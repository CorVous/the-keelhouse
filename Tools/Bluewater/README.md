# Blue water

The dry gallery and existing well exclusions are in BasinAir.cginc. Sea-level attenuation begins at the main tide plane of −0.608 m. A submerged camera uses the wet part of each sightline. The colour of scattered light samples the first part of that path so distant seabed depth changes do not draw a sharp shape on the horizon. Long rays approaching the water surface pick up its reflected light. The scattering approximation uses the same Daywatch sky, handover to moonlight and open-sea depth tint as the water. Recheck the approximation if the tide level, light colours or open-sea tint change.

The sky, shore and opaque structures use this calculation in their own passes. There is no additional water mesh, full-screen overlay, far clip change or new culling. No changes to the Mochie package. The lit camera may be in the water even if the endpoint of the ray is in air. Sky and water reflections from other camera origins and the local pool margins still need live testing.

## Editor review

Use the single saved main scene on Windows D3D11 in the Nightjar editor runner. The reference shader sources are at 2009d04e. In the snippets substitute Before or Saved for @PHASE@. Inventory records the renderer bounds and material paths crossing the tide level. Plates adapts the Daywatch test to the cameras in Views.tsv. For Before use only High and Night in the clock list. The diagnostic magenta sky is set only on a temporary camera in the Before run. It separates uncovered sky pixels from opaque distant coast and structure. Run Check after the last captures to inspect active shaders.

Run Tools/Bluewater/Metrics.ps1 from the project root in PowerShell. The horizon check samples alternate rows 350 to 378 every eight horizontal pixels in the central 1216 columns of 1280 by 720 JPEGs. Bright counts pixels with red above 85, green above 103 and blue above 106. The step metrics are maximum and mean of the largest absolute channel changes between rows two pixels apart. The two open-sea cameras face the same bearing at shallow and deep positions. Values at Salt Harp also include real foreground posts. Inspect those pictures directly.

Run python -B Tools/Bluewater/pack.py and node Tools/Bluewater/test.cjs for the offline comparison. The views are captured in different frames, so wave and lighting animations can differ. No stereo, client performance or build size claim is implied.
