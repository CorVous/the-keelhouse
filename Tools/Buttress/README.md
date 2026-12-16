# The drowned refrain

The entire group of 84 Bloom White trunks continues down to the silt shelf. The 30 original vertices on each lower rim divide into three or five sectors. Each wedge narrows to a fluted leg, opening an arch to either side. A submerged wheel carries eight bells whose lengths follow the inverse frequency ratios of the opening notes in Concepts/Keelhouse/Refrain/songs.py. It is a visual discovery without a new audio source.

The trestles carry the eleven Bloom walks numbered 17 through 27, two Fen spurs and the associated landing timbers, including the drum under the listening seat. The rain stage already has its own support pair. The reed flats have a separate shallow layer above the main bed. The 405 new foundations reach the main bed. There are no texture or script dependencies beyond the existing world materials.

## Reproduction

Use the Nightjar root with Python 3.11 or later. Use a copy of the project at 25ce2c0e with the Buttress tools available, the prior Resonance walks in Output, and only the clean Keelhouse scene open. The installed asset is Evenfall/Buttress.asset. Never install twice. The C# blocks use the Unity 2022.3 editor Roslyn runner with System, generic collections, LINQ, UnityEngine and UnityEditor imports.

1. Run Survey.cs.txt, Bed.cs.txt and Before.cs.txt in the editor. The first block saves the scene bytes and exports meshes in world coordinates. Confirm the original selection still matches the forest and pier indices in Selection.tsv. Bed samples the shelves every four metres.
2. Run `python -B Tools/Buttress/forest.py`. The trunk order and the endpoint grouping come from the source mesh topology. Each .dat contains vertex and index counts followed by XYZ and RGBA bytes, then triangle indices. Meshes ending in C serve as the far profile and collider.
3. Run `python -B Tools/Buttress/job.py Final` and execute the printed preview block in the editor. Compare matched views and run verify.py Final. Save is the only phase that installs geometry. It guards against a changed scene, compares all measurement files to the preview and requires identical trajectories to the earlier forest walks. Run Saved to verify the installed scene, mesh data and materials. Run scene.py to check serialized changes.
4. Run pack.py and node Tools/Buttress/test.cjs for the offline guide. Local images and measurements stay outside Git.

The checks use 16 points around each footing, proximity at 617 contact locations, exact rim vertices, two swept capsule paths per tree and a route from open water beneath the wheel. This does not simulate buoyancy or avatar motion. The distant profile may differ from near ornament. Check performance and swimming in VRChat.
