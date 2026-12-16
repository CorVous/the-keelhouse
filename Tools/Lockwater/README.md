# Lockwater waterfront and lower district

The installed meshes live under Assets/Nightjar/Keelhouse/Lockwater. They share a [daylight variant](Daylight/README.md) of the existing Foundry bronze 0 material. The original packed vertex colors and surfaces are intact. Unity can use the saved assets directly. No Python process or external generator runs in VRChat.

## Reproduce the geometry

Run `python -B Tools/Lockwater/rebuild.py` from the project root with Python 3.10 or newer. It uses the standard library. The saved manufacturing inputs are the Lettersea stroke library and lockwater/original.tsv, an inventory of transforms, object IDs and renderer states at the upload checkpoint. The ten generators in Sources.txt produce mesh files and the two tab-separated manifests. The files in Buffers and the intermediate data beside each generator are ignored by Git.

- Specs.tsv records name, material family, world X/Y/Z, vertex count, triangle count and SHA-256. Each vertex has six little-endian floats for position and normal plus four color bytes. The triangle indices are unsigned 16-bit values.
- Hide.tsv identifies the replacement group, original object name, GameObject ID, MeshRenderer ID and whether that object had collision. A disabled renderer keeps its original object available to the remaining components.
- The five tally assemblies add hardware to existing towers. They have no entries in Hide.tsv. Keep the existing tower and instruments in place.

## Installation record

For watch room signage, run `node Tools/Lockwater/signs.cjs watch-preview.png` with Node, Python and Sharp 0.34.5 available. This typesets the original vector layout in Lettersea. Compare the output with Assets/Nightjar/Keelhouse/Watch/Watch.png. The display sheet uses numerals for times and distances. Stop names follow the same syllabary as the signs along the railway.

Fit.cs.txt records the one-time Unity editor script used for the initial installation on the upload checkpoint. It validates the clean scene, source IDs, asset paths and buffer hashes before writing assets. It refuses an already installed group. For later edits, keep the existing mesh asset GUIDs and update their contents in place. Treat an intentional design change separately from re-creating these original buffers.

The waterfront and lower district are separate groups under *Nightjar - Lockwater*. Positions are in Unity metres. Water, the receiver instruments and controls retain their earlier scene bindings.

## Lower district

The same command rebuilds both sets of buffers. Use `python -B Tools/Lockwater/rebuild.py --lower` to regenerate only the 35 batches in Lower. The second pass has its own Sources.txt, manifests and one-time installation record in Lower/Fit.cs.txt. The two passes use disjoint renderer IDs and mesh names. Regenerating buffers leaves the installed Unity assets alone.

The lower work includes the mitred bridge deck, platform library and canteen, marsh, net and four fly galleries. The working scene adds 54 box colliders, including the inclined walking surfaces under the treads. Four seat parts move 0.93 m west to clear the stair. Check these changes together when revising the loft. The tall service ladder is decorative. Climb the paired flights beside the counterweights to reach the mechanic’s bench.

The fishing birds and the workshop model share the folded neck, yellow bill and long dark legs of the [great egret](https://www.allaboutbirds.org/guide/Great_Egret/id). The models are original geometry.

