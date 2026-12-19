# Sounding stool at The Second Wash

## Site

Frame numbers are seconds in the local Review.mp4. 10730.jpg shows the striped Second Wash canvas, 10765.jpg the entrance to the thinning boards and 10780.jpg the float grid. 10833.jpg is the view up from below at 03:00:33. In 10994.jpg, at 03:03:14, the group is back on the pontoon discussing an accessible glass viewpoint. The nearby white stem in WashBuild starts at (1020, 0, -1472). These frames identify the area. The caisson is a new addition, placed to the west of the trays.

Continue west along Wash Thinning boards to the little landing at (998, .329, -1443). The west side slopes into the water and the south opening leads down a 24.78° enclosed ramp. At the bottom, the seating faces east toward the underside of the white stem. The two front windows face east and south. The glass floor reveals the sounding lines that continue below the room. The return follows the same continuous ramp. Both cushions use KeelBench and face the tree. Standing does not activate a station.

## Integration

Place GlassDive.cs.txt alongside the editor Keelhouse partials as C# and insert Dry.cs.txt at the top of KeelTide.InDryGallery. Compile the Udon change before testing. Run Nightjar.GlassDive.Apply() in the main scene in Edit mode and save via the integration pass. It rebuilds the Sounding stool root only and refreshes the generated contact and render data. The original Pool margins mesh stays unchanged.

The current scene has one 13  Tidal datum MeshFilter using Ripple/Pool margins.asset. Its six submeshes share a single vertex buffer. The new Ripple/Sounding well.asset replaces one triangle in submesh zero with seven around the hull. All other indices and material slots stay unchanged. Positions, normals, tangents, UVs and colours are interpolated at the four new corners. The cut edges run inside the floor, walls and crown at the -.608 waterline. The KeelAspect preview runoff substitution targets transparent falling sheets. This sea uses the opaque KeelSea shader, so keeping the same renderer and materials also keeps its authored depth and reflection behaviour. The existing Inspection glass shader is two-sided, transparent, non-refracting and does not take a second screen capture.

The tide index remains continuous across the region. InDryGallery excludes the interior for both local swim physics and KeelWash ear filtering. The roof and underside remain wet. KeelBench releases swimming on entry and exit. No changes to Daywatch, BasinAir or global water clarity. The Wash materials use the existing local lamp emission and night scale. The water column remains visible through glass. BasinAir uses camera height, so some water tint persists over short interior sightlines.

## Checks

Run python Tools/GlassDive/check.py from Nightjar. It uses the original Dive survey export. The offline check passed for the 18.20 m² aperture, retained outer edges, 1,821 sampled stations along the route, sitting and exit positions and wet space beyond the hull. It is a geometric check, separate from Unity. The generator runs 117 physics checks for support and capsule clearance after installation. Views.tsv provides positions, targets and vertical FOV.

Verify the following in preview and in client.

* Visit the landing from both ends at daylight and night. The entrance should read as a service hatch from the thinning boards. Check the waterline for any sliver or extra reflected sheet.
* Cross the waterline at standing and crouched eye heights. Verify no float, splash filter or opaque water inside the ramp. Inspect the tree and depth lines from both cushions. Exit onto the dry floor.
* Swim across the roof and under the foot light. Check the view into the room from outside and swim west to the immersed grating. Follow the shallow ramp back to the incoming walk.
* Compare editor and KeelAspect preview, especially the glass floor, clipping through the roof, local lamp brightness and the amount of blue haze indoors. Check the two sightlines in stereo.
