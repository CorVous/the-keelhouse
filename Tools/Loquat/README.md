# The Alder bridges

Extract the ZIP and open Index.html. Switch between daylight and night, or drag the comparison slider. The captures use Unity editor previews of the local sky cycle.

## Along the water

Rain Comb has two towpaths, each spanning 464 m from west to east. Five footbridges cross the river between them. The older survey traced part of the route through the river itself. The new survey follows the midpoint between the actual edges of each path.

234 clusters of bank vegetation now sit away from the plank decks and walking lanes. The same changes apply to their two distant models. Six stones were lowered. The high line now meets a shallow copper grate with a sloping drain to the water. Five signs stand farther back along the paths. Both signposts on the centre bridge are 53.5 cm taller with their feet in the original sockets.

At Lockwater, the Seed crossing sign moved to the edge of the walk. The Orchard chart stayed where it was. The old guide line was low and followed a railing. The new walk goes along the centre of the deck and turns toward the south exit.

## Checks and limitations

Routes.tsv compares 324 trials before and after. Each route was walked in both directions at three offsets and three heights (1.05, 1.85 and 2.35 m). Half used Unity scene collision. The other half added temporary collision to selected visible geometry, including foliage. These extra colliders are absent from the saved scene. The original 31 scene failures and 118 failures with the extra geometry dropped to zero after saving.

The limits are 12 cm of horizontal error, 14 cm of height error from the planned surface and 6.5 cm of vertical motion per simulation step. This is a Unity CharacterController approximation. The worst lateral deflection was 11.8 cm near X 1154 on the south path. The largest vertical step was 5.2 cm near X 1291 on the same path. Check these in a headset, especially at night.

A separate scan of opaque triangles between 16 cm and 2.35 m above the routes found 113 mesh and path segment overlaps before the edit. Nine remain, all stones at least 74 cm to the side of the centreline. The scan omits unreadable geometry. The one unreadable candidate, Reedphone, has mesh bounds near world origin outside these walks. The eight sign bases matched their supporting surfaces within 3 mm.

## Project notes

Tools/Loquat contains local editor snippets. Export, Banks, Plants and Posts extract the original scene measurements. routes.py builds the test paths. Scan checks them against the scene. garden.py generates plant translations and surface edits, including the shorter grate and adjustments to the bridge signs. Layout uses the Walk, Plates and Save fragments. Only the Save phase persists changes. scene.py verifies the scope. The Output folder is local and holds the large scene snapshot and measurement files.

No new in-world scripts, renderers or textures. The replacement mesh asset occupies about 45 MB in Unity source format. Download size requires a separate build measurement.
