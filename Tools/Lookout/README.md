# The long water

Six stockades now have two levels of detail. The originals remain in place at close range, including all materials, hand-built details and collision. The second models use the original wall faces, a lighter lower rail profile, four-sided posts, shortened leaf topology and small solid fittings made from their original extremities. Each wall remains visible down to zero screen height. No new texture, runtime script or changes to the water. The source snapshot is 4c2bc2b2.

## Measurements

The six stockades total 106,756 triangles up close and 59,444 at distance. The second set adds about 2.87 MiB of vertex and index data before compression. The largest observed reduction in any one view was 47,312 triangles. From the jetty at Salt Harp two walls switched and the view went from 10,701,221 to 10,688,143. The entire view is still expensive.

Counts.tsv lists view, selected renderer count, triangles before, triangles after, reduction, distant IDs and original IDs. IDs 1 and 2 are rain basins 2 and 3. IDs 7 through 10 are salt beds 2 through 5. The ID pass uses the camera frustum and Unity LOD selection at bias two. It counts meshes before occlusion. Each wall was selected at both levels somewhere in the 36 views. The remaining renderer inventory matched in every view. These counts are not draw calls.

The switch has a margin of 130 metres outside the bounding sphere at 110 degrees vertical field of view and bias one. At the nominal 70 degree bias-one threshold, 24 isolated 1440 by 960 comparisons from four directions showed at most 32 pixels changing by more than 12 levels in any channel. None changed by more than 48. The paired whole-scene trial used 36 views at 1280 by 720. No channel changed by more than 15. Comparisons use uncompressed frames. JPEGs are for viewing.

Times.tsv lists view, median baseline milliseconds, median trial milliseconds, median paired difference and number of faster trials out of 18. The local Unity camera rendered one settling frame before each synchronous render and readback, alternating order in each pair. Both sets were registered and only one set rendered. The mixed results do not establish an improvement in client frame rate. Stereo comfort, client memory, draw calls and download size still need in-client verification.

## Working record

From the original Nightjar project use Export.cs.txt and python -B Tools/Lookout/make.py. The editor fragments use the local Unity Roslyn runner. Capture Measure at Before and keep an editor save-as-copy named Output/Editor.unity. Review the latter against Output/Before.unity before installation. In this session only the three recently created RED_SIM light proxies and their Udon bindings differed. Editor normalization changed their shadow defaults and inspector visibility. No other pending serialized edit was present.

Substitute Fine for the phase in Layout and insert Trial then Switch at ACTION. Timing is a separate ACTION. Review Pixels.tsv, FineEdges.tsv and the camera pairs. The initial rectangular rail experiment used Final. The installed version uses Fine. Insert Install for Save and Install then Switch for Saved. Measure again at After. Run verify.py, scene.py, gallery.py and node Tools/Lookout/test.cjs in the project root using the corresponding paths. The scene audit targets only this checkpoint. Do not run the original installation against an already updated world.
