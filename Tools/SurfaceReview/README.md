# The Keelhouse · Second visit

See [Cor’s creative brief](Direction.md) for the principles behind this build. The sections below follow the work in order. Earlier open questions are recorded alongside their initial tests. See the closing sections for the release and headset checks.

## Working order

- [x] **Stable surfaces.** Detect overlap within combined meshes and across renderers, in the scene and build preview. Identify which faces can appear together. Trace repeated problems to the source, then measure changes. Do not treat every overlap as a visible bug.
- [x] **Distance.** Compare the same view on both sides of each transition. Protect White Forest openings, horn profiles, bridge spans and cable supports. Revisit the covered promenade with fixed feet and changing gaze to isolate the apparent rotation of its planks.
- [x] **Footing.** Walk through the shell bridge without flying. Check the horn platform to its visible rim, gaps in the rails, switchbacks, relief maps and return routes. Resolve bouncing in lifts, confusing bell controls and station access.
- [x] **Discovery.** Follow the rope to a visible load, the instrument trace to a real event and the fabric of each shell to a distinct use. Bring the writing, history and a discoverable translation tool together. Model joints and lived-in objects at hand height. Preserve the depth surprise through a submerged observation point, match night lighting and extend the score and sound sources.
- [x] **Proof.** Compare before and after images and grade independent examples. Repeat the desktop course in Tools/Fifth. Record cost and size changes, remaining VR checks and any licensed sources. Only update the existing VRChat world on Cor’s explicit authorization after local tests.

## Playback samples

Use the original clock of [Towing Song](https://www.twitch.tv/videos/2962663559). The full 54-cue review is local to the recording in Exports/Named/World hop feedback.md. Time labels identify the reported views. Verify the actual surfaces in Unity.

| Development cases | Independent checks |
| --- | --- |
| Market approach 1:36:24, stall 1:37:36 | Shop 1:49:29, landing 2:12:37 |
| Clock canopy and steps 1:59:44 | Exterior drain 2:33:36, shell machinery 3:17:33 |
| White Forest 1:41:50, horn approach 2:35:52 | Exterior crossing 2:29:42, suspended shells 3:08:11 |

Keep the second column out of tuning. Test the same detectors on the whole ship. Inspect pairs of deliberate opposite windings from KeelSolids separately from same-facing overlaps. Repairs must preserve walking and collision geometry, material boundaries and the visible outline.


## Reproduce the offline survey

From Nightjar use Python 3 with NumPy and the .NET 10 SDK. Run locally without Unity. No scene assets are rewritten.

```powershell
python Tools/SurfaceReview/inventory.py --refresh
python Tools/SurfaceReview/extract.py
dotnet run -c Release --project Tools/SurfaceReview -- world Tools/SurfaceReview/Output
python Tools/SurfaceReview/summarize.py
```

Running the .NET program without arguments exercises the geometry tests. An optional third argument after the output path limits the scan to pairs where at least one renderer path contains that string. For example, use `Market`, then run the summary with `focus.tsv`. The separate two-argument mode accepts an earlier survey file such as Tools/Seventh/Output/FarForms.bin and a new TSV output file. This mode compares faces only within each individual local mesh.

The inventory tracks serialized active mesh renderers and distance-controlled alternatives, including separate subassets. The offline pass reconstructs transforms and indexes Unity box primitives with synthetic triangle IDs. It excludes distinct levels of a single native LOD group and the corresponding near and far members of a single KeelDistance slot. Different groups may be flagged even when no camera would see both. Check that result in the build preview. Prefab overrides, animated poses, shader displacement, generated geometry, actual visibility and hardware depth precision require additional checks.

Each bounding hierarchy is tested against itself and potentially overlapping neighbours. Candidate normals must satisfy cos² ≥ 0.999999. The common footprint must exceed 0.00001 m². Its maximum separation from the second plane must be at most 0.5 mm. Exact in the report means below 0.0001 mm. These are inspection thresholds. The largest same-facing hit per renderer pair supplies the point and face indices, falling back to the opposite-facing hit if necessary. Area summaries exclude peaks smaller than 1 cm². The summary counts all same-facing pairs in each qualifying renderer pair. Keep opposite-facing surfaces separate and never delete both faces merely because they match.

The remaining cases include nearly coplanar surfaces at greater separation viewed from far away, and moving pieces sharing depth only at certain times. A hit can be concealed or have indistinguishable material on both sides. A clean result alone cannot certify a scene.

## Distance pass 1

The world-hop checkpoint is `e302ec60`. The new editor table preserves the original coarse indices, then appends original triangles only for fully dropped, disconnected pieces. The component search welds exact positions across split normals and UVs. The first trial selects spans at least 12 local units long or with a bounding rectangle of at least 36 square local units. This admits narrow supports and broad panels. Scale, visibility, transition timing, partially collapsed components and actual projected loss still need checking.

Run after the survey, with meshoptimizer 0.25.0 installed in Tools/Seventh/Output as for the original reduction. The generated cache stays in Output. The reproducible build input is Connected.indices.gz. The original table remains under Tools/Seventh.

```powershell
python Tools/SurfaceReview/distance.py
node Tools/SurfaceReview/refine.cjs islands 12
python Tools/SurfaceReview/restore.py
python Tools/SurfaceReview/compare.py
```

The packer validates every restored triangle against source positions and indices and reopens its output. [Orthographic mesh comparisons](Output/comparison.html) include the East Lock profile (412 to 424 triangles), the horn frames (654 to 668), the bronze supports (50 to 234) and a case where small timber still disappears. The revised table changed 732 of 2,627 entries, adding 110,156 triangles across those entries. A renderer can use a shape more than once or never select its replacement. These totals cannot predict GPU cost. The 35 unmatched shapes stay unchanged. Verify with the actual preview before deciding which changes to retain.

## Cases observed in the serialized working scene

- The Undermarket, Along the open palms deck and Port Dry 234 deck. Renderer IDs 471770451 and 1671877454 have four pairs of same-facing faces at an identical elevation of 68.588 m. The largest intersection is 6.29 m². These are in separate distance slots 50 and 24. Keep one continuous landing when either or both switch.
- First Soil, Pontoons and Work tables. IDs 1209288205 and 1815824930 share slot 295 and a common LOD. Their long vertical faces coincide at x = 647. Check water occlusion before prioritizing.
- Lockwater, Yera. Renderer 1327129253 has intersecting diagonal members with flush faces. The same pattern is present in the authored secondary renderer 970397494. The two levels were tested separately.

## First floor repair

The offline scene scan evaluated 540,573 candidate combinations, excluding 41,686 mutually exclusive pairs. It covered 19,090 renderers with 53,643,844 triangle instances, including distance alternatives. It found 17,060 renderer combinations with at least one candidate (including opposing faces). Of those, 1,283 had a same-facing result between different primary renderers. Run `python Tools/SurfaceReview/joints.py` for a conservative horizontal shortlist. Its initial 364 entries require inspection. The report includes only peak intersections and does not prove visibility.

Five Windward feeds into the REEF, DRAFT, POOLS, CLAY and BELL passages used a 1.1 m overlap across their full 6.1 m width. Their top edges now meet exactly. The underside continues 25 mm into the receiving sill to keep the hidden caps off the same plane. This is reflected in both the serialized geometry and the Span generator. The deck assets remain shared with their original MeshColliders.

The before/after test reads the source vertices of each feed paired with its passage. There were ten same-facing intersections. Ending the whole profile flat would introduce 55 opposite-facing contact pairs. With the bearing, all 600 triangles across the five pairs retest with zero intersections in either direction. This test is confined to the passage ends. The opposite entrance at POOLS joins an oblique arterial and remains open for review. Walk these joins in Unity, check the trim and inspect each transition to the quarter meshes. The baseline in Output still reflects the original scene until the next extraction.

Remaining limitations include 51 explicit renderers with incomplete offline parent chains, asset replacements performed by the build, and the difference between a topology comparison and a VRChat frame. No claims about current build speed or in-headset comfort follow from this survey.

## Landing tests in the editor

Run `fit_landings.py` with NumPy and the pre-repair survey, after `abut.py`. Use `--apply` after reviewing the dry run. The receiving shapes at Port Dry 234 and POOLS are oblique. Kite bridge and Paper stair share a vertical landing edge. The starter plate under the Loft ramp is recessed to meet the floor at the foot of the climb. The three independent smoothed grades share the corrected end coordinates while retaining their ascent profiles. In 1,353 triangles there were 13 hits involving these five approaches before fitting, then zero. Fourteen same-facing and ten opposing pairs within the receiving geometry remain separate candidates.

Use `Inspect.cs.txt` via the local Unity editor with Output/inspect.tsv containing label, camera XYZ, target XYZ and vertical FOV separated by tabs. Views in Output include palms0, palms1, mill1 and pools1 with suffix b for the fitted versions, plus paper1b, loft1b and palmseye. The open palms lamp stands in the through route and several rails are left cantilevered. These are still pending.

Unity may leave empty MeshCollider bounds after a forced import. Confirm the bounds of all active colliders using each reimported asset, including sibling subassets. Refresh stale colliders by toggling enabled off and back on, then call Physics.SyncTransforms and verify the scene is clean. The grade reimport affected 74 of 74 active bounds in this session. All 74 were restored. The standalone floor test `CheckFloors.cs.txt` casts a grid of 19 across by 21 along each join. In the editor, all 1,995 probes found a floor with peak height error 0.02 mm after corrections. These checks cover only the five selected seams and do not test head clearance, lateral motion, or in-client locomotion.

## Terminal rail and lamp pass

Run `fit_frames.py` on the unmodified frame files with the same pre-repair survey, before and then with `--apply`. The script requires exact source meshes and verifies the axis transforms, serialized subasset IDs, channels and triangle winding. It compares overlap IDs across each affected mesh independently. Cross-mesh contacts, release processing and the existing background of 1,169 same-facing pairs in those meshes need separate assessment.

The angle at the Undermarket is carried through the stringers, posts and double rails. The former island lamp is now the junction post at the deep end of the flare in the local, Horizon and Quarter meshes. Both Moth House approaches and the five Windward ends have cast shoes, terminal posts and brass ferrules, simplified at distance. The arterial end at POOLS follows its actual skew. The combined 27 meshes in 21 files gained 1,248 triangles summed across all levels. No additional within-mesh overlap pairs were detected. All eight affected active collider bounds were refreshed. Unity captures palmseyer, lampcorner, mill1br, paper1br, reefr and pools1br were inspected and all 1,995 floor samples passed again. Some shadow strips on the mill platform remain past the new post positions in editor renders. Check lighting in the release preview.

## Visual clipping and collision checks

Visual clipping is a separate workstream. Include implausible structural and furnishing intersections even where they do not block the player. Review route and off-route cases, intentional bearing connections, and moving assemblies separately.

1. Run `extract.py --current` with a current inventory. To update only known mesh edits after this, append `--changed` and each changed renderer asset path. This variant reuses other meshes, so it is only for a known unchanged scene and inventory. Re-extract for a final check.
2. Run `lanes.py` then `dotnet run -c Release --project Tools/SurfaceReview -- lanes Tools/SurfaceReview/Output/current`. This clips primary triangles against three 46 cm wide corridors on recognizable spans, 22 cm to 184 cm above the actual tessellated deck. Check visual-lanes.tsv. The two halves follow the deck diagonal. A result is an intersection interval, not a verdict on whether the geometry belongs there.
3. Run Lanes.cs.txt in the clean Unity editor to sample the same lines with floor rays and body capsules. The output includes differences greater than 75 mm and all contacts. Unpowered lift gates, props on large platforms and some underwater lanes may be intentional. Neither query certifies all stairs or entrances. Loose, complicated and non-Span meshes require separate checks.
4. The first sweep covered 98 mesh instances and 16.3 km of centre lines, split across 3,408 half runs including side lanes. At 162,037 samples Unity found no missing floor greater than 16 cm, 130 high floor readings and 2,157 contacts, with no hit-buffer truncation. The independent geometry sweep found 317 route segment and mesh pairs.

### Whistling Road

Use bore.py --survey on the original files, then dry-run and finally --apply once. Six files carry four rendered groups, two with independent collision assets. Sixteen steel liners and copper returns continue the roadway through obstructions on eight of ten crossings. Each uses the long span's actual slope. All cut triangles are partitioned with a local area check, then each bore is tested again with a 5.3 m clearance width. The test covers the long runs, skipping 4 m at the ends. The lamps and handrails remain where they were. The visible source meshes gained 7,558 triangles across the four groups.

After reimport and collider refresh the same 292 Whistling Road physics contacts were clear. All 29 visual pairs disappeared. The full suite still flags 1,865 contact samples, 110 high readings and 288 visual pairs elsewhere. Zero low readings and zero full buffers. The direct Unity captures in Output are reed, rain, wind, voice and vault, with suffix b for the result. These are editor checks. Assess the generated build levels separately.

| Reed Beds before | After |
| --- | --- |
| ![Beam across the road](Evidence/reed.jpg) | ![Steel sleeve through the web](Evidence/reedb.jpg) |
| ![Pipe shoe through the Lung crossing](Evidence/wind.jpg) | ![The same view through the new opening](Evidence/windb.jpg) |

## Covered faces and the first production preview

Run InventoryMaterials.cs.txt to check rigid shader and motion flags. Run compact.py after a fresh current survey and run the cover command against that same folder. Copy the checked Covered.indices.gz into this directory. The contact solver works independently on original and reduced index buffers. Overlap tests use local coordinates. A removed face must lie within a union of retained larger faces of the same winding to within 0.0000001 m of the same plane. Opposing faces, partial coverage, unrecognized materials, wind-deformed pieces and changed geometry remain intact. KeelSolids consumes masks on temporary build meshes. It retains two-sided rendering unless a separate convexity proof permits culling.

- The source scan found 127,552 covered triangles in 2,264 meshes. Removing them resolves 229,545 of 1,226,854 same-facing pairs there. For the reduced buffers it found 26,040 covered triangles and resolves 32,528 of 82,538 pairs. Some meshes occur in both sets. These are geometric candidates, not a count of visible defects.
- Unity actually removed 100,547 covered triangles in 1,784 variants after production filtering, packing and section splits. KeelDistant processed 2,617 meshes on 3,555 filters with 6,141,544 input and 2,388,296 selected triangles. The added road portals changed the 41 split sources to 199 sections. The preview checks index conservation before applying the surface filter.
- Run preview.py to prepare the temporary editor script based on Tools/Fifth. Twelve camera pairs in Evidence/Switches.tsv passed a foreground contribution test on both sides of their LOD boundary. See pair1, pair5 and pair9. The primary outlines are present in the captures. White Forest fine branches and shelves still change. Probe counts are sampled visible pixels affected by the target, not an image similarity score.
- Run timing.py for an independent copy of the existing Fifth benchmark, run the generated East.cs.txt via the editor, then run Output/audit.py East. First local pass (Evidence/FirstTiming.tsv) had a weighted mean of 4.226 ms over 20,796 timed renders. 119/124 areas, 259/274 motions and 330/362 turns below 5 ms on average. Arc, ReverseReef, Backwash, Rain and Pier were over. There were large stalls, including a 220.30 ms interior interval. No samples excluded from means. Compared with the original three-pass mean of 4.043 ms this needs a repeat under stable load. All 533 ranges applied, scene clean, original streams, renderer state and undo group restored. No VRChat export in this test.

## Fitting partial contacts

The cover command also generates Panels.indices.gz from the same independent source and reduced surveys. Copy both files. A candidate is clipped only on exactly matching axis planes of the same orientation. The larger owner remains, or transfers to an even larger triangle in the same plane. Small edits are rejected where the residual footprint is expensive or unsafe. The checks include coverage, reversed winding, overlapping occluders, residual winding and float rounding of the Unity vertices. The build copy interpolates existing streams and omits unsupported formats or index overflows. Inspect the new edges with the visible light and material. These recipes do not move source colliders.

The first partial preview fitted 66,891 triangles with 83,940 additional triangles and 198,362 additional vertices before culling. The same 100,547 covered faces came out. See Evidence/details.jpg. This result predates enabling rigid ropewalk and cloth surfaces. Cloth nets and the animated rope sample are excluded. An apparent 41 cm jump in Gallery LOOM 0 was measured relative to the hidden sloping deck. The actual floor runs level over the corbel, then descends on its saddle. Adjacent samples at 31 cm intervals change by at most 9.6 cm, with no abrupt 41 cm step.

## Long Splice

The raised crossing in the 02:20:43 VOD still had a crosspiece over the high roller cutting through three strands. The same ropes also intersected guide pins below. Run comb.py against the archived survey before applying once. It refits 86 supports in each of the two authored levels. Separate bearing cheeks leave space over the rollers. Narrow reeds separate three feed lines before the laying top and a wide saddle receives the braided length beyond. Source generation is updated too. Unity refreshed all four affected colliders. The same before and after camera returned the saddle height rather than the central pin, and a ray through the high roller cleared the former obstruction.

![Crossing, loose strands and laid strands, before and after](Evidence/cableProof.jpg)

## First assembly

Programs.cs.txt creates any missing Udon program assets for the reader and the rigging. Install.cs.txt applies all seven generators to an open, clean editor session. Check Output/Install.txt before Save.cs.txt. The first scene install compiled 49 Udon scripts, checked 8 new machinery and reader behaviours, and saved with no missing meshes. The three horns passed 7,500 wall tests over 25 positions, including the gallery sill and bridge. The caisson descent passed 117 walkability probes and two station exits. The listening system now holds 151 sources. Evidence/visNew.jpg and visSea.jpg show the first scene inspection before the night lighting and motion review. See the individual tool folders for other offline evidence. The controlling source after integration lives in Assets/Editor/Nightjar and Assets/Nightjar/Keelhouse.

## Night visit and east descent

Watches.cs.txt uses the two actual Daywatch phases with the cameras in Rooms.tsv. The submerged room now uses eleven light sources at the lamps, a local dry interior and shaded glass. The cable sample starts with its carriage extended. The earlier scene had already wound up the rope. No new external textures or recordings were used.

![The caisson and bench before and after](Evidence/lights2.jpg)

WalkShells.cs.txt calls the original Catmull-Rom path code for the two entries, suspended crossing, nursery, Orchard, descent and loom. Sampling straight through the waypoint chords gave false gaps. The full descent really was blocked in both directions. Run spat.py on the original inlet and its authored low tier. The bore is through the double wall and the same near mesh is used for physics. It removes wall triangles locally and connects the cut boundary to a rolled inner lip. Saddles.cs.txt installs six contoured, collidable thresholds in the existing scene. They are computed from the actual slopes on both sides. Run bench.py after the initial inventory to shorten both drafting surfaces and their supports in all five representations. Each Python mesh repair runs dry without --apply.

The new editor walk covered 23,628 positions in three lanes, including both side lines 72 cm from the middle. Zero lost floors, zero rises above 148 mm, zero capsule contacts. This is a geometrical test of the named routes. The large initial survey had other contacts in furnished rooms, on broad spans and at gates. It is not an all-world guarantee.

![Mouth of the living bank](Evidence/spatProof.jpg)

## Coast archive and derrick

See ArchiveCradles.cs. Use FitCradles(false) on the previous saved set before FitCradles(true). It locates the original girders even in welded assets via their exact corners, then follows earlier face subdivisions. There are 53 bracket stations across ten bays and 21 mesh variants. The new trusses put the outboard load under the walkway and return to the railway below the casts. Soffit.cs.txt also seats the tops against the underside of the changing grade. Compare MapsBefore.jpg and JointsFinal.jpg. The line past the chart faces was physically open before the visual repair too.

![Refitted desk and the raised walk](Evidence/JointsFinal.jpg)

The first production mesh survey includes paired reverse windings, the restored distant profiles, proxy replacements and transient sections. Snapshot.cs.txt uses source geometry for static batch members to avoid counting every neighbour in each combined mesh. Of 539,706 candidate combinations, 41,628 were excluded as mutually exclusive. 16,653 had a contact within tolerance in either direction. This is a screening result. Internal surfaces, same-material intersections, intentionally doubled faces and different groups that cannot simultaneously be seen from the same camera all affect it. One mesh was unreadable.

The largest same-facing peak across separate objects was 1,232.5 square metres at the caps of each Long Splice derrick. The stone ended at exactly the same plane as its external steel jacket. Run heel.py before cores.py on the original export. The first inset cleared 240 pairs in the two fine and two distant pairings. The second step addresses the remaining mast caps, boom cheeks and roller runners. The smaller trim is retained on the visible side. The build uses the saved meshes, and its digest checks skip old recipes if a source changes.

## Runtime geometry and motion checks

Final in-editor production preview before the upload uses 10,779 mesh variants representing 52,271,129 triangles across 19,558 readable instances and all levels. This is not an on-screen count. The final gate-only test in Evidence/TowFinal.tsv leaves 34 same-facing pairs within the original housing, down from 223 in the intermediate check including adjacent pieces. No remaining matched faces between the gate and another renderer in that test.

Run preview.py, then Output/snapshot.cs.txt and Output/yaw.cs.txt. Those generate large local files including two geometry inventories. Each of the 12 monitored transitions was taken from either side of the actual threshold in the build preview. See Evidence/Cuts.tsv. The White Forest shelf changed from 2,530 to 523 triangles at the old last switch. The medium and final levels now share one mesh at 2,530 triangles. The sampled contribution moved from 68 to 67 in the final camera pair. The old 320 to 74 sample used a different camera and is not a direct comparison.

![Twelve transition probes, selected pairs](Evidence/ShellSwitches.jpg)

![Market, shop, loom, drain, pier and enclosed crossings](Evidence/Spotchecks.jpg)

The three walkways of the Long Splice have matching stored plank axes on both the close and district-level meshes. Looking both ways at fixed feet in the production preview did not change the selected district. A forced switch kept the transverse axis. The VOD shows long boards, so this is still a headset check. Lay.shader has a backup for missing TEXCOORD3 on this deck, using 1,049 cross boards per bay. Boards.cs.txt removes the coordinates from disposable copies and compares their appearance with the authored originals.

![Turning at the same spot and forcing a switch](Evidence/YawProof.jpg)

With the deck coordinates deliberately removed from the test meshes, 15 comparisons retained the crosswise plank direction. Grain and colour varied slightly in two of the three bays. [Pixel differences](Evidence/Boards.tsv) are counts out of 42,000 sampled pixels per view.

![Long Splice with and without the authored deck coordinates](Evidence/PlankEvidence.jpg)

Mechanisms.cs.txt swept each of the six actual model functions through 356 instants using temporary transforms. All returned to their start pose and all 1,587 pen samples were finite. The same editor check found zero missing or zero-size enabled non-trigger mesh colliders. Networking, standing comfort and headset audio still need a session with people.

## Timing

From the project root, run timing.py and execute the three editor files East, South and West in Output separately. Then run python Tools/SurfaceReview/Output/audit.py East South West. The test uses the same 1080p, HDR, 4× MSAA and LOD bias 2 as Fifth. All three checks restored scene state. Every light-cluster test succeeded, with depth and desktop water active and the real-time sun shadow switch off.

Across 62,388 timed renders the weighted average was 4.162 ms versus 4.043 ms for Fifth, a cost of 0.119 ms. 121 of 124 location means, 269 of 274 distinct motions and 1,030 of 1,086 individual turns were under 5 ms. ReverseCrest averaged 5.053 ms, Backwash 5.047 and Water_Backwash 5.027. The Lark sweep included a 7.201 ms turn. The 95th percentile completion interval was 5.099 ms. Full tables in Evidence. The tiny missing-UV fallback was added after timing. The cost includes the new geometry and profile corrections. No client or headset numbers are inferred from this benchmark.

### Headset follow-up

- Ride a lift standing and walking with a second person. Look back while it changes speed, cross the sill and ring the bell. Check late joining and desync.
- Turn on the Long Splice under the yellow sails. Cross the nursery and the new cut in the inlet at different avatar heights. Check the deck at low grazing angles and the last White Forest switch at the client's own LOD bias.
- Try the six marks together, watch the rigging at both limits, listen near and away from the three instruments and check the caisson's dry transition and night visibility from the seats.

## Windows SDK build · 19 December 2026

The source checkpoint is `f910a41d` on `revision/second-visit`. The SDK refreshed the Udon synchronization settings, scene network IDs and object references during export. The resulting local scene has Git blob ID `43463fe5e6ae9de224ec90b034aa2fe7d4f81c1a`. These generated changes are separate from the authored checkpoint.

The build hook removed 106,370 covered triangles across 2,976 mesh variants. It trimmed 71,502 partial faces at a cost of 90,149 additional triangles before packing. It adjusted 3,123 detail groups and 1,520 fittings and spillways. These are whole-build counts across distance alternatives. Some overlaps and intentional contacts remain. The tests do not rule out every flicker, clipping error or obstruction.

Unity logged an intermediate build failure while serializing the scene, as it did on the previous export. The VRChat SDK completed BuildWithSignature, restored a clean scene and returned a Windows bundle matching the SDK session by path, timestamp and size. The new file is 595,513,530 bytes (567.9 MiB, up from 548.6 MiB in the previous Unity report). Its SHA-256 is `e6db4436a936e120501b3111f727e5cad0afabb7389674f325f853351faf403a`.


The authorized SDK update completed at 11:02:40 UTC. A fresh VRChat world lookup confirmed The Keelhouse on the same world ID, Windows version 4 to 5, still private and under the same owner.
