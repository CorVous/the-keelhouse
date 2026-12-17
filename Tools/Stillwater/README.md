# Water and light

Open Index.html after extracting Water and light.zip. The first twelve pairs show both optimizations. The remaining twelve pairs isolate the lighting change at high sun and midnight. Slide left or right to compare the original frame on the right with the tuned frame on the left.

## What changed

Desktop Mochie water now shares a refraction capture across 42 pool materials. Flowing water and the opaque sea keep their original shader. The package supplies the surface, reflections, animation and lighting. The derived shader includes the MochiesCode MIT notice. See Tools/Breakwater for the individual water tests and source record.

9,795 mesh renderers using 61 custom shaders no longer request Unity's built-in light and reflection probe blends. Those shaders use their own lighting. The change only applies to these renderer properties. Red's Light Volumes, point lights, Daywatch, the probes available to avatars and materials using probe lighting are intact. Future changes to any of the listed shaders or materials that add probe sampling should re-enable the corresponding renderer settings. The tested target is the Windows desktop shader path.

The baseline is commit 1547fbe2 with the earlier distance change already applied. No camera clipping, model swaps, level-of-detail changes or altered geometry were used to achieve this result.

## Measurements

In Unity 2022.3.22f1 on a laptop RTX 3060, 12 fixed cameras gave a median paired time reduction of 17.22% at 1280 × 720 with 2× MSAA. At 1920 × 1080 with 4× MSAA that reduction was 15.24%. The higher-resolution Salt Harp medians were 34.76 ms before and 23.63 ms after. These are editor render times with synchronous image readback. Stereo, gameplay, other avatars and the VRChat client need separate profiling.

- Combined uses 24 alternating pairs after two warm-up pairs per view at 720p. One settling render precedes each timed frame. 285 out of 288 pairs were faster.
- Wide uses four alternating pairs of five-frame blocks per view at 1080p, after a warm-up block pair. Each block begins with three untimed renders. 239 of 240 paired samples were faster. Adjacent frames within a block are related.
- Times.tsv lists medians of the original and tuned times and the median of the individual percentage savings, which can differ from the percentage calculated from two medians. Pairs.tsv contains the measurements.
- Pixels.tsv counts pixels exceeding 12 or 48 in any 8-bit color channel before JPEG encoding. Across the 25 combined views the largest difference above 12 covered 32 pixels at Crest. No pixel exceeded 48. The separate probe check had no pixels above 12 in 50 day and night comparisons. No material reference changed during this lighting check.
- In the next headset test, compare the long views from Salt Harp and Lark. Check the terraced pools and both eyes at the waterline where one surface can be seen past another.

## Source record

The one-time editor tools in Tools/Stillwater operate on the working project at the water checkpoint 9ce5c07b. Inventory.cs.txt and select_renderers.py filter custom shader paths and exclude prefabs, property blocks, unsupported includes and probe readers. Use Prepare.cs.txt with SAVED false before installation. Watch.cs.txt compares the two lighting states. Save.cs.txt requires the pre-change scene snapshot and writes an undo record. With SAVED true, repeat Watch and run Paired with FOLDER Combined and PAIRS 24, then Wide. Run verify.py to summarize the test data. scene.py audits the changed records against the snapshot and Git. Only the two probe flags may change in those records. Local editor snapshots and camera passes stay outside Assets.

## Water and clock compatibility

Bindings.cs.txt checks the actual Daywatch component, including inactive references. The 57 renderer slots match, with 42 shared pools and 15 original desktop references. 56 materials are active. All eight light chambers and 25,371 active probes remain. Daywatch/Sweep and Bluewater/Plates support both names. Historical one-time generators and the pinned Departure package report refer to the older shader-only checkpoint. Use Bindings and the two exact desktop names for new release checks.
