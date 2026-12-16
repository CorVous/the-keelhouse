# Conch Baths and White Beds

These are authoring tools. The saved meshes are in Assets/Nightjar/Keelhouse/Evenfall/Spatway.asset. No authoring scripts run in the world.

Each of the three routes has a separate walking surface, with slope changes spread out over multiple sections. Visible board edges, drain bars and paint are independent. Match both corners of a landing to the actual camber of the receiving deck. Leave the full through lane clear. Keep the rail posts outside the opening. Check every new join in both directions, near both edges as well as in the centre.

## Reproducing the comparison

Run commands from Nightjar. Use a separate project copy at 03dcc31d with these tools added and the original Keelhouse scene open on its own. Do this before installing the new asset. The editor snippets assume Unity 2022 and a main-thread Roslyn runner with UnityEngine, UnityEditor, System, generic collections and LINQ in scope. Use Python 3.11 or later.

1. Copy the original saved scene bytes to Tools/Spatway/Output/Before.unity. Run the C# printed by `python -B Tools/Spatway/job.py Export` in the editor. Selection.tsv lists the source meshes, including some unused references. The three bath arms start at indices 17, 20 and 23. Each set contains a near mesh, its collider and the distant mesh.
2. Run board.py, thresholds.py and paths.py from Tools/Spatway in that order, keeping the project root as working directory. The archived Seabed.tsv comes from Bed.cs.txt. It guides the depth of the piles. Layout.cs.txt also checks the actual submerged collider vertices by raycast against the shelf.
3. Use job.py to print and execute each editor block separately. Before records the original. Final temporarily fits the meshes and restores the originals. Check the pictures in Output and run `python -B Tools/Spatway/motion.py Final`. Save writes the asset and scene once, provided the original scene and preview motion still match. Saved checks the installed mesh streams and repeats the tests.
4. Run scene.py to check the scene delta against the local snapshot. Run pack.py and then `node Tools/Spatway/test.cjs` to produce and test the local review under Concepts/Keelhouse/Bath walks.

The probes simulate grounded movement, including under the surface. The six millimetre limit in pack.py applies to changes in rise between consecutive samples. It is a local regression threshold. Check at actual walking and running speeds in VR, especially where swimming gives way to walking.
