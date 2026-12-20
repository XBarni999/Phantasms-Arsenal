using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PhantasmsArsenal
{
    internal sealed class ExperimentalMissiles : IDisposable
    {
        private const string BurstWeapon = "WI_MPBM";
        private const string ManeuverWeapon = "WI_QAAM";
        private const float BurstFuseRadius = 90f;
        private const float ReattackWindow = 4f;
        private static readonly AccessTools.FieldRef<Missile, MissileSeeker> ActiveSeeker =
            AccessTools.FieldRefAccess<Missile, MissileSeeker>("seeker");
        private static readonly FieldInfo InfraredSource = AccessTools.Field(typeof(IRSeeker), "IRTarget");
        private static readonly MethodInfo LoseInfraredLock = AccessTools.Method(typeof(IRSeeker), "LoseLock");
        private readonly Harmony harmony = new Harmony("ua.ncmod.arsenal.experimental-missiles");

        internal ExperimentalMissiles(ManualLogSource log)
        {

            if (InfraredSource == null || LoseInfraredLock == null)
            {
                log.LogError("MPBM and QAAM flight extensions require Nuclear Option 0.34.6.");
                return;
            }

            harmony.Patch(AccessTools.Method(typeof(ARHSeeker), nameof(ARHSeeker.Initialize)),
                prefix: Patch(nameof(SelectBurstSeeker)));
            harmony.Patch(AccessTools.Method(typeof(Missile), "ServerFixedUpdate"),
                postfix: Patch(nameof(CheckBurstFuse)));
            harmony.Patch(AccessTools.Method(typeof(Missile), "CalcRange"), postfix: Patch(nameof(CapRange)));
            harmony.Patch(AccessTools.Method(typeof(Missile), "Detonate"), prefix: Patch(nameof(BeforeDetonate)),
                postfix: Patch(nameof(AfterDetonate)));

            harmony.Patch(AccessTools.Method(typeof(Missile), "StartMissile"), postfix: Patch(nameof(AttachExhaust)));
            harmony.Patch(AccessTools.Method(typeof(IRSeeker), nameof(IRSeeker.Seek)),
                postfix: Patch(nameof(CheckReattack)));
            log.LogInfo("MPBM single blast, QAAM single reattack enabled.");
        }

        public void Dispose() => harmony.UnpatchSelf();

        private static HarmonyMethod Patch(string name) =>
            new HarmonyMethod(typeof(ExperimentalMissiles), name);

        private static bool IsWeapon(Missile missile, string name) =>
            missile && missile.GetWeaponInfo()?.name == name;

        private static bool IsAirTarget(Unit target) =>
            target && target.definition != null && target.definition.typeIdentity.air > 0f;

        private static bool SelectBurstSeeker(Missile ___missile, Unit target, GlobalPosition aimpoint)
        {
            if (!IsWeapon(___missile, BurstWeapon) || !target || IsAirTarget(target))
                return true;

            var optical = ___missile.GetComponent<OpticalSeeker>();
            if (!optical)
                return true;

            ActiveSeeker(___missile) = optical;
            optical.Initialize(target, aimpoint);
            return false;
        }

        private static void CheckBurstFuse(Missile __instance, Unit ___target)
        {
            if (!IsWeapon(__instance, BurstWeapon) || __instance.disabled || !__instance.IsArmed() ||
                !__instance.IsTangible() || __instance.timeSinceSpawn < 1f || !IsAirTarget(___target))
                return;

            var missilePosition = __instance.rb.position;
            var offset = ___target.transform.position - missilePosition;
            if (offset.sqrMagnitude <= BurstFuseRadius * BurstFuseRadius &&
                !Physics.Linecast(missilePosition, ___target.transform.position, PhysicsLayers.StaticsMask))
                __instance.Detonate(-__instance.rb.linearVelocity, false, false);
        }

        private static void CapRange(Missile __instance, ref float __result, ref float noEscapeDistance)
        {
            var info = __instance.GetWeaponInfo();
            if (!info || (info.name != ManeuverWeapon && info.name != BurstWeapon)) return;
            __result = Mathf.Clamp(__result, 0f, info.targetRequirements.maxRange);
            noEscapeDistance = Mathf.Clamp(noEscapeDistance, 0f, __result);
        }

        // Run once on the authority, including a dedicated server without a local RPC client.
        private static void BeforeDetonate(Missile __instance, out bool __state)
        {
            __state = __instance && !__instance.disabled && __instance.IsServer &&
                IsWeapon(__instance, BurstWeapon) && __instance.IsArmed();
        }

        private static void AfterDetonate(Missile __instance, bool __state)
        {
            if (__state && __instance.disabled)
                BurstZone.ApplyBlast(__instance.transform.position, __instance.ownerID);
        }

        private static void AttachExhaust(Missile __instance)
        {
            var name = __instance.GetWeaponInfo()?.name;
            if (name == "WI_R460_Poseidon" || name == "WI_R460_Poseidon_Nuclear" || name == "WI_R460_Poseidon_TEL")
            {
                if (!__instance.GetComponent<PoseidonExhaust>())
                    __instance.gameObject.AddComponent<PoseidonExhaust>().Bind(__instance);
                return;
            }
            if (name == BurstWeapon && !__instance.GetComponent<BurstExhaust>())
                __instance.gameObject.AddComponent<BurstExhaust>().Bind(__instance);
        }

        private static void CheckReattack(IRSeeker __instance, Missile ___missile, Unit ___targetUnit)
        {
            if (!IsWeapon(___missile, ManeuverWeapon) || ___missile.disabled)
                return;

            var state = ___missile.GetComponent<ReattackState>();
            var source = InfraredSource.GetValue(__instance) as IRSource;
            if (!___targetUnit || ___targetUnit.disabled || source == null || !source.transform ||
                source.flare || ___missile.targetID.NotValid)
            {
                ___missile.SetProxyFuse(null, null);
                if (state)
                    state.Spent = true;
                return;
            }

            if (!state)
                state = ___missile.gameObject.AddComponent<ReattackState>();
            if (state.Spent)
                return;

            var offset = source.transform.position - ___missile.rb.position;
            var forward = ___missile.transform.forward;
            var alignment = Vector3.Dot(forward, offset.normalized);
            if (!state.Turning)
            {
                if (offset.sqrMagnitude < 450f * 450f)
                    state.MadeClosePass = true;
                if (!state.MadeClosePass || alignment > -0.12f || !___missile.EngineOn())
                    return;

                state.Turning = true;
                state.Deadline = ___missile.timeSinceSpawn + ReattackWindow;
                ___missile.SetProxyFuse(null, null);
            }

            if (___missile.timeSinceSpawn >= state.Deadline || !___missile.EngineOn())
            {
                state.Spent = true;
                LoseInfraredLock.Invoke(__instance, null);
                InfraredSource.SetValue(__instance, null);
                return;
            }

            if (alignment >= 0.55f &&
                !Physics.Linecast(___missile.rb.position, source.transform.position, PhysicsLayers.StaticsMask))
            {
                state.Spent = true;
                ___missile.SetProxyFuse(source.transform, ___targetUnit.rb);
                ___targetUnit.GetComponent<Aircraft>()?.LockedByMissile(___missile);
                return;
            }

            // A lead solution behind the missile can flip repeatedly. Aim through
            // the turn until the native seeker can resume a forward attack.
            var axis = Vector3.Cross(forward, offset);
            if (axis.sqrMagnitude < 0.001f)
                axis = ___missile.transform.up;
            var direction = Quaternion.AngleAxis(55f, axis.normalized) * forward;
            ___missile.SetAimpoint(___missile.GlobalPosition() + direction * 600f, Vector3.zero);
        }
    }

    internal sealed class ReattackState : MonoBehaviour
    {
        public bool MadeClosePass;
        public bool Turning;
        public bool Spent;
        public float Deadline;
    }

    internal static class BurstZone
    {
        private const float Radius = 150f;

        // Fraction of remaining part HP. Only the central region can break a fresh part.
        internal static float DamageFraction(float distance)
        {
            if (distance <= 90f) return Mathf.Lerp(1.55f, 1.02f, distance / 90f);
            if (distance <= 130f) return Mathf.Lerp(1.02f, .18f, (distance - 90f) / 40f);
            if (distance <= 140f) return Mathf.Lerp(.18f, .10f, (distance - 130f) / 10f);
            return Mathf.Lerp(.10f, 0f, (distance - 140f) / 10f);
        }

        internal static void ApplyBlast(Vector3 center, PersistentID owner)
        {
            // The stock preset handles map scenery. Include ground units as well as aircraft here.
            // Gather before dealing damage so detaching a part cannot change this snapshot.
            var parts = new Dictionary<UnitPart, float>();
            foreach (var hit in Physics.OverlapSphere(center, Radius, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!hit) continue;
                var part = hit.GetComponentInParent<UnitPart>();
                if (!part || !part.parentUnit || part.hitPoints <= 0f || part.parentUnit is Missile) continue;
                var point = hit.bounds.ClosestPoint(center);
                if (Physics.Linecast(center + Vector3.up * .5f, point, out var cover, PhysicsLayers.StaticsMask) &&
                    cover.collider != hit && cover.collider.GetComponentInParent<UnitPart>()?.parentUnit != part.parentUnit) continue;
                float distance = Vector3.Distance(center, point);
                if (part.parentUnit.GetComponent<Aircraft>())
                {
                    // Use the aircraft centre at the rim, so a long wing cannot cause a sudden damage jump.
                    float pivot = Vector3.Distance(center, part.parentUnit.transform.position);
                    distance = Mathf.Lerp(distance, pivot, Mathf.InverseLerp(90f, 110f, pivot));
                }
                float loss = part.hitPoints * DamageFraction(distance);
                if (loss > 0 && (!parts.TryGetValue(part, out float previous) || previous < loss))
                    parts[part] = loss;
            }
            foreach (var entry in parts)
            {
                if (!entry.Key || !entry.Key.parentUnit) continue;
                IDamageable victim = entry.Key;
                float tolerance = Mathf.Max(.01f, victim.GetArmorProperties().blastTolerance);
                victim.TakeDamage(0f, entry.Value * tolerance, 1f, 0f, 0f, owner);
            }
        }
    }
}
