# Open crossings

Three platforms between the market and Molt had an unbroken rail and a solid barrier across an apparent exit. Each now has a 3.28 m opening. The underpass opening follows the angle of its path. Two new slopes carry the walking surface from the pier to the lower boards.

Salt Harp's two brine paths used to occupy the same space for about 19 m from the center of the platform. One deck now fans out from the platform edge over 14.6 m. The ropes along the inside of the fork begin at a common post. The swimming stair still opens onto the side.

## What the checks cover

Open Index.html locally after extraction. Choose Day or Night and drag the slider left to see the previous layout. All 32 pairs use Unity editor cameras.

Routes.tsv records 216 simulated walks per version. Each of six lines was walked both ways at three offsets (center and 76 cm either side) and three controller heights (1.05, 1.85 and 2.35 m). The last line crosses between the two branches before the post. One set uses active scene collision. The second temporarily makes the five detailed timber meshes solid as well, to detect visually obstructed paths.

The radius was 28.3 cm. Limits were 12 cm lateral error, 11 cm vertical error from the guide and 5 cm rise or drop per sample. The old scene failed 54 of 108 normal walks and 96 of 108 with visible timber included. The saved scene passed both sets. Only local Unity physics was exercised. Headset movement and VRChat physics still need a client pass.

A separate triangle survey of recorded routes stopped reporting all six center crossings associated with these rails. The wider survey has 165 other hits including repeated approaches, props and lines cutting corners. These require individual inspection. It skips short or steep segments and one unreadable mesh.

## Reproduction in the project

Start from local revision 4a4d2f7e with the clean Keelhouse scene open in the editor. Use an empty Tools/Clearway/Output folder. Run the C# text snippets in the editor with System, System.Linq, System.Collections.Generic, UnityEngine and UnityEditor in scope. Routes.tsv in the tools directory contains the original survey lines. The optional routes.py uses local design tables to reconstruct them.

1. Run Scan.cs.txt with @phase@ set to Full. Run Export.cs.txt for the source mesh buffers, collision snapshot and original views. From the project root run python -B Tools/Clearway/make.py.
2. Substitute Old, Preview, Save and Saved in sequence for @phase@ in Layout.cs.txt. Insert Walk.cs.txt at // WALKS each time. For Preview and Saved insert Plates.cs.txt inside a block with var stage=phase at // PHOTOS. Only for Save insert Save.cs.txt at // SAVE. This creates the asset and writes the scene after comparing the preview walks. Review the preview before that step.
3. Run the survey again with Saved as the phase. Use scene.py against the original local revision to isolate the changed objects, then pack.py and node Tools/Clearway/test.cjs to verify the comparison files.
