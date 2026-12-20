using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PhantasmsArsenal
{
    internal sealed class AircraftMountCompatibility : IDisposable
    {
        private const string HaveDashExternal = "HaveDashII_Single";
        private const string HaveDashInternal = "HaveDashII_SingleInternal";

        private sealed class Rule
        {
            public readonly string Mount;
            public readonly string LegacyMount;
            public readonly string[] Donors;

            public Rule(string mount, string legacyMount, params string[] donors)
            {
                Mount = mount;
                LegacyMount = legacyMount;
                Donors = donors;
            }
        }

        // Only use the donor's eligibility. The Arsenal mount retains its prefab,
        // store count, and JSON key for existing loadouts and multiplayer.
        private static readonly Rule[] Rules =
        {
            new Rule(HaveDashExternal, null, "AAM2_single", "AAM2_double", "AAM2_triple",
                "Aryx_Interceptor1_AAM2_Triple_Compact", "baanish_icarus_AAM2_conformal"),
            new Rule(HaveDashInternal, null, "AAM2_single_internal", "AAM2_double_internal", "AAM2_triple_internal",
                "AAM2x8", "Aryx_KingRaptor_AAM2_x2_Internal_Compact", "Aryx_KingRaptor_AAM2_x3_Internal_Compact",
                "Aryx_Interceptor1_AAM2_Quad_Internal",
                "JP_FS20E_FULL_AAM2_single_internal"),
            new Rule("Apex6_AirRail", null, "AGM_heavy_single", "AGM_heavy_internal*", "AGM84H_Mount*",
                "bomb_250_single", "bomb_250_single_kukri", "bomb_250_internal",
                "bomb_250_glide_single", "bomb_250_glide_internal"),
            new Rule("Apex6_SingleRail", null, "AGM1_*", "bomb_250_single", "bomb_250_single_kukri",
                "bomb_250_glide_single", "bomb_350_glide_single"),
            new Rule("Apex6_Pallet8Mount", null, "UnitCargo", "MunitionsSmallPallet2x4"),
            new Rule("Apex8_Pallet4Mount", null, "UnitCargo", "MunitionsSmallPallet2x4"),
            new Rule("R460_Poseidon_Mount", "R460_Poseidon_Mount_Modded", "AGM_heavy_single",
                "AGM_heavy_internal*", "CruiseMissile1_internal*", "AGM84H_Mount", "AShM1_single",
                "agm_84h_k_slam_er_single_ext", "AGM_heavyx2", "AGM_heavy_double", "AGM_heavy_triple"),
            new Rule("R460_Poseidon_Twin_Mount", null, "AGM_heavyx2", "AGM_heavy_double", "CruiseMissile1_internalx2",
                "CruiseMissile1_internalx3", "CruiseMissile1_internalx4", "CruiseMissile1_internalx6"),
            new Rule("R460_Poseidon_Nuclear_Mount", "R460_Poseidon_Nuclear_Mount_Modded",
                "CruiseMissile20kt_internalx2"),
            new Rule("CB_Blackout_AGM_heavy_single", null, "AGM_heavy_single", "AGM_heavyx2", "AGM_heavy_double",
                "AGM_heavy_triple", "AGM84H_Mount", "AShM1_single", "agm_84h_k_slam_er_single_ext"),
            new Rule("CB_Blackout_AGM_heavy_double", null, "AGM_heavyx2", "AGM_heavy_double", "AGM_heavy_triple"),
            new Rule("CB_Blackout_AGM_heavy_triple", null, "AGM_heavy_triple"),
            new Rule("CB_Blackout_CruiseMissile1_internal", null, "AGM_heavy_internal",
                "AGM_heavy_internalx2", "CruiseMissile1_internal*"),
            new Rule("CB_Blackout_CruiseMissile1_internalx2", null, "AGM_heavy_internalx2",
                "CruiseMissile1_internalx2", "CruiseMissile1_internalx3", "CruiseMissile1_internalx4"),
            new Rule("CB_Blackout_CruiseMissile1_internalx3", null, "CruiseMissile1_internalx3",
                "CruiseMissile1_internalx4", "CruiseMissile1_internalx6"),
            new Rule("CB_Locust_bomb_cluster1_single", null, "bomb_250_single", "bomb_250_single_kukri",
                "bomb_cluster1_single", "bomb_cluster1_single_kukri"),
            new Rule("CB_LawnChair_bomb_cluster1_single", null, "bomb_250_single", "bomb_250_single_kukri",
                "bomb_cluster1_single", "bomb_cluster1_single_kukri"),
            new Rule("CB_Locust_bomb_500_double", null, "bomb_250_double", "bomb_250_double_line",
                "bomb_250_glide_double", "bomb_500_double", "bomb_500_double_line"),
            new Rule("CB_LawnChair_bomb_500_double", null, "bomb_250_double", "bomb_250_double_line",
                "bomb_250_glide_double", "bomb_500_double", "bomb_500_double_line"),
            new Rule("CB_Locust_bomb_250_triple", null, "bomb_250_triple", "bomb_500_triple"),
            new Rule("CB_LawnChair_bomb_250_triple", null, "bomb_250_triple", "bomb_500_triple"),
            new Rule("CB_Locust_bomb_cluster1_single_internal", null, "bomb_250_internal",
                "bomb_250_internalx*", "bomb_250_glide_internal*", "bomb_cluster1_single_internal"),
            new Rule("CB_LawnChair_bomb_cluster1_single_internal", null, "bomb_250_internal",
                "bomb_250_internalx*", "bomb_250_glide_internal*", "bomb_cluster1_single_internal"),
            new Rule("CB_Locust_bomb_cluster1_dual_internal", null, "bomb_250_internalx2",
                "bomb_250_internalx3", "bomb_cluster1_dual_internal"),
            new Rule("CB_LawnChair_bomb_cluster1_dual_internal", null, "bomb_250_internalx2",
                "bomb_250_internalx3", "bomb_cluster1_dual_internal"),
            new Rule("CB_Locust_bomb_cluster1_triple_internal", null, "bomb_250_internalx3"),
            new Rule("CB_LawnChair_bomb_cluster1_triple_internal", null, "bomb_250_internalx3"),
            new Rule("SPICE1000_Single", null),
            new Rule("SPICE1000_Dual", null)
        };

        private static readonly FieldInfo PylonOptions = AccessTools.Field(typeof(Hardpoint), "pylonOptions");
        private static readonly Type PylonOptionType = AccessTools.Inner(typeof(Hardpoint), "HardpointPylon");
        private static readonly FieldInfo PylonOptionMount = PylonOptionType == null ? null : AccessTools.Field(PylonOptionType, "mount");
        private static readonly FieldInfo PylonOptionRenderer = PylonOptionType == null ? null : AccessTools.Field(PylonOptionType, "renderer");

        private static AircraftMountCompatibility instance;
        private readonly Harmony harmony = new Harmony("ua.ncmod.arsenal.aircraft-mounts");
        private readonly ManualLogSource log;

        internal AircraftMountCompatibility(ManualLogSource logger)
        {
            instance = this;
            log = logger;
            var runner = AccessTools.TypeByName("Blueprinter.PatchRunner");
            var apply = runner == null ? null : AccessTools.Method(runner, "ApplyAllOps", new[] { typeof(Encyclopedia) });
            if (apply != null)
                harmony.Patch(apply, postfix: new HarmonyMethod(typeof(AircraftMountCompatibility), nameof(AfterBlueprinterOps)));
            else
                log.LogWarning("Blueprinter operation hook unavailable. Arsenal will check stock mounts when aircraft are initialized.");

            harmony.Patch(AccessTools.Method(typeof(WeaponManager), "InitializeWeaponManager"),
                prefix: new HarmonyMethod(typeof(AircraftMountCompatibility), nameof(BeforeWeaponManager)));
            harmony.Patch(AccessTools.Method(typeof(LoadoutSelector), "AssignAircraft"),
                prefix: new HarmonyMethod(typeof(AircraftMountCompatibility), nameof(BeforeLoadout)));
            harmony.Patch(AccessTools.Method(typeof(WeaponSelector), "PopulateOptions"),
                prefix: new HarmonyMethod(typeof(AircraftMountCompatibility), nameof(BeforeStationOptions)));
            harmony.Patch(AccessTools.Method(typeof(Hardpoint), "SpawnMount"),
                postfix: new HarmonyMethod(typeof(AircraftMountCompatibility), nameof(FitAgniPoseidon)));
            if (PylonOptions != null && PylonOptionMount != null && PylonOptionRenderer != null)
                harmony.Patch(AccessTools.Method(typeof(Hardpoint), "ShowPylon"),
                    postfix: new HarmonyMethod(typeof(AircraftMountCompatibility), nameof(ShowPoseidonDonorPylon)));
        }

        private static void AfterBlueprinterOps(Encyclopedia __0)
        {
            if (!__0 || __0.aircraft == null || instance == null) return;
            int additions = 0, aircraftCount = 0, both = 0, combined = 0;
            var missing = new List<string>();
            var byMount = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var definition in __0.aircraft)
            {
                int count = ApplyDefinition(definition, Encyclopedia.WeaponLookup, byMount);
                if (definition && definition.unitPrefab)
                {
                    var sets = definition.unitPrefab.GetComponentInChildren<WeaponManager>(true)?.hardpointSets;
                    if (sets != null && sets.Length > 0)
                    {
                        bool air = false, strike = false;
                        foreach (var set in sets)
                        {
                            if (set?.weaponOptions == null) continue;
                            air |= set.weaponOptions.Exists(o => o && o.jsonKey?.StartsWith("QAAM_", StringComparison.Ordinal) == true);
                            if (!set.weaponOptions.Exists(o => o && o.jsonKey?.StartsWith("MPBM_", StringComparison.Ordinal) == true)) continue;
                            strike = true;
                            if (IsCombined(set)) combined++;
                        }
                        if (air && strike) both++;
                        else missing.Add(definition.jsonKey + (air ? " (no MPBM)" : strike ? " (no QAAM)" : " (neither)"));
                    }
                }
                if (count == 0) continue;
                additions += count;
                aircraftCount++;
            }
            instance.log.LogInfo($"QAAM and MPBM on {both} aircraft, MPBM combined slots: {combined}. Missing: {string.Join(", ", missing)}");
            instance.log.LogInfo($"Stock hardpoints added {additions} Arsenal options across {aircraftCount} aircraft.");
            foreach (var result in byMount)
                instance.log.LogInfo($"Stock hardpoints added {result.Key} to {result.Value} stations.");
        }

        private static void BeforeWeaponManager(WeaponManager __instance)
        {
            if (!__instance.GetComponentInParent<Aircraft>()) return;
            Apply(__instance, Encyclopedia.WeaponLookup);
        }

        private static void BeforeLoadout(Aircraft __0)
        {
            if (!__0) return;
            ApplyDefinition(__0.definition, Encyclopedia.WeaponLookup);
            Apply(__0.weaponManager, Encyclopedia.WeaponLookup);
        }

        private static void BeforeStationOptions(HardpointSet __2)
        {
            ApplyMissiles(new[] { __2 }, Encyclopedia.WeaponLookup, null, true);
            ApplyStation(__2, Encyclopedia.WeaponLookup);
        }

        private static void FitAgniPoseidon(Aircraft __0, NuclearOption.SavedMission.Loadout.Mount __1, GameObject __result)
        {
            var mount = __1.WeaponMount;
            if (!__result || !__0 || !__0.definition || __0.definition.jsonKey != "1509_palafighter1" || !mount)
                return;
            if (mount.jsonKey != "R460_Poseidon_Mount" && mount.jsonKey != "R460_Poseidon_Nuclear_Mount")
                return;

            // The Agni places the attachment at the underside of its existing pylon.
            // The standard single Poseidon extends 0.145 m above that attachment.
            __result.transform.localPosition += Vector3.down * 0.15f;
        }

        private static void ShowPoseidonDonorPylon(Hardpoint __instance, bool __0)
        {
            var mount = __instance.GetMount().WeaponMount;
            if (!__0 || !mount || mount.jsonKey?.StartsWith("R460_Poseidon_", StringComparison.Ordinal) != true)
                return;
            if (!(PylonOptions.GetValue(__instance) is Array options) || options.Length == 0) return;
            var rule = Array.Find(Rules, item => item.Mount == mount.jsonKey || item.LegacyMount == mount.jsonKey);
            if (rule == null) return;
            Renderer donorRenderer = null;
            int donorRank = int.MaxValue;
            foreach (var option in options)
            {
                if (option == null || !(PylonOptionRenderer.GetValue(option) is Renderer renderer) || !renderer) continue;
                var stockMount = PylonOptionMount.GetValue(option) as WeaponMount;
                if (renderer.enabled || stockMount == mount) return;
                if (!stockMount) continue;
                var rank = Array.FindIndex(rule.Donors, donor => MatchesDonor(stockMount.jsonKey, donor));
                if (rank < 0 || rank >= donorRank) continue;
                donorRank = rank;
                donorRenderer = renderer;
            }
            if (donorRenderer) donorRenderer.enabled = true;
        }

        private static int ApplyDefinition(AircraftDefinition definition, Dictionary<string, WeaponMount> mounts,
            Dictionary<string, int> byMount = null)
        {
            return definition && definition.unitPrefab
                ? Apply(definition.unitPrefab.GetComponentInChildren<WeaponManager>(true), mounts, byMount)
                : 0;
        }

        private static int Apply(WeaponManager manager, Dictionary<string, WeaponMount> mounts,
            Dictionary<string, int> byMount = null)
        {
            if (!manager || manager.hardpointSets == null) return 0;
            int additions = ApplyMissiles(manager.hardpointSets, mounts, byMount);
            foreach (var station in manager.hardpointSets)
                additions += ApplyStation(station, mounts, byMount);
            return additions;
        }

        // Match by vanilla WeaponInfo so renamed and third-party racks also qualify.
        // Use a secondary family only when the whole aircraft lacks the primary one.
        private static readonly string[] AirDonors = { "AAM1_single", "AAM2_single", "AAM3_single", "IRMS1_double" };
        private static readonly string[] StrikeDonors = { "BallisticMissile1_single", "AGM_heavy_single", "bomb_500_single",
            "bomb_500_glide_single", "AShM1_single", "AShM2_single", "CruiseMissile1_internalx2", "ARM1_single" };
        private static readonly string[] LightDonors = { "AGM1_single", "bomb_250_single", "missile_ufo_internal" };

        private static bool HasStockInfo(WeaponMount option, string[] donors, Dictionary<string, WeaponMount> mounts)
        {
            foreach (var key in donors)
                if (option.jsonKey == key || (option.info && mounts.TryGetValue(key, out var stock) && stock && stock.info == option.info))
                    return true;
            return false;
        }

        private static bool IsCombined(HardpointSet station) =>
            station.name?.IndexOf("combined", StringComparison.OrdinalIgnoreCase) >= 0;

        private static int DonorTier(WeaponMount option, Dictionary<string, WeaponMount> mounts)
        {
            if (!option || option.Cargo || option.turret || option.NotAllowed(true) || option.ammo < 1) return 0;
            if (HasStockInfo(option, AirDonors, mounts))
                return HasStockInfo(option, Mmr, mounts) ? 1 : 2;
            if (HasStockInfo(option, StrikeDonors, mounts))
                return HasStockInfo(option, Piledriver, mounts) ? 3 : 4;
            if (HasStockInfo(option, LightDonors, mounts)) return 5;
            // Some packs clone both the mount and its info but retain the stock family in the key.
            var key = option.jsonKey;
            if (key == null || key.StartsWith("CB_", StringComparison.Ordinal)) return 0;
            if (key.Contains("_AAM1_")) return 1;
            if (key.Contains("_BallisticMissile1_single")) return 3;
            if (key.Contains("_AGM_heavy_") || key.Contains("_bomb_500_") || key.Contains("_AShM2_")) return 4;
            return 0;
        }

        private static readonly string[] Mmr = { "AAM1_single" };
        private static readonly string[] Piledriver = { "BallisticMissile1_single" };
        private static readonly string[] ExternalAir = { null, "QAAM_Single", "QAAM_Twin", "QAAM_Triple" };
        private static readonly string[] InternalAir = { null, "QAAM_InternalSingle", "QAAM_InternalTwin", "QAAM_InternalTriple" };

        private static int AddOption(HardpointSet station, string key, Dictionary<string, WeaponMount> mounts,
            Dictionary<string, int> counts)
        {
            if (!mounts.TryGetValue(key, out var mount) || !mount || !mount.prefab ||
                station.weaponOptions.Exists(o => o && o.jsonKey == key)) return 0;
            station.weaponOptions.Add(mount);
            if (counts != null)
            {
                counts.TryGetValue(key, out int count);
                counts[key] = count + 1;
            }
            return 1;
        }

        private static int ApplyMissiles(HardpointSet[] stations, Dictionary<string, WeaponMount> mounts,
            Dictionary<string, int> counts, bool primaryOnly = false)
        {
            if (mounts == null) return 0;
            int bestAir = primaryOnly ? 1 : 9, bestStrike = primaryOnly ? 1 : 9;
            var candidates = new List<(HardpointSet station, WeaponMount donor, int air, int strike)>();
            foreach (var station in stations)
            {
                if (station?.weaponOptions == null) continue;
                bool combined = IsCombined(station);
                foreach (var donor in station.weaponOptions)
                {
                    int tier = DonorTier(donor, mounts);
                    if (tier == 0) continue;
                    int air = tier <= 2 ? tier : 3;
                    int strike = combined ? 10 : tier == 3 ? 1 : tier == 4 ? 2 : tier == 5 ? 3 : 4;
                    bestAir = Math.Min(bestAir, air);
                    bestStrike = Math.Min(bestStrike, strike);
                    candidates.Add((station, donor, air, strike));
                }
            }
            int added = 0;
            foreach (var c in candidates)
            {
                bool bay = c.donor.missileBay;
                if (c.air == bestAir)
                {
                    int count = c.air <= 2 ? Math.Min(3, c.donor.ammo) : 1;
                    added += AddOption(c.station, (bay ? InternalAir : ExternalAir)[count], mounts, counts);
                }
                if (c.strike == bestStrike)
                {
                    string key = !bay ? "MPBM_Single" : c.strike == 1 && c.donor.ammo >= 2
                        ? "MPBM_InternalTwin" : "MPBM_InternalSingle";
                    added += AddOption(c.station, key, mounts, counts);
                }
            }
            return added;
        }

        private static bool MatchesDonor(string key, string donor)
        {
            if (key == null) return false;
            return donor.EndsWith("*", StringComparison.Ordinal)
                ? key.Length >= donor.Length - 1 && string.CompareOrdinal(key, 0, donor, 0, donor.Length - 1) == 0
                : key == donor;
        }

        private static int ApplyStation(HardpointSet station, Dictionary<string, WeaponMount> mounts,
            Dictionary<string, int> byMount = null)
        {
            if (station?.weaponOptions == null || station.weaponOptions.Count == 0 || mounts == null) return 0;
            var existing = new HashSet<string>(StringComparer.Ordinal);
            bool stockBombStation = false;
            bool scytheExternal = false;
            bool scytheInternal = false;
            var scytheInfo = mounts.TryGetValue("AAM2_single", out var scythe) && scythe ? scythe.info : null;
            foreach (var option in station.weaponOptions)
            {
                if (!option || string.IsNullOrEmpty(option.jsonKey)) continue;
                existing.Add(option.jsonKey);
                stockBombStation |= option.jsonKey.StartsWith("bomb_", StringComparison.Ordinal);
                if (scytheInfo && option.info == scytheInfo && !option.NotAllowed(false))
                {
                    scytheExternal |= !option.missileBay;
                    scytheInternal |= option.missileBay;
                }
            }
            int additions = 0;
            foreach (var rule in Rules)
            {
                if (existing.Contains(rule.Mount) || (rule.LegacyMount != null && existing.Contains(rule.LegacyMount))) continue;
                if (!mounts.TryGetValue(rule.Mount, out var mount) || !mount || !mount.prefab) continue;
                var hasDonor = rule.Donors.Length == 0 ? stockBombStation :
                    Array.Exists(rule.Donors, donor => donor.EndsWith("*", StringComparison.Ordinal)
                        ? station.weaponOptions.Exists(option => option && MatchesDonor(option.jsonKey, donor))
                        : existing.Contains(donor));
                if (!hasDonor && !(rule.Mount == HaveDashExternal && scytheExternal) &&
                    !(rule.Mount == HaveDashInternal && scytheInternal)) continue;
                if (mount.Cargo && (station.hardpoints == null ||
                    !station.hardpoints.Exists(h => h?.bayDoors?.Length > 0 && h.GetCargoDoor()))) continue;

                station.weaponOptions.Add(mount);
                existing.Add(rule.Mount);
                additions++;
                if (byMount != null)
                {
                    byMount.TryGetValue(rule.Mount, out var count);
                    byMount[rule.Mount] = count + 1;
                }
            }
            return additions;
        }

        public void Dispose()
        {
            harmony.UnpatchSelf();
            if (instance == this) instance = null;
        }
    }
}
