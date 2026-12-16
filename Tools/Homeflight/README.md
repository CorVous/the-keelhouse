# The Returning Fish

From the ramp at Lantern go uphill on the Salt road. The lower bridge joins at (323.66, 692.21, 310.44), the upper at (332.67, 715.79, 381.87). The signs use Lettersea rota and nu. This is a companion to the theatre's Long Fish. News from a launched reef goes to the sewing table, then into the cloth above the road. The two inlays on the backs of the eyes tell the story without writing.

The open mouth, stretched cloth and forked tail take inspiration from [the carp streamers over the Kitakami River](https://www.japan.travel/en/my/experiencing-traditional-events-matsuri/3-famous-cherry-blossom-viewing-spots-tohoku/). The hoops and fabric form a stationary gallery. The drawing table and its shears, spools, pearl buttons and discs are scenery. All meshes are original. They share the existing Swifts Foundry bronze material. No new texture or runtime script is needed.

## Scale

The compact study occupied roughly 22 by 56 metres. Spreading the structure over about 46 by 129 metres leaves room for the broad head, two distinct bridges, a sewing floor and a rising walk through the narrowing tail. The 179.7 m centre line climbs 23.58 m with a level floor in the middle. At 2 m/s the detour takes 90 seconds. The 75.8 m stretch of original road takes 38 seconds. The loop takes just over two minutes. The main ramps gain 11.79 m over 39 horizontal metres each. There are two model levels, 50,364 and 18,848 triangles, selected independently across five groups. The last level continues to zero screen height.

## Editor work

Run from Nightjar. Survey.cs.txt checks the space above Lantern in the full scene. The origin is (317.5, 704, 347.5), with local forward along (65, 0, 515). The existing road has a transverse slope at each bridge mouth. The first eight subdivisions unwind this to a level approach.

1. Run `python -B Tools/Homeflight/build.py` to regenerate the buffers in Output. The generator shares the Lockwater mesh kit and Lettersea strokes.
2. The editor snippets replace the PHASE comment in Layout.cs.txt. With both flags false, insert Preview.cs.txt then Photos.cs.txt with @phase@ replaced by Trial. The temporary render meshes also serve as contact surfaces for a second sample pass. The preview is removed at the end.
3. For the original installation only, on 5a20399a, set write true and check false. Insert Preview.cs.txt, disable the new store root for Photos.cs.txt with @phase@ set to Before, reenable it and insert Save.cs.txt. Save requires a clean single Keelhouse scene and a new asset folder.
4. For the saved scene set check true with write false. Insert Check.cs.txt and then Photos.cs.txt with @phase@ set to Saved. Run `python -B Tools/Homeflight/verify.py` on this revision, then `python -B Tools/Homeflight/pack.py`. The latter assembles an offline guide with 26 pairs of editor views under Concepts/Keelhouse/Incline.

The walking test uses downward support rays and a 72 cm diameter capsule at ten or more samples per metre. Five routes include the landings with offsets to 1.21 m each way. Eight more cross the level sewing floor. The nearby trolley check projects a horizontal 3.84 by 6.76 m cabin rectangle on both straight tracks. Its gap to the inner limit of the new meshes is conservative because the calculation ignores height. The floor tests and photographs leave in-client motion, detail transitions, comfort and two-way passing to check in VR.

