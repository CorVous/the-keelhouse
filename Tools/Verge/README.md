# Walking Salt

The local editor recipes reproduce the high road additions at 5e911924 and the subsequent lookout. Both roots reuse the Foundry bronze material and existing mesh format. No textures or runtime scripts were added.

Run from the Nightjar project with Python 3.10 or newer.

1. Run `python -B Tools/Verge/build.py` then `python -B Tools/Verge/point.py`. Output under this directory stays local.
2. `python -B Tools/Verge/compose.py check` prints a Roslyn snippet to run in the Unity editor with the clean Keelhouse scene open. Repeat with `--point` for the lookout. Each checks the saved near and far meshes, collider and floor coverage, and photographs the result. The editor surface supplies UnityEngine, UnityEditor, System, System.Collections.Generic and LINQ imports.
3. `python -B Tools/Verge/verify.py` checks scene deltas at this revision against 6489b1eb and 5e911924. `python -B Tools/Verge/pack.py` requires the local Before photos from installation.
4. For reconstruction only, preview and write are one-time modes for a scene without the corresponding root and asset directory. Run the road first and then the lookout. Preview temporarily activates the meshes. Write checks coverage, photographs the prior state, creates the assets and saves the scene. Existing directories stop installation.

Survey and Joints record the original geometry. Ports.tsv records branch intervals before narrowing to the actual decks measured with PortScan. Distances are horizontal along each road segment. Two continuous lines and a separate station walk cover the route. Additional straight lines intentionally pass through existing station stairs and truss feet. The independent floor test ignores those and looks for the old or new deck. Gate tests check the new collider only. Rail probes run across both faces at half metre intervals.

The final six camera locations compare the end before and after the lookout. The offline guide shows those six first. No SDK build, upload or VR performance result is implied.
