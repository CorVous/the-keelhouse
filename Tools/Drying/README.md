# The changing bench

The shelter stands where the high salt walk meets two routes into the bath. From the high walk turn left at the new square head. The last span swings away from the shelter so the rail runs beside the entry. The old near, distant and collision meshes remain in their original assets. Four replacement meshes in Drying.asset keep the original topology and materials.

Five pairs of clogs share the dry side of the platform. Match their straps to the bands on the line. The louvres shelter the bench from spray. A creel sits at one end and a jug with three cups at the other. Three RED_SIM points follow the centres of the existing lantern lenses. Indices 66 through 68 are west, bench and east. No new textures.

## Checks

- 90 local Unity CharacterController runs. High walk, east bath, west rock, bench and west shallows in both directions at three offsets and three heights. Each lane tapers to centre at the turns. The western start uses the island collider for its rock height.
- For the new layout only, temporary mesh colliders on the visible high rails and towel rack test physical clearance even where decorative meshes have no collision in play. The old controller could walk through the rail. See the overhead and front views for the original obstruction.
- Routes.tsv records the route number from zero, direction, lane offset, height, sample count, maximum horizontal error, maximum vertical deviation from the guide line, largest vertical movement per sample, worst lateral position and result. Distances in metres. Samples no more than 41 mm apart along the centreline. The largest vertical movement on the rock approach went from 56.7 mm to 18.8 mm. This is a geometric test, not a headset comfort measurement.
- Reviewed images under the local day and night sky. The checks include point registration, lens positions and saved mesh references. No VRChat build or upload. Test the high turn and the west joint in a headset on the next visit.

## Reproduction

Use a clean copy of 031f4476 with Keelhouse open for an original export. The editor fragments run in the existing local review harness. Insert Plates.cs.txt at the VIEWS marker in Export.cs.txt to produce the original pictures. Keep Output local. Run python -B Tools/Drying/make.py from Nightjar. Use Layout.cs.txt with the phase token set to Final, Save or Saved. Insert Walk.cs.txt at TEST, Plates.cs.txt at CAMERA for picture runs and Save.cs.txt at SAVE only for the initial Save phase. Never reapply the installation to a later version. Saved checks the installed meshes against the original export and generated files without saving. Run scene.py against the immediate result for the scoped Git comparison. Run gallery.py and node Tools/Drying/check.cjs for the offline comparison.
