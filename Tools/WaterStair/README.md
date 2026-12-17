# The water stairs

From the sea look for the light on the right. The hook, rescue ring and line on the left are static details. Approach from beyond the submerged end of the ramp, look forward and swim up the middle. Each of the thirteen lamps has a warm RED_SIM point light centred in its lens. The 53 earlier points remain registered. The existing 25,371 Unity probes have not been rebaked. The editor screenshots show the lenses and the clock-driven lighting. Light on avatars needs a live check.

## Measured routes

The same 13 ramp meshes remain in use. The added tide staffs, braces and foundations use the existing Metal material. They total 70,696 triangles near and 11,216 at distance. The distant meshes are also the collision surfaces. Twenty-six checks against the shelf, shoal and socket stones found all feet seated. There are no new textures or runtime scripts.

The walk tests drove Unity CharacterControllers along the middle and 48 cm either side at four heights. The approach approximates buoyancy and the ramp test uses grounded movement. The 156 reports match before and after. For the separate transition test, the production KeelTide source runs on the exported water index with simulated movement, raycasts against the 39 measured straight slopes and a simple floor response. All 624 cases released swimming on their ramps. These tests cover the centre lanes. They cannot reproduce every approach angle, headset tracking or player collision.

## Cost

The inward Salt Harp view selects 11,046,181 triangles in 8,053 mesh renderers. Turning the same camera to sea gives 270,553 in 46 renderers. The new stairs account for 10,320 and 5,848 triangles respectively. Those counts are from a Unity replacement shader with a detail bias of two. They do not measure GPU time, draw calls or headset frame rate. No build or upload was made.

## Replay

Run from Nightjar. In a separate local copy at 3e5b7a51 use the Nightjar Unity bridge on the main scene. Survey and Ramps are standalone editor snippets. job.py prints the combined snippets for each stage. Run Before first. Export the water index with Tools/SoundingLine/Survey.cs.txt and use this command for handoff tests.

    dotnet run --configuration Release --project Tools/Dive/Replay/Replay.csproj -- --exits Tools/WaterStair/Output

Run make.py and capture Start, then Final. Save is a one-time installation. Copy and Stabilize recorded the automatic editor normalization of the RED_SIM runtime camera fields. Saved verifies the installed lighting and mesh data. Cost records the 18 views. Run scene.py to check the scene and pack.py and test.cjs to check the gallery. The snapshots and camera frames in Output are local.
