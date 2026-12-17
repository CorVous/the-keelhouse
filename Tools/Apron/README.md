# The Assay Well

Swim out from Sounding between the two gauging walks. The little copper canopy lies at X 520, Z 3384, in front of the central brine grille. The ramp begins at Z 3361. There is a curved bench on the far side of the open well. This is a swimming destination with a walkable deck. There is no dry bridge to it.

Thirty-four vaulted bays span the north salt pans. Every fourth pier projects a sloping cutwater. The lower sea stays open between their feet. The paired timber supports on the ramps now have sleeves, yokes and braces. The station carries three static gauging floats with weighted keels and sample racks. These are scenery. They do not run an active salinity simulation.

## What was tested

Unity editor checks cover twelve CharacterController approaches from the sea, the two sides of the deck in both directions, two vertical lines of 65 sphere clearance tests through the open well, and 12 bed rays per foundation on 45 piers. Routes.tsv records the deck, dive and bed checks. The saved scene was compared with the preview, including normals, vertex colours, geometry, material assignments and the two levels of detail. The sea retains its existing shader. The new geometry uses the existing passage material.

These tests do not establish VRChat swim behaviour or headset performance. Check the ramp at different avatar heights, the bench turns, the weight guides and the underwater approach in client. Day and night captures use the local sky driver.

## Rebuilding from the preceding scene

Run Export.cs.txt in the clean preceding Keelhouse scene. Also retain the original Trusses exports 9_0 and 10_0 in Tools/Trusses/Output for the ramp pile positions. Run python -B Tools/Apron/make.py from the project root. The editor snippets use UnityEditor and UnityEngine with System, generic collections and LINQ. Substitute the phase in Layout.cs.txt, insert Check and Walk at TEST and MOTION, and wrap Plates in braces at CAMERA for preview and verification. Preview with Final. Only the Save phase uses Save.cs.txt in place of SAVE and omits Plates. Verify using Saved. Save refuses a changed scene or an existing asset. For the comparison capture Before with the same Plates prior to installation. Finally run pack.py and node Tools/Apron/test.cjs. The scene audit is specific to the original local checkpoint and working tree.
