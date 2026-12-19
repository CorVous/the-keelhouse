# Keelhouse desktop rendering at 6 ms

This pass keeps the existing Keelhouse scene and uses the build copy for the distance changes. In Unity, **Nightjar â†’ Keelhouse â†’ Real-time Sun Shadows in Builds** still restores the more expensive sun shadows for subsequent builds. The performance runs use the default unchecked setting. The scene's sun remains set to Soft.

## Desktop results

All 124 locations averaged below 6 ms across the three final runs, with a weighted mean of 4.893 ms for 62,388 timed renders. Salt Harp was the slowest area at 5.975 ms, followed by the watch roof at 5.964 ms and the pier at 5.935 ms. That leaves little margin at those locations.

| Run | Mean per render | Turns averaging under 6 ms |
| --- | ---: | ---: |
| FinalA | 4.708 ms | 360 / 362 |
| FinalB | 4.907 ms | 331 / 362 |
| FinalC | 5.064 ms | 295 / 362 |

The repeated runs slowed down. The cause is unconfirmed. Across all three, 986 of 1,086 turns and 268 of 274 location, route and direction combinations averaged under 6 ms. The worst individual turn averaged 8.042 ms looking right from spawn. The steady readback intervals had a median of 5.083 ms, a 95th percentile of 6.225 ms and a maximum of 39.113 ms during that turn. These are completion intervals in a queued editor test. They include waiting on the readback and cannot establish individual GPU execution time or a frame rate guarantee.

## Changes

* KeelArrival derives each district's transition distances from the bounds of both its distant mesh and all detailed renderers. Where possible it brings the change closer to the district, keeping the original separation between the two thresholds. Each adjusted group has at least 220 m beyond its bounds for approaching players to regain the detailed meshes. The Wick rush beds use this full 220 m margin, while architectural districts keep at least 45 percent of their original near distance. The runtime controller keeps its original scan rate. These distances are serialized to Udon only on the build copy.
* KeelAspect adjusts eligible opaque levels up to a bounds radius of 120 m. The additional adjustment shortens the distance for the highest detail by at most 20 percent, with a guard for nearby objects. The new distant cutoff is nominally 24 pixels after 780 m at 1080p, a 90Â° vertical field of view and LOD bias 2. The earlier six- and thirteen-pixel rules still apply to smaller objects. Detail changes can be visible, especially with other LOD biases or zoom. No collider, zone, sky or gameplay setting was removed.
* The surface shaders skip unnecessary atlas reads and avoid work on dry sightlines. Walls and rails take one projection sample on axis-aligned faces. KeelLocal walks nonempty light mask words in the existing light order. The existing light types, clustered illumination, camera depth, fog, and desktop Mochie water stay enabled.
* KeelAspect shares the existing pool refraction capture for the Broken water and Harp returns channels, the distant Draft spray and the distant versions of four spillways. Above the distance threshold a spillway samples the earlier scene color, so water behind the spray can refract differently. The near spillways keep their dedicated capture. Both levels use the same mesh with no final cull. The nominal changeover is at least 150 m with a 90° vertical field and LOD bias 2. The existing Draft spray keeps its own transition distance. Only neutral materials driven by the shared day and night palette qualify.
* The experiments that reduced the near cloth detail and changed hull geometry were rejected. There are no new geometry tables, textures or runtime dependencies.

## Comparison checks

The earlier run with the water change and the old reed distances is in BeforeReeds. It used the same full course three times. Salt Harp averaged 6.028 ms and the pier 5.830 ms. RushGap.tsv compares the old reed distances (Stock) with margins of 110, 155 and 220 m. Each pair of values at the end of a row is the submission time and the total elapsed time per render in milliseconds. At Salt Harp the median of four 86-render turns was 5.88 ms for Stock and 5.47 ms at 220 m. In RushGapPixels.tsv, 105 of 2,073,600 pixels changed by over 12 levels on any RGB channel at that view with the 220 m margin. The shorter margins had larger differences.

WetCheck.tsv lists the four extra renderers that reuse the full mesh at distance. WetCompare.tsv compares 20 views with the original refraction in the same editor update. Repeat compares two draws of the original to show the measurement noise. The four close spillway views differed by at most four out of 255 on any RGB channel. The two highest-difference views, ReverseCrest and Water_Salt, each had six pixels above 12 levels. These image comparisons preceded the reed range change. FogDepth.tsv records the remaining depth differences for seven views.

## Reproduce

Run from the Nightjar project root with the saved Keelhouse scene in edit mode. Use the previous Tools/Tenth/normal.py prepare and Tools/Seventh/verify.py prepare steps to create the baseline test sources. Run `python -B Tools/Sixth/prepare.py FinalA FinalB FinalC`. The generated files in Output are C# snippets for the Unity editor. Use one at a time. CheckProgram checks the active scene and shaders. Arrival.cs.txt verifies the backing data on a temporary clone and checks spawn selection with the original same-scene renderer references. Views captures 14 angles. Water compares the original and shared capture within a single editor update at 20 views and also repeats the original capture to measure variation. It checks for matching mesh references and bounds on all four new distance switches. FogDepth checks seven depth comparisons. Switch tests the opt-in sun and restores the setting. Run FinalA, FinalB and FinalC on the default profile.

The course uses the production distance calculation and the existing preview of build geometry. Each course uses one temporary scene setup for the five original segments with the district controller reset between them. Check the restoration report, the shadow and depth flags in Aspects.txt, and the range count. Run `python -B Tools/Sixth/audit.py FinalA FinalB FinalC` after all three finish. The audit checks camera order, the two-render readback queue, total elapsed time, all 20,796 timed renders per course, and scene restoration. Each course has 362 turns. Areas.tsv weights all renders at each camera. Motions.tsv also distinguishes route and yaw direction. Every timed read counts in the averages. Only the separate steady interval statistics omit each turn's first completion and last two reads.

This is a Unity editor camera render measurement on the desktop RTX 3060 Laptop GPU at 1920 Ã— 1080, HDR enabled, four MSAA samples, camera depth and the original 18 km far plane. Client updates, other avatars, VR stereo and headset frame pacing remain unmeasured.
