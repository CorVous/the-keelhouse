# Keelhouse desktop rendering at 5 ms

## Three-run results

The full route averaged **4.043 ms** over 62,388 timed renders. All 124 locations and all 274 distinct camera motions averaged under 5 ms. The pier was the slowest area at 4.884 ms. The slowest motion was the repeated pier stress test at 4.901 ms.

| Run | Turns averaging under 5 ms | Slowest turn |
| --- | ---: | ---: |
| East | 355 of 362 | 5.121 ms |
| South | 360 of 362 | 6.659 ms |
| West | 347 of 362 | 5.266 ms |

Across all runs, 24 of 1,086 individual turns missed the goal, including the 6.659 ms forward sweep at Lark. The 59,130 steady completion intervals had a median of 4.220 ms, a 95th percentile of 5.025 ms and a 31.138 ms maximum. These measurements do not guarantee a 5 ms frame cap.

[Area timings](Areas.tsv) · [Motion timings](Motions.tsv) · [First 18 views](Front.png) · [Next 18 views](Back.png)

## Method

Use the open saved Keelhouse scene in edit mode. Reuse the camera sources from Tools/Tenth and Tools/Seventh as described in Tools/Sixth. From Nightjar run `python -B Tools/Fifth/prepare.py East South West`. In the Unity editor run each generated snippet in Tools/Fifth/Output separately. CheckProgram verifies shaders and the shadow setting. Arrival checks the serialized Udon distance controller on a clone. Views captures 36 angles. Faces compares the two winding modes in one session. FogDepth checks depth at seven locations. East, South and West each replay the full unchanged course in both directions. The labels distinguish repetitions, not separate parts of the map.

Run `python -B Tools/Fifth/audit.py East South West` after the courses finish. It checks the camera order, every render and readback, clustering and depth, all 533 approach margins and restoration of the preview. The area mean includes every render of the location, weighted by render count. Motions.tsv separates routes and turn direction. The steady interval values omit the first and final two completions of each turn to exclude queue startup and drain. They measure readback pacing, not GPU execution time.

The test runs on the RTX 3060 Laptop GPU in the Unity editor with a preview of the production build hooks. Resolution is 1920 × 1080 with HDR, 4× MSAA, LOD bias 2, camera depth, light clustering and an 18 km far plane. The default shadow switch stays off. Desktop Mochie water, day and night, and fog stay active. Avatars, gameplay, VRChat client overhead and stereo headset performance need separate checks.

## Rendering changes

* KeelSolids groups triangles by exactly coincident positions and checks each small component for paired edges, consistent orientation, convexity and a thin axis. It orders faces outwards and adds the reverse winding on all uncertain surfaces in a converted mesh. The depth and color passes use the same culling mode. The original editable meshes, materials and colliders remain unchanged. An eye clipped into the interior of a solid can see a difference.
* The distance controller brings detailed districts back 74 metres beyond the bounds, keeping the previous gap between entry and exit. At the main spawn 482 of 533 districts initially use their distant meshes. Close-up detail can return later on a fast trolley.
* KeelAspect brings native detail transitions closer based on the bounds and protects the tall supports, main ribs, coast and piers with longer ranges. Small details can appear or disappear visibly in the distance. Camera field of view and client LOD settings affect the thresholds.
* Tests with welded hull vertices, simplified distant shading and removing unused displacement work from the water shader were discarded because the timings were inconsistent or the appearance changed too much.

## Comparison

The previous six-millisecond profile averaged 4.893 ms, with 101 of 124 locations under 5 ms. The closed-solid optimization alone averaged 4.682 ms with 108 locations under 5 ms. FacesOnly contains this intermediate checkpoint. The mesh comparison before the distance changes recorded 104 pixels above a 12/255 maximum channel difference across 124 pairs of 1080p views.
