# Keelhouse desktop performance

In Unity, check **Nightjar → Keelhouse → Real-time Sun Shadows in Builds** before building to restore sun shadows on avatars and moving objects. Uncheck it to return to the faster default. The switch is local to this project path on this computer and affects subsequent builds. The editable scene retains its original sun.

The sky, key light, water palette, material shading and light volumes still follow KeelDaywatch. The RED_SIM fog manager calls EnsureVrcCameraDepth at startup and on camera changes. This preserves camera depth independently of the light.

## Rendering

* KeelAspect runs on the build copy after KeelBeds, KeelBays, KeelArrival and KeelStreams. Existing detail distances depend on material and physical extent. Occupied rooms, timber, illuminated workshops and close shell profiles have individual guards. Small fittings get native Unity detail groups. Screen thresholds vary with camera field of view and client detail bias. The original colliders, motion and scripts remain in place.
* The final detail cutoff applies only to eligible groups and fittings with bounds radius up to 46 m. At 1080p, 90° vertical field of view and a detail bias of two, the nominal limits are six pixels after 260 m for small fittings or 13 pixels after 500 m for more distant objects. Narrower fields and other client settings change these distances. Some small details can visibly drop out. No district is disabled as a unit.
* With sun shadows enabled, KeelShadows uses existing geometry for sunlight, comparing silhouette and nearest depth from the authored sun direction. Static shadow shapes remain in place through district switches. Small, submerged and low marsh details omit shadow casting. Expect differences on avatar receivers and at other sun angles.
* KeelDistant rebuilds distant surfaces from retained corners. Distant.indices.gz is editor input and stays outside the world bundle. Each record matches a SHA-256 digest of the exact source positions and triangle indices. Unmatched meshes keep their geometry. Retained corners keep vertex attributes and bounds. Distant surface detail and silhouette can change as levels switch.
* KeelLocal optimizes the scene's analytic point lights and skips empty cluster mask words. Revisit the shader assumptions if adding other light types, additive volumes, custom light textures or projected shadow maps.

## Measurement

The desktop target is a mean below 7 ms in each camera turn. Unity renders at 1920 × 1080 with HDR, 4× MSAA, camera depth, the existing detail bias, clustered lighting and an 18 km far plane. The timing covers editor camera rendering with a temporary representation of the build changes. Avatars, actual gameplay, client overhead, stereo projection and headset pacing are outside the measurement.

### December 17 desktop results

Across six courses on the RTX 3060 Laptop GPU and i7-11800H, all 124 locations averaged below 7 ms. Salt Harp was slowest at 6.70 ms. Areas.tsv includes all 124,776 timed renders in those courses. Motions.tsv keeps forward and reverse sweeps, repeated turns in either direction, stress turns and revisits separate. It groups only identical camera movements across repetitions. All 274 distinct movements averaged below 7 ms. The slowest was the reverse sweep at ReverseCrest at 6.88 ms.

Individual turns still exceed budget. 59 of 2,172 timed turns reached at least 7 ms. The slowest was 11.07 ms at Salt Harp. Across 118,260 steady intervals the median was 5.47 ms, p95 was 7.03 ms, and the maximum was 49.56 ms. No single course passed all 362 turns. The three independent-preview courses passed 359, 357 and 324 turns. Their per-slot means passed 348 of 362. The three continuous courses passed 361, 360 and 352 turns. Their per-slot means passed 361 of 362, with the first Lark sweep averaging 7.45 ms. In a separate diagnostic the empty readback control averaged 0.75 ms and four of five consecutive Lark turns missed 7 ms. The six course reports retain the original cold starts. The spikes are unresolved.

Unity verified 66 Nightjar surface shaders without errors, the three desktop water shaders, the active fog depth provider, and the saved daywatch program. The fog depth check flagged 81 samples in seven 800 × 450 views. The menu test restored 1,626 shadow-only renderers in the optional profile. The project setting was verified off after testing, with soft shadows still present in the editable scene.

### Reproduction

From Nightjar, run `python -B Tools/Tenth/normal.py prepare` followed by `python -B Tools/Seventh/verify.py prepare`. In the saved Keelhouse scene in edit mode, run the generated Output/Normal scripts one at a time in order Sweep, Back, Turns, Stress and Revisit. Check restoration, the selected sun setting, camera depth and shader errors. Run `python -B Tools/Seventh/verify.py` to validate the timings and generate NormalTimes.tsv. The queue allows two frames in flight. All reads count in each mean. The interval statistics omit the first interval and the last two during queue drain.

CheckProgram verifies the active fog manager and water shader imports. Switch captures the optional profile and resets the setting in a finally block. Views captures the current setting. FogDepth checks for opaque samples in front of 40 m where sampled camera depth is beyond 41 m.

For the independent previews, repeat the five scripts using the Repeat and Confirm prefixes and run `python -B Tools/Seventh/compare.py`. It writes Comparison.tsv even when one or more of the 362 turn means across the three repeats miss the target. The first development pass in FirstPass.tsv predates the final detail change and stays separate.

To avoid rebuilding over 21 million vertices for every segment, run `python -B Tools/Seventh/continuous.py Continuous` and execute Output/Continuous.cs.txt in Unity. Do the same with Second and Third. Each preview reuses its temporary geometry across all five routes, resetting distance groups between segments. It uses the original camera rotations, warmup, render count and timing code. The editor can be busy for roughly two minutes per course. Each course writes its own restoration report. Run `python -B Tools/Seventh/compare.py continuous` to validate and generate ContinuousComparison.tsv. Run `python -B Tools/Seventh/areas.py` for the weighted mean of all renders at each camera, pooling both directions, repeats, stress tests and revisits across all six courses. The table also lists the worst individual turn and over-budget counts per camera.

## Rebuilding the index table

Run `python -B Tools/Seventh/trial.py Survey` then execute Output/Survey.cs.txt in Unity. It records source geometry before KeelAspect. Install meshoptimizer 0.25.0 under the ignored Tools/Seventh/Output directory with npm --ignore-scripts. Run `node Tools/Seventh/forms.cjs Coarse` followed by `python -B Tools/Seventh/pack.py`. Recheck the route and images after changes. The offline mesh simplifier is meshoptimizer by Arseny Kapoulkine, MIT licensed. Its code does not ship with the world.
