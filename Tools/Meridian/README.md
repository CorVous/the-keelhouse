# The Meridian charts

The 11 routes run for 15.42 km in plan. Nine junctions carry a common schematic of the lower roads. North is +Z, east is +X. X and Z have different scales so that the two long shores can be read separately. A gold ring marks this landing, its two Lettersea glyphs sit east of the plan and each road has a plaque for the next junction or destination. Follow the hoods at an entrance to step onto a side deck. End shoulders at the Orchard, slip and horns taper to existing walkways. The original Needle rail, Crown split and Salt high road stay in place.

## Editor reconstruction

Run from Nightjar. Use the current saved Keelhouse scene and the editor Roslyn tool with UnityEngine, UnityEditor, System, System.Collections.Generic and LINQ imports. The complete editor snippets are assembled as text. No gameplay scripts or extra packages are required.

* Survey.cs.txt records road cross sections every 35 cm or less at nine offsets. It samples the outer edge, looking for rails and walkable surface beyond it. Doors.tsv records the selected side openings along each segment. These 38 rows are supplemented by the three end shoulders, Slings and the Comb in build.py. The two apparent openings under the harbour derricks were solid. The Slings check follows the grade in SlingsEnds.cs.
* Run `python -B Tools/Meridian/build.py`. It emits buffers, camera positions, gate positions, railing spans and walking samples into ignored Output. It shares the mesh builder and the Lettersea alphabet with Lockwater.
* Print a single script with `python -B Tools/Meridian/compose.py check` and execute it in the editor. It matches the saved mesh streams, transforms, material, detail pairs and collision geometry. It writes Saved photos into the local Concepts tree. The preview and write modes apply once to the earlier cdcb842e state. Write captures the original scene before adding a new root and creating its assets. It refuses an existing asset folder. Use check for an installed scene.
* Run `python -B Tools/Meridian/verify.py` at this installation revision to check all old scene records, the added references and the Trials file. The original and current comparison photos are local. With both sets, run `python -B Tools/Meridian/pack.py` then `node Tools/Meridian/guide_test.js` for the offline guide.

## Limits of the checks

The two paths on each road pass the existing stairs on their clear side. All 22 runs and 43 side transitions passed with a 72 cm capsule. A second test sweeps the gate openings only against the new collider. Straight diagnostic lines deliberately cross pre-existing stairways, braces and signs. The side of the wooden incline at Slings still gives a height change if approached sideways through its railing. Check it in VR at the ramp mouth. The guide uses editor cameras and has no client performance data.

The close models have 296,200 triangles across 47 groups. The distant set keeps every span with 41,948 triangles. Visible buffer data for both sets totals 20,395,376 bytes before compression. The separate contact mesh has 10,110 triangles. These figures exclude engine overhead and are not an upload size estimate. The scene reuses Foundry bronze and vertex colours. No new textures or external art.
