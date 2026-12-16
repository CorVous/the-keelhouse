# The blue return

The installation uses existing materials and 37 replacement meshes in
Evenfall/Cambers.asset. No new runtime scripts, textures or scene objects.

## Scope

- West Lock's timber ended some six metres past the drain. Shorten the
  bridge deck, planks, far meshes and contact surface. Tie the upper
  and lower rails into the lamp posts. Leave the tram lane open.
- Fit Fifth Tide, North Wash, Seedfall and Kite to the slope across each
  opening. Ease both ends of the swing plate and remove raised hardware
  from foot contact. Bring the wearing surfaces at Pools and Clay flush.
- Move the Orchard gauge clear of the dial and walking lines.
- Cut both halves of twelve bends on their bisectors. Split long edges
  locally to preserve grades away from the bend. Keep all four UV channels
  of the road's first coordinate set. The steel plate at the Needle
  and the existing half-width Lantern knuckle need special treatment.
- Match the two outside rows of the collision surface at 31 metal crossings
  to the road underneath. Keep decorative plate edges visible. They can
  sit up to about 76 mm above contact at the outer row.

## Reproduction

Relative to Nightjar at 38b19ac8, with the original Meridian sample table.
Use the existing Unity editor Roslyn runner. Output is local and ignored.
The scene, mesh layout and transforms must correspond to the source revision.
The TSV files record the fitted cross sections and asset identities.

1. Keep an exact copy of the prior scene at Output/Before.unity. The Survey,
   Export and West snippets collect the original sources and world-space
   vertices. Keep the export order consistent with Pieces.tsv. The ID numbers
   are local to this survey. Confirm the source names before using fit.py.
2. Use python -B Tools/Cambers/lips.py to rebuild Lines.tsv and
   python -B Tools/Cambers/fit.py for the edits. Planes.tsv uses the two
   inbound directions at each sharp joint from Sills/curbs.py.
3. Capture Baseline.cs.txt with the camera snippet at the action marker
   and Before as the phase. For Fit.cs.txt place Tests.cs.txt at the checks
   marker, Camera.cs.txt at the action marker and replace @phase@ with Final.
   Use false for @save@ and @check@ to restore all assignments after review.
4. Review with python -B Tools/Cambers/verify.py Final. For installation
   substitute Save.cs.txt at the action marker with @save@ true, @check@
   false and phase Save. Only run once. For readback use the camera action
   with @save@ false, @check@ true and phase Saved.
5. Run verify.py, then pack.py and node Tools/Cambers/test.cjs from Nightjar.
   The test archive contains 12 image comparisons and the route notes.

## Test limits

The 449,558 grid samples include edge probes beyond usable lane widths.
Check for lost support compared with the original, then assess surface
continuity inside the walking lanes. Tall signs are solid, so the grid
height check around the Needle and Fifth Tide is limited to the joint
clear of each sign. Separately, the route capsule test covers 22 through
lines, 43 branches and 78 plaza lines. The 1,444 transverse checks cover
the approach lips. The longest walking lines are sampled more coarsely.
Client and headset testing remain open.
