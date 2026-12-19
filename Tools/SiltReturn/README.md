# South settling slip

A continuous, collidable return to First Soil, paired with a 42.7 mm bronze nosing at the upper end of the Sounding stool shore ramp. The two parts use the existing wash finish and leave the tide index, water planes and swim behaviour intact.

From Silt mouths ascend clear of the traps at X 710, Z −623.7. Swim west to X 700 and then north towards the small amber beads. The flared foot starts 2.49 m below datum at Z −616.4. The boards lighten from dark wet timber to honey as they rise into air. Three lit lenses face three samples from the settling trays. Four posts continue through the planting bed into the buoyancy tanks. The low bridge clears the brush fence and comes ashore between the piles at X 701.644, Y 0.620, Z −594.340 on Home past the roots. The steepest longitudinal grade is about 31.1%. Follow the boardwalk left to Crab or right to the quay spur.

## Installation

Execute Install.cs.txt as a standalone editor block on the open main scene. It uses Silt.bin and Lip.bin, replaces its own generated meshes and leaves saving to the integration pass. Run Check.cs.txt after installation for physics rays and body capsules against the scene. It requires Output/Feet.tsv and writes Output/Contacts.tsv. Views.tsv is in GlassDive order.

## Offline evidence

From Nightjar with NumPy, run survey.py, build.py, check.py, joints.py in this folder in order. They use SurfaceReview/Output/current, WaterStair/Output, SoundingLine/Output/Tide.bin and BelowWorks/Output from its .NET replay. Refresh Output/local.npy after updating the survey. The two binaries carry positions, vertex colours, wash material tags, triangle indices and a count separating contact geometry from raised decorative detail.

* Stations.tsv gives station index, Z, X, Y and half width. The 6,232 triangles of the new slip include a 3,852 triangle bearing mesh. The caisson plate adds two triangles. The old angled beam ended in a downward bevel just before its flat dock. The plate bridges the bevel between the original vertices.
* Joins.tsv gives the support count and greatest height change in mm at 1 mm intervals along each of 19 lanes per seam. All 4,446 samples had footing. The largest step at the settling slip was below 0.001 mm and the one at the old dock measured 12 mm at its deck strip. At all four pile centres the new post extends to Y −2.49 through the pontoon top at −1.437.
* Routes.tsv gives dive index, return name and successive X,Z swim points. Checks.tsv gives index, dive, return name, floor samples, missed samples, peak deviation in metres from the ramp chord, and unrelated approach candidates. The offline test used the surveyed return faces, the source assets for missing entries and Wash Caisson, and this pair of new parts. Three lanes, centre and ±48 cm, yielded 10,320 supported samples across eleven returns. The largest 49.7 mm deviation is a difference from the reference slope, not a step measurement.
* On the approaches the test checks water lookup about every 24 cm. It screens old scene triangle bounds across a 64 cm wide lane from Y −1.67 to +0.43 up to the final transition onto each ramp. It excludes water and mist surfaces. The new dives and two return areas are included. No unrelated approach candidates remained. This screen cannot reproduce character controller or headset movement and does not include every change since SurfaceReview. Use the editor contact check and try swimming in both directions in client.
