# Ferry trials

The installed scene is Assets/Scenes/Keelhouse Trials.unity. The proving basin is east of the lifts. It uses the main world's hulls and deck layout with separate instances, seat bindings and swimming data. Both runs spend 14 seconds accelerating and 14 seconds braking. The under-200 m branch in KeelCrossing shortens the middle of the crossing and the time alongside.

## Installation record

These are one-time Unity editor snippets for the original Trials scene at 347ff5cb. The saved scene already contains the result. Running the generator again on the installed scene is unsupported.

1. Capture both scene files in Output as Main.unity and Before.unity. Survey.cs.txt inspects the original scene. Program.cs.txt checks the compiled ferry program.
2. Stage.cs.txt takes the Geometry, Build, Bind, Check and Camera snippet bodies at the matching uppercase comments. Set @PHASE@ to Test for the disposable preview or Fit for the mesh and material export. The comparison uses Unity copies Editor.unity and Fitted.unity. Wait for the additive scene to close after each pass.
3. From the project root, run `python -B Tools/BasinRun/scene.py --prepare` with these snapshots. This creates Verified.unity with the new root and the updated tide records. Apply.cs.txt checks the original scene before replacing it. Let Mochie generate a separate map for the practice water with Trials open on its own.
4. Save a copy as Loaded.unity in Output. Verify.cs.txt is for the saved scene before SDK normalization. It checks wet samples, seats, deck transitions and speed, renders the nine views and writes Tested.unity. The SDK may subsequently populate NetworkIDs and DynamicMaterials.
5. With the local snapshots, `python -B Tools/BasinRun/scene.py` checks the saved result and the unchanged main scene. Run `python -B Tools/BasinRun/package.py` to package the saved views for offline review. Output and the review bundle are local.

Editor checks cannot establish VR comfort, multiplayer timing or the experience of swimming out. Check these in a new instance with another player.
