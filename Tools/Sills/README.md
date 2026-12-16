# At the threshold

Editor-only Keelhouse fitting pass, relative to 00ce91d4. The result is in
Evenfall/Sills.asset. There are no runtime components. Source meshes remain in
place, including those shared between the render and collision channels.

The through road should meet each first span at one cross section. For new
branches, measure the outer edge at both sides and the middle, including
crossfall. Fit the boards, structural supports, handrail ends and all collision
representations together. Leave shallow inlays and grating detail visible
but keep the walking surface continuous. Sample the outside lanes as well
as the center. Test both directions, diagonal approaches and a walk in VR.

## Local reproduction

From Nightjar, run Python with -B. Unity snippets use the editor Roslyn runner
with UnityEngine, UnityEditor, System, System.Linq and System.Collections.Generic.
Use the original scene for the baseline, with the Meridian output sample table.

1. The Survey, More, Treads and Roads snippets collect source geometry and
   control measurements. Keep a byte copy of the baseline scene in
   Output/Before.unity. Output is ignored. The TSV manifests here record
   the actual source names, channels, transforms by owner and fitted end indices.
2. Run python -B Tools/Sills/cast.py for the two metalwork streams.
   curbs.py can reproduce Curbs.tsv and Seams.tsv from survey mesh 1.
   Capture the baseline with Camera.cs.txt after the first four lines of
   Fit.cs.txt, using Before as the phase. Supply a return value.
3. Run Fit.cs.txt with the // ACTION marker replaced by Camera.cs.txt,
   both flags false and @phase@ set to Aligned. This restores assignments
   on exit and writes the baseline plus preview profiles. Review before saving.
4. For the original installation only, substitute Save.cs.txt at the action
   marker with @save@ true, @check@ false and @phase@ Save. For readback
   use the camera action with @save@ false, @check@ true and @phase@ Saved.
   The latter checks each regenerated vertex, index and vertex color.
5. Run python -B Tools/Sills/verify.py with baseline and saved measurements.
   pack.py and node Tools/Sills/test.cjs prepare and check the local gallery.

## Remaining survey

Twelve sharper bends exceed the 5 cm design tolerance in curbs.py. Recut
the visible spans with the collider there. Flat turns are excluded. The first
trial at those turns lost road support under part of the painted edge.
Investigate West lock near (199.5, 19, -263.5), North wash, Fifth tide,
Swing bridge, Seedfall, Pools gate, Clay gate and Kite ascent separately.
The eight off-center Orchard samples touch Imprint Sound 09 Gauge.
The 117 Watch bench hits remain solid on purpose. Ray and capsule tests do
not simulate VRChat locomotion or confirm comfort in a headset.
