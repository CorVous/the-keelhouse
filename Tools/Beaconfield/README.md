# Beaconfield

Unity light probe placement in Keelhouse. These are unbaked positions. The pass adds no lights, textures or runtime behaviours. Existing RED_SIM lights and volumes are independent of Unity probe placement. Do not use the Nightjar scene's LightingData as a bake destination for Keelhouse.

## Reproduce on e0d2cb99

Use an empty local Output folder, a single open Keelhouse scene with on-demand lighting, and the Nightjar editor bridge. Run Survey and Scan, then run `python -B Tools/Beaconfield/prepare.py` from the project root. Run Filter in Unity, then `python -B Tools/Beaconfield/Verify.py`. Track and Fork use the local Gills survey from Tools/Tarn/Output. Tetra runs the interpolation geometry check. Place is guarded against existing groups, scene edits or different counts. It saves the scene. Read checks the live groups. scene.py checks the serialized scene against the saved survey and the base revision.

Upward faces of enabled solid colliders supply the deck candidates. Large surfaces use coarser spacing. Positions for rail passengers and counterlifts follow the scripted routes. Water depths come from KeelTide and downward rays. Filter uses a 20 cm clearance sphere against solid colliders. That check cannot identify an enclosed cavity or an uncollided visual mesh.

## Recorded checks

Unity used all 22,998 sites in 153,453 tetrahedra across 48 groups. No saved position failed the collider clearance test. The saved positions match the submitted coordinates to the nearest millimetre. Distances below are metres to the nearest probe, a placement diagnostic only. The checks use route and surface samples and do not evaluate irradiance, light leaks or illumination on avatars. Inspect those after a separate bake.

| Sample | Count | Median | 95th | 99th | Maximum |
|---|---:|---:|---:|---:|---:|
| Lamp centres |70|1.27|1.28|1.47|1.47|
| Rail |12055|10.7|16.49|19.1|23.3|
| Vertical rides |2647|7.29|12.4|13.25|15.7|
| Paths |122691|9.12|17.02|20.4|27.23|
| Lockwater |745|1.24|3.34|3.71|3.94|
| Residential courts |5548|2.87|5.32|6.23|7.24|
| Gills ridge |313|11.03|18.1|20.66|22.63|
| Return shoal |134|8.84|16.54|20.98|22.36|
