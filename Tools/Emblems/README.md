# The trading marks

Extract the folder and open Index.html. Browse 32 market pitches, view both faces of every sign and jump to the neighbouring counter. The shop directory uses English labels for the viewer. In the world you see only the pictogram and the existing Lettersea syllabary.

The sign names are short shop marks. Some name an object or material associated with the business. The word under Waxed Thread means “spindle”, and the one under Sail Patches means “sail”. The sign at Last Tea adds the finality marker po before biyo. The two faces read in the same order.

The canopy stalls use the original awning posts. Seven pitches under radial umbrellas have separate timber supports with a bolted foot. The lowest point of the hanging enamel is 2.39 metres above the decking. The nearest new post centre is 2.20 metres from a recorded route centreline. The posts have solid colliders. The brackets and signs above head height are visual detail. The market uses one existing material and no additional texture. Sixteen new meshes contain 31,644 triangles in total across both levels of detail. Each of the eight groups keeps a solid silhouette down to zero screen height.

## Source and checks

The original pitch positions and canopy dimensions come from LaceMarket.cs. Run model.py with Python 3.13 to build the local mesh data. The Lettersea.json file contains a snapshot of the glyph strokes needed here. The --lettersea switch refreshes those strokes using the original Concepts/Keelhouse/Lettersea source.

Start at 85059c2a. Insert Trial.cs.txt or Install.cs.txt at the ACTION comment in Signs.cs.txt for Unity editor execution. The trial makes temporary objects and photographs them in the same frame as the original scene. Installation checks nine deck points per new post and overlaps against existing static colliders before writing. Run Check.cs.txt on the saved revision to verify the actual geometry, recapture the viewpoints and make all 64 shop portraits. Run audit.py to compare the complete serialized scene and measure the distance to the previously recorded Lace routes. Run Tools/Shuttle/gallery.py with both local Output directories to assemble the viewer and ZIP.

The distance study in the Court folder was made before the trading signs. Its timing figures only describe that earlier grouping pass. The shop gallery compares the pre-installation scene with the actual saved result. Lighting and water can vary between captures.
