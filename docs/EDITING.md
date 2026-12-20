# Editing Phantasm's Arsenal

Open the Blueprinter project and navigate to:

`Assets/Blueprinter/Mods/PhantasmsArsenal/Packs/`

Each pack has its own folder: **Poseidon**, **Killjoy**, **Apex**, **CircuitBreaker**, **HaveDashII**, **Spice1000** and **ExperimentalMissiles**.

MPBM and QAAM share the ExperimentalMissiles folder. The editable Blender sources live in `Art/MissilePrototypes`. The editor script expects the checkout beside Blueprinter-Editor in a folder named Phantasm's Arsenal. Set the ARSENAL_REPOSITORY environment variable before starting Unity to override this path.

| Folder | What to edit |
| --- | --- |
| Prefabs | Missile/drone body, seeker, motor, mass, effects and deployable objects |
| Mounts | Weapon racks, pylons and cargo mounts |
| WeaponInfo | Display name, description, range, icon and weapon category |
| Definitions | Unit identity and detectability |
| MountInfo | Ammunition count and mounting data |
| Operations | Carrier compatibility and Blueprinter registration |
| Models | Imported meshes and their source materials |
| Materials / Textures / Icons | Appearance and inventory images |
| Animations | Wing deployment and other authored animations |

## Weapon map

| Weapon | Pack / prefab |
| --- | --- |
| Poseidon conventional | Poseidon/Prefabs/R_460_Poseidon_TEST.prefab |
| Poseidon nuclear | Poseidon/Prefabs/R_460_Poseidon_Nuclear.prefab |
| Poseidon TEL missile | Poseidon/Prefabs/R_460_Poseidon_TEL.prefab |
| Poseidon TEL vehicle | Poseidon/Prefabs/R460_Poseidon_TEL.prefab |
| Killjoy conventional | Killjoy/Prefabs/Kinzhal_HE.prefab |
| Killjoy nuclear | Killjoy/Prefabs/Kinzhal_Nuclear.prefab |
| Apex ground drone | Apex/Prefabs/Apex6_Ground.prefab |
| Apex airborne drone | Apex/Prefabs/Apex8_Air.prefab |
| Apex pallets | Apex/Prefabs/Apex6_Pallet8.prefab and Apex8_Pallet4.prefab |
| Blackout | CircuitBreaker/Prefabs/Blackout.prefab |
| Locust dispenser | CircuitBreaker/Prefabs/Locust.prefab |
| Lawn Chair dispenser | CircuitBreaker/Prefabs/LawnChair.prefab |
| Locust contact mine | CircuitBreaker/Prefabs/LocustMine.prefab |
| Zhdan smart mine | CircuitBreaker/Prefabs/ZhdanMine.prefab |

Edit the combined pack directly. Original separate mod folders are retained as reference; their Unity GUIDs differ from the combined copy. Keep internal weapon keys unchanged unless you also update runtime matching logic. Existing custom names and icons were copied without redesign.

Arsenal also adds mount options at runtime based on the stock mounts already present in each station. See `Runtime/AircraftMountCompatibility.cs` for the stock-to-Arsenal mappings. Locust and Lawn Chair use separate matching rules for single, dual, and triple racks and internal bays. Apex pallets require an existing pallet option and a cargo door. Aircraft that adopt the supported stock mounts receive the corresponding options when Blueprinter finishes loading or when the game initializes the aircraft or its loadout screen.

The SPICE-1000 prototype uses the stock optical glide-bomb components and supports the existing I-TGT designation flow. Its editor assets are in `Packs/Spice1000`. The 60 km target-range setting and in-game damage value are balance parameters. Stations that offer a stock bomb get single and dual options, with a maximum of two SPICE rounds per physical hardpoint.

Runtime C# belongs under the repository's `Runtime` folders. Gameplay scripts are compiled into the DLL, not imported as duplicate game scripts in Unity.

## Build

For the Nuclear Option 0.35 port, use Blueprinter 2.2.0 or later with the matching Unity 6 editor. The local 0.35.1 project uses Unity 6000.3.28f1. Import the game assemblies and assets into that project, refresh operation references, and build `_donotship` before building Arsenal. Keep the `PhantasmsArsenal` folder and its `.meta` files together.

1. Save the edited assets.
2. Open Blueprinter's standard Mod Builder and select `PhantasmsArsenal`.
3. Use display name `Phantasm's Arsenal` and version `1.0.0`, then copy the output into the repository's `Bundles` folder.
4. Run `dotnet build Runtime/Arsenal.csproj -c Release`. Set both `GameDir` and `BlueprinterProject` when overriding local paths. The project takes `Assembly-CSharp.dll` from the Blueprinter editor and the other managed dependencies from the game installation, so both need to target the same game version.
5. Install `Runtime/bin/Release/net472/Phantasms-Arsenal.dll`, restart the game, and test the changed weapon in a mission.

When updating the repository after editing in Unity, copy the mod folder together with its `.meta` files into `UnityAssets/PhantasmsArsenal`.
