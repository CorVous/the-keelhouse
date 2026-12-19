# The Keelhouse, individual places

[Continue to the 19 December 2026 pass on trades and equipment](Walks.md). The counts and timings below refer to the earlier revision 75a71838.

Local continuation from private Windows version 5. The working scene is [Keelhouse.unity](../../Assets/Scenes/Keelhouse.unity). See [Cor's direction](../SurfaceReview/Direction.md) and the [second visit report](../SurfaceReview/README.md) for the earlier construction, traversal, LOD and surface work.

[Open the searchable fieldbook](Fieldbook.html)

## What to look for

I used a small question at each place. Who was here a minute ago, and where could you find the other half of their work? Sometimes that meant leaving something alone. The folded blankets already on two Lockwater benches, for instance, stay in place. The new repairs sit on the backrest.

- In [36 shell homes](../HarbourVisit/Views.tsv), the lamp beside the basket is a place to keep something personal. Compare a child’s boat with the turns of thread at another lamp. Look for the egret taking shape from the watch table to the Long Fish.
- [Thirty-two exchange stalls](../FoundVisit/README.md) pass goods to one another. The small plate at the sail patch counter shows the spindle across the way. Find the reverse sign and the wax. The upper rooms, rain crew lockers, theatre and overnight berths carry other parts of those stories.
- At [20 rail stops and ten weather shelters](Views.tsv), compare what people carry at the two ends of a bench or on opposite sides of the shelter. Each station shelf clips to the back with braces and a lip. Ten more windowsills, sixteen open stock bays and 167 work and rest settings bring that traffic into individual rooms. [Lockwater seating and smaller tables](Mending.tsv) have their own list.
- Follow the trade from [the rail at 31 piers](../PierVisit/README.md) to [11 dives](../BelowWorks/Survey.tsv). The two horns below each float point toward the shore exit. Count the depth cuffs in tens of metres, look for a different local trade on each collar, then check the juvenile colony down on the weight. First Soil gets a walkable landing and the western dock gets a lip over a bevel.
- Compare the [growing rooms](../InlayVisit/README.md), [watch stations](../UpperVisit/Sites.tsv), [outside workshops](../FleeceVisit/Sites.tsv) and [overnight repairs](../KeeperVisit/Sites.tsv). The new small fittings and objects are static. They use existing materials and add no audio or pickup scripts.

## Evidence

[Before and after at ten settings](Evidence/Places.jpg) · [Review coordinates](Sites.tsv) · [Change counts](Evidence/Pairs.tsv) · [Mesh inventory](Evidence/Inventory.tsv)

There are 647 paired views, including multiple looks at a single place. This is a record of work inspected across the ship. It cannot establish that every piece of furniture or every possible entrance was individually visited. The first 521 comparisons use the pre-pass scene for their baseline. The next 126 use the first installation as their baseline. The final mesh refit repeated 284 cameras. Five original views had fewer than 40 changed pixels. [Looking over or around the obstruction](Evidence/Angles.jpg) shows the three patches on upper bunks, folded cloth up on a high shelf and pigments behind the two large vases. The A camera at the pigment table is inside the woodwork. Use B. These extra sightlines are diagnostic views. Water movement can also trigger pixel changes.

The final Freight and Mending geometry checks cover 182 local groups, 101,140 triangles and zero same-facing coplanar candidates in those groups at a 0.5 mm plane tolerance and 1 mm overlap threshold. This check does not cover all contacts between different meshes or LODs. The earlier world-wide checks remain in SurfaceReview.

## How to review a place

Open the local [fieldbook](Fieldbook.html) next to its Output directory. Filter by collection, search a site or item, and step through the results with the arrows. The fieldbook uses the original 647 pairs for comparison. Extra angles, the two sky settings, and the changes in reflected lamplight are separate tabs where available. A direct example is [the Rain fan balance](Fieldbook.html#BelowWorks021). Day and night show the final shader. These are editor renders. The high and night cameras share positions and aim. Ripples, sky and moving effects can differ.

Raw, full-size captures stay in the local review directory outside Git. The source scripts, reference coordinates, checks, selected pairs and [before](Evidence/BeforeBalance.jpg), [after](Evidence/Balance.jpg) and [daylight](Evidence/BalanceDay.jpg) examples are tracked. On this workstation run `python Tools/Visit/book.py` from the project root to validate the local files and rebuild the index. `node Tools/Visit/test-book.cjs` checks the controls against a mock document. The original .cs.txt mount scripts record how the saved scene was built and are not startup scripts.

## Construction and movement

- 442 mesh filters, 302,574 source triangles, 398 local LOD groups and 44 colliders across twelve roots. The 31 pier attachments, eleven underwater structures and two shore additions have collision. Small furnishings stay out of locomotion. Audit.cs.txt checked the mesh, shader, material, collider and renderer references on the new roots.
- 42 red_sim points sit at the float, work collar and heel of each of eleven lines, plus nine lenses along the First Soil exit. The existing light manager has 125 assigned points. Each new point has a Udon backing component and its matching manager entry. Wet bronze around the lighted edges also carries baked falloff in the existing mesh stream. That lets the arms and pans stay readable through the water at night. It does not add a real-time shadow pass.
- Unity PhysX returned 10,320 supported samples with zero blocked capsules across the three lanes of all eleven returns. The largest absolute deviation from the reference surface was 16.06 mm. The wider span check had 162,037 samples with zero missing floors, 110 high floor samples, 1,865 body contacts and no full query buffers. [All flagged rows](Evidence/Lanes.txt) matched the prior pass after sorting the simultaneous collider names. The test does not establish that all those contacts are intended.
- Mechanisms.cs.txt checked the travel and return of six [reader settings](Evidence/Reader.tsv), 1,587 finite rig values and the active non-trigger mesh colliders. It found zero missing meshes or empty collider bounds. Motion comfort and networked play still require a visit.

## Desktop timing and limits

Three local preview runs with the existing 1920 × 1080, 4× MSAA course. Each run staged the production grouping, checked light clustering on 22,244 renders with zero fallbacks, restored meshes and visibility and left the editor scene clean. These use the project's render and readback timing method. They do not predict full VRChat or headset frame times.

|Pass|Weighted mean|Location means below 5 ms|Steady interval p95|Steady intervals at least 5 ms|
|---|---:|---:|---:|---:|
|[Private v5 basis](../SurfaceReview/Evidence/Timing.txt)|4.162 ms|121/124|5.099 ms|4,937/59,130|
|[New places before lamp spill](Evidence/BeforeSpill.txt)|4.206 ms|120/124|5.155 ms|7,394/59,130|
|[Final local pass](Evidence/Timing.txt)|4.208 ms|121/124|5.214 ms|7,130/59,130|

The full weighting includes all 62,388 timed renders per pass. The steady statistic omits the first interval and the last two intervals of each turn according to the existing audit. The final mean was 0.046 ms above the v5 basis. The 0.003 ms gap between the two local passes is too small to attribute to the shader. [ReverseCrest, Pier and Backwash](Evidence/Areas.tsv) averaged 5.083, 5.033 and 5.004 ms. 1,010 of 1,086 individual turns averaged under 5 ms, with the slowest at 7.326 ms on the third Lark sweep. The longest steady interval was 45.88 ms.

The three course scripts use [the same source](Course/East.cs.txt) with East replaced only in the two output paths by SlipA, SlipB and SlipC. Run `python Tools/Visit/Course/audit.py SlipA SlipB SlipC` from Nightjar to recheck the local recordings. [Motion summaries](Evidence/Motions.tsv) and individual turn records are in Evidence.

The last known uploaded Windows bundle was 595,513,530 bytes. No new upload or bundle export was made for this local continuation. Its exact size against the 1 GB limit is unmeasured. Before the next release, check the size, stereo at the rail and market, seated reach around the new shelves, LOD thresholds on approach, the standing trolley ride, and swim down and back at night with another player. In particular try climbing onto the new First Soil slip at different avatar heights.

