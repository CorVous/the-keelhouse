# Across · Long crossings

Extract Across.zip and open Index.html. Start with the shell beds, the White Forest bend and the slings. Use Before and After, or drag across the view. The large numbers under the pictures describe how many triangles Unity selected in the original scene and the saved scene. Counts.tsv contains the measurements and Views.tsv lists camera coordinates, aim and vertical field of view.

## Findings

The largest change is visible in the geometry counts on long approaches. Lark saves 636,819 triangles out of 9,280,261. At Salt Harp the same reduction still leaves 9,700,891. The interior of Quiet Market, the canal household, the submerged view and five other cameras keep their original counts. Fifteen of the 24 views improve. The total across these cameras falls by 3.76%. The cameras were chosen to inspect crossings and approaches. They are not a representative time sample of a world visit.

The new models need 32,794,186 bytes of vertex and index buffers, about 31.3 MiB before runtime overhead. They share the existing materials, including the light texture on Lockwater. Player frame time, GPU memory in the client and compressed upload size have not been measured in this test.

## How the geometry changes

141 paired renderers cover 67 Lockwater meshes, 39 at the Exchange, 33 in First Soil, one at Rain Comb and one in the shell passage. The close meshes and colliders are unchanged. Each distant replacement uses a regular Unity LODGroup. The last level continues to zero screen height. Changes depend on the camera and the current quality settings.

The editor considers short edges within the original mesh. It keeps separate corners for material colours, hard normals and UVs, including the workshop lighting and wind data. It checks the bounds and compares three orthographic projections at 128 × 128. A one-pixel allowance tolerates small shifts. The surface-area and coverage checks reject substantial losses or expansions. Thin rails or leaf tips can still merge. Another 128 candidates kept their original models.

## Verification

The recorder uses an editor-only replacement shader to identify the triangle mesh renderers Unity selected with a detail bias of 2. It counts each selected mesh once per renderer, including its obscured surfaces. It does not count additional passes, particles or shadow casters separately. These figures do not measure draw calls.

Before and After pictures come from a matched one-frame substitution test at 1280 × 720. The differences were measured before JPEG compression. The largest was 210 pixels with a change above 12 in at least one eight-bit colour channel. Geometry counts come from separate passes on the saved scenes. Each camera selected exactly the same set of objects when distance counterparts were matched back to their originals. All 141 replacements were observed. Check transitions in motion, especially on the railway and over the shell beds.

## Source record

The editor snippets under Tools/Range are kept outside the Unity compile path. The source scene checkpoint is 0ecab22b. The order used was Before, Models, Trial, review, Install, Check and After. The reviewed list is Accepted.tsv. prepare.py assembles a snippet for one phase in the local Unity review folder. The install step runs only against the original configuration and checks the candidate list before changing the scene. It is not a repeatable update command for the installed scene. verify.py compares the source checkpoint with the saved scene and the two renderer inventories. gallery.py packages the checked views. Raw captures and generated reports stay under the ignored Output folder.
