# Brine · Salt Harp sea fans

Open Index.html in the review folder. Compare the tide fork and both swim exits with the view from the crest. The counts below each photo cover just the sea fans. The images are deliberately similar.

## How the beds work

The six original beds were each between 745 and 897 metres wide. Approaching one end could bring the whole bed into close detail. Each now has four reaches. All 2,818 plant clusters retain both authored models, including their trimmed edges at the swim exits. The final level stays visible to zero screen height.

The detail threshold uses each reach's bounding sphere plus 42 metres at a 110 degree vertical field of view and a detail bias of one. A separate test doubled the switching thresholds on the new groups to approximate the reduced bias in isolation. The VRChat client's stereo projection and its own frame time still need testing.

## Measurements

The comparison uses 16 fixed 1280 × 720 Unity editor views. The original and staged views share a frame. The saved scene reproduced the trial selection counts in every view. Across the 16 cameras, selected sea fan triangles fell from 3,501,738 to 2,310,036. The views sample key approaches and exits. Their aggregate gives each camera equal weight.

The main Harp view changed from six plant renderers to 21. The number of selected fan triangles fell from 230,608 to 203,088. The median editor camera render with synchronous readback was 21.32 ms for both configurations over 23 samples after warmup. The new groups help most on angled approaches and narrow crossings. They have a cost in renderer count. The resident editor mesh total for these plants went from 34,023,304 to 32,078,608 bytes after rendering. The shorter indices account for much of the change. Neither measurement establishes player performance or upload size.

## Source record

The source scene is a5be4297. Run prepare.py with Trial, Wide, Install or Check to print an editor script. Trial and Wide target the original six groups. Install is a one-time change after visual review. Check audits the saved scene. Diagnostic is a separate temporary isolation test for performance investigation. It restores visibility in a finally block. No visibility controls from that test are installed in the world.

Run python -B Tools/Brine/verify.py at the installation commit after Check. The script compares every packed triangle against the original source meshes and verifies the scene changes and all 16 selection counts. The output folder is local. The ZIP includes measurements alongside the viewer.
