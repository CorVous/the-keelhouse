# The first pearl

The feeder frames, walking network, windways and rail bearings share a single mesh asset. 476 heads meet 692 feet. The orchard adds one stem carrying three curled arms, a tuning pedestal, a crane seat and ten nursery supports. There are 705 feet overall. The 216 large forks have swimmable openings. The terrain heights and original plates are inputs, so this geometry is specific to this revision.

## Local replay

In a copy of the e19af1b1 Keelhouse scene, run Survey, Export and Wide as Unity editor statements. The survey indices depend on the original scene order. From the Nightjar root run python -B Tools/Saddles/index.py. Scan is a diagnostic. Run Before, then python -B Tools/Saddles/orchard.py. Output holds the large temporary snapshots and is ignored by Git.

In Layout substitute Test and Landing at // TEST and // MOTION. Insert Camera at // CAMERA except during installation. Replace @phase@ throughout by Final, Save or Saved. Final is temporary. Save inserts Save.cs.txt at // SAVE and requires identical results against the original snapshot. Saved verifies the imported meshes, two levels of detail and colliders. Do not install twice. The prior swim checks require local SavedLanes.tsv files for Shoal, Buttress, Holdfast and Stilts.

The 223 straight tests check clearance for a 70 cm wide, 194 cm high vertical capsule in both directions, with the detailed meshes included. The 751 older lines check for interference from these additions. Foot and contact checks sample points on the shelf and sockets. The 12 First Soil tests use an editor CharacterController. These checks cannot establish client performance, comfort or swimming behaviour.

scene.py checks this revision locally. Column.cs.txt renders the saved positions again with the updated Outer Works shader. Verify all four shaders are supported before using the images. pack.py uses the earlier Tools/Wash listening preview and 34 camera pairs to make the review ZIP. Run node Tools/Saddles/test.cjs to check the gallery. No external assets are required.

To replay head tracking for the new swim lines, change to Tools/Wash and run dotnet run --configuration Release -- --lanes ../Saddles/Output/SavedLanes.tsv with the local water survey. This samples the two ends and the three quarter points of each line. It checks water gain and cutoff using the local test doubles. It cannot model audio voice limits.
