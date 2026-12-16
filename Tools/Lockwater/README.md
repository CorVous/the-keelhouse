# Lockwater waterfront trades

The installed meshes live under Assets/Nightjar/Keelhouse/Lockwater. They use the project’s existing Foundry bronze 0 material and its packed vertex colors. Unity can use the saved assets directly. No Python process or external generator runs in VRChat.

## Reproduce the geometry

Run `python -B Tools/Lockwater/rebuild.py` from the project root with Python 3.10 or newer. It uses the standard library. The saved manufacturing inputs are the Lettersea stroke library and lockwater/original.tsv, an inventory of transforms, object IDs and renderer states at the upload checkpoint. The ten generators in Sources.txt produce mesh files and the two tab-separated manifests. The files in Buffers and the intermediate data beside each generator are ignored by Git.

- Specs.tsv records name, material family, world X/Y/Z, vertex count, triangle count and SHA-256. Each vertex has six little-endian floats for position and normal plus four color bytes. The triangle indices are unsigned 16-bit values.
- Hide.tsv identifies the replacement group, original object name, GameObject ID, MeshRenderer ID and whether that object had collision. A disabled renderer keeps its original object available to the remaining components.
- The five tally assemblies add hardware to existing towers. They have no entries in Hide.tsv. Keep the existing tower and instruments in place.

## Installation record

For watch room signage, run `node Tools/Lockwater/signs.cjs watch-preview.png` with Node, Python and Sharp 0.34.5 available. This typesets the original vector layout in Lettersea. Compare the output with Assets/Nightjar/Keelhouse/Watch/Watch.png. The display sheet uses numerals for times and distances. Stop names follow the same syllabary as the signs along the railway.

Fit.cs.txt records the one-time Unity editor script used for the initial installation on the upload checkpoint. It validates the clean scene, source IDs, asset paths and buffer hashes before writing assets. It refuses an already installed group. For later edits, keep the existing mesh asset GUIDs and update their contents in place. Treat an intentional design change separately from re-creating these original buffers.

The working scene has a single *Lockwater - waterfront trades* child of *Nightjar - Lockwater*. The renderer groups belong to the same neighborhood, and their positions are in Unity metres. Water, the receiver instruments and controls retain their earlier scene bindings.

