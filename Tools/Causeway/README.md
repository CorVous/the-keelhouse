# Seedfall

The high road meets the walk at (192.28, 25.04, −574). The sheltered table at (265, 15.4, −574) shows four stages of seed growth. At (368.95, 0.92, −551.95) the walk meets Nest quay beside the striped return. Turn towards the beds to follow the older walk to Coils.

The leaning pylon and cable fan take their cue from the [Sundial Bridge at Turtle Bay](https://www.turtlebay.org/sundial-bridge). Here a pair of legs straddles a landing above the water. The route drops 24.1 m. The steepest straight grade is 20.4%. The two faces of each sign use the existing Lettersea words guma for the beds and lomu for Sound. All materials are local. The benches, seed table and lamps are scenery.

## Editor procedure

Run commands from Nightjar. Output is disposable. The editor snippets use the Nightjar Unity Roslyn command.

1. Run `python -B Tools/Causeway/build.py` to generate seven close models and seven distant models plus the collision strip, fixtures and probes. The generator shares the Lockwater geometry helpers. Survey.cs.txt records the original east-bank support grid.
2. Layout.cs.txt with both flags false makes a temporary preview, checks support and capsule clearance and removes the preview. For comparison photos use the camera block from Check.cs.txt before the preview and at the phase comment. Change the destination Saved to Before and Fit respectively.
3. For installation on the original dcb4393f revision only, set write to true and insert Save.cs.txt at the phase comment. The current scene already includes Seedfall.
4. To inspect the saved scene, use check true and write false with Check.cs.txt at the phase comment. This verifies the mesh streams, distance groups, material, walking surface, contact count and 3,679 positions. It writes 28 saved views and the cabin measurements.
5. Run `python -B Tools/Causeway/verify.py` against the installation checkpoint. Subsequent scene changes will produce other differences. Run `python -B Tools/Causeway/clearance.py` to compare both directions of the serialized Sound route with the crossing. The test expands segment bounds by the largest sampled horizontal cabin radius plus 10 cm and adds 10 cm below the lowest measured part of the cabin. It gives 3.747 m of vertical separation. It assumes upright cars and does not simulate network motion.
6. After capturing both sets, run `python -B Tools/Causeway/guide.py`. Extract Seedfall.zip and open Index.html.

## In-client checks

Walk both directions with short and tall avatars. Try passing in front of the benches and walking from the swim ramp across the mouth of the bridge. Check the lower rail ends, the descent at speed, the overhead car, the curve and the visibility of the fine cables in stereo. The editor audit uses a 62 cm capsule and vertical support probes. It cannot confirm VR comfort, swimming transitions, performance or the compressed build size.
