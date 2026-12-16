# The striped returns

The 17 remaining exits around the White Beds use the old marker posts and submerged bearings. The new planks fit the actual pier edges, with an extra strip of deck on either side at 03, 04, 06 and 12. The road kerbs stop at the opening. The three Conch Baths returns were installed in Spatway.

The contact surface is continuous from the flat walk through the toe. The five road entrances also fade the crossfall of the incoming deck to zero. The slope follows a trapezoidal speed profile with 62 cm transitions at both ends. Visible paint, brass, fasteners and tread strips are independent of contact. The raised wood faces under the old pier planks now share the bearing height of the pile caps.

## Reproduction

Work in a separate project copy of c7f48d5a with these tools added, only Keelhouse open and clean in Unity 2022, before installing Tidemark. Use Python 3.11 or newer from Nightjar. The C# blocks run on the editor main thread with UnityEngine, UnityEditor, System, LINQ and generic collections in scope. Use the archived Holdfast survey and Spatway lane data or reproduce those passes first.

1. Generate C# using `python -B Tools/Tidemark/job.py Export` and execute the output. Selection.tsv identifies all source meshes. The two far meshes excluded from installation did not need kerb cuts.
2. Run datum.py from Tools/Tidemark to generate the axes and camera table. Execute Survey.cs.txt for the source scene copy and ray survey. Run frame.py, build.py and paths.py in order. These write the pier, road and return mesh streams and the motion targets under Output.
3. Run the editor blocks printed by job.py Before and Final. Inspect the views and check the paths using check.py Final. Preview restores the old meshes on exit. Save is the single installation step. It checks the scene snapshot, target points, rise across samples, repeated controller positions and the old bath routes before writing anything. Saved checks the installed mesh streams and repeats the walks and images.
4. Run scene.py to compare the before and after records, then pack.py and `node Tools/Tidemark/test.cjs` to write and check the offline comparison. The old source snapshot and captures stay outside Git.

Check actual swimming, foot placement and comfort at running speed in VR. Grounded probe motion through the submerged portion cannot measure the swimming system.
