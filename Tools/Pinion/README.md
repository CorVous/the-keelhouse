# Draft and Crown

Open Index.html locally after extracting the archive. Drag the slider to compare the same viewpoint before and after the changes. Day and Night switch between two Unity editor lighting previews.

## Walking the route

At Draft, follow the new guard around the machinery. The rail dips to a brass scale at the handwheel. The drive keeps its original motion. The fittings and scale are static.

At Crown Sound, the old brace ran through the walking lane. Both feet of the upper frame now sit within the deck. Take the crossing below the high end of the stair. A run of closed, ventilated lockers fills the low end. The sign above the lower landing is 96 cm higher and 8.2 cm farther inboard. The Salt landing needed no change along the tested turn.

## Verification

The nine routes include three approaches at Draft, both Crown turns, the Sound crossing, the underpass, the locker frontage and the climb. Each was tested both ways at three offsets and three controller heights (1.05, 1.85 and 2.35 m), first against scene collision and then with temporary colliders on selected visible meshes. Of 324 simulations, 57 exceeded the limits before the change and zero after saving.

Routes.tsv records maximum sideways error, height error relative to the planned path and vertical travel per simulation step. The limits were 12, 14 and 6.5 cm respectively. The last two position fields locate the first two measurements. Each simulation uses a Unity CharacterController. Actual VRChat movement, head clearance and comfort need a headset check.

The saved scene repeated all 52 guard ray hits and 18 foundation samples. An offline test checked the new metalwork against a conservative swept volume of the three gear sets. The scene changes use seven existing mesh filters and three mesh colliders. No additional renderers, textures or scripts run in the world.

## Local source

Tools/Pinion contains the capture and fitting scripts. Output holds the local scene snapshot, extracted meshes and test logs and is excluded from Git. build.py prepares the new meshes and sweeps.py checks gear clearance. Layout.cs.txt takes the phase and the Walk, Plates and Save fragments. Only the Save phase writes to the scene. scene.py verifies the affected objects against the pre-edit scene. pack.py assembles the comparison, and test.cjs exercises the viewer controls.
