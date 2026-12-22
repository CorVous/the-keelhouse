# Work over water

Install PierVisit.cs.txt alongside BelowWorks.cs.txt as editor C# partials. Call Nightjar.PierVisit.Apply() once in the open Keelhouse scene and save assets and scene through the integration pass. Replacing Work over water regenerates 31 single-slot meshes and their matching static MeshColliders. The fittings reuse the wash material. BelowWorks supplies the folded blade, brass bead and seed shapes. No new runtime scripts.

## Look from the rail

The number matches PierNN in Views.tsv. Views use camera XYZ, target XYZ and vertical FOV. The stair attachments sit on the lamp side of WaterStair, opposite its life ring. Their scale is small enough to inspect above the water. Several hang a sample of the much larger gear in BelowWorks. Descend from the toe, not through the supports. The two Lace ramps and the Molt ramp stay in shallow water.

| Camera | Place | Objects |
| --- | --- | --- |
| 00–01 | Bow, Gauge | Blue cuttings, a small pressure bell |
| 02–03 | Lace courts | Red spool with a weighted thread, brass reed and wound yarn |
| 04–05 | Lark, Molt wade | Three strands under a towing eye, basket of shell halves |
| 06–08 | North fan, Raft return, Rain fan | Pipe array, shell rake, hanging balance |
| 09–12 | Sounding, South shore, Spat, Turn | Profile gauge, spiral, three strings of growing shells, twisting colony |
| 13–18 | Wick field viewing rails | Moisture basket, pith comb, drying bobbins, weighted reel, dipped tapers, three hooded lights |
| 19–22 | Russet channel, low fork, Outer carpet, Freshwater | Dye spool, frond sample, collecting basket, sounding pail |
| 23–25 | Wet feet, listening path, Under the sill | Paired boots, five tuned bells, a ring of shell weights |
| 26–30 | High lip and return shoal | Reef fan, sighting rings, basket of calcified growth, a reed gauge and a spreading colony |

## Offline survey

Run from Nightjar with .NET 10 and NumPy. sites.py is only for regenerating the table and cameras after a survey. It uses WaterStair/Output/Ramps.tsv, Visit/Output/all.tsv and Concepts/Keelhouse/Bloom/Bearings.tsv. The last five footings are hand-selected shore vertices from The Gills. Keep the listed order when rebuilding the table.

Run python Tools/PierVisit/replay.py then python Tools/PierVisit/look.py. Refresh Output/edges.npy by removing that cache when changing the sites or SurfaceReview/Output/current. The replay shares the BelowWorks math harness. It produced 34,350 triangles. Checks.tsv records contacts with the surveyed render geometry. The test queries triangle bounds, the face normals and nine edge cross products. Every attachment had support contacts. No triangles entirely beyond 28 cm from their mounting axis contacted another surveyed renderer. The near category includes the intentional collars, post footings and any members which reach back to them. Pair counts include multiple distance variants. The check omits water and root mist, and cannot certify physics, individual contacts inside the attachment area, simultaneous visibility, material brightness or the latest combined scene. Check those at player height and repeat the ramp trials in Unity.
