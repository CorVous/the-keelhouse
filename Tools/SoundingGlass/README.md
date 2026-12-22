# The Keelhouse · December 17 desktop review

Open [the comparison](Review.html) locally. The Output directory holds the captures and timing logs. The source scene stayed clean throughout the checks. The private upload remains unchanged.

## Compass inlays

The eight spears overlapped near the boss at the watch pier and at both Pilo landings. Each replacement splits the brass, enamel and central pin into matching sectors. The light coordinates follow the old enamel chart. The distant market reduction folded 25 triangles across their neighbours. It now retains the five fitted mosaics. The transverse and longitudinal pieces of metal at the pier have different top heights.

From Nightjar run `python -B Tools/SoundingGlass/check.py`. The installed meshes passed the planar overlap test on 57,750 triangles across Lockwater and both levels of the 20 First Soil designs. This tests the selected mesh surfaces independently. It cannot detect an unrelated renderer obscuring a floor. Distance.cs.txt previews the three far meshes on temporary objects at their saved transforms.

The migration from f5068681 used `roses.py --apply` then `market.py`. The first step needs the original Git LFS lighting charts. Avoid automatic simplification of the artwork on future distance passes.

## Lettersea

The Unity editor statements in Survey.cs.txt record the mesh inventory. Run scan.py for matching strokes of the old rail alphabet. The initial pass examined 11,484 mesh records. The one-time conversion with `translate.py --apply` replaced 44 legends on the Companion, Pinion and Pennant revisions. The converter checked the three revised buffers again. A stencil scan alone cannot detect lettering on textures.

Run `node Tools/SoundingGlass/stations.cjs` with Sharp and Python on the path to regenerate the 2048-square Press texture. The original route symbols and 20 pin coordinates stay in place. The shared sheet has 115 text fields. Boards.cs.txt captures the printed signs at Lockwater.

## Fog depth

The camera colour pass rendered both sides of sheet geometry. Its depth texture missed many back faces as well as surfaces with no caster pass. YardDepth supplies a two-sided caster to the opaque materials. The moving trolley indicators, projected stage and clipped paper use their own vertices or masks.

Depth.cs.txt and After.cs.txt compare the opaque depth buffer at 40 m with the camera texture at 41 m. Red marks a foreground pixel with sampled depth beyond 41 m. Green means both place the surface in front. At 800 × 450 with 4× MSAA, seven views had 37,781 red pixels before and 77 after. This checks opaque geometry at a single threshold. Transparent water, mirror views, moving avatars and actual stereo playback still need client inspection.

## Timing

Desktop editor at 1920 × 1080 with 4× MSAA. Use the Tenth normal test, redirecting its output directory to Tools/SoundingGlass/Output. Keep the first sweep separately as Cold.tsv. Run timing.py to report the results. The first sweep and warm forward sweep preceded the final market distance mesh and station sheet refresh. The reverse sweep and repeated turns include those changes.

| Run | Turn means ≤7 ms | Turn means ≤10 ms | Slowest mean |
| --- | --- | --- | --- |
| First sweep after shader imports | 87 / 124 | 120 / 124 | Lark 19.993 ms |
| Warm sweep | 87 / 124 | 124 / 124 | Right 9.957 ms |
| Reverse sweep | 88 / 124 | 123 / 124 | Pier 10.068 ms |
| Repeated difficult turns | 3 / 48 | 48 / 48 | Pier 9.933 ms |

The three warm runs yielded 12,384 steady intervals with a median of 6.394 ms and a 95th percentile of 9.639 ms. There were 222 intervals above 10 ms. These runs deliberately revisit the hardest views. The first sweep was measured separately after shader changes. No VRChat client or headset timing is implied.
