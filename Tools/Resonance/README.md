# The rain seat

The former spur sat on top of the listening path and extended over the rain platform. The replacement has twenty boards, a tapered opening, a cubic rise and two handrails with pierced drops. Its eight collision spans have no individual plank lips. The fluted substructure picks up twelve supports at this junction. It leaves the rest of the forest outside this local change. The sharper changes of slope above the listening bend and the root walk have short vertical curves. The route from the counter is an unchanged control.

## Local reproduction

Use the Nightjar root, Python 3.11 or later, and a disposable copy of 2af1d351 with these tools available. Open only Keelhouse in Unity 2022.3.22. The C# files are editor snippets for the local Roslyn runner, which imports UnityEngine, UnityEditor, System, generic collections and LINQ. No client build is needed. The installed asset is Evenfall/Resonance.asset. Never install over it.

1. Run Export.cs.txt in the editor. Selection.tsv identifies source components by name, parent, mesh identity and vertex count. This saves a scene snapshot and world space raw inputs for the shared Spatway mesh writer. The boards use UV channel 3.
2. Run `python -B Tools/Resonance/routes.py` and `python -B Tools/Resonance/fair.py`. The two old deck triangles per interval are the source of the walking lines. Previously subdivided faces around the listening bend are identified separately. The changed grades are limited to 16 mm of departure from the original vertical profile.
3. Print a block with `python -B Tools/Resonance/job.py Before`, then run it in the editor. Repeat with Final for a reversible preview. Inspect matching views, SupportsFinal.txt and `python -B Tools/Resonance/trace_walks.py Before Final`. The baseline allows the original ramp height relative to the new route. The controller tolerances and graph units are in the packaged notes.
4. Only Save creates assets or saves the scene. It checks the snapshot, the matched trajectories and an upper limit of 6 mm for changes in rise over consecutive intervals close to 4 cm. Use Saved after installation to verify the mesh data and remeasure walks and foundation contact.
5. Run scene.py to compare Unity records to the snapshot, pack.py for the local guide and ZIP, and `node Tools/Resonance/test.cjs` for the guide controls. The earlier Udon synchronization settings remain outside this change.

The rays test all 24 vertices on the bottom rings against the silt shelf. Upward clearance is checked at the eight preexisting timber ends by casting down onto the replacement mesh from 80 cm above their bottom vertices. The tests approximate walking, without a headset, locomotion scripts, water physics or networked players. Review the turn and both slopes in VR.
