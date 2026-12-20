# Phantasm's Arsenal

One DLL containing editable Blueprinter weapon packs and an **I-TGT GPS targeting system** for **Nuclear Option**.

![Updated Apex-6 ground launcher](docs/images/apex-6-launcher.png)

[Download the latest release](https://github.com/XBarni999/Phantasms-Arsenal/releases/latest) · [GPS quick start](docs/ITGT-QUICKSTART.md) · [GPS planning guide](docs/ITGT-GUIDE.md) · [Weapon gallery](docs/GALLERY.md) · [Editing guide](docs/EDITING.md)

| Pack | Weapons |
| --- | --- |
| MPBM | Heavy air and surface missile with a single area burst |
| QAAM | Short-range infrared missile with one possible return pass |
| Poseidon | R-460 aircraft, nuclear and TEL anti-ship variants |
| Killjoy | HSM-290 conventional and nuclear ballistic missiles |
| Apex | Apex drones, airborne variants and cargo pallets |
| Circuit Breaker | Blackout HPM missile, Locust mine dispensers, Lawn Chair and Zhdan smart mines |
| SPICE-1000 | Optical glide bomb with single and dual racks |
| HAVE DASH II | Low-signature radar-guided air-to-air missile with external and internal mounts |

## Aircraft and pylon compatibility

Arsenal adds Apex drones and pallets, airborne Poseidon variants, AGM-180 Blackout, Locust and Lawn Chair to stations that offer matching vanilla mounts. This works for stock and mod aircraft without requiring an aircraft-specific operation for each compatible station. Locust and Lawn Chair retain their two- and three-dispenser racks. Killjoy uses the dedicated stations listed below.

### SPICE-1000 — optical glide bomb

Choose a single or dual rack on a station that supports vanilla bombs. Each compatible physical station can carry up to two SPICE-1000s, so six bomb stations can carry up to twelve. Each bomb costs $220,000.

![SPICE-1000 with its wings deployed, rendered from the Unity prefab](docs/images/spice-1000.png)

## What each weapon does

### MPBM & QAAM

**MPBM** costs $3.2 million and has a configured range of 24 km. It uses radar for air targets and optical tracking for surface targets. The missile produces one burst with native Piledriver effects. Check regular Piledriver pylons and bays. Combined bays are excluded.

**QAAM** costs $950,000 and has a configured range of 8 km. After a close miss it can turn back once if it still has power and a valid target. Check MMR-S3 stations for single, twin and triple options.

Both look for alternative stock stations if the preferred family is absent. The HUD can show a shorter estimate depending on flight conditions. [View the models and exhaust previews](docs/GALLERY.md#mpbm-and-qaam)

### HAVE DASH II

![HAVE DASH II model](docs/images/have-dash-ii.png)

HAVE DASH II uses Nuclear Option's native team datalink after launch. Its onboard radar starts searching within 9 km of the estimated target position. The missile has a smaller in-game radar signature on the rail and in flight, and accelerates faster than the stock Scythe.

Each missile costs $1.335 million. Compatible Scythe stations, including the F-22E's supported wing stations and internal bays, can carry one HAVE DASH II per station. [Model and mount previews](docs/GALLERY.md#have-dash-ii)

### R-460 Poseidon — anti-ship cruise missiles

Use the conventional aircraft missile against ships. It is an air-launched cruise missile with a configured maximum launch range of 200 km; practical reach depends on the launch conditions. The nuclear aircraft variant replaces the conventional warhead with a 1.5-kiloton nuclear warhead for concentrated targets. Both aircraft variants share the same exterior.

The TEL variant is launched from a ground vehicle and uses a detachable booster before cruise flight. Its configured engagement range is 108 km. The TEL runtime keeps its automatic target selection focused on ships. The ground launcher and aircraft variants are separate loadout options. Conventional R-460 rounds cost $1.2 million each on both launch platforms. The R-460 has a new model and textures, with launch flame and smoke followed by a speed-responsive heat trail. The TEL has two round tubes. The cover on the firing tube ejects at launch and returns after rearming.

### HSM-290 Killjoy — heavy ballistic strike

Killjoy is a heavy air-launched aeroballistic missile for long-range surface strikes. It accelerates through its motor stages, coasts along a guided lofted trajectory, then dives steeply onto the target. Launch altitude and aircraft speed affect its reach; there is no fixed minimum release altitude. Choose the conventional version for an explosive strike or the nuclear version for a nuclear strike. It requires a compatible heavy-missile station.

| Aircraft | Killjoy HE and Nuclear stations |
| --- | --- |
| KR-67 Ifrit | Centerline heavy pylon |
| Alkyon AB-4 | Wing pylons |
| SFB-81 Darkreach | Forward and rear internal weapon bays |
| FS-41 Eclipse | Centerline pylon |
| PB-22 Trident | Forward and rear internal weapon bays |

### PB-22 Trident weapon options

| Weapon | Station |
| --- | --- |
| HSM-290 Killjoy HE and Nuclear | Forward and rear weapon bays |
| CBU-82M Locust and CBU-82S Lawn Chair, three dispensers per mount | Forward and rear weapon bays, inner and outer pylon groups |
| AGM-180 Blackout | Forward and rear weapon bays, inner and outer pylon groups |

### Apex — expendable attack drones

Apex-6 is a low-altitude jet attack drone with a 38 kg shaped-charge/HE warhead. Apex-8 carries a 68 kg shaped-charge/HE warhead and has a flight-speed limit of 890 km/h in Arsenal. Apex-6 costs $300,000 per drone and Apex-8 costs $550,000. Select a surface target before launch; these are expendable attack weapons rather than reusable aircraft under player control.

The redesigned Apex-6 has a rounded airframe, new panel markings and painted turbine blades. The ground launchers use a six-rail rack for Apex-6 and a four-rail rack for Apex-8. Both update the visible drones when the game reports ammunition changes. Cargo pallets carry eight Apex-6 or four Apex-8 drones. After a ramp drop, they wait seven seconds for separation, then launch their drones at 0.8-second intervals. Pallets require the corresponding compatible cargo mount; aircraft rails and the TEL use their own mounting operations.

### AGM-180 Blackout — temporarily suppress air defenses

Blackout carries a high-power microwave emitter. In native targeting mode, select an **enemy ship, ground radar or SAM**. With I-TGT, assign a mark and arm GPS to launch toward that coordinate. Blackout remembers the original target or coordinate after launch.

At the default settings, emission starts within 10 km and lasts 20 seconds. Blackout heads toward an orbit around the designation and suppresses exposed electronics within 10 km. Terrain blocks exposure. The missile carries a 20 kg impact charge.

**Friendly aircraft are affected too.** Aircraft of every faction in the emission zone lose radar contacts and remote datalink access. Local optical observations remain available. Electronics recover four seconds after their last exposure. Radar-guided launches can be restricted during the outage; optical, infrared, laser, inertial and unguided weapons retain their native launch behavior. After emission ends, Blackout attacks its remembered surviving target.

### CBU-82M Locust — contact minefield

Locust is an unguided 400 kg dispenser delivered using CCIP. It deploys conventional 7 kg contact mines onto the ground to threaten vehicles crossing the mined area. Mines last 210 seconds after touchdown by default. Use it to cover roads or vehicle routes. The mines are submunitions; select the dispenser in the aircraft loadout.

### CBU-82S Lawn Chair / Zhdan — sensor ambush

Lawn Chair carries eight Zhdan sensor mines. Zhdan scans for enemy ground vehicles within 90 m and requires a clear line of sight. It begins scanning five seconds after landing. Terrain, bridges and obstacles can prevent detection or attack.

When a target is available, the mine checks its attack corridor, reserves the target, hops upward and hands off to a vanilla GS25 at a 40 m apex. Each mine gets one shot, and unused mines expire after 300 seconds. Locust and Lawn Chair have internal three-dispenser options for Darkreach, Alkyon and PB-22 Trident. PB-22 also has external triple racks.

## I-TGT GPS screen

**1.1.5:** CYCLE is the default assignment mode. Successful releases traverse all marks in creation order and wrap: ten weapons with six marks use 1–2–3–4–5–6–1–2–3–4. Each weapon type has its own queue; explicit STORE/PYLON/TYPE assignments override it. BIND in CYCLE resets to the first mark. The GPS marker and delivery cues appear only in cockpit view.

![I-TGT topographic GPS planning screen](docs/images/itgt.png)

During flight, press **F6** (default). Change the binding in the game's **Settings → I-TGT GPS SETTINGS** panel: click the binding, then press a new key; Escape cancels. No launcher is displayed while the MFD is closed. The MFD has a light topographic map in a dark bezel, 100 m contours, shaded relief, a north-up grid and an aircraft silhouette with a white nose tip. The terrain layer is generated at 2048×2048 with filtered mipmaps. Terrain sampling and relief shading run gradually after entering a mission; the map displays the generation progress. See the [detailed planning guide](docs/ITGT-GUIDE.md).

1. Click the map to create a mark (up to 16). Coordinates are mission east/north positions in kilometres, with terrain elevation in metres; these are not real-world latitude/longitude.
   Alternatively, select a Data Link target and press **DL→GPS** to copy the first selected target's known HQ position into a new mark. This saves a coordinate snapshot, not a moving target link.
2. Select a compatible weapon with normal controls or **WPN**. Leave **SCOPE = CYCLE** to traverse all marks automatically, or choose **TYPE** for a fixed weapon-type assignment, **PYLON** for one pylon, or **STORE** for one mounted bomb/missile. **PREV/NEXT** select a mark and **SLOT** chooses the store to program. **BIND** saves a fixed assignment; in CYCLE it resets the queue to the first mark.
3. Press **ARM** or **GPS**. Fixed scopes also bind the selected mark; CYCLE preserves its cursor and removes any fixed TYPE assignment. Releases follow native store order and resolve STORE, then PYLON, then fixed TYPE, then CYCLE. The next designation is displayed. Queue position advances only after successful spawning, and fixed assignments do not consume it. Each released weapon retains its captured coordinate. GPS uses single-store releases; native object-target salvos resume after disarming.
4. Use the mouse wheel or **+/−** to zoom, right-drag to pan, **OWN/TGT** to recenter, and **DEL** to remove the selected mark. Drag the bezel's header to move the screen or its lower-right corner to resize it. F6 closes it without disarming GPS. Close the screen before firing; native menu and landing-gear weapon safeties still apply.

Mouse-driven camera pan, tilt and zoom are blocked while the cursor is over the MFD (including resize drags). Leaving it restores normal camera input. Flight controls remain available.

Supported guidance: optical guided bombs, optical missiles, INS/optical cruise missiles, ballistic INS missiles, and laser-guided bombs with a coordinate midcourse. Optical terminal acquisition searches near the mark and requires line of sight and seeker field of view. Laser acquisition requires a genuinely illuminated target. If no target is acquired, the coordinate remains the aim point. Blackout activates around the coordinate using its existing HPM flight logic.

The flight HUD marks the selected GPS point with a diamond, central point, distance and bearing, including a direction marker when it is off screen. With GPS armed, it follows the next store's assignment. Bright outlined text above the main flight HUD provides an advisory bomb delivery cue without a background: **TOO FAR / HOLD**, **TURN LEFT/RIGHT**, **CLIMB**, or **RELEASE WINDOW ~**. This symbology hides when I-TGT, the map, chat or a cursor-driven menu is open, so it does not draw over interface panels. The estimate uses aircraft altitude/velocity and the native weapon range model; the green window is approximate, without terrain-path or wind prediction. There is no arbitrary minimum-distance rejection. It does not guarantee impact or bypass weapon safeties. Deleting all marks restarts numbering at T01.

GPS-guided weapons with a native submunition dispenser require a real exposed enemy surface unit near the designated point before dispensing. GPS flight alone does not fabricate a target. The GPS adapter uses the native networked dispenser damage/deployment path after observing that unit, allowing the native submunition target selection to continue. Empty coordinates cannot satisfy this target requirement. Locust and Lawn Chair remain unguided CCIP mine dispensers.

Enable `Diagnostics / ExportWeaponInventory` in the Arsenal config to export loaded weapons and GPS eligibility to `BepInEx/config/Phantasms-Arsenal-GPS-weapons.csv` and aircraft stations to `Phantasms-Arsenal-hardpoints.csv`. The exporter refreshes both files outside missions. Eligibility is based on the actual prefab seeker, not the weapon's displayed name. This is adapter compatibility, not proof of a successful flight for every weapon. See the [installed weapon table](docs/GPS-WEAPONS.md) and [CSV](docs/GPS-WEAPONS.csv).

Unguided bombs/dispensers, high-drag submunitions, radar/IR lock weapons and laser-only missiles cannot be assigned. GPS release currently requires **single player or the multiplayer host**; remote clients retain native targeting. Marks and assignments reset when changing aircraft or entering another mission. The flight UI reports unsupported selections.

The native game map uses the generated topographic background by default. **TOPO** toggles that replacement while the I-TGT screen keeps its own topographic map. The BepInEx `I-TGT` section controls the toggle key, native background replacement and default window size. This is generated from the active mission's terrain, with faint native image detail, terrain colours, hill shading and contours. Entering another mission rebuilds the map; changes to terrain during the same mission are not tracked continuously. Live visual/launch validation is recorded separately from compilation.

## Installation

Arsenal **1.1.19** targets Nuclear Option **0.35** and requires BepInEx and Blueprinter **2.2.0 or newer**. For Nuclear Option 0.34, use [Arsenal 1.1.18](https://github.com/XBarni999/Phantasms-Arsenal/releases/tag/v1.1.18). Extract the release ZIP into the game folder or replace the existing `Phantasms-Arsenal.dll` under `BepInEx/plugins/`. Keep only one copy.

Before installing, move the separate Poseidon, Killjoy, Apex and Circuit Breaker DLLs and `.nobp` files outside `BepInEx/plugins`. The Arsenal replaces them and uses their existing weapon identities and configuration IDs. Loading both copies can duplicate weapons or patches. Third-party aircraft packs remain separate dependencies for their optional carrier integrations.

## Gallery

The gallery shows renders from the editable weapon prefabs and their source models. See [the gallery](docs/GALLERY.md).

## Editing and building

The editable pack lives at `Assets/Blueprinter/Mods/PhantasmsArsenal` in the Blueprinter project. See [the editing guide](docs/EDITING.md) for folders and weapon locations. The repository's `UnityAssets/PhantasmsArsenal` contains the same editable assets, with unique Unity GUIDs.

Build the edited `PhantasmsArsenal` folder with Blueprinter's standard Mod Builder, using display name `Phantasm's Arsenal` and version `1.0.0`. Place the resulting `.nobp` in `Bundles`, then compile with `dotnet build Runtime/Arsenal.csproj -c Release`. Game and Blueprinter reference paths can be set with `-p:GameDir` and `-p:BlueprinterProject`. The output is `Runtime/bin/Release/net472/Phantasms-Arsenal.dll`; it embeds the bundle.

The DLL preserves each pack's runtime plugin and configuration identity. A single embedded Blueprinter bundle contains the combined assets and operations.

## Validation

Release compilation and source/embedded bundle SHA-256 checks passed against Nuclear Option 0.34.6. The 1.1.17 bundle was checked for nine MPBM and QAAM mounts, range settings, textures, exhaust materials and stock explosion references. The final MPBM airburst change has not been verified in a mission.

In 1.1.15 testing, Arsenal registered 595 additional mount options across 36 aircraft. A SPICE-1000 drop was tested before the dual-rack visual fix. Clearance and release behaviour across aircraft remain to be checked in flight.

I-TGT was opened in Tutorial 3 and Depot Strike. Topographic rendering, mark creation, GPO-500 assignment and a normal-trigger coordinate release were verified in a mission. GPO-500 ammunition changed from 12 to 11 and its initialized seeker logged the assigned GPS coordinate. This does not establish impact accuracy or terminal acquisition for every supported weapon. See [I-TGT validation](docs/ITGT-VALIDATION.md) for the tested build and remaining checks.
