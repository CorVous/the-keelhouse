# The Long Splice

The 136 m braided section has 1,836 steps per strand. In the distant mesh, 229 full turns become a straight run for each of the three colours. The last half turn and the separate supports and fittings retain their original triangles. The largest crosswise shift is under 91 mm. Both levels use the original material. The last LOD threshold is zero. There is no new collider, shader, script or distance cutoff.

## Review record

The source scene is a41267ce with local SDK synchronization changes. Run Python from the Unity project directory. The C# bodies are for the existing local Unity editor script runner with UnityEngine, UnityEditor, Linq and generic collections. Do not reapply these one-time edits to the installed scene.

1. Preserve the original scene as Output/Initial.unity. Use Measure.cs.txt with @PHASE@ set to Before. The sixteen cameras use the existing D3D11 Horizon recorder and a detail bias of two.
2. Run `python -B Tools/SaltReach/strands.py`. Replace the ACTION comment in Source.cs.txt with Trial.cs.txt. Check the ten matched camera pairs and Pixels.tsv. The columns are camera name, changed pixels over 12 and over 48 levels, peak channel difference and average maximum channel difference. Review Editor.unity with `python -B Tools/SaltReach/scene.py --check`.
3. Substitute Install.cs.txt for the ACTION comment to create the mesh and save a candidate scene copy. Run scene.py with --prepare before Save.cs.txt. The save checks the current scene against the reviewed copy. Source.cs.txt on its own verifies the existing LOD group after installation.
4. Measure again with After. Run scene.py without arguments to verify the saved scene and report.py to compare geometry, count renderer matches by root, object name and material, and package the review. The local snapshots stay under Output. The Git scene excludes unrelated SDK flags present before the edit.

Client stereo, quality settings and frame times still need a live check. A camera selecting fewer triangles does not establish a specific frame rate gain.
