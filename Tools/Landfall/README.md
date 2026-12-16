# Landfall

A stationary daylight sky for the exterior of Keelhouse. The source is procedural. No downloaded images or third-party textures are included. The cloud profiles take their cues from the [WMO description of Cumulonimbus capillatus](https://cloudatlas.wmo.int/en/species-cumulonimbus-capillatus-cb-cap.html). The impact rays take their cue from [NASA's Tycho description](https://science.nasa.gov/resource/tycho-crater-on-the-moon-labeled/).

## Field

Air.cs traces a volume in kilometres into an upper hemisphere lookup. It records opacity, sunlight and high cirrus. A second field encodes a pitted lunar surface with impact rays and two relief gradients. The shader combines them with the direction of the existing sun. It draws no terrain or buildings. The moon and weather are distant sky features with no local parallax. They are fixed to the current sun. Moving the sun in future requires updating the weather illumination as well as the shaders with fixed lighting.

The desktop imports use BC7 with full mip chains for the 4096 by 1024 front and the 512 by 512 moon. In the editor Unity reported 11,185,608 and 699,784 bytes respectively. These numbers do not measure the upload. The sun, ambient settings, fog, water, lightmaps and RED_SIM settings were left alone. The project still requires a headset check for stereo rendering, horizon shimmer and brightness.

## Reproduction from 27522697

Start in the project root with an isolated Keelhouse scene and empty local Output. Use the Unity bridge for Survey. For the Before views use Camera after the survey preamble with phase set to Before. In Tools/Landfall run `dotnet run -c Release -- 4096 4`. For a temporary preview in Stage set @PHASE@ to Test and insert Camera at // CAMERA. Bind material to a Skybox on the cameraHost before rendering. Run Import once to create the assets then use the same camera with phase Compressed. Save applies the approved sky reference once if the snapshots match. For phase Saved insert Camera as written without the local sky override. Run `python -B Tools/Landfall/scene.py` from the root to check the scene delta. Rebuild the offline comparison with `python -B Tools/Landfall/pack.py` and `node Tools/Landfall/test.cjs`.
