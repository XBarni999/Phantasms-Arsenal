using System;
using System.Collections;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace Apex6AmmoVisuals
{
    [BepInPlugin("ua.ncmod.apex6.ammo-visuals", "Apex-6", "1.2.1")]
    [BepInDependency("com.nikkorap.blueprinter", "2.0.1")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private Harmony harmony;
        internal const float EngagementRange = 137000f;
        private const float Apex8SpeedLimit = 890f / 3.6f;
        private void Awake()
        {
            harmony = new Harmony("ua.ncmod.apex6.ammo-visuals");
            harmony.Patch(AccessTools.Method(typeof(Weapon), nameof(Weapon.SetWeaponStation)),
                postfix: new HarmonyMethod(typeof(Plugin), nameof(StationAssigned)));
            harmony.Patch(AccessTools.Method(typeof(Missile), "CalcRange"),
                postfix: new HarmonyMethod(typeof(Plugin), nameof(LimitRange)));
            harmony.Patch(AccessTools.Method(typeof(Missile), "StartMissile"),
                postfix: new HarmonyMethod(typeof(Plugin), nameof(DeployAirWings)));
            harmony.Patch(AccessTools.Method(typeof(Missile), "ServerFixedUpdate"),
                prefix: new HarmonyMethod(typeof(Plugin), nameof(LimitApex8Speed)));
            PalletHooks.Install(harmony);
            // Also cover a launcher already loaded when the plugin is enabled.
            foreach (var launcher in FindObjectsByType<MissileLauncher>(FindObjectsSortMode.None))
            {
                var unit = launcher.GetComponentInParent<GroundVehicle>();
                if (!unit || unit.weaponStations == null) continue;
                foreach (var station in unit.weaponStations)
                    if (station.Weapons.Contains(launcher)) Attach(launcher, station);
            }
            Logger.LogInfo("Apex and Poseidon station visuals enabled.");
        }
        private static bool IsDroneInfo(WeaponInfo info) => info != null &&
            (info.name == "WI_Apex6_Air" || info.name == "WI_Apex6_Ground" ||
             info.name == "WI_Apex8_Ground" || info.name == "WI_Apex6_PalletDrone");
        private static void LimitRange(Missile __instance, ref float __result, ref float noEscapeDistance)
        {
            var info = __instance == null ? null : __instance.GetWeaponInfo();
            if (!IsDroneInfo(info)) return;
            // Preserve shorter native estimates, but never advertise beyond the mission envelope.
            __result = Mathf.Min(__result, EngagementRange);
            noEscapeDistance = Mathf.Min(noEscapeDistance, __result);
        }
        private static bool IsApex8(WeaponInfo info) => info &&
            (info.name == "WI_Apex6_Air" || info.name == "WI_Apex8_Ground");

        private static void LimitApex8Speed(Missile __instance)
        {
            // The air-launched WeaponInfo also supplies the Apex-8 cargo pallet.
            if (__instance.speed <= Apex8SpeedLimit || !IsApex8(__instance.GetWeaponInfo())) return;

            var body = __instance.rb;
            if (body) body.linearVelocity = Vector3.ClampMagnitude(body.linearVelocity, Apex8SpeedLimit);
        }

        private static void DeployAirWings(Missile __instance)
        {
            var info = __instance == null ? null : __instance.GetWeaponInfo();
            if (!IsApex8(info)) return;
            var model = __instance.transform.Find("Apex6_Visual");
            var animation = model == null ? null : model.GetComponentInChildren<Animation>();
            if (animation == null || animation.clip == null) return;
            __instance.StartCoroutine(PlayAfterSeparation(animation));
        }
        private static IEnumerator PlayAfterSeparation(Animation animation)
        {
            yield return new WaitForSeconds(0.2f);
            if (animation != null) animation.Play();
        }
        private static void StationAssigned(Weapon __instance, WeaponStation __0)
        {
            if (__instance is MissileLauncher launcher) Attach(launcher, __0);
        }
        private static void Attach(MissileLauncher __instance, WeaponStation station)
        {
            if (__instance == null || __instance.missile == null ||
                (__instance.missile.jsonKey != "Apex6_Ground" && __instance.missile.jsonKey != "Apex8_Ground" &&
                 __instance.missile.jsonKey != "R_460_Poseidon_TEL")) return;
            var view = __instance.GetComponent<RailAmmoView>();
            if (view == null) view = __instance.gameObject.AddComponent<RailAmmoView>();
            view.Bind(__instance, station);
        }
        private void OnDestroy() { harmony?.UnpatchSelf(); }
    }

    // Visual-only. Never write to the station, the ammo counter or its cell index.
    public sealed class RailAmmoView : MonoBehaviour
    {
        private static readonly FieldInfo Cell = AccessTools.Field(typeof(MissileLauncher), "currentCell");
        private MissileLauncher launcher;
        private WeaponStation station;
        private GameObject[] models;
        private bool caps;
        private int previousAmmo, previousCell, lastNativeCell;

        public void Bind(MissileLauncher value, WeaponStation assigned)
        {
            if (launcher == value && station == assigned) return;
            OnDisable();
            station = null;
            if (assigned == null) return;
            launcher = value;
            var unit = value.GetComponentInParent<GroundVehicle>();
            if (!unit || Cell == null) return;
            string key = value.missile.jsonKey;
            caps = key == "R_460_Poseidon_TEL";
            models = new GameObject[caps ? 2 : key == "Apex8_Ground" ? 4 : 6];
            string prefix = caps ? "PodCap_" : "LoadedDrone_";
            foreach (var t in unit.GetComponentsInChildren<Transform>(true))
            {
                string name = t.name;
                if (name.StartsWith(prefix, StringComparison.Ordinal) &&
                    int.TryParse(name.Substring(prefix.Length), out int index) && index >= 1 && index <= models.Length)
                    models[index - 1] = t.gameObject;
            }
            station = assigned;
            if (isActiveAndEnabled) Subscribe();
        }

        private void OnEnable() => Subscribe();
        private void Subscribe()
        {
            if (station == null) return;
            previousAmmo = -1;
            station.OnUpdated += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (!launcher) return;
            int count = models.Length;
            // RpcSyncAmmoCount changes the station only. A shared station's
            // aggregate count cannot describe a single launcher.
            bool single = station != null && station.Weapons.Count == 1 && station.FullAmmo == count;
            int ammo = Mathf.Clamp(single ? station.Ammo : launcher.ammo, 0, count);
            int native = ((int)Cell.GetValue(launcher) % count + count) % count;
            if (ammo == previousAmmo && native == lastNativeCell) return;
            int next = native;
            if (single && native == lastNativeCell && previousAmmo >= 0)
                next = (previousCell + Mathf.Max(0, previousAmmo - ammo)) % count;
            if (caps && previousAmmo == ammo + 1)
            {
                int fired = (next + count - 1) % count;
                var cap = models[fired];
                if (cap && cap.activeInHierarchy)
                    StartCoroutine(Toss(cap, fired == 0 ? -1 : 1));
            }
            previousCell = next;
            lastNativeCell = native;
            previousAmmo = ammo;
            for (int i = 0; i < count; i++)
            {
                bool loaded = (i - next + count) % count < ammo;
                if (models[i] && models[i].activeSelf != loaded) models[i].SetActive(loaded);
            }
        }

        private IEnumerator Toss(GameObject source, int side)
        {
            // Use the floating origin so a world shift cannot separate the effect from the vehicle.
            var cap = Instantiate(source, Datum.origin, true);
            Destroy(cap, 1.65f);
            var tr = cap.transform;
            var start = tr.localPosition;
            var rotation = tr.localRotation;
            var travel = rotation * new Vector3(side * 4f, 3f, 5f);
            for (float t = 0; cap && t < 1.6f; t += Time.deltaTime)
            {
                tr.localPosition = start + travel * t + Vector3.down * (6f * t * t);
                tr.localRotation = rotation * Quaternion.Euler(420f*t, side*310f*t, 90f*t);
                yield return null;
            }
            if (cap) Destroy(cap);
        }

        private void OnDisable()
        {
            if (station != null) station.OnUpdated -= Refresh;
            StopAllCoroutines();
        }
    }
}
