# High watch

Run `python Tools/UpperVisit/make.py` with NumPy from Nightjar, then run UpperVisit.cs.txt once against a clean, saved Keelhouse scene. The script checks for existing meshes, installs The high watch and marks the scene dirty. It leaves saving to the caller. Upper.bin stores only generated geometry. Sites.tsv lists one proposed view per treatment in world metres, approximate eye to target at 60–70° vertical. Aim before relying on a view for a comparison.

The 45 non-colliding, shadowless renderers share the existing Hardware material. They add 27,508 triangles before distance culling. The Python export checks finite nondegenerate triangles, duplicate triangles at equal vertex positions, 16-bit limits and unique site names. It does not check intersection with the scene, reachability, visible detail, controller travel, partial coplanar surfaces or timing. Verify those in Unity. The new apparatus is static. Pairs on both Fleece walks carry the same tally and different water levels. Four colours recur at Rain Comb, First Soil, the post and the theatre.

| Anchors inspected in Assets/Editor/Nightjar | Extent and deliberate omissions |
| --- | --- |
| RainComb, RainGreen, RainHouse, RainBuild | Cage, elbow, tank, bywash, mess, mending and four individual foot chests. Existing catwalk and laundry left open. |
| SoilWalk, SoilStation, WoodSite | Five landings including both counters and skiff ties. Farm planting, fauna and tide animation retained. |
| BloomForest, BloomRoads | Seven named White Forest landings only. The auxiliary structures and underwater vault are separate. |
| RidgeRoof, RidgeWays, RidgeRecords | Five roof perches, two waiting benches, seven registries. No eighth bank across the stair opening. Keep the moving ladder, brake, nests and bird travel clear. |
| PansItems, PansWays, PansFoundation, EggDeck, EggImport | Keeper, bin, drying rack, feed and drain, both ends of the sieve. No changes to chair, crank or borrowed sieve mesh. |
| FleeceSurvey, FleeceBuild | Cistern, nursery, seven overhead joints and fourteen paired rain glasses. No changes to canvas geometry or stock animation. |
| LanternWings, LanternSeats, LanternSurvey, SwiftTea, SwiftQuay | Four cup ledges, paired tile steps, west table and tea service. Eastern table in another pass. Stations, nests and motion left clear. |
| DialCabin, DialGear, DialMaterials | Two desks, two waiting seats. Leave drive, calendar and scale visible. |
| Saved Last sounding.asset and Tools/Visit/Output/all.tsv | Reels at opposite rail uprights. Original source mesh and collider untouched. |

This is a site ledger for this pass. It does not certify every surface or every habitation in the world. No external assets added.

Run `python Tools/UpperVisit/check.py` after both make scripts. It independently reads each binary, checks stream structure and triangle areas, and screens same-facing triangles within a renderer by normal rounded to three decimals, maximum tested plane separation 0.5 mm and projected overlap deeper than 1 mm along all six edge normals. The first trial reported 546 and 254 candidates. Replaced segmented cylinders around arcs with continuous sweeps and adjusted reed ends, test spokes, fork trim and fold widths. Final result was zero candidates in either generated stream. This screening can miss differently quantized normals and smaller overlaps. No existing world triangles are included in this test. The two scripts share watch.py. Regenerate both bundles if editing it.
