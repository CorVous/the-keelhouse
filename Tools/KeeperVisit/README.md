# Leave for the next hand

Run `python Tools/KeeperVisit/make.py` from Nightjar using Python 3 and NumPy. It shares the primitive writer and arc construction in ../UpperVisit/watch.py. On the original SurfaceReview survey run `python Tools/KeeperVisit/check.py`. The independent check needs SurfaceReview/Output/{renderers.jsonl,source.jsonl,source.bin}. Its mesh screen comes from ../UpperVisit/check.py.

Run KeeperVisit.cs.txt once after saving the Keelhouse scene. It reads Keeper.bin, reuses Hardware from Slings Facing ends, creates 14 shadowless renderers with local culling and marks the scene dirty. Save separately after inspection. Static geometry only, 6,894 triangles. No original mesh edits or new materials, interactions, audio, runtime scripts or colliders. Sites.tsv gives the 29 sightlines at approximate player eye height. Start with 52–60° vertical.

## Where to look

* FirstVoice.cs and Instruments.cs give the interval chest shelf next to the cup. The old snapped peg is beside its brass replacement.
* ChorusRooms.BenchWork and ChorusRoads give ten table frames. Cross the centre of each platform and turn to the keeper's lamp. Look for a reed wick, hammer press, curved cleaning brush, calipers, stitched test bellows, sailmaker's palm, tide bird repair, unequal sample cups, wax stamps and a repaired intake slat. The record stands and valves stay in place.
* The Gills has an open watch bench and tide reader beside the old siphon. Follow the bead tally by the post, then find the repaired slat and mitts. This reader at z 2571.53 is separate from the crossing's reader at z 4556.49. The seat, reader and lip were measured directly from the saved meshes. The reef and five shore footings are outside this pass.
* Compare the six patched quilts with the boot rack in CapeRoom.cs. Each pair shares a cloth colour. Count the stripes and match them with studs on the shelf. The named slots without boots retain spare heel straps. The patches follow the actual folds, with stitches sunk through them.
* SpindleLoft.cs has four bunks including the small cot with the hanging boats. Each has a low aisle-side pocket, fastened into the base board. The toy echoes the mobile. The window sills, bedding top and work surfaces in the main visit ledger are untouched. Drawleaf, the Exchange, Lockwater and the rails are separate passes.

## Checks

29 sampled support coordinates on the original triangles were within 0.111 mm of their modeled locations. Probes check one point per sightline, including a central reference on each keeper table. They do not measure all object contacts. The generated-stream screen found zero same-facing overlap candidates within individual groups at its tested thresholds. See ../UpperVisit/README.md for the geometric limits. Confirm fit, camera access, distance cuts, collision with existing surfaces, comfort and timing in the scene. No Unity action is required to regenerate either the input geometry or the offline checks.
