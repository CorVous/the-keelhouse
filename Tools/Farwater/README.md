# Long sightlines

Open Index.html in the extracted folder. The tuned frame appears on the left of the slider. The original appears on the right. Try the bank for White Forest branches and market roofs, Nacre roofs for shell highlights, and Rain Comb for the long view over the water. The three close-up pictures have no geometry counts.

## What changed

In the main Keelhouse scene 2,556 transitions across 2,130 existing LOD groups now switch to their lower-detail meshes sooner. Every edited group retains its original renderers, center, size and final level extending to zero screen height. Near meshes, collision and movement stay intact. The Pale bank material permits GPU instancing for repeated shells. Of its 341 active renderers, 69 meshes are unique. Unity also serialized two unchanged sunlight defaults when saving the material. No shader changes, new geometry, extra textures or runtime scripts.

The saved scene selected 100,783,971 triangles across 16 fixed views, down from 108,323,880. This is a 6.96% reduction weighted by triangle count, with savings in every view. Rain Comb saves 1,048,351 and the reef approach saves 1,028,890. Salt Harp still draws from a selection of 10,411,211. At Salt Harp the selected renderer count stayed at 8,118 and the timing difference was inconclusive. This is the strongest candidate for a separate CPU submission and GPU pass study.

## Evidence and limits

- Counts.tsv uses the editor replacement shader to record every triangle mesh renderer Unity selects at a detail bias of 2. Counts include surfaces obscured by other geometry. Extra passes, draw calls and particles are outside this count. Each camera retained exactly the same objects after matching LOD levels to their groups.
- Pixels.tsv compares 1280 × 720 frames before JPEG compression. The largest area with an RGB channel difference above 12 was 834 pixels at the bank, or 0.091% of the image. Fixed frames cannot show every transition in motion.
- Times.tsv summarizes 24 alternating pairs per camera on Windows Unity 2022.3.22f1, D3D11, 2× MSAA. Two warm-up pairs were discarded. Each measurement used one settling render followed by a timed render and synchronous readback. The median of 192 paired percentage reductions was 1.84%, with 116 faster trials. Paired percentages compare the two samples in each pair before taking the median, so can differ from the ratio of the two independent column medians. Results vary across views. This test cannot establish headset frame rates or isolate the gain from instancing.
- Views.tsv lists camera position, aim and vertical field of view in degrees. The additional checks in Matched.cs.txt cover Homes, Shore and Passage. The current files are newer than the 622ee268 SDK build. Check stereo rendering and moving transitions in the next client test.

## Source notes

The editor snippets are offline project tools. Use the project root as the working directory. The reference is bed0acc1 plus the local SDK serialization tracked by scene.py. Keep original scene and material snapshots under Output as Before.unity and Before.mat. Measure.cs.txt takes Before or After in place of @PHASE@. Levels.cs.txt records the original hierarchy. Masks.cs.txt tests four orthographic silhouettes of 3,868 candidate transitions. choose.py --first generates the initial proposal. Prepare.cs.txt followed by Review.cs.txt isolates high-error contributors. Review.tsv records the exclusions from the first inspection. Run choose.py with no arguments for the accepted plan.

Install.cs.txt is for an untouched base only. It now preserves authored bounds through SetLODs, incorporating the bounds restoration that was done separately during development. After installation, measure again with After. Matched.cs.txt performs the paired test and restores the saved configuration. Run verify.py to compare renderer inventories, scene.py to audit the serialized changes, and gallery.py to assemble the offline comparison. Outputs and snapshots stay outside Assets.
