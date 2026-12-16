# Keelhouse asset credits

Materials obtained through the [local asset catalog](http://cc0.cor.home/llms.txt). The creator names and licenses below come from the individual asset and pack records. The catalog mixes licenses, so each new pack needs its own license entry. Only items confirmed in a saved scene count as in use.

## The Strandlines

The surrounding islands reuse Rob Tuytel’s [Concrete Moss](https://polyhaven.com/a/concrete_moss) from Rain Comb and the Salt map from Swifts. Both were already in the project. [Terrain and references](../../Tools/Skerries/README.md) · [Shader](../../Assets/Nightjar/Keelhouse/Landfall/Strandlines.shader)

## Ripple and Skein · Under the streets

Ripple uses desktop Mochie/Water and existing wave maps. The roof cubemap was captured in the Unity editor. Three 64-pixel cubemaps blend its light with the existing sea sky. [Water notes](Ripple/Notes.md)

Skein adds original models and a local shader with RED_SIM Light Volumes. It reuses Rob Tuytel’s [Concrete Moss](https://polyhaven.com/a/concrete_moss) from Rain Comb (CC0 1.0) and Salt from Swifts. No additional catalog downloads. [Existing source records](Rain%20Comb/Rain%20Comb%20sources.json) · [Geometry](Skein/Models.tsv) · [Shader](../../Assets/Nightjar/Keelhouse/Skein/Skein.shader)

## Cantor · Four instruments

Original geometry, a shared shader and a 4096 × 12 RGBA timing texture derived from the Refrain note lists. The models use vertex color and short-range occlusion calculated in Blender. No new catalog assets. [Construction](Cantor/works.py) · [Horn assembly](Cantor/post.py) · [Timing](Cantor/score.py) · [Asset IDs](Cantor/Saved.tsv)

## Refrain · Original music

The theatre's [Tow Song](Lantern/score.py) supplies the melody. All [six new arrangements](Refrain/Programme.tsv) were synthesized for the Keelhouse without external samples or catalog assets. [Compositions](Refrain/songs.py) · [Further arrangements](Refrain/far.py) · [Instruments](Refrain/players.py) · [Listening edition](Refrain/album.py)

## Winnow · Indexed geometry

The [optimized scene](Spatfall/Winnow/README.md) uses 466 local mesh derivatives. The [manifest](Spatfall/Winnow/Manifest.tsv) records the path, original and derived GUIDs and content hashes. Credit the same source assets as Spatfall. No additional catalog files or texture maps were imported.

## Inlay · Lockwater growing rooms

All room fittings and the inlaid floors use newly drawn local geometry, the existing Watch material and the original Lockwater lantern material. The nested grading sieves, weights and balance take their proportions and use from the [Sharjah pearl grading sieves recorded by Museum With No Frontiers](https://sharinghistory.museumwnf.org/database_item.php?id=object%3BAWE%3Bua%3B41%3Ben). No catalog assets or additional texture maps were imported.

## Shuttle · Wetland banks and repeated fittings

The [two distant banks and thirteen material variants](Spatfall/Shuttle/README.md) reuse existing Nightjar geometry and materials. No new maps, models or catalog downloads.

## Cantor · Inner orchard

The [five crane assemblies and twelve deck runs](Spatfall/Cantor/Compare.html) reuse the Watch and Red Fen materials. The main design reference is the supplied growing-bed image from Gemini Batch 1. [Liebherr EC-B crane photographs](https://assets-cdn.liebherr.com/versions/46352830-d62e-47c6-9805-4f47d8b147ee/original/#page=1) informed the machinery decks and cabs. All new geometry was built locally. No additional catalog assets.

## Spatfall · West crossing

The [nursery](Spatfall/README.md) uses the existing timber, linen and metal materials. The basket frames are original meshes inspired by [the Environment Agency’s description of putcher ranks](https://assets.publishing.service.gov.uk/media/5a7c38dc40f0b67d0b11faf7/scho0904bidf-e-e.pdf#page=69). No new catalog assets.

The [flag beds](Spatfall/Marsh.html) use new hand-built geometry with the existing Red Fen material. Design references include [Virginia Cooperative Extension’s floating wetland study](https://www.pubs.ext.vt.edu/content/pubs_ext_vt_edu/en/BSE/BSE-76/BSE-76.html) and [NC State’s northern blue flag](https://plants.ces.ncsu.edu/plants/iris-versicolor/). No external images or new textures were added to the world.

## Night watch · Lockwater

The [walking chart, recording strip, rail diagram, watch log and signs](Watch/Printer.svg) were drawn locally from scene data using [printshop.py](Watch/printshop.py). One 2048 × 2048 texture uses the existing Imprint shader and project surface maps. No additional catalog assets.

## Crown incline · Soundings and Weather

The [Coast Archive study](Soundings/Coast%20archive.png) and [weather kite study](Weather/Kite%20yard.png) were created with the built-in image generator. The [archive prompt](Soundings/Prompt.txt) and [kite prompt](Weather/Prompt.txt) are included. Both districts use original Unity meshes and shaders. Each has a separate projected sun field.

Chart brass and Sun through silk reuse four existing textures from the Copper and antler material. The project paths beneath Assets/Nightjar/Keelhouse are `Voices/Salt oak.jpg`, `Swifts/Bronze.jpg`, `Swifts/Salt.jpg` and `Rain Comb/concrete_moss_diff_2k.jpg`. No additional catalogue downloads were needed.

## The Molt

The [silk beds](Lace/Molt/README.md) use new procedural pen shells, trestles, timber structures, work tools and repeated strands. The Pen Shell shader reuses the growth texture from the existing bank nacre and samples the local sun mask. The awning, workshops, launches and landings reuse existing credited finishes. No new catalog resources. The [design painting](Lace/Molt/The%20Molt.png) was generated with ChatGPT Image and is kept outside the world. The walk compares editor photographs. The reference links in the guide are historical and biological background.

## The Lace

[Lockwater’s north bank](Lace/README.md) uses procedural Unity meshes, the existing Indigo and nacre shaders, a local sun mask and copies of the desktop Mochie materials and maps. It reuses earlier credited surface sets. No new catalog assets. The user supplied the Gemini shell and crane painting from Batch 1, file ending in (1). ChatGPT Image made the [exchange study](Lace/Exchange.png). Both are design references. The atlas photographs come from the working Unity scene.

## Rain stairs and the north salt beds

The [skimmers](Skimmers/Skimmers.blend), woven sieve, baskets, wetland meshes, feed lines, racks, shelters and walks are project models. The [concept](Flow/Rain%20stairs.png) was generated with ChatGPT Image. The beds reuse the credited Rain Comb materials and Runoff audio. The timber uses the existing Indigo finish. The water uses the installed desktop Mochie shader and new local maps. No additional catalog textures or audio were downloaded.

## Six ways ashore

The [volunteer cork](Cork/README.md) is an original Blender model with painted vertex colours, 4,269 triangles and a lighter distant mesh in Unity. The aprons, rails, striped posts and timber supports are project geometry. No new textures or external downloads.

## Back to the boards

The new ramps and marker posts use the existing timber, teal paint and cord finishes through Indigo. No new downloads. The [local swimming code](../../Assets/Nightjar/Keelhouse/Tide/KeelTide.cs) uses the [Campsite swimmer](../../../Campsite/Unity/Assets/Swim/Scripts/SwimPlayer.cs) as a reference for reading head height, surface recovery and movement inputs. No audio, controllers or shader files were imported from Campsite.

## The Last Mat

[Painting](Mat/The%20last%20mat.png) made with ChatGPT Image for this project. [Concept brief](Mat/Concept.txt). Original [loom](Loom/Loom.blend) and [lunch tin](Lunch/Lunch.blend) made in Blender. The shelter, slip, mat fences and blue stitching were modelled for the crossing. No new catalog downloads.

The user supplied the 2048 × 2048 reed screen from Nano Banana, file `Gemini_Generated_Image_cg8bhecg8bhecg8b.jpeg` in [Returns](../../../_incoming/Keelhouse%20surfaces/To%20generate/12%20Reed%20screen/Returns). [Prompt and three references](../../../_incoming/Keelhouse%20surfaces/To%20generate/12%20Reed%20screen.zip). [Unity texture](../../Assets/Nightjar/Keelhouse/Mat/Reed%20screen.jpg) is the original JPEG. Indigo reads its brightness for the woven detail on the curved shelter and reflects alternate lengths so the fibres meet.

The cutters use their short reeds to build permeable fences that catch silt. Inspiration came from [Wetlands International’s work on the coast of Java](https://www.wetlands.org/case-study/building-with-nature-indonesia/). The apprentice, the blue stitch and the workshop are fiction.

## The Egg Sieve

[Painting](LastPond/Egg%20sieve.png) made with ChatGPT Image for this project. [Prompt](LastPond/Egg%20sieve%20prompt.txt). Original Blender geometry for the [plovers](Plover/README.md) and [sieve](Sieve/Sieve.blend). The pond reuses oak, bronze, stone, salt and linen from the Second Wash. No additional downloaded textures.

Volunteers spread oyster shells on former salt flats to help conceal the nests of western snowy plovers. [South Bay Salt Pond Restoration Project](https://www.southbayrestoration.org/event/2025-mud-stomp). The crew at the washing quay, the marked bands and the high salt pan are fictional.

## Spindle · Keelhouse High Water

[File names, SHA-256 hashes, exact mirror links and treatment](High%20Water/Spindle%20sources.json) · [Material bindings](High%20Water/Materials.txt)

| Credit and source | License | Asset and placement | State |
| --- | --- | --- | --- |
| Rob Tuytel · [Poly Haven](https://polyhaven.com/a/blue_metal_plate) | CC0-1.0 | [Blue Metal Plate](http://cc0.cor.home/polyhaven/textures/blue_metal_plate/textures/blue_metal_plate_diff_2k.jpg) · Lung pressure lining, expansion joints and inspection galleries | In scene |
| Rob Tuytel · [Poly Haven](https://polyhaven.com/a/blue_painted_planks) | CC0-1.0 | [Blue Painted Planks](http://cc0.cor.home/polyhaven/textures/blue_painted_planks/textures/blue_painted_planks_diff_2k.jpg) · Painted galleries, stairs and bunk frames | In scene |
| Rob Tuytel · [Poly Haven](https://polyhaven.com/a/roof_slates_02) | CC0-1.0 | [Roof Slates 02](http://cc0.cor.home/polyhaven/textures/roof_slates_02/textures/roof_slates_02_diff_2k.jpg) · Roof pitches over the workshops and houses | In scene |
| Rico Cilliers, colormass · [Poly Haven](https://polyhaven.com/a/rough_linen) | CC0-1.0 | [Rough Linen](http://cc0.cor.home/polyhaven/textures/rough_linen/textures/rough_linen_diff_2k.jpg) · Sailcloth, rugs and market shades | In scene |
| Dimitrios Savva · [Poly Haven](https://polyhaven.com/a/seaworn_sandstone_brick) | CC0-1.0 | [Seaworn Sandstone Brick](http://cc0.cor.home/polyhaven/textures/seaworn_sandstone_brick/textures/seaworn_sandstone_brick_diff_2k.jpg) · Ropewalk arch, bread ovens and nesting flasks | In scene |
| Dimitrios Savva · [Poly Haven](https://polyhaven.com/a/terracotta_floor_tiles) | CC0-1.0 | [Terracotta Floor Tiles](http://cc0.cor.home/polyhaven/textures/terracotta_floor_tiles/textures/terracotta_floor_tiles_diff_2k.jpg) · Kitchen and courtyard pavers | In scene |
| Rob Tuytel · [Poly Haven](https://polyhaven.com/a/white_plaster_02) | CC0-1.0 | [White Plaster 02](http://cc0.cor.home/polyhaven/textures/white_plaster_02/textures/white_plaster_02_diff_2k.jpg) · Limewash on homes and the kitchen | In scene |

Original 2K diffuse maps remain intact. World materials apply tint, scale, mipmaps and Unity compression.

## Moth House · Keelhouse Moth House

The [renderer report](Moth%20House/Materials.txt) confirms three reused CC0 sources. The full creator records, original URLs and hashes remain under [Spindle](High%20Water/Spindle%20sources.json) and [Rain Comb](Rain%20Comb/Rain%20Comb%20sources.json).

| Existing catalog entry | Placement in the mill |
| --- | --- |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | Moving bast paper, test shades, roof, drying boards and dyed cloth |
| [Terracotta Floor Tiles](https://polyhaven.com/a/terracotta_floor_tiles) · Dimitrios Savva | Cantilever landing |
| [Leafy Grass](https://polyhaven.com/a/leafy_grass) · Charlotte Baglioni | Mulberry plots |

## Witness Yard · Keelhouse Witness Yard

Two Poly Haven maps from the Spindle collection return in [the yard](Witness%20Yard/Materials.txt). The originals and their checksums remain in the [source list](High%20Water/Spindle%20sources.json). No additional CC0 files were downloaded.

| Credit and source | License | Placement |
| --- | --- | --- |
| [Terracotta Floor Tiles](https://polyhaven.com/a/terracotta_floor_tiles) · Dimitrios Savva | CC0-1.0 | Paved court and threshold |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | CC0-1.0 | Indigo curtains, counter cloth and drying sails |


## The Second Wash · East Lock

[Concept painting](Wash/Second%20wash.png) and [prompt](Wash/Concept%20prompt.txt) made with ChatGPT Image. The rail stop and its custom of paying rent in strips of cloth are from [DRAFT](Draft/README.md). The new work of collecting shells on those strips is fiction. The timber rafts, lines, baskets, awnings, test strings and sorting table were modelled in the project. The references are [Galicia’s growers on suspended ropes and raft construction](https://mexillondegalicia.org/en/about-galicia-mussel/), [Vigo’s bateas](https://turismo.vigo.org/en/mussel-farms) and [Hiroshima Prefecture’s description of shell collectors](https://www.pref.hiroshima.lg.jp/uploaded/attachment/236181.pdf#page=42). No images were imported from those sites.

The Second Wash shader is adapted from First Soil. It reuses the Salt oak boards, Swifts Bronze and Salt, [Rough Linen](https://polyhaven.com/a/rough_linen) by Rico Cilliers and colormass from Spindle, and Concrete Moss by Rob Tuytel from Rain Comb. Both Poly Haven sources are CC0 1.0 and were already in the project. The four older trees use the local White Forest shader and growth relief.

## White Forest · Keelhouse Littoral

[Shore survey](Littoral/Shore.html) and [Unity comparison](Littoral/Compare.html). New shell meshes, test strings and layered shell samples were made locally. The original arcade, collecting lips, arches and western trees are derived from the saved Soil scene. The forest shader adapts the existing Bank nacre shader and uses its growth relief with RED_SIM light volumes. The rack reuses the existing Bloom Polished steps material. No additional CC0 downloads or generated images.

## First Soil · Walking Wood survey

The [Soil scene](Soil/README.md) uses original bank, brushwood, crab, skiff and shed meshes, a local adaptation of the Dew shader, the existing White Egret model, Salt oak from Voices and Bronze and Salt from Swifts. The ground reuses Rob Tuytel’s Concrete Moss and Charlotte Baglioni’s Leafy Grass from Poly Haven, both CC0 1.0. [Source records](Rain%20Comb/Rain%20Comb%20sources.json). The new sun map was generated locally.

[ChatGPT Image study](Dew/First%20soil.png) and [prompt](Dew/First%20soil%20prompt.txt). The [site diagram](Dew/First%20soil.html) uses existing Unity geometry and a proposed walking loop. No new map assets in the Dew export. References for the proposed banks and burrows come from [Wetlands International’s report on permeable structures in Demak](https://www.wetlands.org/wp-content/uploads/2021/07/Ecological-mangrove-restoration-by-use-of-permeable-structures.pdf#page=5) and the [University of the West Indies guide to the mudflat fiddler crab](https://sta.uwi.edu/fst/lifesciences/sites/default/files/lifesciences/documents/ogatt/Uca_rapax%20-%20Mudflat%20Fiddler%20Crab.pdf#page=2). The families collecting soil for travelling groves are fictional.

## The dew line · Keelhouse Dew

[ChatGPT Image study](Dew/Dew%20line.png) and [prompt](Dew/Concept%20prompt.txt) for design. Original [geometry](Dew/Inventory.txt), [planting](Dew/Planting.txt) and [shader](../../Assets/Nightjar/Dew.shader). The painting stays in the Fieldbook. The material uses the existing Salt oak from Voices, Bronze and Salt from Swifts and two Poly Haven CC0-1.0 maps from the [Rain Comb catalog](Rain%20Comb/Rain%20Comb%20sources.json). [Leafy Grass](https://polyhaven.com/a/leafy_grass) by Charlotte Baglioni breaks up the fronds and [Concrete Moss](https://polyhaven.com/a/concrete_moss) by Rob Tuytel supplies surface variation. No new external texture downloads.

Design references only · [MIT News on recovering mist](https://news.mit.edu/2018/new-system-recovers-fresh-water-power-plants-0608), [UF/IFAS on the shield frond](https://gardeningsolutions.ifas.ufl.edu/plants/ornamentals/staghorn-fern/) and [NC State on staghorn ferns](https://plants.ces.ncsu.edu/plants/platycerium-bifurcatum/). The exhaust gardens, print loft and work routines are fictional.

## The reed cutters · Keelhouse Fen

| Credit and source | Use | State |
|---|---|---|
| Nightjar original geometry, shaders and [sound synthesis](Fen/sound.py) | [Intertidal shelf, reeds, thatch, nests, wren, workbenches, arch drains and rain cups](Fen/Inventory.txt). [Four mono loops](Fen/Audio.txt). | In scene |
| Rico Cilliers and colormass · [Poly Haven Rough Linen](https://polyhaven.com/a/rough_linen) | Reused the Spindle copy for reed fibre and soil breakup. | CC0-1.0, in scene |
| Earlier Voices and Swifts entries | Salt oak, bronze and salt layers from this project. RED_SIM volume sampling and full desktop Mochie water retained. | In scene |
| [Broads Authority](https://www.broads-authority.gov.uk/__data/assets/pdf_file/0015/136302/Large-print-Broadcaster-2024.pdf#page=68), [Cornell Lab](https://www.allaboutbirds.org/guide/Marsh_Wren/lifehistory) and [Norfolk Wildlife Trust](https://www.norfolkwildlifetrust.org.uk/habitats/wetlands/reedbed) | Tapping board, woven dome anchored to stems and patches of reeds at different ages. | References only |

## The cloth district · Keelhouse Hearth

| Credit and source | Use | State |
|---|---|---|
| Nightjar original models and shader | Ten houses, eight stalls, work tools, operator’s gallery and local daylight field. [Scene inventory](Hearth/Inventory.txt) | In scene |
| Rico Cilliers, colormass and Rob Tuytel, Poly Haven | Reuse of [Rough Linen](https://polyhaven.com/a/rough_linen) and [White Plaster](https://polyhaven.com/a/white_plaster_02) from the Spindle entry. | CC0, in scene |
| Existing Voices and Swifts resources | Salt oak, bronze and salt layers. RED_SIM volume sampling on older quay structures and new work. [Rebound pieces](Hearth/South%20materials.txt) | Reused |
| Original trade marks and ledger guides | [House marks](Hearth/House%20marks.svg) and [delivery slip](Hearth/Tally.svg) | Texture request only |

No new catalog files. [Workshop references and credits](Hearth/README.md)

## Living banks · Keelhouse Bloom

| Credit and source | Use | State |
|---|---|---|
| Original Nightjar geometry and shaders | Nursery shells, forest, rushes, tuning cranes, quay, pool, suspended drying shells and condensation. [Scene inventory](Bloom/Inventory.txt) | In scene |
| Existing Slings growth texture and Low Road timber material | Bank nacre, stone, walkways and landings. Earlier source entries still apply. | Reused |
| Mochie desktop Water and RED_SIM Light Volumes | New sheltered pool material shares the tidal datum map. | Reused |
| User-supplied Gemini studies of the [beds](Bloom/Beds.jpeg) and [pool](Bloom/Pool.jpeg) | Form, spacing, light and staging. | Reference gallery only |

No additional catalog downloads for this pass. [Field notes and natural references](Bloom/README.md)

## The low road · Keelhouse Low Road

The [walk at Reef](Low%20Road/Walk.md) reuses the timber in SurfaceMap(0) with five existing Swifts textures (Salt, Bronze, Enamel, Indigo and Coral). Geometry, board UVs, net weave, tide shading and the local sun map were built for this walk. No additional CC0 downloads. [Mesh inventory](Low%20Road/Materials.txt)

[Three rings](Low%20Road/Three%20rings.png) was painted with ChatGPT Image from [a Unity capture at Reef](Reef/23%20Return.jpg) and [the water-level prompt](Low%20Road/Three%20rings%20prompt.txt). This painting is for the fieldbook only.

## First light · Keelhouse Tow

The [gate study](Tow/First%20light.png) uses ChatGPT Image and [this prompt](Tow/Tow%20prompt.txt) with [a local Unity view](Swifts/Vault/After/03%20Gate.jpg). The gate geometry and shader are original. The bronze, lime, enamel and salt textures are reused from Swifts. No additional CC0 downloads.

## The vault and the Swifts · Keelhouse Swifts

The user supplied eight Gemini materials for [the structure](Swifts/Structure.tsv) and [the sleeping house](Swifts/Materials.txt). The vault, painted metal, bronze, salt mask, clay, copper, indigo and quilt are stored under [Swifts](../../Assets/Nightjar/Keelhouse/Swifts). [Reference sheet and generation briefs](Swifts/request.py) use local Unity views and the [original ChatGPT Image painting](Swifts/Swifts.png). The trusses, collars, mineral growth, inn and fixtures are original geometry. [Source files and SHA-256 checksums](Swifts/Returns.tsv) also cover the two Walking Wood textures. No new catalog downloads.

## The Walking Wood · Keelhouse Wood

ChatGPT Image supplied the [painting](Wood/The%20Walking%20Wood.png). The [carrier](Wood/Cradle.html), slings, trees, wildlife, buildings, equipment and canopy shadow map are original project assets. [Material assignments](Wood/Materials.txt) reuse the existing Salt oak, white plaster, rough linen, blue metal and seaworn sandstone. The user supplied the two Gemini images [Red mangrove](../../Assets/Nightjar/Keelhouse/Wood/Red%20mangrove.jpg) and [Orange sling](../../Assets/Nightjar/Keelhouse/Wood/Orange%20sling.jpg). These replace the trial bark and strap surfaces. No new catalog downloads.

## The Button House · Keelhouse Buttons

The [workshop inventory](Buttons/Materials.txt) records the existing Salt oak and Spindle surfaces `white_plaster_02`, `blue_metal_plate` and `rough_linen`. The offcut meshes, press, furniture, clothing, hardware, projected sunlight and contact maps were made in the project. The [design painting](Buttons/Button%20house.png) came from ChatGPT Image. The [Iowa Button Industry Collection](https://sirismm.si.edu/EADpdfs/NMAH.AC.0504.pdf#page=4) informed the craft. No new catalogue assets.

## Bridge timber · Keelhouse Reach

The bridges reuse the existing wood textures, including Salt oak. The [mesh inventory](Reach/Bridges/Decks.tsv) lists the original meshes and their new deck coordinates. The distant geometry, [button shell models](Buttons/Study.html) and viewer were built in the project. ChatGPT Image supplied the [West Lock concept](Buttons/Button%20house.png). The button house is a study outside the scene. No new catalog downloads.

## The Borrowed Sun · Keelhouse Sun

The lemon terraces, kitchen, inspection walk and mirror reuse Salt oak, Shell lime, Foundry bronze and five Spindle textures, `seaworn_sandstone_brick`, `blue_metal_plate`, `blue_painted_planks`, `terracotta_floor_tiles` and `white_plaster_02`. See [mesh and texture bindings](Sun/Materials.txt) and the original credits above. The trees, leaf shading, sliced fruit, tile pattern, nacre mosaic and canopy shadow map were generated in the project. ChatGPT Image supplied the [design study](Sun/Borrowed%20Sun.png) for the fieldbook. No new catalog assets.

## The Undermarket · Keelhouse Market

The folding kitchen, press, growing fans and port walks use the existing Salt oak, Shell lime and Foundry bronze surfaces, plus the Spindle collection’s `blue_metal_plate`, `white_plaster_02` and `rough_linen`. The gill colours, shell prints and deck contact map are generated in the project. See the [material inventory](Market/Materials.txt) for mesh bindings. The [concept painting](Market/Undermarket.png) was made with ChatGPT Image for the fieldbook. No new catalog downloads or additional stock licenses in this pass.

## Crown · The Chart Table

[Mesh and material report](Crown/Materials.txt) · [Station sheet](Crown/Press.svg) · [Sources and verification](Crown/README.md)

- The platform diagram, twenty pictograms, notices, miniature, porch, lamps, benches and brass arrows are original to the project. The [print program](Crown/printworks.py) uses locally installed Georgia and Arial to rasterize the text. The client gets one 2048 × 2048 BC7 texture. No fonts are bundled.
- The framing and miniature reuse Foundry bronze and Shell lime from Outer Works. This pass adds no downloads from the asset mirror. Its Unity scene keeps separate full Mochie water materials and baked maps.

## Splice · The Long Splice

[Mesh and material report](Splice/Materials.txt) · [Guide and design sources](Splice/README.md)

- The upper gallery uses the existing Salt oak, Blue Metal Plate and Rough Linen maps. The decks, two projected sun maps, line twist shader, winding bench, grille, rigging, knots and new crane details were made in this project. No new downloads from the mirror.
- The four cars share the existing Tern and Oyster meshes, enamel, motors and bells. The winding wheel reuses the Passage cable and Lantern catch recordings. Full Mochie water uses its own set of map bindings in this scene.
- [Ropewalk](Splice/Ropewalk.png) is an original ChatGPT Image concept. [Canvas layout](Splice/Canvas.png) is an overhead projection of four mesh bays. The handoff sheet and painting stay outside the runtime scene.

## Dial · The Tide Office

[Material bindings](Dial/Materials.txt) · [Concept and references](Dial/README.md)

- Reused the Spindle copies of Blue Metal Plate, White Plaster 02, Terracotta Floor Tiles, Rough Linen and Seaworn Sandstone Brick credited below and the existing Salt oak map. No new mirror downloads.
- Reused the Passage cable and Lantern hide recordings for the winding mechanism and catch. The office, pressings, drive, diagrams, dial and two shadow maps were made in this project.
- Water uses the same full Mochie shader and normals as Waters, with separate local copies of its materials and water maps. The art reference is a ChatGPT Image study using the earlier Unity view. No museum artwork or scan is bundled.

## Waters · Desktop water

[Mochie’s Unity Shaders](https://github.com/MochiesCode/Mochies-Unity-Shaders/tree/master/Mochie) · [Installed package 2.0.2](../../Packages/com.mochie.shaders/package.json) · MIT. Full [Water shader](../../Packages/com.mochie.shaders/Water%20Shader/Water.shader) and supplied [Normal 2](../../Packages/com.mochie.shaders/Unity/Textures/Normal%202.png), [Normal 3](../../Packages/com.mochie.shaders/Unity/Textures/Normal%203.png) and [Foam 4](../../Packages/com.mochie.shaders/Unity/Textures/Foam%204.png). The [water build](../../Assets/Editor/Nightjar/WatersBuild.cs) captures reflection maps in Unity and carries over two existing indoor reflections. The package bakes depth and lighting maps for the [installed surfaces](Waters/Materials.txt). No additional catalog downloads.

## Shore · The Visitors’ Book

The [material list](Shore/Materials.txt) reuses three CC0-1.0 maps from cc0.cor.home. Their paths and hashes are in the [Spindle manifest](High%20Water/Spindle%20sources.json).

| Poly Haven map | Credit | Placement |
| --- | --- | --- |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) | Rob Tuytel | Ramp rails, fittings, window structure, lanterns |
| [Seaworn Sandstone Brick](https://polyhaven.com/a/seaworn_sandstone_brick) | Dimitrios Savva | Descent supports and the top of the wave barrier |
| [White Plaster 02](https://polyhaven.com/a/white_plaster_02) | Rob Tuytel | Lime, fine surface grain on the marine life and glass wear |

The benches and writing stand reuse Salt Oak from Voices. Lower air and Runoff come from the existing sound collection. The [ray and fish](../../Assets/Editor/Nightjar/ShoreManta.cs), [stone and coral](../../Assets/Editor/Nightjar/ShoreGarden.cs), [desk](../../Assets/Editor/Nightjar/ShoreBook.cs) and water effects are generated locally. [The painting](Shore/Visitors.png) was made with ChatGPT Image for design reference. No additional CC0 downloads.

## Ridge · The Return Post

[Ridge materials](Ridge/Materials.txt) reuse four CC0-1.0 diffuse maps from the local Poly Haven mirror at cc0.cor.home. See the [Spindle source manifest](High%20Water/Spindle%20sources.json) for paths and checksums. No new catalog downloads.

| Map and author | Use |
| --- | --- |
| [Terracotta Floor Tiles](https://polyhaven.com/a/terracotta_floor_tiles) · Dimitrios Savva | Curved tower wall, nest interiors and gallery paving |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | Ladder bearing, brake, gear teeth and roof supports |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | Letters, ledger and feather grain |
| [White Plaster 02](https://polyhaven.com/a/white_plaster_02) · Rob Tuytel | Pebbles and drawer inserts |

## Returned paint and generated surfaces

The following two images came from the user's Nano Banana sessions. They are tracked separately from the CC0 mirror. Both originals are kept under `_incoming/Keelhouse surfaces/To generate`. Hashes are SHA-256 of the original JPEGs.

| Package | Unity asset | Placement | SHA-256 |
| --- | --- | --- | --- |
| 05 Witness Yard · Kiln brick.jpg | [Kiln brick](../../Assets/Nightjar/Keelhouse/Witness%20Yard/Kiln%20brick.jpg) | [Two bottle kilns](Ridge/Clay/Import.txt), radial courses | `D05A3FB9CF0D7E79564AA57DF26C66F69348DE619D2BADD9475B5B28016B1B61` |
| 06 Ridge pigeon · Pigeon paint.jpg | [Return paint](../../Assets/Nightjar/Keelhouse/Ridge/Return%20paint.jpg) | [All perched pigeons](Ridge/Clay/Flock.txt), four views projected onto the clay mesh | `FF4245EC92C3DA3147C24D3D4B3256E059A54EC7D7AACCF3C644A098D8C19E5F` |

[RidgeNacre.cs](../../Assets/Editor/Nightjar/RidgeNacre.cs) generates the shared [growth data](Ridge/Nacre/Surface.txt) locally. The two slopes, height and crystal variation share one 1024² linear BC7 texture. [Shellworks](../../Assets/Nightjar/Keelhouse/Slings/Slings.shader) adds the angle-dependent colour. Desk, archive, drafting floor and nursery each have separate contact maps generated from scene geometry.

## Slings · The Menders’ Loft and the nursery

[Slings materials](Slings/Materials.txt) reuse three Poly Haven diffuse maps from cc0.cor.home under CC0-1.0. The [Spindle source manifest](High%20Water/Spindle%20sources.json) records mirror paths and hashes. The nacre bands and colour shift are generated in the shader. No additional catalog files downloaded.

| Map and author | Use |
| --- | --- |
| [White Plaster 02](https://polyhaven.com/a/white_plaster_02) · Rob Tuytel | Grain on both shell surfaces and chalk marks |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | Suspension hardware, darning pins, pulley rims and nursery frame |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | Braids, cords, teaching sample, seedlings and orchard foliage |

## Lantern · The Long Fish

[Theatre materials](Lantern/Materials.txt) use the same three CC0-1.0 Poly Haven maps listed in the [Spindle source manifest](High%20Water/Spindle%20sources.json). The manifest includes the local mirror paths and original file hashes. No new catalog downloads.

| Map and author | Use |
| --- | --- |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | Kite cloth, cotton cushions, hanging kites and shadow grain |
| [Terracotta Floor Tiles](https://polyhaven.com/a/terracotta_floor_tiles) · Dimitrios Savva | Curved seating and glazed ceramics |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | Railway brackets, theatre lamp and pierced metal puppets |

The existing Salt Oak map from Voices is used on the walks, bows, worktables and drum. [Tow song and Hide](Lantern/score.py) are original synthesized recordings. High wind and Lower air are reused from the passage. The [theatre notes](Lantern/README.md) include the performance and weather references.

## Pans · The Spare Room

[Workshop materials](Pans/Materials.txt) reuse three CC0-1.0 textures cached from the local Poly Haven mirror. The [Spindle manifest](High%20Water/Spindle%20sources.json) records their original links and SHA-256 hashes. No additional downloads.

| Map and author | Use |
| --- | --- |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | Sluice, piers, tank glaze and lifting gear |
| [White Plaster 02](https://polyhaven.com/a/white_plaster_02) · Rob Tuytel | Salt crust and terrace beds. The brine material shares the binding and generates its surface ripples in the shader. |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | Mist sails, cane weave, lines, apron and bedding |

The frame and boards use the existing Salt Oak map. The hoist uses Cable strain. The air and drain reuse High wind, Lower air and Runoff. [Immersion](Pans/immersion.py) synthesizes the two-second splash locally. The [workshop notes](Pans/README.md) credit the architectural and artistic references.

## Horizon · Keelhouse Horizon

Both [road materials](Horizon/Paving.txt) use Rob Tuytel’s Poly Haven CC0-1.0 [Concrete Moss](https://polyhaven.com/a/concrete_moss) from [Rain Comb](Rain%20Comb/Rain%20Comb%20sources.json) for the pavement and [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) from [Spindle](High%20Water/Spindle%20sources.json) for cast joints and surface wear. The projection reuses the yard’s local height map. [Distant models](Horizon/Distance.tsv) inherit all material bindings from their near versions. No new catalog files were imported.

## Reef · Keelhouse Reef

The Last Fire uses five CC0-1.0 Poly Haven diffuse maps from [Spindle’s catalog records](High%20Water/Spindle%20sources.json). See the [mesh bindings](Reef/Materials.txt), [material builder](../../Assets/Editor/Nightjar/ReefLight.cs) and [shell shader](../../Assets/Nightjar/Keelhouse/Reef/Reef.shader). No new downloads.

| Existing catalog credit | Placement |
| --- | --- |
| Dimitrios Savva · Seaworn Sandstone Brick | Perforated reef and grow stones |
| Dimitrios Savva · Terracotta Floor Tiles | Mineral staining on the limestone, sampled through the secondary texture slot |
| Rob Tuytel · White Plaster 02 | Rebuilt ballast frames |
| Rob Tuytel · Blue Metal Plate | Tow bands, cast kettle, hearth, lifting gear and mussel fringe |
| Rico Cilliers, colormass · Rough Linen | Diving hoods, ropes and small gear |

The raft also reuses the project’s Voices materials. The [coal sounds](Reef/coals.py) were synthesized locally.

## North · Keelhouse North

[Material assignments](North/Materials.txt) reuse the [original mirror files and SHA-256 hashes](High%20Water/Spindle%20sources.json). The shed, drive and spray also reuse the existing Salt Oak and Foundry Bronze maps from Voices. The water surface, caustics, kelp and glass shapes are procedural. Sound comes from the existing Runoff, Cable strain and Lower air clips.

| Credit and source | License | Placement |
| --- | --- | --- |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | CC0-1.0 | Screen, return flume, supporting ironwork and drive |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | CC0-1.0 | Drying lines, wicker, thatch and blade grain |
| [Seaworn Sandstone Brick](https://polyhaven.com/a/seaworn_sandstone_brick) · Dimitrios Savva | CC0-1.0 | Sloping walk, dry floor and reef apron |

## Bell · Keelhouse Bell

[Material assignments](Bell/Materials.txt) reuse the [original source files and checksums](High%20Water/Spindle%20sources.json). Oak and bronze return from Voices. A [local synthesis script](Bell/tones.py) generates all eight bell notes. No recorded samples were sourced.

| Credit and source | License | Placement |
| --- | --- | --- |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | CC0-1.0 | Headstocks, posts, bronze weathering and drive |
| [Terracotta Floor Tiles](https://polyhaven.com/a/terracotta_floor_tiles) · Dimitrios Savva | CC0-1.0 | Furnace and moulding floor |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | CC0-1.0 | Listening cloth and hammer wraps |
| [White Plaster 02](https://polyhaven.com/a/white_plaster_02) · Rob Tuytel | CC0-1.0 | Listening room shell |
| [Seaworn Sandstone Brick](https://polyhaven.com/a/seaworn_sandstone_brick) · Dimitrios Savva | CC0-1.0 | Split moulds |

## Cape · Keelhouse Cape

[Material assignments](Cape/Materials.txt) reuse three CC0 maps with the [original mirror links and checksums](High%20Water/Spindle%20sources.json). The pitch pine and gunmetal finishes also use the existing oak and bronze maps from Voices.

| Credit and source | License | Placement |
| --- | --- | --- |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | CC0-1.0 | Slipway rails, overhead girder and hoist frame |
| [Seaworn Sandstone Brick](https://polyhaven.com/a/seaworn_sandstone_brick) · Dimitrios Savva | CC0-1.0 | Winch deck and its legs |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | CC0-1.0 | Quilt covers, yellow coat and signal floats |

## Draft · Keelhouse Draft

The [renderer list](Draft/Materials.txt) uses three existing Poly Haven maps. See [the Spindle source list](High%20Water/Spindle%20sources.json) for original mirror paths and checksums. No new CC0 downloads. The bronze and oak maps also return from Voices. [High wind](Draft/harp.py) is an original sound generated for the wind harp.

| Credit and source | License | Placement |
| --- | --- | --- |
| [Blue Metal Plate](https://polyhaven.com/a/blue_metal_plate) · Rob Tuytel | CC0-1.0 | Cowl sheets and throat lining |
| [Seaworn Sandstone Brick](https://polyhaven.com/a/seaworn_sandstone_brick) · Dimitrios Savva | CC0-1.0 | Drive platform and supports |
| [Rough Linen](https://polyhaven.com/a/rough_linen) · Rico Cilliers, colormass | CC0-1.0 | Wind streamers and the keeper's fabric rolls |

## Rain Comb · Keelhouse Rain Comb

[File names, SHA-256 hashes, exact mirror links and treatment](Rain%20Comb/Rain%20Comb%20sources.json) · [Material bindings](Rain%20Comb/Materials.txt)

| Credit and source | License | Asset and placement | State |
| --- | --- | --- | --- |
| Rob Tuytel · [Poly Haven](https://polyhaven.com/a/concrete_moss) | CC0-1.0 | [Concrete Moss](http://cc0.cor.home/polyhaven/textures/concrete_moss/textures/concrete_moss_diff_2k.jpg) · Keeper cistern, washhouse and spillways | In scene |
| Charlotte Baglioni · [Poly Haven](https://polyhaven.com/a/leafy_grass) | CC0-1.0 | [Leafy Grass](http://cc0.cor.home/polyhaven/textures/leafy_grass/textures/leafy_grass_diff_2k.jpg) · Wet meadow shelves and banks | In scene |
| Rob Tuytel · [Poly Haven](https://polyhaven.com/a/mossy_rock) | CC0-1.0 | [Mossy Rock](http://cc0.cor.home/polyhaven/textures/mossy_rock/textures/mossy_rock_diff_2k.jpg) · Stream ledges, boulders and stepped banks | In scene |
| Dario Barresi, Rico Cilliers · [Poly Haven](https://polyhaven.com/a/rock_face_03) | CC0-1.0 | [Rock Face 03](http://cc0.cor.home/polyhaven/textures/rock_face_03/textures/rock_face_03_diff_2k.jpg) · Exposed retaining rock, cleft walls and the fractured shelves in the Listening Pool | In scene |
| Amal Kumar · [Poly Haven](https://polyhaven.com/a/rocky_trail) | CC0-1.0 | [Rocky Trail](http://cc0.cor.home/polyhaven/textures/rocky_trail/textures/rocky_trail_diff_2k.jpg) · Walkable gravel paths along the sluice | In scene |

Original 2K diffuse maps remain intact. World materials apply tint, scale, mipmaps and Unity compression.
