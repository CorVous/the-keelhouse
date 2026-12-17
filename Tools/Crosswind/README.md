# The rain register

From the covered station on the east service gallery, follow the road downhill to the red wheel. The six collectors upstairs feed the six sight tubes beneath the deck. Read the brass marks above each tube to match it to a collector. The water levels and valve are static. The lower timber bridge leads to a separate dial.

The station is near (1472, 25, 768). The road and overhead deck run alongside each other. To walk downhill, follow the stripe on the right side of the station. For the covered table take the level approach through the sign. At the bottom, the raised curb now stops on either side of the timber bridge.

## What changed

The existing upper canopy stands 43 cm higher on its original posts. The two hanging bulbs and the new oval inspection lamp each have a warm RED_SIM point light. The instrument frame follows the slope beneath the deck. A protected sight line through the open bays preserves the valley view. Near and distant geometry share the positions of the gauges, canopy, drain and curb cuts. Eight mesh streams including two collision meshes changed. The fittings use the existing material and vertex colors.

## Local verification

Open Index.html after extraction. Use the Day and Night buttons and the comparison slider to inspect the same twelve camera positions in Unity. Routes.tsv lists the original and saved walks.

Each of the three approaches was tested in two directions along three lines at controller heights of 1.05, 1.85 and 2.35 m. The radius was 30.8 cm. The second pass temporarily made the visible geometry solid on six detailed meshes to catch visual obstructions. Normal scene collision passed before and after. In the extra pass, the original curb blocked 18 bridge walks and the canopy obstructed six tall walks. The saved revision passed all 108 runs. The lane coordinate is local X from 1472 on the road and the station, or Z from 768 at the bridge. The controller may move a few centimetres sideways at the narrow upper turn.

The old straight survey line at The Fork ran through the side of the upper structure. The tests here measure the actual through lane, lower turn and high walk. They do not certify the whole Rain Comb route. No in-headset test or new lighting bake was performed.

## Editor record

Use the Nightjar project root with the editor Roslyn runner, System, System.Collections.Generic, System.Linq, UnityEditor and UnityEngine. This records a one-time change from d1c7266c. The saved check uses the original asset references written under Output. Do not repeat installation in the completed scene.

- Run Export.cs.txt in the clean Keelhouse scene and capture Before with Plates.cs.txt inside a block defining stage, after the shared scene and output preamble. The optional Survey.cs.txt uses the same preamble and Scout.tsv as Views.tsv for the initial inspection.
- From the project root run python -B Tools/Crosswind/initial.py. In Layout substitute Old, Preview and Save for @phase@ in order. Use Walk.cs.txt at // WALK, Save.cs.txt only at // SAVE for Save and Plates.cs.txt in a block with var stage=phase at // VIEW for Preview and Saved.
- Run Copy.cs.txt on the next editor update. VerifyLamps.py checks the six new lamp records against this copy. Run build.py for the recessed hood, then Refit.cs.txt with Walk.cs.txt at // WALK. Refit checks the editor copy again and repeats the walkthrough before saving.
- Run Layout with Saved to compare mesh streams, registered point positions, updated walks and cameras. Run scene.py for the scoped scene audit, pack.py and node Tools/Crosswind/test.cjs for the comparison viewer.
