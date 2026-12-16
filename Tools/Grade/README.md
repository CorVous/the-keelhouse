# First Soil · The quay boards

The 36 mouths of the western boardwalks are shaped to the perimeter of
13 drums. The threshold carries a straight line of planks on one side and
a curved bearing on the other. The brass heads stay out of collision.
The walking surface across each drum caps the joints between its boards.
Each approach follows a cubic height curve with a flat start and a final
tangent taken from the next span. It keeps the original path beyond the
transition and reuses the Western silt material and its UV channel 3.

Quiet's return pivots at the end of the long descent. The submerged
extension turns with it. At Flume the legs, table and both versions of
the instruments move 46 cm south. All four legs remain on the drum.

## Local reproduction

Use Nightjar at 4a2c20cc in the Unity editor with only Keelhouse open.
Run the C# statements with the project's Roslyn runner. The installed
meshes are in Evenfall/Grade.asset. Do not install twice.

1. Keep an exact copy of the scene at Tools/Grade/Output/Before.unity.
   Run Export.cs.txt and Extra.cs.txt. The main lane table was taken
   from the original Tidewalk survey.
2. Run python -B Tools/Grade/fit.py. The output includes matched probe
   lines and the inventory of render and collision meshes. For Quiet
   the three ramp checks use the same offsets in the local ramp frame.
3. Use Original.cs.txt for the original images and measurements.
   In Layout.cs.txt replace // CHECKS with Motion.cs.txt in braces.
   Replace // ACTION with Camera.cs.txt for preview or readback. Set
   @phase@ to Final for preview, Save for installation, Saved for readback.
   Set @save@ and @check@ false for preview. Use Save.cs.txt in place
   of the camera with @save@ true only on the original revision after
   reviewing the preview. Use @check@ true and @save@ false on readback.
4. Run python -B Tools/Grade/verify.py Original Final Saved. Run scene.py
   at the installation revision for the working snapshot comparison.
   Run pack.py and node Tools/Grade/test.cjs for the local gallery.

## Reading the tests

The three rows report long routes, boardwalk mouths and swim approaches.
Columns give runs, stopped runs, target samples, maximum absolute vertical
motion in mm, maximum absolute difference between two consecutive vertical
motions in mm and occurrences of differences exceeding 6 mm. All figures
refer to measured Unity controller positions. These are geometric diagnostics
and vary with sampling interval. The longest target increment is 48 mm.

Each walk uses two controller sizes, both directions and separate downward
contact moves. A run stops at 32 cm of lateral drift or 25.5 cm of vertical
error from its reference line. The original two Flume runs ended early.
Their statistics include the part measured. The 96 approaches to the water
stop at 78 cm depth. The tests do not emulate client locomotion or swimming.
Check changes in slope, particularly the striped descent, in a headset.
