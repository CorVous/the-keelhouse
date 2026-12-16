# The luggage bridge

The old steam yard deck occupied the same space as the climb from the
railway station to the courtyard. Take the existing opening at the
outer compass pier down to the rail bay on the west platform. The
landing flares from a 2.94 m deck to 5 m. Each of the six piles has a
foot at y = -12.7 m. The lowest surveyed shelf point on the centreline
was -11.95 m. Keep the west opening clear across both detail levels.

The Orchard is a four-way crossing. The high road meets the tiles at
z = 47.68 m. Its steel approach now climbs 1.45 m over 3.32 m. The
White Beds ramp meets the opposite east face at x = 90 m. Taper the
first boards and all physical and distant versions to meet the tile.

The five old promenades and eight loft flights use shaped collision.
The location of the visible individual stair treads stays the same.
Test foot placement in a headset. The ease into the steeper stairs
can put the contact surface roughly 9 cm off the former linear plane
at the ends. Treads themselves also differ from the linear plane.

## Reproduction from bc0691ed

Use Nightjar as the working directory. Only the clean main scene should
be open. Run Python with -B. Run the C# statement batches with the local
Unity editor Roslyn runner. Keep a working copy of the initial scene in
Tools/Keelson/Output/Before.unity. Skip all installation on the fitted
scene. Keelson.asset is already assigned in that scene.

1. Query records the unfiltered collider inventory. Survey records the
   local mesh inventory and reference photographs. Selection.tsv holds
   just the original rows used here. Match by path, name and parent.
2. Run paths.py. Run Find with @check@ and @save@ false followed by
   Export to capture mesh streams, component IDs and transforms. Run
   build.py to create the new buffers and 88 test polylines.
3. Run job.py Before to print the baseline motion and camera statements.
   Run the emitted code, then do the same with Final for a temporary fit.
   Check the photos and run analyze_motion.py Final. Check stops in
   Output/Final.tsv. The temporary colliders use separate GameObjects
   placed at the original transforms. The saved colliders share the
   original objects with the disabled boxes.
4. Save was run once with the guarded job after inspecting the preview.
   The code refuses to save when the scene bytes have changed or the
   motion capture differs from Final. Check the installation with
   job.py Saved and scene.py. The latter compares the editing snapshot
   and preserves the pre-existing local sync flags outside the commit.
5. Run pack.py and node Tools/Keelson/test.cjs. The gallery contains the
   check conditions and results. The test checks the image references,
   shortcuts and slider. Actual VR comfort, client performance, and foot
   contact on the tread ends remain playtest items.
