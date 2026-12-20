# Changelog

## 1.1.19 — Nuclear Option 0.35 compatibility

- Rebuilt the Arsenal asset bundle in Unity 6 for Nuclear Option 0.35. The bundle contains all 68 Arsenal prefabs and resolves its stock asset references against the new game.
- Updated aircraft loadouts, the Circuit Breaker mount hook, Apex cargo deployment, and the I-TGT designation runtime for the 0.35 API.
- Verified startup, the I-TGT panel opening, and return from a mission to the main menu on 0.35.1. GPS-guided release and multiplayer behavior were not verified in that run.

Requires BepInEx and Blueprinter 2.2.0 or newer. Extract the ZIP into the game folder or replace your existing Phantasms-Arsenal.dll under BepInEx/plugins. For Nuclear Option 0.34, use [v1.1.18](https://github.com/XBarni999/Phantasms-Arsenal/releases/tag/v1.1.18).

## 1.1.18 — Poseidon and Apex launcher overhaul

- Rebuilt the R-460 Poseidon model and textures. Added a smoky launch plume and a heat trail that responds to flight speed.
- Replaced the TEL rack with two round tubes. The cover on the firing tube ejects at launch and returns upon rearming.
- Reworked the Apex-6 airframe, paneling and markings. Painted the turbine blades onto the existing intake disk.
- Rebuilt the six-rail Apex-6 and four-rail Apex-8 ground racks.
- Switched launcher visuals to the game's weapon-station updates and reduced redundant exhaust rendering updates.
- Verified the packaged assets and tested simulated ammunition changes, including partial reloads. Live launch and multiplayer behavior remain unverified.


## 1.1.17 — MPBM & QAAM

Two Ace Combat Zero–inspired additions for Nuclear Option, with original models and textures.

- **MPBM** ($3.2M, 24 km) works against air and surface targets. It has a custom exhaust and smoke trail, one burst, and the game's Piledriver explosion effects. Look for it on compatible Piledriver stations outside combined bays.
- **QAAM** ($950K, 8 km) can make one more pass after a miss while its motor is running. It inherits compatible MMR-S3 stations, including single, twin and triple racks.
- Both use alternative stock mounts on aircraft without the preferred stations. The HUD keeps shorter range estimates when launch conditions limit reach.

## 1.1.16

- Added HAVE DASH II, a low-signature air-to-air missile with faster acceleration than the stock Scythe.
- Uses native team datalink in midcourse and begins onboard radar search within 9 km of the estimated target position. Radar warnings use the game's native logic.
- Added external and internal single-missile mounts that inherit support from compatible Scythe stations, including F-22E stations.
- Added a faceted model, recessed nozzle, custom loadout icon and stock-based exhaust tuned for both motor stages.

## 1.1.15

- Expanded aircraft and pylon compatibility for Apex, Poseidon, Blackout, Locust and Lawn Chair through matching vanilla mounts. Locust and Lawn Chair keep their multi-store racks. Killjoy keeps its dedicated station rules.
- Added the SPICE-1000 optical glide bomb at $220,000 each. Compatible vanilla bomb stations can use single or dual racks. Both holders on the dual rack have independent Blueprinter bindings.
- Lowered the single Poseidon mount on the KR-33 Agni to clear its stock pylon.
- Reworked AGM-180 Blackout surface markings, panel normals and nozzle materials.
- Updated I-TGT key capture and added optional hotkey tracing.

## 1.1.14

- Reduced Apex-6 to $300,000 and Apex-8 to $550,000 per drone. Updated the eight- and four-drone pallet prices to $2.4 million and $2.2 million.
- Capped Apex-8 at 890 km/h in the host simulation across aircraft, TEL, and pallet launches.
- Reduced the conventional R-460 Poseidon to $1.2 million per round for both aircraft and TEL.
- Rebuilt the Apex-8 airframe, wing roots, intake, nozzle, and surface markings. Fixed opaque materials covering the ground intake and nozzle, and closed gaps in the Apex-6 engine meshes. Updated the gallery.
- Removed periodic Apex resource scans, made weapon inventory CSV export opt-in outside missions, and reduced redundant I-TGT input and Locust visual processing.

## 1.1.13

- Added Killjoy HE and Nuclear to the PB-22 Trident's forward and rear internal weapon bays.
- Updated the aircraft and weapon compatibility lists.

## 1.1.12

- Added internal racks carrying three Locust or Lawn Chair dispensers for Darkreach, Alkyon and PB-22 Trident.
- Added external triple dispenser racks and Blackout options to compatible PB-22 stations.

## 1.1.11

- Added Blackout, Locust and Lawn Chair mounts for more mod aircraft using their recorded hardpoint options.

## 1.1.10

- Redesigned I-TGT around the map, next release designation, and a labeled toolbar with expandable weapon bindings.

## 1.1.9

- Added a configurable GPS arm/disarm hotkey with cockpit feedback.
- Draw topography as a separate layer and reuse the loaded satellite tiles in I-TGT.

## 1.1.8

- Increased spherical trigger radius to 5 m for Locust and sensor range to 90 m for Zhdan.
- Added an aircraft hardpoint inventory for authoring Blueprinter operations.

## 1.1.7

- Show GPS release steps and weapon-specific guidance in the I-TGT window.

## 1.1.6

- Simplified GPS arming and next-release feedback. Map mode is saved, and individual store bindings are under advanced controls.
- Pad Ifrit presets and standard loadouts when the Killjoy pylon adds a final empty slot.
- Spread Locust contact mines through the center of the drop zone and shorten the Zhdan jump before release.
- Allow Blackout to engage ships, circle its designation during emission, and return to the original target with a 20 kg charge.

## 1.0.1 — 2026-10-14 — hotfix

- Reduced Blackout by 12% and raised its AGM mounts to prevent ground clipping on low pylons.
- Spaced the Compass internal dual Lawn Chair mounts to prevent store and bay-wall clipping.

## 1.1.5 — 2026-10-08

- Restricted GPS target markers and delivery cues to the cockpit camera.
- Added default CYCLE sequencing through all marks in creation order, wrapping after the final mark. Each weapon type has an independent queue, with explicit store/pylon/type assignments taking priority.
- Advance the queue and consume individual assignments only after an actual spawned release. Failed/blocked release attempts and HUD previews do not advance it. CYCLE BIND resets the queue; arming preserves its position.
- Skip deleted queue entries and reset queues on aircraft/mission changes or a cleared plan.

## Documentation update — 2026-10-08

- Translated GPS quick-start, planning and compatibility documentation into English and refreshed the test-release package.
- Replaced the I-TGT screenshot with the user's current topographic-map capture.

## 1.1.4 — 2026-10-08 — test build

- Gave GPS flight symbology a separate bright text style with a thin dark outline, fixing its dim colour multiplication without adding a background panel.
- Hide flight cues and target markers while I-TGT, the map, chat or a cursor-driven menu is open, preventing overlay on those interface layers.
- Refined the world target diamond with an outlined frame, centre point, range label and off-screen direction indication.
- Added separate Ukrainian quick-start and detailed planning guides covering settings, datalink import, assignments, release order, HUD cues, cluster requirements and troubleshooting.
- Published as a prerelease for mission testing; delivery estimates and broad weapon compatibility remain subject to flight validation.

## 1.1.3 — 2026-10-08

- Added DL→GPS to copy a selected datalink target's known HQ coordinate into a new GPS mark.
- Added persistent key rebinding and native topography toggling in the game's Settings screen. Removed the always-visible I-TGT launcher.
- Suppressed camera pan/tilt/zoom commands while the pointer is over I-TGT or resizing it, preserving flight input.
- Replaced the own-aircraft cross with a silhouette and contrasting nose tip.
- Keep the generated native map layer opaque when the game reapplies its theme tint.
- Added a Ukrainian usage guide and a bomb/missile compatibility table, excluding UFO placeholders, external fuel tanks, guns, laser installations and non-weapon equipment.

## 1.1.2 — 2026-10-08

- Moved GPS delivery cues above the flight HUD as small text without a background or accent panel.
- Removed the arbitrary minimum-distance delivery warning that incorrectly rejected successful close guided-bomb releases.
- Added a GPS-specific native cluster-dispenser approach check requiring an actual exposed enemy surface unit near the mark. Coordinate guidance alone no longer depends on datalink position accuracy to activate dispensing after visual observation; native deployment and submunition selection remain in use.
- Export loaded weapon definitions, actual seeker types, GPS compatibility and dispenser requirements to `BepInEx/config/Phantasms-Arsenal-GPS-weapons.csv`.

## 1.1.1 — 2026-10-08

- Restyled I-TGT buttons with inset faces, borders, shadows, hover/press feedback and accents for GPS and binding controls.
- Reset mark numbering to T01 after deleting every mark, while preserving surviving mark identities and assignments.
- Added a world-position GPS diamond, an off-screen edge marker, target distance and bearing. Preview shows the selected mark; armed GPS shows the actual next store's assignment.
- Added approximate bomb release cues using current altitude, velocity, heading and the native weapon range calculation: turn toward the target, climb, hold, release window, or pass again. The cue is advisory and does not alter native safeties or release order. Accuracy and HUD presentation require live validation.

## 1.1.0 — 2026-10-08

- Added an I-TGT GPS targeting MFD with a dark bezel, side buttons, grid, own-aircraft marker, up to 16 coordinate marks, zoom, pan, drag and resize. Open it with F6 or the I-TGT button during flight.
- Added TYPE, PYLON and STORE assignments: program a weapon type, an entire pylon, or one mounted bomb/missile. Individual stores override their pylon and weapon type. The native release order is preserved, each release captures its coordinate, and unassigned compatible stores are held while GPS is armed.
- Added terrain-derived shaded relief and 100 m contours. The topographic layer also replaces the native map background by default; contacts and native map controls remain available. Toggle this replacement with TOPO or the BepInEx configuration.
- Rebuild the terrain layer when entering another mission or changing native map dimensions/background. Clear GPS marks and assignments on aircraft or mission changes.
- Increased the generated terrain layer from 512×512 to 2048×2048 to reduce pixelated coastlines when zooming. Added trilinear filtering and mipmaps, and spread terrain sampling and shading across frames with a small processing budget.
- Added coordinate releases for optical guided bombs, optical missiles, INS/optical cruise missiles, ballistic INS missiles and laser-guided bombs. Radar/IR lock weapons, unguided dispensers and high-drag submunitions are excluded. GPS mode is opt-in and available in single player or to the multiplayer host.
- Preserved the coordinate for each releasing rail. Optical weapons can acquire an exposed enemy surface target near that point during terminal approach; laser terminal acquisition requires illumination. Blackout can use its existing coordinate activation path.
- Reused the existing embedded weapon bundle. Live launch/impact validation is required before release.

## 1.0.3 — 2026-10-08

- Corrected Eclipse dispenser collision isolation to include registered aircraft parts reparented outside the aircraft transform hierarchy. Version 1.0.2 missed these articulated bodies and did not resolve the reported wing reversal.
- Reapply isolation after part initialization and rearming; detached aircraft parts and separately spawned missiles retain normal collision behavior.
- Log registered-part and collision-pair counts for verification. In-mission confirmation remains pending.

## 1.0.2 — 2026-10-08

- Isolated Locust and Lawn Chair mounted-dispenser colliders from their own FS-41 Eclipse carrier to prevent contact forces against articulated wing bodies.
- Kept carrier wing control, mount mass and drag, external collisions and separately spawned dispenser/mine collisions unchanged.
- Added an Eclipse dispenser collision-isolation diagnostic to the BepInEx log. The reported reversed-wing behavior still needs an in-mission retest with this build.
- Reused the verified 1.0.1 weapon bundle; this update changes runtime collision handling only.

## 1.0.1 — 2026-10-08

- Reduced Blackout's prefab scale by 5%, including its collider, for additional ground clearance. In-mission clearance verification remains pending.
- Rebuilt the combined Blueprinter bundle and DLL with the smaller Blackout.
- Expanded the README with each weapon's purpose, targeting requirements, variants and limitations, including Blackout's effects on friendly aircraft.
- Fixed Poseidon gallery face culling and orientation, improved preview materials and removed the duplicate aircraft-variant image.
- Removed repository helper tools while retaining runtime source, editable assets and documentation.

## 1.0.0 — 2026-10-08

- Combined Poseidon, HSM-290 Killjoy, Apex and Circuit Breaker assets in one Blueprinter bundle embedded in one DLL.
- Preserved existing weapon identities, custom names, icons and runtime configuration IDs.
- Added editable Unity packs organized by weapon family and asset function, with unique GUIDs and remapped internal references.
- Added Unity menu commands for bundle builds and studio gallery renders.
- Added 12 Unity renders, including Killjoy with its warhead fins folded and engine lights disabled for clean studio presentation.
- Verified the embedded bundle against its source SHA-256; the combined pack has not yet been tested in a live mission.
