# Below Salt Harp

Open Index.html in the review folder and drag the slider or use Before and After. All 12 pairs use fixed Unity editor cameras. The last four views show the discovery under the grading house. I designed the pipes as the house's gravity-fed return to the sea. They are static sculpture with no new sound or flow simulation.

## What changed

219 piers gather the loads of the brine walks, the high bridge, the grading house, the two bypasses, the sounding steps and the outer stockades. The new geometry reuses Drowned supports. The 42 groups have 340,510 triangles up close and 76,688 in their distant meshes. Those distant meshes double as collision geometry. Small fittings and shellfish are visual detail. The water surfaces, shale beds and swimming code are unchanged.

## What was checked

Unity checked for new geometry at 1,350 original support locations. Sixteen rays around each of the 438 shoes found the silt shelf at least 1.30 m above the bottom edge. Seven straight capsule sweeps used a 70 cm diameter and a total height of 1.94 m. They include a route from the water surface on the north side to the space inside the ring and down to 85 m. This tests physical clearance. The swim controller, accessible dive depth, stereo comfort, frame rate and upload size still need checking in the client or SDK. No build or upload was made.

## Replay in the project

The starting checkpoint is cc823cc6. Use an isolated copy with a clean Keelhouse scene. Run Survey, Bed and Shale from Tools/Reedwork as Unity editor snippets. Verify the ordering of the Survey and Shale tables before rebuilding. The script reads positional mesh indices. From the project root run python -B Tools/Reedwork/build.py. The job.py script prints the Unity snippet for each step. Capture Before, then run Final to preview. Save checks the original scene bytes and the preview reports. Saved verifies mesh data, LOD and collider assignments and repeats the tests. Finally run pack.py. The output folder contains the original snapshot, intermediate meshes, reports and frames.
