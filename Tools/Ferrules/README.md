# The acorn gate

The Walking Wood entrance had a 16 mm difference between stone and
timber. At the edge of the lane the controller could climb a short post.
Fit the last boards to the stone, give the rail ends a pair of capped piles
and carry the change in height over the last metre. The piles and the
brass-tipped acorns share the same near and distant renderer assignments.

Bird and Crab now meet the old road squarely. Their beams are shortened
and the first run of planks follows a ramp with a level start. The final
metres of Seedfall meet Nest quay on a taper. At all eight striped returns,
round the first 19 cm of descent and blend back into the original slope
over the next 1.05 m. Keep the contact profiles within the visible boards.

## Reproducing this fit

From Nightjar at d785b48b, use the local Unity editor Roslyn runner
with only the clean main scene open. Save an exact working copy of the
scene as Tools/Ferrules/Output/Before.unity. No runtime script is needed.
The fitted meshes live in Evenfall/Ferrules.asset.

1. Survey.cs.txt gathers nearby objects. The numerical IDs depend on
   hierarchy order. Confirm the same Inventory.tsv, then run Streams.cs.txt
   and compare Inputs.tsv. Run python -B Tools/Ferrules/fit.py, meshcheck.py
   and paths.py. Sides.tsv comes from the previous Grade fit. Its first
   108 lines cover the drum entrances and its last 24 follow the slipways.
2. Run Original.cs.txt. For Layout.cs.txt put Motion.cs.txt in braces
   at // CHECKS and Camera.cs.txt at // ACTION. Set both @save@ and
   @check@ false and replace @phase@ with Final. This temporary preview
   restores the original assignments. Review the views and report.
3. Only for the original installation use Save.cs.txt in place of the
   camera. Use @save@ true and phase Save. On the installed scene use
   the camera with @save@ false, @check@ true and phase Saved. The
   readback checks mesh streams against the fit files. scene.py checks
   scene changes relative to the original snapshot and existing flags.
4. Run python -B Tools/Ferrules/report.py Original Saved. The columns
   are run count, stops, samples, largest vertical movement in mm,
   largest change between consecutive vertical movements in mm and
   number of those changes over 6 mm. The script also compares the
   three motion records byte for byte. Run pack.py and node
   Tools/Ferrules/test.cjs for the offline comparison guide.

## Limits

The 6 mm measure is a project diagnostic for this particular input spacing.
Both normal changes in grade and actual steps affect the result. The
71 long routes are sampled with a Unity controller at 1.13 m and 1.85 m
in each direction. Tests of the four joints use five offsets and the
drum and swim checks each use three. Each target increment is at most
48 mm. The test stops if lateral error exceeds 32 cm or vertical error
exceeds 25.5 cm. It does not reproduce VRChat movement or swimming.

The peak change on the 284 long walks went from 11.77 mm to 5.285 mm.
The steepest part of the Bird approach and the shoulders of the striped
ramps now have a slightly larger vertical movement per increment. Check
both in VR and look for shimmer on brass approaching from the low side.
