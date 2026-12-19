# The Keelhouse · Working lives
19 December 2026 · Local continuation of 75a71838 in [Keelhouse.unity](../../Assets/Scenes/Keelhouse.unity)

[Fieldbook](Fieldbook.html) · [Twelve comparisons](Evidence/Tour.jpg) · [Three trades](Evidence/Trades.jpg) · [Other angles](Evidence/Shoulder.jpg)

## What can two people discover?

In a house, look for a little boat with two white stripes on its red sail. Back at the loom you can see the same stripes forming under tension. Across the ship, even the roots arrive in bundles with two white ties. Somebody is still darning a piece of that cloth. The repetition gives two explorers something specific to recognize when they meet again.

Follow the buttons in the fieldbook to see [seven stops per trade](trades.py). These are physical clues. There are no quest markers, written explanations or new in-world controls.

|Trade|Source and work|In transit|Use and next life|
|---|---|---|---|
|Red sail|Paired roots and a dye pan with a drying sample|Tied skeins and a bobbin on station trays|Striped cloth at the loom, a child's boat, a darned offcut|
|Choir fish|Clay fish with a mouthpiece, a cobalt test and open finger holes|Glazed whistle in a cradle|Family sizes, a bedside pair, tuning pipes at Voice and a brass repair in the Menders Loft|
|Spat basket|Shell samples and the first turns of a split cane base|Slatted nursery with its float, then a loaded basket|Grading tray, empty cage used as a window planter, replacement lashings and a spare buoy|

## A wider pass

I used the previous 647 views to look for repeated props, unoccupied edges and unclear functions. A cylinder gains a kettle and a firebox. An instrument has a needle, a supply and an isolation wheel. A tool at a stall is shaped like the thing you would actually cut or measure with. The aim is recognition from where you stand. These are static objects. Small instruments and shell work can still take a close look.

|Area|Mesh groups|New views|Triangles|Examples|
|---|---:|---:|---:|---|
|[Upper works](../HeightLife/README.md)|96|109|45,648|Ovens, gauges, rope tensioners and bell pulls|
|[Outer reaches](../EndsLife/README.md)|53|53|41,390|Moon dials, hanging fish, roller brakes and submerged gauges|
|[Waterfront](../ShoreLife/README.md)|31|47|37,900|Exchange tools, saws, vat taps, seed chests and rescue hooks|
|[Along the walks](lines.py)|133|133|165,872|Nesting terns, sounding leads, fire buckets, tool boards, telescopes and nursery pots|

The new geometry contributes 290,810 triangles. Reworking existing small objects adds 7,744 more, giving a net increase of 298,554. Each new group shares the hardware material, has a distance cutoff and casts no real-time shadows. No new texture sets, audio files, colliders or moving parts were added. Routes and gravity are unchanged.

The edge survey started with 157,733 probes and found 11,598 candidates. I spaced the 133 selections at least 37 m apart and adjusted the types after looking at the views. Seven Exchange sites lacked a convincing support and were left alone. This covers many previously quiet reaches of the ship. The counts measure camera views. Individual rooms may still contain ambiguous objects.

## What was checked

* [363 matching comparisons](Evidence/Changes.tsv) cover 342 new views and 21 reworked ones. I also inspected [49 offset views](Evidence/Shoulder.jpg) and [21 close views](Evidence/Trades.jpg). The updated fieldbook has 989 entries and 2,186 image references. Earlier views remain historical captures. The fieldbook's trade comparisons use the previous local revision.
* [Physical clearance](Evidence/Passage.txt) checked 151 existing groups and 313 new ones against three 46 cm wide sample lanes from 22 cm to 1.84 m above the paths. I reduced ten dial faces and four bell mounts and moved four counter objects 17.4 cm inward. The final test returned zero lane intersections or overlapping triangle bounds between the tested new and adjacent sets. The local surface checks found no remaining same-facing coplanar candidates in the tested sets. Mounts intentionally enter their supports. Two atmosphere planes cross the windsock at Flight.
* Repeating the Unity span checks gave 162,037 floor samples with no missing floors. The previous 110 high floors and 1,865 body contacts remained. All 2,268 flag records matched after normalizing name order. Existing flags include gates. The 10,320 swim return samples showed no gaps or blocks, with maximum floor error about 16 mm. The mechanisms check covered 1,587 rig values and six reader positions. There were no empty or invalid enabled solid mesh colliders.
* [Measured visibility](Evidence/Equipment.tsv) includes all 313 new groups and 342 sightlines. All were within their calculated cutoff at the inspection cameras. At 60° with editor LOD bias 2 the cutoffs ranged from 130 to 561 m. This does not test stereo pop-in or avatar-dependent reach.

## Reproducing the review

Run from Nightjar. The installed scene and mesh assets are saved in Git. The offline fieldbook uses the local sibling Output directory for its full captures. The contact sheets are included in Git.

* Rebuild the trade meshes with `python -B Tools/Visit/freight.py`. The other generators live in the linked area folders. [Edges](Edges.cs.txt) and [edgepick](edgepick.py) produce the walking-edge candidates. The selected inputs are frozen in [Clear.tsv](../LinesLife/Clear.tsv). `python -B Tools/Visit/lines.py` reproduced the same mesh and view files byte for byte.
* The Unity editor snippets [Refit](Refit.cs.txt) and [RebuildLife](RebuildLife.cs.txt) update installed geometry. [FitLife](FitLife.cs.txt) was for first installation. Keep the clean saved scene and its previous captures before any subsequent refit.
* Use [views.py](views.py), [tradeviews.py](tradeviews.py) and [sideviews.py](sideviews.py) for camera lists. The paired captures and detail views feed [lifecheck.py](lifecheck.py). Run `python -B Tools/Visit/book.py` and `node Tools/Visit/test-book.cjs` to check the index, image references, search, navigation and order of all three trades.

## Desktop timing

The existing [1920 × 1080, 4× MSAA Unity preview course](Course/East.cs.txt) ran three times with only the output tag changed to RoundA, RoundB or RoundC. The editor restored the scene cleanly on every pass. Light clustering built for 22,244 renders with zero fallbacks in each run. All 533 ranges passed. The audit weights 62,388 timed renders. The steady interval figures exclude the first and last two intervals per turn.

|Revision|Mean|Areas below 5 ms|Turns below 5 ms|Steady p95|Steady intervals ≥5 ms|
|---|---:|---:|---:|---:|---:|
|[75a71838](Evidence/Timing.txt)|4.208 ms|121/124|1,010/1,086|5.214 ms|7,130/59,130|
|[Working lives](Evidence/RoundTiming.txt)|4.178 ms|122/124|1,027/1,086|5.097 ms|5,467/59,130|

The weighted mean changed by −0.031 ms. [73 location means increased](Evidence/Delta.tsv) with a median change across all locations of +0.008 ms. The heavily sampled Pier improved from 5.033 to 4.966 ms. Small differences can reflect run variation.

* [Backwash](Evidence/RoundAreas.tsv) averaged 5.544 ms. The forward pass opened with a [139.1765 ms wait](Evidence/Waits.tsv) for the first readback with three renders queued. The two repeats opened at 8.6824 and 7.6867 ms. All results are included. The initial stall accounts for most of the increase, though the later forward turns still averaged 5.363 and 5.068 ms. All three reverse turns were below 4.91 ms. The source of the first stall remains uncertain.
* ReverseCrest improved to 5.032 ms, still above target. Four of its six turns exceeded 5 ms, with the slowest at 5.188. [Forward Water_Backwash](Evidence/RoundMotions.tsv) also exceeded 5 ms, though the overall location mean was just under.
* Sound rose 0.204 ms to 4.138 ms with a 27.893 ms interval in RoundC. LineSound rose 0.136 ms to 4.833 ms. Its six turns ranged from 4.723 to 4.932 ms. Recheck these views alongside Backwash and ReverseCrest on the next pass.

Run `python -B Tools/Visit/Course/audit.py RoundA RoundB RoundC` on the local recordings. [compare.py](Course/compare.py) in the same folder compares the saved area summaries and scans the original six recordings for waits. The preview measures desktop rendering and readback. Full VRChat and headset performance remain unmeasured for this revision.

## Before release

The uploaded world remains unchanged. The last Windows bundle measured 595,513,530 bytes. The new bundle size against the 1 GB limit needs a build. In headset, check stereo depth at the dial faces, whistle holes and tool boards, reach from the counter and a seated position, distant rail pop-in, standing trolley movement and the underwater return at night. Have two people try matching the stripes or identifying the whistles without opening the fieldbook first. These checks are pending.

