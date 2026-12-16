# Tidewalk · First Soil

The centre of each compass shows the landing and its Lettersea name. Each large arrow carries the mark of the next landing. A red mast on a branch leads to the elevated Sound road via Seedfall. A green tree leads to the Walking Wood by way of the garden shed. The small ring and stripes indicate one of the eight western swim ramps. The bridge and tree also appear full size at the final turn. A single branch can lead to both exits.

These are physical enamel inlays. All 20 use the existing Foundry bronze material and a close and distant mesh. There are no new textures, colliders, scripts or interaction prompts. The former paths, benches, working tables and ramps retain their scene records. At Bird and Crab the narrow three-way turns carry smaller compasses. The landings next to them have distinct Heron and Fiddler marks.

## Following a route

From the high road, cross Seedfall to Nest. At the spiral for Coils, take the shoot towards Spore. Look for the boat at Punt, then the crab at the original beds. Continue through Fiddler and the Gate to the Walking Wood. This is the shortest marked route between the two approaches, about 665 m. An alternative follows Flume, Plume and the Rookery. The diagram in the offline guide is schematic. Lengths come from the 3D path polylines.

## Reproduction

Run the Python scripts from Nightjar with `python -B Tools/Tidewalk/<script>.py`. The geometry helpers live under Causeway and Lockwater. Original.tsv and Western.tsv preserve the local Soil and Beacon path surveys. The two paths at the old garden are split at the turns. The sloping ends of the two footbridges meet the old paths slightly away from their centres.

1. Run routes.py, then channel.py, leaving.py, inlay.py and checkfaces.py in that order. Only the first script prepares Places.tsv. The second extends the walking report and cameras. The detail and distant levels contain 44,184 and 6,732 triangles. The face test checks each packed planar mesh separately. It excludes unrelated world geometry.
2. Survey.cs.txt and Inspect.cs.txt use Unity editor Roslyn commands. On the original revision 5866c708, Inspect records Base views and 284 CharacterController walks. These use 1.13 m and 1.85 m bodies of radius 0.27 m, with a 0.24 m step offset. The controller follows the 71 polylines in both directions. Each increment uses at most 0.165 m horizontal travel and a separate downward move. Peak horizontal error over 0.32 m or vertical error over 0.255 m fails the run.
3. Layout.cs.txt expects Checks.cs.txt at the VERIFY comment. With both flags false it constructs a temporary layout. For the original installation only, set write to true and insert Save.cs.txt at CAPTURE. The current scene already contains the inlays. For a read-only inspection use check true, write false and Review.cs.txt at CAPTURE. This checks 108,005 points against deck support, compares material, placement and mesh streams, repeats the walks and writes the Saved photos. verify.py checks the installation delta, the two shortest-path chains from every dial, and exact matches between the two walking reports.
4. For the outgoing views use the camera block from Review.cs.txt with Leaving.tsv and the Leaving directory. With all camera sets present, run pack.py. Open Concepts/Keelhouse/Tidewalk/Index.html or extract Tidewalk.zip. From the extracted guide directory run `node /path/to/Tools/Tidewalk/test-guide.cjs` to run the control and filename tests. This uses a small simulated document and does not assess browser layout.
5. Check the signs from a short avatar, the distance transitions on the long ramps, and stereo legibility in the client. Multiplayer traffic, motion comfort, swimming and actual client frame time remain unverified.
