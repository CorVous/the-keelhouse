# Under Lockwater

The old floodplain contributed a second visible surface beneath the open sea. The nursery and sling pool each added another. Their bespoke Mochie materials and original elevations stay in place. Five faces of the sea were cut around both pools. A continuous 6 cm vertical rim joins the water levels. The redundant floodplain renderer stays disabled for reversibility. Its object has no collider.

The tide surface lookup already prefers the higher face. It is independent of rendered geometry and requires no reserialization. Dive with a forward stroke and downward gaze. Aim horizontally to keep your depth, aim up to rise or press Jump once to return. The small water index in Trials selects the 6 m cap. The original main limit was 21 m. SoundingLine now allows up to 96 m where there is sufficient clearance, with respawn below the shelf at Y = -106. An exit ramp hands movement back to walking near the surface. The controller uses velocity and preserves the existing gravity and station handling.

## Checks at this revision

Run from the Nightjar root. Replay/Replay.csproj links the actual controller and exercises it with minimal test doubles for the Unity and VRChat APIs. Run `dotnet run --configuration Release --project Tools/Dive/Replay/Replay.csproj` and `python -B Tools/Dive/program.py`. These cover logic, bindings and serialized bytecode. VR and multiplayer remain untested.

Editor snippets use the Nightjar Roslyn bridge with the main scene alone. Survey and Export inspect the original scene at 14f1b9ae. Run clip.py with Python 3 from the project root. Substitute Before.cs.txt at // ACTION in Layout.cs.txt with @CHECK@ false for the reversible preview. Save.cs.txt was used once at the same marker after checking the snapshot in Output/Preflight.unity. Never reinstall on a fitted scene. With @CHECK@ true substitute Read.cs.txt for the saved mesh and photos. verify.py compares the editor snapshots and the serialized geometry. The 80 seat flags normalized on editor reload are outside the water change. Local previews, editor snapshots and measurements remain ignored.

Run pack.py with the local paired pictures from Dive and Winnow, then node Tools/Dive/test.cjs. The ZIP contains comparison images, controls and test notes only.
