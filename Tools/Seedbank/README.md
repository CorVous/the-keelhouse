# First Soil at distance

The western beds keep the original meshes and collisions at close range. Eighteen two-level LODGroups provide a cheaper version of the nine settling basins and their ballast, all the way to screen height zero. The distant versions share Western silt, including the fourth UV channel. They add 20,470 vertices and 25,428 triangles, roughly 1 MiB of raw buffers. No new runtime scripts or textures.

## Selection

I surveyed the 135 ungrouped western meshes and nine Lark pieces at revision 0701a025. Of these, 64 western candidates saved at least 350 triangles and more than 24 percent each. The first six-direction study showed loss of projected width in thin structures, particularly the stays from Corks to Rookery. The final set is restricted to terrain. Lark and the railway keep their original geometry. A distant terrain pair must preserve the original boundaries, connected components and extents. The basin switch is farther away than the ballast switch to reduce changes in the reflection line.

## Reproduce from 0701a025

1. Run Export in the active, clean Keelhouse scene using the local editor bridge. It expects the WaterStair Cost survey indices for that scene, verified by name, material, membership and vertex count. To recreate the survey first, use the WaterStair camera recorder. Run Measure with @PHASE@ set to Before for the 39 matched views.
2. Run dotnet run -c Release in Tools/Seedbank. The edge contraction pass follows Reachline. It keeps extrema and boundary edges, only contracts along current edges to retained samples, constrains face turns and plane error, and allows longer moves on the flat ballast. Choices.tsv records the approved indices, span divided by transition height, and names. From the project root run python -B Tools/Seedbank/verify_shapes.py and capture its output in Tools/Seedbank/Output/Shapes.tsv. This independent check compares connected sets, axis bounds, Euler characteristic and boundary incidence.
3. In Layout substitute @phase@ with Final and replace // ACTION with Profile, Trial and Switch, each in its own brace block. Trial renders same-frame pairs with temporary objects. Switch compares isolated pieces from two directions at the switch at bias one. Save and Saved use Profile in braces followed by Install. Only Save creates the asset and saves the scene. Saved rechecks imported buffers, the levels, materials and transforms.
4. Run Measure again with After. From the project root run python -B Tools/Seedbank/scene.py, python -B Tools/Seedbank/pack.py and node Tools/Seedbank/test.cjs. The scene audit isolates the prefab additions and excludes unrelated Unity serializations from the Git snapshot.

## Results

All 42 connected parts and their outlines survived. In 108 projected profiles at a nominal 1024-pixel height, 49 coverage samples differed and all had a neighbour within one pixel on the other mesh. The worst of 24 complete 1280 by 720 comparisons changed 28 pixels by more than 12 levels in any colour channel. At bias two the saved scene selected 77,000 fewer triangles at Salt Harp. Across 39 views, 13 improved and 26 were unchanged. All selected renderers matched their counterparts. Stereo motion, frame time and upload size remain to be measured in the client or SDK.
