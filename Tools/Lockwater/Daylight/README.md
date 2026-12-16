# Light in Lockwater

Lockwater’s two groups of mesh renderers use a local variant of Outer Works. The lighting texture changes the illumination of the original paint and timber. It leaves the sky, moving machinery, VRC Light Volumes, the material on the other districts and the water reflections alone.

The three channels hold diffuse visibility, access to the same direct light used in Outer Works, and warm light from fixtures and windows. Visibility rays run against the 85 meshes as one neighbourhood. A roof can shade the platform below it, and a market table can shade the boards under it. The bake uses 24 hemisphere directions, three slightly different sunlight directions on lit faces and separate visibility checks for local fixtures. Small lights are grouped by the positions of their emissive faces. Occlusion and lamp falloff are approximations. Only static geometry from these two groups participates. A player, car or another district cannot cast shadows into this texture.

## Reproduce and verify

Use a .NET 10 SDK and Python 3.10 or newer. From this directory run

```
python -B ../rebuild.py
dotnet run -c Release
python -B verify.py
```

The first command recreates the original geometry buffers. The second checks the input hashes and produces Output/Light.bin and paired coordinates for each mesh. The final command compares the installed vertices, normals, colors and indices with the original manifests and checks the saved coordinates against Output. The optional arguments `--sample` and `--lamps` run a small performance sample or dump the emitter bounds without replacing a full bake.

The neighbourhood shares one 4096 × 4096 linear BC7 texture. Every connected face group has its own rectangle. The shader reads UV2 at texel centres. There are no mip levels, so a distant sample cannot blend into a different room. Filtering is limited to a single chart during baking. The twisted fabric panels use the same diagonal as their source triangles. Some tiny curved fittings share one light sample per connected surface.

Install.cs.txt records the one-time editor installation from the unlit checkpoint. It checks for a clean main scene, previous assets, original vertex layout, UV validity, geometry preservation and the expected number of meshes. Running it against an already installed district is intentionally rejected. For a later relight, update the existing texture and UVs together, keeping all mesh, texture and material GUIDs. The full output and compiler intermediates are ignored by Git. The installed assets and sources are tracked.

In the editor, check a view up at the sails, a low view across the pots, the reading benches beneath the market, the bunks, a turn in the fly stairs and the little mechanical bird. In a headset, check thin seams, highlights in motion and light on the avatar separately.
