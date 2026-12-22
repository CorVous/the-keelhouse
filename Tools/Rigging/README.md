# Rigging

Copy KeelRigging.cs.txt to a runtime folder in Assets as KeelRigging.cs. Copy FitRigging.cs.txt to Assets/Editor/Nightjar/FitRigging.cs. It extends the existing Keelhouse class, so compile it in the same editor assembly. Allow UdonSharp to generate its program asset and compile before installation.

With Assets/Scenes/Keelhouse.unity active in edit mode, run Tools/Nightjar/Fit rigging or Nightjar.Keelhouse.FitRigging(). The installer writes shared meshes under Outer Works, regenerates only the Rigging • hierarchy, reuses materials, and changes the visible Draft Chart bench mesh. The Lettersea source and collision meshes stay intact. Save assets and scene through the host build after inspection. If the Lettersea source changes, check the three local cutting boxes before updating its GUID.

## Inspection

- At the Splice winder, look from the side along the hanging drop. Three twisted hanks lift the fish from the open slatted creel. The original dark counterweight carries the brass arm. The creel slot faces that arm. Watch the 12 second lift and return on KeelLay's 66 second cycle.
- In Draft, stand on the central aisle facing the three paper drums. Watch a full intake sweep. Each ink path and its corresponding pen use the same 529 heights over the 132 second KeelBreath cycle. Peak excursions build during the two 13.5 second changes of trim. Returning to the room resamples the server clock. This is a periodic chart, without per-frame mesh edits.
- At Slings, sight along the nearest pair towards the lowest gold pin. A rigid 2.48 m rod drives a shuttle on a double guide. The free strand reaches the next pin. During lift the shuttle withdraws. During return it seats against the bottom stitch. Check both endpoints and that the traveler clears the bob. The running line is a visual tension indicator, with no textile simulation.
- In ClientSim or a build, check culling and measure frame time on the three approaches. The one additional local behaviour polls proximity every 0.49 s. It updates pens only within 25 m and follows the height of the existing pair within 120 m. No colliders, pickups, lights, network writes or audio are added.
- From project root, python Tools/Rigging/check.py checks the original saved mesh and a 1001 pose sweep. It does not validate a Unity compilation, rendering or GPU budget.
