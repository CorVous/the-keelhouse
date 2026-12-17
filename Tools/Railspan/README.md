# The long view from Lark

Distant geometry on three Quay railway lines and the return watch. Lark's nine meshes go from 88,744 to 27,304 triangles at distance. The 44 conductor meshes go from 96,416 to 19,696. The camera chooses each mesh independently. The maximum reduction across the 131 views was 127,536. At Salt Harp 45 of the 53 meshes used the lighter versions and the whole scene went from 10,740,071 triangles to 10,615,887. No new textures.

Lark uses the original procedural model with simpler deck, post, flight, lamp and lathe details. Its lantern roof, lifeboat hull, davits and rigging stay in view. The rail paths use adaptive chords with all four profile corners checked at each source section. Maximum sampled corner deviation is 28 mm. All end sections match exactly around the three loops. The collider meshes and moving cars stay on their original geometry. The station and track transitions have a clearance margin of 205 and 130 m respectively beyond the enclosing sphere at 110 degrees vertical FOV and LOD bias one. The final threshold is zero.

## Review

The local Unity editor ran 4,422 surface and headroom checks at Lark. At bias two the 131 cameras saw all 53 parts at each detail level somewhere in the sample. Before and after sets have the same unrelated renderer inventory and exactly one renderer per visible target. The isolated transition test draws each part from two directions at the projected size for bias one and a 70 degree field of view. The largest change above 48 levels on any colour channel was 23 pixels in a 960 by 640 frame. These tests cannot measure stereo comfort, client frame timing or runtime download size. Check the descent and track in motion in VR.

## Reproduction

Use a clean local copy of 9d1f17ae with these tools, Unity 2022.3.22f1 and D3D11. Run python -B Tools/Lark/build.py to regenerate the Lark probes if needed. The .cs.txt files are Roslyn bodies. Run Export once and python -B Tools/Railspan/make.py from the project root. Capture Measure with @PHASE@ set to Before. The last 16 camera positions were refined separately, so for Closer use only the lines from Tools/Railspan/Views.tsv. Layout uses Walk at WALK and Switch at ACTION for Preview and Saved. Only Save uses Save.cs.txt at ACTION. Preview and inspect first. After Saved, capture Measure with After. Run scene.py to audit the local scene, verify.py for per-camera triangle accounting, pack.py and node Tools/Railspan/test.cjs for the comparison. The scene audit recognizes the pre-existing local editor serialization differences.
