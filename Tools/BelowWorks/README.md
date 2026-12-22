# Eleven wet trades

Install BelowWorks.cs.txt as Assets/Editor/Nightjar/BelowWorks.cs. Call Nightjar.BelowWorks.Apply() in the main scene. Save the scene and assets through the integration pass. Rebuild replaces only Eleven wet trades and its Wash Divers meshes. One mesh, material slot and static mesh collider per site. The geometry uses the existing shader and textures. The integrated scene adds three red_sim points per site through [the light installer](../Visit/DivingLights.cs.txt). ReflectLamps records their local surfaces’ falloff from the nearest real lamp in UV channel 3. Material code 21 uses bronze with reflected light. The source material is the existing Second Wash finish. The yellow and pearl beads use its lamp channel.

Each double-striped submerged float carries a triangular bridle pointing back towards shore. Follow the taut cable and keep a little clear of the bronze work collar. Every ten metres a cuff carries short tallies, with a broad amber band worth five. The pile continues into surveyed silt or shoal. The little open filter tubes above it shelter in its lee. The shore points below are in X,Z. Water is at Y = −0.608. Survey.tsv lists work elevations, ground elevations and suggested clear columns to ascend. Views.tsv holds three eye-level camera setups per dive in GlassDive order.

| Entry or shoreline reference | What the diver can trace |
| --- | --- |
| Lark 293, −3405 | The tow eye, three opened strands and the first weeds on the cut ends |
| Gauge 1165.5, −3683 | A graduated set of pressure bells under the cape gauge |
| Sounding stool west landing 993, −1443 | A gathering rake with shed white branches below the south window |
| Bow 2057.8, −796 | Cropped ribbon weeds under the azure lido |
| First Soil south pontoon edge 700, −605 | Broad sediment traps empty into fired clay jars. The settling slip now connects the water to this edge. See [return tests](../SiltReturn/README.md). |
| South shore 86, −17 | The spiral shell beside the listening pool |
| Spat 71, 677 | Juvenile shell strings separated by age |
| Rain fan 636.5, 1465 | A suspended balance with heavy and porous reef samples |
| Turn 1504, 2886 | The helical walk repeated in the nursery colony |
| Sounding 575, 3278 | A profile cast of the shallow reef above the shoal |
| North fan 530, 3913 | A colony of inverted siphons hanging in the Salt Harp pipe pattern |

From Nightjar run python Tools/BelowWorks/replay.py then python Tools/BelowWorks/check.py with .NET 10 and NumPy. The replay extracts the generator, actual geometry methods and Dive vector doubles. It emitted 47,756 triangles. The second test uses SurfaceReview/Output/current and SoundingLine/Output/Tide.bin. Remove Output/local.npy after replacing those inputs. It confirmed water lookup at both the column and the ascent, bed elevation within 21 mm at the centre, finite vertices inside the work envelope and no unrelated surveyed triangle bounds in each 16 m square below −0.9 m. It excludes mist volumes and water. The later Sounding stool was placed outside the square. These are geometric checks. Verify the material, wash glow and sightlines in the editor, run collider checks in the installed scene, and try the return in client. No guarantee of clearance under the apparatus itself.

