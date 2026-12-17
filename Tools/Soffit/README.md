# Under the salt pans

From open water, dive below the front wall beside the Assay Well and surface in the air space under the first bed. The clearance falls as the water descends through the six stages. Drop below the stockades to pass between stages. The route to the grading pipes remains open.

Each bed has a 47 cm slab fitted to its existing shale mesh. There are 24 curved frames per bed with transverse ties, underside flanges and drain fittings. The existing slab top, retaining walls, walkways, water, planting, lights and swimming scripts are unchanged. The undersides use the existing passage material. The exposed island and fan root meshes now have fitted faceted bases.

## Checks and limitations

The import verifies geometry, colours, normals, renderer assignments, colliders and both detail levels. The final level extends to zero screen height and its mesh supplies collision. Small plugs, straps and fasteners are visual detail. The seven original Reedwork capsule sweeps remain clear. Upward rays from below the slab found solid undersides below 2,924 lower post samples across 42 ramps, and under 1,520 seven-sided rock openings. The files use metric scene coordinates. Checks.tsv lists bed, ramp mesh number, X, bed height, Z and result, followed by rock records and seven named paths. The tests verify geometric clearance. They do not simulate head tracking, buoyancy, avatar movement or comfort in VR.

Across 143 cameras the median increase was 48,544 triangles. Facing the structure from Salt Harp the visible set gained 31 renderers and 85,334 triangles, bringing that view to 10,701,221. These are camera submissions, including items behind other objects. Stereo frame time and current build size are unmeasured. The 36 pairs of mesh buffers add about 6.4 MiB before overhead and compression. No build or upload.

## Replay

Start with aa071177 in Unity 2022.3.22f1, using the local Roslyn editor runner. Run the Fanlight survey and trials first. Then run Export.cs.txt. From the Nightjar root run python -B Tools/Soffit/make.py. Lanes.tsv contains the seven original routes from Reedwork. For the original cameras run the setup through outdir in Export, declare stage as Before and use Plates.cs.txt. Use Layout.cs.txt with @phase@ set to Final, Save and Saved in order. Insert Check at TEST. Use Plates inside braces at CAMERA except during Save. Insert Save.cs.txt at SAVE only when saving. Measure uses phase After. Run verify.py, scene.py, pack.py and test.cjs. The scene audit separates known local editor serialization changes from the new geometry.
