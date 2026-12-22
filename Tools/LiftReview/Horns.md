# Horn contact

## Evidence

The local Review.mp4 stills here use elapsed VOD seconds. 9662.jpg (02:41:02) shows the gears when Yulind reports falling through the horn. The fall itself is off camera. 9897.jpg, 9902.jpg, 9904.jpg and 9907.jpg show the end of the Turnmouth air walk, identifiable by its circular Trim Sight.

DraftHeads.WindHeads emits each scoop with solid=false. The first housing turns 44° about its longitudinal axis in 13.5 seconds under KeelBreath. DraftRoutes.OutletGallery finishes the deck and side frames before emitting the final slab and rail, which are batched into hangers with solid=false. Each end is therefore missing support for the final 0.78 m of visible deck.

## Integration

Compile HornContact.cs.txt as editor C# and call Nightjar.HornContact.Apply() on the loaded Keelhouse scene. The optional argument selects an existing mesh folder. The method updates three mesh assets and marks the active scene dirty. Save in the calling integration pass. Rerun after rebuilding Draft.

The tubular mesh tracks both sides of the visible sheet and its returned edge. It omits decorative bolts, ribs, rolled bead and gear teeth. The throat extends to meet the fixed sleeve. Existing rails receive thin guards up to the top beam, preserving the Salt bridge entrance. No extra wall closes the mouth or extends above the rail. The first shell is parented under the moving housing. A player stepping into the horn can slide along its slopes. No player parenting or forced rotation is added.

## Tests

Run python Tools/LiftReview/horn_check.py for an independent geometry calculation. It checks sheet connectivity, longitudinal monotonicity, and wall vertices against the walkway envelope at every degree of trim. Observed minimum sampled vertex gaps were 7.42, 2.97 and 6.31 m. These samples do not establish in-client character movement.

Apply invokes Unity ray checks in 23 moving and two fixed poses, restoring the housing in a finally block. Check the Unity log for completion. In a client, approach each sight, walk into its side and end rails, look through the ring, and jump over the rail into the flare. Remain in the first horn through a complete trim change and check for clipping, abrupt impulses and head motion. Verify the passage near the bearing and walk back through the Salt bridge doorway. The open lip still leads to a drop beyond the visible surface.
