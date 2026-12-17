# Keelhouse frame budget

The target is 10 ms for a rendered frame. The local budget check is a 1920 × 1080 editor camera on D3D11 with 4× MSAA, depth texture, HDR, 18 km far plane and detail bias two. The measurements cover camera rendering only. They exclude avatars, gameplay, actual stereo projection and the rest of the client. Ten consecutive renders share one final single-pixel readback to wait for completion. Two untimed renders settle each view. Submit time can itself include stalls. It is not an isolated GPU measurement. Other studies that read back a complete image every frame have different overhead.

## First geometry pass

The saved scene has 864 native LOD groups in place of 3,263 separate groups. Near geometry remains individually referenced. The last level shows merged geometry at all distances beyond the switch. Each triangle was checked against the original in order, allowing two millimetres in anchor-local coordinates for transformed vertices. 93 more batches join fixed surfaces in identical world coordinates. Existing colliders and transforms are unchanged. Some plant transitions happen together now and can occur slightly earlier or later. Keep an eye on Rain Comb and views along the Salt Harp gardens. Groups under scripted or animated parents were excluded.

The new assets contain 957 meshes split across 14 files. These add storage for drawing efficiency. Size in the next compressed world bundle must be checked separately. These are ordinary native meshes and LOD groups. No new player scripts or far-plane changes.

## Checkpoint tools

The source is 9da0aee4 plus the editor's unrelated local serialization. Use the original scene and Tools/Tenth/Output/Before.unity snapshot for the one-time construction steps. The tools run from the Nightjar project root. The statement files run in the Unity editor connection.

1. Inventory.cs.txt exports the original groups and models. compact.py and solo.py form the proposed groups. Moving.tsv records excluded railway groups. Put a copy of it in Output.
2. Combine Group.cs.txt with Trial.cs.txt and End.cs.txt. PLAN is Compact. The first trial used STAGE Second before excluding the railway groups. SecondMesh and SecondIgnored in Output are the input to the saved pass. The installation checks the filtered plan, excludes scripted parents and verifies the original source file. Use Save instead of Trial with STAGE Install.
3. Run Route.cs.txt with STAGE Saved to check live material and LOD links and measure the saved scene. Use scene.py to verify serialized changes. It checks every near reference and all 957 distinct mesh references and excludes previously existing local differences for Git.
4. Diagnostic.cs.txt times temporary isolation controls. Those controls are never saved in the world.

## Long views and local lighting

Checkpoint d055d215 is the input to this second geometry pass. The saved levels keep the previous levels and every original renderer link. Switch positions are shared within each spatial group. Source meshes are combined with their authored materials, then reduced on a grid tied to the last transition distance. Clusters never span separate source meshes. Every part must retain at least three triangles, with at least eight for a full group. The last level still extends to zero screen height. The 1,077 new meshes have 1,021,874 vertices and 1,541,116 triangles in total. Visible totals depend on the camera. No added player code. The scene has 2,102 more disabled original detail groups. No collider, original renderer, gravity, camera or script settings were edited.

Run Count.cs.txt then ReachInventory.cs.txt on the input, preserving the initial scene as Output/Now/Before.unity. Run reach.py to make the spatial plan, then concatenate Reduce.cs.txt with TestReach.cs.txt (LOG set to LeanCost) or SaveReach.cs.txt (LOG set to Built). Run longview.py after saving to check all changed components. These construction scripts are single-use against the input snapshot. CheckReach.cs.txt with STAGE set to a new directory name validates the saved levels and captures the 25 views. Run report(stage) with the same name. Longview.tsv is the recorded checkpoint with six timed blocks per view.

KeelLocal.cginc optimizes the unclustered point-light loop for six Nightjar shaders on D3D11. The clustered path still calls the installed Light Volumes function. Verify the range storage and helper signatures when upgrading red.sim.lightvolumes from 3.0.1. Lamp.cs.txt and Mask.hlsl.txt are the pre-install lighting experiment. For that test 24 views had zero pixels differing by more than 12 codes on any channel. Bank had one. The gains in that unclustered editor test may not transfer to a clustered client.

Inspect the planting in Rain Comb, the elevated Fleece crossing, tree silhouettes and distant railings in stereo. The worst paired visual difference in the geometry test was at Rain, with 26,311 pixels over 12 codes and 2,780 over 48 out of 2,073,600 pixels. Check the next compressed build size before uploading. The larger geometry file sizes in Git are uncompressed Unity text serialization.

## Desktop water checkpoint

The 42 level pools still use the shared capture. Six opaque surfaces use the desktop sea variant without refraction grabs. Eight flowing surfaces share their own capture after the pools. All three variants use the desktop Mochie forward passes. The original package shader remains on one inactive material. KeelWet.cginc uses the same conservative range tests as the custom surfaces for the unclustered additive path. The installed clustered lighting function still handles clustered cameras.

Use water.py shaders against 746beed0 and the installed Mochie package. Import KeelWet.cginc and the three shaders before running water.py materials. The script changes only shader identifiers and preserves local water map bake fields. Run water.py check then WaterCheck.cs.txt. WaterTrial.cs.txt is the temporary pre-install experiment. Use Shore.tsv for the extra surface and submerged views. Across the 36 image pairs, the maximum channel difference was two out of 255. Overlapping streams, both eyes, underwater transitions and the full day cycle still need client testing.

Tide.tsv is the saved second water pass. Comparison.tsv uses the earlier sample from before both geometry passes as its starting point. The initial pass used four alternating ten-render blocks per view, and the current pass used six timed blocks after one extra warm-up block. These are separate editor runs. The earlier and current values should not be read as a per-frame guarantee. Run gallery.py with the local captures to package the offline comparison.

## Static transitions

The input is 0b262921. Profile.tsv is the saved pass. Comparison.tsv now compares the original four blocks with this latest checkpoint. The route median was 8.671 ms, with 20 of 25 medians passing and 15 of 25 passing all six timed blocks. Salt Harp, Lark, West, Sound and Start were still above budget. Check moving approaches to the white trees and gardens in stereo, especially at lower client detail settings.

For a historical replay on the input snapshot, use Count.cs.txt with Output/TideCost and retain a copy of the input scene there as Before.unity. Append TransitionTest.cs.txt to Transitions.cs.txt with RUN set to Cut. After checking changes use SaveTransitions.cs.txt as the suffix instead and verify the result with transitions.py. This accepts only changes to the recorded screen height thresholds. It verifies that the final levels remain visible and the renderer links are unchanged. The largest image change in the paired test was 43,992 pixels above 12 codes per channel in the Bank view, with 5,669 above 48.

## Static batch flags

The 790aae3f scene was used for BatchTrial.cs.txt. The editor simulation uses temporary copies of the selected immobile far meshes, grouped with StaticBatchingUtility.Combine and checked against the original renderers. SaveBatch.cs.txt applies only BatchingStatic flags to those 1,370 source objects (1,409,580 vertices). No combined meshes from that simulation were saved. In the corresponding image comparison only one Rain pixel differed by more than 12 channel values and none exceeded 48. A larger selection of 3,090 pieces with 3.4 million vertices did not give a consistent benefit.

Use the same scene snapshot as Output/Sight/Before.unity, plus the JoinedList.tsv from BatchTrial, to run batch_flags.py. The visibility experiment tried only existing opaque walls, roof and piers. It increased costs and was reverted. The resulting scene was identical to the input snapshot before setting the batch flags.

BatchModel.cs.txt reruns the route after setting the flags, using temporary copies of the flagged meshes to simulate build batching. BuildModel.tsv is separate from editor-only results because build grouping and client workload can differ. The simulation reached a 10 ms median in 20 of 25 views. The slowest median was 10.85 ms. Check size and peak memory on the next Windows build before uploading. No occlusion data or runtime scripts were added.

## Wider route and clustered lighting

On 7771be04 run Rails.cs.txt and traverse.py to rebuild Traverse.tsv. This adds the reverse of each main camera, 34 fixed samples from the three railway paths, 11 water views and 16 Railspan views. The railway samples do not run the vehicles or their scripts. Use the recorded JoinedList.tsv for the batching guard. Traverse.cs.txt tests all 111 cameras with simulated batching, writes captures, and uses the ordinary editor lighting path. There were 91 passing medians, 84 cameras with all four block averages within budget, and all 34 rail samples passed by median. The slowest median was 11.69 ms looking back into the homes.

LightVolumeClusteringPreview resets clustering on ordinary editor cameras. Grid.cs.txt directly invokes the installed manager during pre-cull for a paired test of 18 hard views. It counts the accepted grid renders and restores the preview. There were no fallback frames among 1,116 requests. Four view medians passed with fallback lighting and 15 with the authored grid. The largest channel difference was four out of 255. This changes the test harness only. The world already had clustering enabled.

Turns.cs.txt sweeps from −9° to +9° in ten renders. Of the same 18 views, 13 passed by median and eight passed all four blocks using the authored grid. Both alternatives passed 13 medians. Density 0.6 and 48 slices were retained. Run sweep.py after all three captures to regenerate the timing tables. Isolation.cs.txt separately times temporary resolution, depth and MSAA controls. Orbit.cs.txt is a visibility recorder using the editor diagnostic shader. It reports submitted renderers and triangle counts before batching, including objects behind other surfaces. All camera scripts require a saved Keelhouse scene, no build in progress and edit mode.

## Projected finishes

Axial.cs.txt is a paired temporary shader experiment on 9275ee9a. Copy the optimized KeelSurface.cginc to Output/Finish.hlsl.txt before replaying on that snapshot. The variant skips the fine layer beyond its existing fade endpoint and skips projections with zero weight. Derivatives are taken before the branches so neighbouring pixels retain consistent texture filtering. The original projection follows the vehicle in motion.

Run paired.py for AxialTimes.tsv. In this test 15 of 18 difficult turning views passed by median and ten passed all seven blocks, up from 14 and eight respectively. The median across views changed from 9.71 to 9.67 ms. At this scale timings fluctuate, so use the per-view results with caution. Only two pixels across 111 stationary image pairs exceeded 12 codes on any channel, neither by more than 48. The installed shaders compiled without warnings in D3D11.

## Turning through the full route

Run Sweep.cs.txt on 57916bfa followed by python -B Tools/Tenth/turning.py from Nightjar. This uses the installed shaders, the 1,370 simulated batch members and the authored clustering grid. The camera moves in two-degree increments within each block. The warm-up block and screen captures are excluded. All 6,771 grid requests succeeded. SweepTimes.tsv records the results. The interactive gallery in Concepts/Keelhouse/Turning pairs each centre view with its four ten-render averages. The median across 111 view medians was 6.50 ms. Eight medians missed budget and 19 views had at least one block above 10 ms. The highest block average was 12.49 ms at ReverseCrest.

Reverted experiments used temporary editor objects only. A further 459 distant meshes reduced geometry but increased CPU cost at Harp and Lark. A single shared water grab changed 54,955 pixels by more than 12 codes at Backwash. A combined cluster and range loop and reordered opaque queues failed to improve the worst views consistently. Use the same editor setup for comparisons. No VRChat build or headset timing is represented in these numbers.

A separate experiment adjusted 2,276 existing static transitions. It changed 47,361 pixels above 12 channel values at Ivory. Bank improved, but the Harp and Lark results got worse and the controls were noisy. Those threshold changes were discarded.

## Runtime controllers

The camera-only tests exclude Udon. The controller tests below measure redundant operations and compare motion and palette values. They cannot establish headset frame times. The scene inventory found 32 moving cars on three railway controllers, 13 paired lifts and 57 Daywatch slots. No changes were made to the scene or route data in this pass.

Use Behaviour.cs.txt to check the active inventory. From Nightjar run python -B Tools/Tenth/rail_replay.py Before then run the generated Output/Replay.cs.txt in the editor. Repeat with After and run rail_checks.py. Before extracts the sampling code at ae92ad54. After uses the working source. Each run steps all three real schedules at 40 Hz including additional discontinuities and stationary intervals. The replay uses temporary transforms and synthetic feet and seating inputs. It records the requested movement instead of teleporting a player. Audio and gates are measured at the requested values, with zero starting gate offsets verified against the scene. No actual VR tracking, station callbacks or network sync are exercised.

The 110,800 replay frames yielded matching checksums per line for cars, rotation, gate travel, motor values, station hands and rider movement. RailChecks.tsv records the totals. Car transform writes dropped from 1,220,800 to 990,269, heading chord evaluations from 1,072,730 to 539,578, each motor parameter from 1,220,800 to 340,209, and gate writes from 315,647 to 48,499.

ClockReplay.cs.txt checks every lift at 10 ms intervals over a complete cycle plus 30 samples, and samples the palette every 180 ms for a two-hour day. All 56,383 skipped lift evaluations out of 256,790 had identical rise, speed, open fraction and heading. The palette was identical at the 2,984 omitted evaluations out of 5,001. This eliminates 170,088 repeated water property block updates in that cycle. Daylight transitions still update all slots together. The sky, moon positions, clock and lighting directions keep updating.

After Unity reloads and UdonSharp compiles, Programs.cs.txt checks the linked bytecode. For this pass the counterlift, railway and sky programs had 5,764, 24,124 and 8,644 bytecode bytes respectively. Test boarding during dwell, moving cars in VR, the practice return bends, shadows through dusk and all water transitions in a future client run.

## Last level refit

Input 8bddeebf. The 681 revised models occupy only the last detail level. Their source, transition distances, materials, transforms and collider meshes are unchanged. The other 396 models in these ten assets are byte identical. The Needle, Tidal ivory, Gantry, Granite, Keel, mossy_rock and Indigo were excluded after a wider trial changed too many silhouettes. Total last-level geometry in these files went from 1,541,116 to 913,554 triangles. File sizes from disk are uncompressed Unity text, independent of the download size.

For historical reproduction use a clean copy of the input with the original working scene. Run ReachFit.cs.txt and compare Output/ReachFitMeshes.tsv with ReachFitMeshes.tsv before continuing. Use fit_backup.py before SaveFit.cs.txt. SaveFit verifies the inputs, one-use meshes and collider exclusions before updating the ten assets. Run fit_check.py to verify serialized mesh identity, counts and the SHA-256 of each source. The editor steps write their raw results to Output. Run measure('ReachFit',5,21) from paired.py for the timing table. Never reapply the save step to the optimized files.

The test improved 65 of 105 paired ten-render blocks. The median paired difference was -0.077 ms. Across 111 image pairs 81,719 pixels changed above 12 codes per channel and 9,645 above 48. Check the second railway line at samples 7 and 8 in stereo. Run Refit.cs.txt on the saved assets and python -B Tools/Tenth/turning.py --refit to regenerate the gallery. The simulated static batch membership matched JoinedList.tsv, all 6,771 cluster requests succeeded, and the scene remained clean. 103 of 111 medians and 91 of 111 sets of four block averages passed. The median across views was 6.33 ms. The improvement is small compared with the variation between runs. This test still misses the 10 ms goal.

## Sightline costs at 3f8019d1

Run Sightlines.cs.txt with the source scene and then sightlines.py after the Refit run. Repackage with turning.py --refit. The replacement shader stamps individual renderer IDs at the centre of each turn. These counts describe selected geometry, including occluded triangles. The actual draw count depends on batching and the passes in each shader. The submission times come from the regular turning blocks and include any stalls. Across 111 views the renderer count correlated with median submission time (0.988) and triangle count with median total time (0.962). These are associations, not isolated GPU timings.

GeometryTrials.tsv compares four rejected experiments, each with five paired blocks of ten turns at 23 viewpoints. The raw controls and single-use scripts are in the local Output directory. geometry_trials.py summarizes the paired blocks. All temporary remappings were restored. The 111 image checks per experiment use the maximum absolute difference in an RGB channel above 12 codes out of 255.

| Trial | Change tested | Faster blocks out of 115 | Median paired change | Changed pixels across 111 pairs |
|---|---|---|---|---|
| Solid | Batch another 442 fixed meshes | 26 | +0.3463 ms | 249 |
| Union | Join 1,095 distant pieces in 390 neighbourhood groups | 81 | -0.0817 ms | 198,100 |
| Tight | Limit grouping to 277 groups and retain more near detail | 60 | -0.0184 ms | 132,152 |
| Span | Add a longer range to 87 heavy pieces | 69 | -0.0506 ms | 15,750 |

Solid regressed several views. Union changed the appearance at Rain and Rail2_1. Tight and Span had small gains relative to the timing variation with mixed results at Harp and West. All four used the same simulated static batching on the input. A new build could batch the changed objects differently.

## Quarters

The local distance controller on the Keelhouse - Quarters root exchanges sets of fixed renderers for 533 distant meshes. The source scene remains visible when no player is present. The original objects, LOD groups, cameras, scripts, collision and lighting remain in place. A single group switches per frame with at most 48 source renderers. Travel back toward an area uses the inner radius. Outward travel uses an additional 64 m of hysteresis. After moving at least 8 m the controller scans 12 groups per frame. A position jump of over 200 m prioritizes restoring detail and scans up to 32 groups at once. A player arriving abruptly may briefly see a coarser version before local detail returns. Changes are local to each viewer and based on player position. A remote camera far from its operator can see the operator's distant detail level.

The 3,129 source meshes at the last detail level and independent static meshes total 3,589,988 triangles. Their grouped representations use 1,840,321 triangles and 1,694,373 vertices. These additional buffers occupy memory even when inactive. Neither these asset sizes nor the Git LFS file sizes establish the compressed client size. Check the next local client build. When modifying any linked model, regenerate the relevant distant group or temporarily disable the Quarters root before starting play. Keep all original renderers enabled in edit mode. The originally enabled LOD geometry is the fallback.

### Construction and validation

The input to this checkpoint was 861674b8 plus the local editor serialization. The one-time construction scripts operate on the matching snapshot under Output/Study. Use quarter_inputs.py and Sightlines.cs.txt to capture the inputs before any scene changes. Quarters.cs.txt is the bounded temporary test. Use PrepareQuarters.cs.txt after KeelDistance.cs imports and let UdonSharp finish compiling. SaveQuarters.cs.txt requires identical trial records and program bytecode. It is a one-time step that refuses to replace existing assets. Don't run it again in the saved world. QuartersMeshes.tsv records the actual input indices, mesh sizes, radius, material, centre and number of links. Scene hierarchy order and Unity's floating point bounds affect this plan. Rerun the trial and check the images when changing either.

The disk check in quarters_check.py verifies the original scene snapshot, all 533 mesh IDs, 13,651 renderer links including 51 prefab source IDs, the two versions of each binding in the UdonSharp and Udon components, and a single extra scene root. The final scene had exactly one change to an existing YAML record, the additional entry at the end of the root list. This includes restoration of the 123 LOD bounds that Unity recomputed during an earlier temporary group trial. The Git checkpoint leaves the previous local prefab, lighting and Udon serialization out of the commit.

### Timings and limits

The paired trial improved 122 of 130 blocks across 26 views. The median paired difference was -0.60 ms. Across 111 image pairs, 57,807 pixels changed by more than 12 channel values and 5,111 by more than 48. Inspect Rain, Reef and Rail2_7 in stereo. In the saved world, Passageway.cs.txt replays the same Survey source as KeelDistance in C# and verifies the enabled states and hysteresis range after every approach. It uses the 1,370 simulated static batch members and checks the light grid on all 6,771 camera renders. All 555 approaches settled. The test waits for switching to finish before timing, which took up to 322 simulated frames between arbitrary viewpoints. Run passage.py after it and turning.py --passage for the local gallery. 110 of 111 medians and 433 of 444 ten-render block averages came in at or below 10 ms. The median across views was 5.87 ms. Harp was highest by median at 10.06 ms. The largest block was 19.48 ms at ReverseIntake.

Cruise.cs.txt includes the C# survey and actual changes to Renderer.enabled inside the timed loop. The 12 sweeps use 600 renders apiece with a 16 degree turning arc each way. Seven positions sample straight 10.78 m camera advances and five follow about 126 m of authored rail geometry. The 21 m/s rail and 1.8 m/s walking camera speeds assume 100 frames per second. These are camera probes only. They do not model passengers, track acceleration, collision, the Udon interpreter, stereo, avatars, VRChat or a full game loop. Run the script with reverse set to false then true. Use cruise.py and cruise.py --reverse for the timing tables. The second test changes the order of the 12 paths and preserves travel direction.

The first run passed 681 of 720 moving blocks, the second 677 of 720. The slowest blocks in each occurred at the start, 21.81 ms at Harp and 16.54 ms at Rail0_15. West had 57 of 60 and 26 of 60 passing blocks, with medians of 9.83 ms and 10.02 ms. This is still above the requested frame budget on some approaches. The checks measure block averages, which can conceal slower individual frames.

## Screened detail transitions

The source is 6d80d4b0 with the existing editor serialization. The timing pass changes 533 transition distances in 426 existing static groups. It adjusts the LOD reference size of 104 groups so the chosen screen heights fit within Unity's range. The previous meshes, local reference points, renderer arrays, final level through zero height and collider data are unchanged. At 90 degrees vertical FOV and bias two, the candidate distances extend at least 68 m beyond the group bound for intermediate levels, 110 m for the last, or 195 m for the last level of Long view groups. Projected switching depends on the user's FOV and quality settings.

Run shelf_input.py with that original scene before the one-time experiment. Generate the unrestricted trial from Measured.cs.txt by omitting the two lines containing "allowed" and replacing "Measured" with "Shelf". Run ShelfReview.cs.txt on the unrestricted manifest and screen.py on the resulting 2,778 isolated pairs. This compares appearance and coverage from three angles at each proposed threshold. It excludes 393 of 926 changes. The review only samples those angles. It cannot establish that every transition will be invisible. Run Measured.cs.txt and screen.py --check to validate the final plan. Use paired.measure('Measured',6,26) to tabulate the trial. MeasuredRules.tsv and MeasuredGroups.tsv are the selected transitions and final manifest respectively. SaveMeasured.cs.txt requires an unchanged snapshot and exact manifest. Run measured_check.py against the saved scene and backup. It checks the YAML records, including all renderer bindings, and keeps the prior 184 unrelated records out of the Git snapshot.

The filtered trial won 116 of 156 paired blocks. The median of the paired differences was -0.121 ms. Across 111 matched images 56,943 pixels changed above 12 channel values and 5,729 above 48. The largest areas of change were Sound and Rail2_1. The editor test uses the same camera and lighting setup as Passageway.

For the saved scene use Passageway.cs.txt with "Passageway" replaced by "Headway". Run Cruise.cs.txt in both test orders with "Cruise.tsv" and "ReturnTrip.tsv" renamed to "Motion.tsv" and "Backtrack.tsv". Run motion.py, motion.py --reverse and turning.py --headway. The local gallery includes the ten-render averages, view medians and comparisons to the previous sweep.

All 111 view medians were within budget. The median across views was 5.61 ms. ReverseHomes was highest at 9.00 ms. Of 444 turning blocks, 441 passed. Reef, Lark and WatchRoof had one miss apiece with the largest at 11.54 ms. All 6,771 lighting grid requests succeeded in the turning test and all 7,224 in each movement test. The moving tests passed 713 and 711 blocks of 720 each. The worst block in each was the first, 11.42 ms at Harp and 12.37 ms at Rail0_15. Further misses occurred at Harp and West. These are editor averages. The 10 ms per-frame target remains open.

## Four-direction and individual-render checks

On c1c2c427 run Compass.cs.txt, Pace.cs.txt, pace.py and turning.py --headway. Compass keeps the original camera locations, looks down four degrees and sweeps across each cardinal direction with 90 degrees vertical field of view. North is +Z. Some coordinates are shared, including Arc and ReverseArc. The 444 observations are individual blocks of ten, with 443 within budget. The first one at ReverseSpill looking north took 12.02 ms. On repeating that view in Pace, no forced-readback samples there exceeded 10 ms.

Pace checks 16 selected directions over three rounds of 36 renders each. Every camera rotates in one-degree increments. Wide views are labelled by compass heading. The other rows keep the authored orientation and FOV. Each approach is primed with a standard turning block. The two sequences alternate order across rounds.

* Drain reads one pixel after each render. The measurement includes waiting for GPU completion, which prevents normal overlap. The 1,728 samples had a median of 9.76 ms and a 95th percentile of 10.84 ms. There were 598 samples over 10 ms. A second immediate read took a median of 0.40 ms. It is recorded separately and is never subtracted.
* Stream submits 36 renders in sequence and reads one pixel after the last. The separate submit measurement includes any CPU stalls on the render call. Sixteen calls exceeded 10 ms. The per-view stream mean includes the final wait but does not label that entire wait as one frame. The highest mean was 9.40 ms at ReverseArc facing north.

The two modes help locate pressure around the arcade, western approach and nursery. Neither measures frame presentation in a VR client. A headset run with system frame timings is still needed. The gallery at Concepts/Keelhouse/Headway/Index.html includes all raw and summary tables.

## Local Windows export

BuildHeadway.cs.txt runs the SDK Build method only for the clean scene at c1c2c427 with its existing editor-local changes. The desktop export finished on December 17, 2026, in 35 minutes and 51 seconds after dispatch. The returned bundle was 600,350,783 bytes, up 48,135,571 bytes from 622ee268. The Unity size log estimated 3.10 GB uncompressed. The bundle size and working memory of a running VRChat client are different measures.

The intermediate Unity message says failure during bundle processing as in the older export. CheckHeadway.cs.txt checked the final report timestamp, loaded the bundle and found one streamed scene at Assets/Scenes/Keelhouse.unity. The final result was Succeeded, zero errors, 24 warnings. Six warnings were connection timeouts during the build, seven were in the lighting package and eleven were in two project shader includes. There were 533 distant meshes across 13 assets, occupying 68,415,256 bytes before bundle compression, plus one serialized distance program. The restored scene had 13,651 detail links, 533 distant links, no missing links, 25,371 probes, one RED_SIM manager and 56 active desktop water materials.

The SDK assigned ID 467 to KeelDistance, updated its sync field and reordered scene descriptor materials. The geometry records remained unchanged. headway_check.py compares the local Output/Shelf/Headway.unity snapshot to the saved result. The earlier editor-local changes stay out of version control.

## Rejected shader experiment

The tested revision was reverted. The export and the working tree retain the same shaders and the eleven warnings about potentially uninitialized return values. Both current functions have early returns and a final return for the remaining paths. In the trial KeelLocal and KeelSurface initialized their results before divergent branches. The former still called the light volume package for clustered lighting. The latter kept gradients before the distance test. For a one-time comparison on c1c2c427, put the trial files LampNext.hlsl.txt and FinishNext.hlsl.txt in Output/LampNext.hlsl.txt and Output/FinishNext.hlsl.txt, respectively. Run Prism.cs.txt and paired.measure('Prism',6). The trial with temporary materials was faster in 72 of 108 paired blocks. The median paired difference was -0.112 ms. Across 111 image pairs 23 pixels differed by over 12 channel levels, none by over 48. CompilePrism.cs.txt with the two trial files temporarily installed at Assets/Nightjar/KeelLocal.cginc and Assets/Nightjar/KeelSurface.cginc respectively compiled the first pass of ten shaders in the editor without messages. This does not establish that every variant of a future SDK export will compile without warnings.

For this temporary revision, repeat the Headway tests. Replace Passageway with Lantern in the turning script. Rename the two output files in Cruise.cs.txt to LanternMotion.tsv and LanternBacktrack.tsv. Prefix the output files in Compass.cs.txt and Pace.cs.txt with Lantern. Run motion.py --lantern in both orders, pace.py --lantern and turning.py --lantern. The output is in Concepts/Keelhouse/LanternTimings. Every test uses mono rendering in the Unity editor with simulated static batching, the local distance update in C# and the actual light grid. No upload or live headset measurements are involved.

The trial passed 444 of 444 turning blocks but only 1,394 of 1,440 moving blocks. The forced readback median rose to 10.30 ms in the later run. Time, thermal conditions and different editor states can affect these comparisons. The following controls test changes within one session.

For Match.cs.txt keep the trial shaders installed and put copies of the c1c2c427 includes in Output/LampBefore.hlsl.txt and Output/FinishBefore.hlsl.txt. It alternates between installed trial and temporary original materials over six paths in both orders. The distance controller starts in the same state for each comparison. Check match.py for the resulting timing table. The original passed 624 of 720, the revision 606. The median paired change was +0.033 ms. Harp was slower by 0.217 ms and Rail0_9 by 0.393 ms.

Four.cs.txt uses temporary materials for all combinations of the two changes. Run four.py. The combined variant passed 575 of 720 compared with 560 for the original, but raised the 95th percentile from 10.72 to 10.95 ms. Neither individual change showed a reliable benefit. All 29,952 light grid requests succeeded. The results are kept for reference. The temporary edits are absent from the final scene and the bundle.

## Restored scene check

Restore both original includes, reimport them and repeat the turning sweep with Passageway replaced by RepeatTurn. Run turning.py --headway again to include both tests. This second check passed all 111 medians and 438 of 444 blocks. The first timed pass contained all six overruns. WatchDavit had the highest block average at 17.42 ms and Start had the highest median at 9.38 ms. The position of the peaks can change between runs. Inspect the first pass as well as the sustained views. The target of all frames within 10 ms is still open.

## Lockwater distance review

The source for this pass is dca89550, including the local editor changes that followed the Windows export. The trial is limited to groups centred within 900 m east or west and 970 m north or south of the origin, with heights between -320 m and 320 m. Large groups extending close to the test camera are excluded from the final selection. All final levels retain their zero-height endpoint.

1. Use finial_input.py on the original snapshot. To generate the full candidate set from Finial.cs.txt, omit both lines containing "allowed" and replace "Finial" with "Shoal". Run that script and FinialReview.cs.txt from the Unity connection. The review captures fine and coarse geometry against the same background from five directions at each proposed switch.
2. Run finial_screen.py, then Finial.cs.txt and finial_screen.py --check. The checks use the change in covered area, the number of pixels that change between foreground and background, and RGB differences. The 3,300 comparisons admitted 339 switches out of 660, across 268 groups. Of these groups 45 also need a smaller LOD reference size to keep screen thresholds within range. No render bounds or source meshes were resized.
3. Use paired.measure('Finial',6,26) to tabulate the camera trials. FinialMove.cs.txt and finial_run.py replay matching movement and survey state in both orders. SaveFinial.cs.txt checks the original scene bytes and exact tested manifest. finial_check.py verifies that the only serialized changes are LOD transition heights and reference sizes on the selected records.
4. In the trial the new thresholds were faster in 100 of 156 matched turning blocks, by 0.044 ms at the median. Across 111 view pairs, 24,784 pixels changed by more than 12 channel levels and 4,413 changed by over 48. Inspect the White Forest from rail 2 and the open views at Bank. The matched movement check improved 437 of 720 blocks by a median paired difference of 0.054 ms overall. Passing blocks increased from 685 to 690. The aggregate 95th percentile moved from 9.996 to 9.975 ms. The effect is small relative to system variation.

## Initial render state

KeelArrival.cs is an editor-only scene processor for Keelhouse. It runs before UdonSharp removes its proxies. It sets the initial renderer flags in the build copy for groups beyond the controller's outer radius from every allowed spawn, including spawn radius. A bad reference, unexpected enabled state, shared renderer, malformed array or missing spawn prevents changes. The scene on disk remains fully detailed. This does not remove assets from the build or replace ongoing local distance updates.

Arrival.cs.txt compares two initial states over 500 renders per direction, with a 30-degree turn to either side and an 80-degree vertical field of view. It uses the descriptor spawn at (0, 0.08, -7) and a 1.62 m camera height. Run arrival.py for ArrivalTimes.tsv. The test counts frames ending with pending controller work, excluding the last update that finishes the scan. The two arms settled on the same 362 distant meshes with no final pixels differing by more than 12 channel levels. The four headings alternate which arm runs first. This uses the editor render loop and the C# version of the controller. Actual client startup, Udon execution, shader warmup and stereo are outside its scope.

The original state needed 362 frames ending with work pending. The prepared state needed 44. Forward-facing blocks during the first 100 renders averaged 13.94 ms and 10.18 ms respectively. Across 500 renders the averages were 10.94 and 10.06 ms. Other directions showed smaller changes. ArrivalCheck.cs.txt compares the compiled build processor to the settled renderer flags, restores the scene and tests multiple spawns. In this scene 9,408 original renderers start in their distant representation. The test with a second spawn reduced the prepared count to 299. Confirm arrival, fast travel and stereo transitions in the client.

## Windows arrival export at 304b7f0d

BuildArrival.cs.txt and CheckArrival.cs.txt are the local SDK request and post-export checks. The input was the working scene snapshotted at Tools/Tenth/Output/Finial/Arrival.unity, including existing local edits. The SDK reordered the descriptor's DynamicMaterials during export. There were no other changes to the source scene from the build. No upload was performed.

The Windows export completed on 2026-12-17 in 36 minutes 49 seconds with zero errors and 24 warnings. Six were editor bridge timeouts, seven were light volume shader warnings and eleven were Nightjar shader warnings. The local bundle Keelhouse-304b7f0d.vrcw is 600,348,186 bytes. Its SHA-256 is b03f8ab0c152bfd6df3312dc74159c05391ff02cf737de433549c3d55b10ac89.

For an independent check, save the bundle in Library/NightjarReview. Use the following PowerShell commands from Nightjar with Unity 2022.3.22f1's Data/Tools on PATH. The extraction is temporary and requires roughly 3.5 GB. The Python check uses the scene snapshot and Output/ArrivalPreset.txt from Arrival.cs.txt.

```powershell
Push-Location Library/NightjarReview
WebExtract.exe Keelhouse-304b7f0d.vrcw
Set-Location Keelhouse-304b7f0d.vrcw_data
binary2text.exe BuildPlayer-Keelhouse ArrivalDump.txt -largebinaryhashonly
Pop-Location
python -B Tools/Tenth/arrival_bundle.py
```

The SDK wrote the distant references first. The check follows the exported Udon array indices and verifies the group offsets, distance thresholds and each paired renderer state. All 14,184 initial flags matched. The scene starts with 362 distant renderers and 4,243 detailed renderers enabled in these groups. All 14,133 names available inline matched too. The other 51 references are stripped prefab records. These checks verify the packaged configuration. Frame times above were measured separately in the editor.

The forward spawn direction remains over budget, with only 20 of 50 ten-render blocks within 10 ms and a 10.337 ms 95th percentile. Include the actual spawn alongside the older Start viewpoint in future trials. The two views have different sightlines.

## Forward spawn isolation

Run Landing.cs.txt in the editor and python -B Tools/Tenth/landing.py. This settles the distance controller at the actual landing, then temporarily suppresses each group for a paired comparison. Bounds distance is measured to the closest point. The three headings are -24, 0 and 24 degrees relative to the spawn. The second pass reverses the order of the two treatments. The Full row controls for measurement scatter. Each comparison includes both shader and geometry effects, including changes to what is visible behind an object. Do not sum overlapping rows.

Of the groups by shader, Outer Works showed the largest median difference at 2.121 ms. The 25 to 140 m range differed by 2.450 ms. Water differed by 0.435 ms. The renderer count alone was a weak predictor of impact. Catchment accounted for 2,553 renderer bounds in the forward frustum, including LODs, with a median difference of 0.149 ms.

Run Foundations.cs.txt followed by python -B Tools/Tenth/landing.py --works to compare temporary shader variants on the same Outer Works geometry. All 1,958 material bindings were restored, the scene stayed clean and clustering succeeded on all 1,498 camera renders. The control recompiles the original shader with a different name. Each arm has twelve comparisons including both orders. Positive values indicate faster test renders.

The flat fragment shader saved 1.406 ms at the median compared to -0.001 ms for the control. Backface culling on all surfaces saved 0.611 ms, suppressing projected finish saved 0.396 ms and disabling noise saved 0.121 ms. These deliberately change the image and none were kept. A future test should restrict backface culling to verified closed solids with consistent outward winding. Exclude sheets, interiors and any mesh where the back faces can be seen. Continue to measure moving views and compare images before retaining any change.

## Lockwater daylight specialization

The existing _QUAY_LIGHT shader variant belongs to the static daylight atlas in Lockwater. OuterSolids.cs.txt surveyed the Outer Works geometry. Its columns include triangles in positive-volume, negative-volume, open and near-zero-volume components after welding identical positions. These are diagnostic counts, not a guarantee of watertight geometry. Lockwater has open surfaces and mixed winding. Both sides remain visible on every surface.

QuayCheck.cs.txt forces a synchronous import of the two edited sources and checks every loaded renderer including inactive meshes and distant representations. The 165 daylight renderers all use one material with no property blocks and no board coordinates above 40 on UV channel 3. The zone, ink and vehicle values are zero, finish is 2 and the pigment set is 15. The shader now compiles those settings directly for this keyword and omits the board-strip projection in that variant. Keep this keyword confined to this material. Recheck these assumptions before editing the daylight material or applying it to other meshes. No other variant changes its inputs. There are no edits to scene objects, cameras, materials or mesh data in this pass.

QuayCostTimes.tsv and PlankingTimes.tsv are exploratory fixed-heading tests using the Foundations protocol. Simple uses fixed settings without deck projection. Zone keeps deck projection. Depth adds a colorless two-sided depth prepass, and Together combines the prepass and Simple. Planking tests a dynamic branch with explicit texture gradients, the same branch with an extra pass on all Outer Works, and skipping deck projection on daylight alone (Special). The broad changes produced little benefit. TimberTimes.tsv compares the narrower two-pass trial with the original. Its gains at Lockwater did not hold up well on distant routes. There is no extra pass in the installed shader.

Run python -B Tools/Tenth/steady_before.py from the project root to extract two checksum-verified control files from eb1ce2b1. Run Steady.cs.txt in the editor and python -B Tools/Tenth/steady.py. Authored denotes the previous material in a temporary shader, Variant denotes the installed shader. Each route has 240 moving renders per arm in each of two orders. The 48 measurements per arm are ten-render averages. Arrival starts at the actual spawn with a 30-degree turn each way and walks about 4.3 metres. The rail routes follow the track for about 50 metres. Pixel comparisons cover the 111 Traverse views plus Arrival. The test restores all edited bindings in a finally block.

StillTimes.tsv records the earlier comparison with the pre-change shader installed and the proposed shader in memory. It improved 230 of 336 paired blocks and raised the number within budget from 287 to 306. The peak channel difference was 10.

The installed comparison in SteadyTimes.tsv improved 189 of 336 blocks. On the forward arrival the median paired saving was 0.146 ms. Across all routes 288 blocks met the budget versus 297 in the control. The largest drop was at Harp. The installed material and the previous material matched within 3 channel levels across 112 views. Unity reported all 66 Nightjar shaders used by the sampled mesh renderers supported and free of compiler errors. All 7,840 requests for clustered lighting succeeded and the scene stayed clean.

For the shorter interleaving run Shift.cs.txt, use the same control files and run python -B Tools/Tenth/steady.py Shift. This changes the order of the two materials every 40 renders, using eight untimed warmup renders after each switch. It carries over the controller's survey cursor, movement threshold and pending work for fair comparison inside a route. The earlier validation routine for teleport destinations only applies at the start of each route. It assumes a full distance scan has just finished. The runtime deliberately delays subsequent scans until the player moves eight metres.

ShiftTimes.tsv improved 191 of 336 blocks. The number meeting budget rose from 290 to 294. There were 8,064 successful clustered light requests and no fallback. Run python -B Tools/Tenth/steady_pool.py to pool the two installed comparisons by route, retaining all spikes. They have equal sample counts but different warmup and interleaving.

In total, 61 of 96 spawn blocks, 69 of 96 Start blocks and 64 of 96 ReverseHomes blocks were faster. Those three routes together went from 216 to 225 within budget. The installed change is retained for these local gains. Across all seven routes 582 of 672 blocks met budget versus 587 in the controls. The 95th percentile rose from 10.553 to 10.613 ms. The widest difference in compliance was at Harp where 75 blocks met budget versus 84. There is no evidence of an overall frame time improvement from this material alone. The tests are editor render batches, excluding avatars, Udon, stereo and VRChat client overhead.

Reeds.cs.txt repeats the temporary Landing isolation protocol at Harp with the Traverse heading, a 64 degree field of view and turns of 16 degrees each way. Run python -B Tools/Tenth/landing.py --reeds. Of 8,932 enabled mesh renderers including LOD alternatives, 7,972 bounds intersected the centre camera frustum. Temporarily suppressing meshes with bounds entirely beyond 600 m reduced median time by 4.068 ms. The individual differences were 3.925 to 4.216 ms. Suppressing only the daylight material varied from -0.236 to 1.193 ms with a 0.179 ms median, too noisy to attribute Harp spikes to the material. The strongest lead here is the distant geometry. Keep its appearance and measure which alternatives actually draw at Harp. No visibility or distance cuts are installed.

## Distant geometry at Harp

Input de5382ad with the existing local scene edits. Wake.cs.txt uses the Horizon recorder for 111 Traverse cameras and the descriptor spawn. Settle each view independently using the departure radii. The renderer identifiers are measured before combining static batches. Run python -B Tools/Tenth/wake.py for WakeCounts.tsv. Rows describe selected geometry, including occluded surfaces. Far means the closest point of the renderer bounds is at least 600 m away. Independent means no enabled LOD group, no distance controller and no MonoBehaviour on the renderer or its parents. This category can include moving or prefab objects. It is a first screen. WakeLayout.cs.txt checks vertex formats and sharing on the expensive routes.

At Harp, 1,976 of the 2,543 selected meshes were far. They contributed 4,152,044 of 5,506,312 triangles, including 1,478,615 in the existing distance groups. An experiment adding a separate far level to independent structures passed 120 of 120 ten-render blocks on twelve headings but improved only 64 paired measurements, with a median saving of 0.017 ms (FoldStoneTimes.tsv). Keeping just four candidates reduced image changes. PendantTimes.tsv and OutlookTimes.tsv cover those four with different switch distances. The original passed more moving blocks in both tests. Outlook.cs.txt is the more conservative version. No new LOD group or object was saved.

## Lighter meshes for existing distance groups

Spar.cs.txt clustered positions without checking for disconnected geometry. It saved 637,487 triangles at the expense of 60,351 pixels differing by more than 12 channel levels. Dowel.cs.txt welds exact positions for the connectivity test, clusters only within a connected component and averages unique positions in each cell. Components retaining less than 72 percent or more than 122 percent of their original surface area revert to the original positions. Vertex attributes are retained on surviving corners. It never adjusts switch distances. Run fold.py Spar and fold.py Dowel on their outputs.

DowelReview.cs.txt bisects groups in views where more than 500 pixels differed above 12 channel levels. It records a group if its isolated change reaches 200 pixels above 12 or 40 above 48. The 17 groups identified in DowelReview.tsv were excluded before testing Spool.cs.txt. The remaining 237 meshes are used only at distance. On the original Wake selection, these changes remove 191,858 triangles at Harp, 110,450 at Arrival and 216,939 at Lark. Moving views can select different levels.

The saved files contain 1,582,163 triangles, down from 1,840,321. Vertices fell from 1,694,373 to 1,638,079. The 13 Unity asset files shrank from 138,464,906 bytes to 131,193,532 on disk. These are serialized asset sizes. No new SDK export or upload was made. The scene SHA-256 remained c1eead1ab08111df3b1cffcc3af6eab7352218f3dfeabe4a9f70ed53bcc158a2. The 533 mesh identities, bounds, collider references, camera settings and material bindings stayed in place. All 296 other mesh records are byte identical.

### Reproducing the checks

Use python -B Tools/Tenth/spool_before.py to obtain verified originals from the de5382ad LFS objects. On the pre-change scene only, Spool.cs.txt tests the screened set, and SaveSpool.cs.txt requires the matching SpoolModels.tsv, pristine originals, exclusive use by the distant renderers and no collider links. The save operation is one-time. Do not reapply to optimized assets.

On the saved files run python -B Tools/Tenth/spool_control.py. This runs spool_check.py and creates a local binary stream from the originals for in-memory comparisons. Installed.cs.txt loads that stream and independently repeats the reduction. It checks the vertices, normals, colors, triangle indices and every UV channel against the saved meshes. It compares the two versions within the same session and restores all bindings. The earlier CheckSpool.cs.txt also examined seven trial PNGs from a previous session. Those images differed and should not be treated as same-frame controls.

### Live renderer checks

EditorUtility.CopySerialized left the editor drawing stale mesh data even though the CPU arrays matched the rebuilt meshes. The first installed comparison (316 of 336 blocks within budget) is superseded. Resubmitting the vertex and index arrays, restoring bounds and calling UploadMeshData(false) fixed the discrepancy. SaveSpool.cs.txt includes these steps.

Circuit.cs.txt compares four renders at each of 112 poses in the same session, using the saved mesh, the independent rebuild, the original and the saved mesh again. Run python -B Tools/Tenth/circuit.py to check the images and produce CircuitTimes.tsv. The rebuilt and repeated renders differed from the saved version by at most 3 channel levels out of 255. Against the original, 15,620 pixels across the 112 views differed by more than 12 levels. Rail2_7 had the largest area at 1,400 pixels. Check the distant silhouettes on the second railway and at Rain Comb during stereo traversal.

The four turning blocks per view gave 442 of 448 within budget. All 112 medians were within budget and 107 views passed all four times. ReverseCrest missed twice. WatchDavit, LineSound, ReverseHomes and Rail0_9 missed once each. The 95th percentile was 9.015 ms and the peak was 11.986 ms at WatchDavit. These ten-render averages can conceal single-frame spikes.

### Moving routes

Run python -B Tools/Tenth/outlook.py Spool and python -B Tools/Tenth/outlook.py Installed for the seven moving routes. Each pass has 336 paired ten-render blocks. The pre-install trial improved 206 and raised the number meeting budget from 306 to 309. For the corrected runs, copy Output/Installed.tsv and Output/InstalledPixels.tsv to InstalledFirst.tsv and InstalledFirstPixels.tsv in the same folder before repeating Installed.cs.txt. Run outlook.py with InstalledFirst, Installed and InstalledBoth separately. InstalledByBlock.tsv puts the four passes in chronological order within each arm. Before is the original, Trial is the saved mesh.

The first run passed 300 blocks versus 304 originally. The repeat passed 312 versus 294. Together, 417 of 672 blocks improved. The mean fell from 8.768 to 8.669 ms and the 95th percentile from 10.464 to 10.343 ms. The peak rose from 15.816 to 16.661 ms at Harp. Both rail routes met budget for all 192 blocks. Lark regressed from 92 to 90 passes and Start from 96 to 93. Results vary between runs. A power cap was active in one GPU sample during the repeat. The data do not establish the cause of isolated spikes.

Of 60 over-budget moving blocks, 33 came from Arrival. Only Arrival blocks 4 through 9 missed at least three times in four passes. Blocks 6 through 9 missed every time. To reproduce, begin at (0, 1.7, -7) facing positive Z at 80 degrees vertical FOV. Follow Installed.cs.txt frames 40 through 99, moving 0.018 m per render with yaw 30 sin(0.028 f) degrees. Isolate costs at this heading before further global changes. These are editor camera timings. The 10 ms goal remains open.

## Watch room and pier at 4b973c1d

All trials use the existing local Keelhouse scene, at 1920 × 1080 and 4× MSAA with mono editor camera renders. Ten consecutive renders share one final readback. The saved change only reorders the oriented triangles within eight Lockwater daylight meshes. Collision, vertices, projection, UVs, normals, materials, lighting, thresholds and the scene file are unchanged.

### What was ruled out

Run Foredeck.cs.txt, Facing.cs.txt and Stave.cs.txt in the editor and python -B Tools/Tenth/foredeck.py to regenerate the paired tables. These tests face 0, 29 and 22 degrees at 1.28 m along the spawn path. Positive times are savings. Priority for the entire daylight material saved 0.042 ms at the median, while drawing the floor early cost 0.191 ms. Solids.cs.txt examined the daylight meshes. After welding by position, 139 of 162 had unbalanced edges. Only 12 had entirely closed negative-volume components and none had exclusively closed positive-volume components. Dropping one side is unsafe. Rendering the two sides in separate passes was also slower. Both sides remain visible in one pass.

LightProfile.cs.txt reads the package's own scene feature detector and build configuration. Ship.cs.txt uses the resulting configuration in temporary variants of 32 Nightjar shaders for 209 materials. Use python -B Tools/Tenth/outlook.py Ship. This estimate of existing feature stripping improved 233 of 336 comparisons, with compliance changing from 303 to 311 blocks. The 112 image pairs differed by over 12 levels at 17 pixels, peak 44. This is an estimate of the difference between preview and build lighting, separate from the change below. No package edit or SDK export.

Sounding.cs.txt tested bringing all existing distant representations closer while retaining a margin of at least 270 m beyond the group bounds and the existing 64 m hysteresis. This changed 185,978 pixels above 12 color levels in 113 views. SoundingReview.cs.txt checks four directions at the proposed inner radius, then halfway back to the original if needed. It skips groups with native culling. Use python -B Tools/Tenth/sounding.py --select. Of 533 groups, 116 passed the screen over 3,684 rendered pairs. Two small groups had no measured coverage, so the screen alone cannot certify their appearance. Shoal.cs.txt tests this shortlist, summarized by sounding.py --filtered. Changes above 12 dropped to 1,528 pixels, but the right turn passed just two of eight blocks in both versions. These distance changes were discarded.

### Installed triangle order

The Plane variant in Stave.cs.txt improved all twelve fixed comparisons. Each triangle is ordered by perpendicular distance from the eye to its plane, plus 2 percent of the distance to its centroid. The eye is 1.28 m forward of the spawn, 1.62 m above the floor. The intent is to let nearby surfaces write depth before more expensive fragments behind them. This is a fixed order shared by all cameras. No runtime sorting or new draw calls.

Run python -B Tools/Tenth/stave_check.py for verified original meshes from local Git LFS at 4b973c1d. WalkIn.cs.txt runs on the pre-change files. SaveStave.cs.txt is a one-time editor operation checking the eight backups, exclusive use and absence of mesh collider references. It changes the index order and restores the submesh descriptor. Run stave_check.py again to compare every oriented triangle with multiplicity and every other serialized byte. WalkOut.cs.txt reconstructs each original index buffer from the backups, independently checks the installed order and times both arms in both orders. Use python -B Tools/Tenth/walk.py WalkIn and python -B Tools/Tenth/walk.py WalkOut. The local test holds distance state fixed throughout to measure the watch room. The pier and return paths extend beyond the 8 m controller movement threshold.

The pre-save trial improved 272 of 288 paired blocks. Passing blocks rose from 260 to 270 and the 95th percentile fell from 10.240 to 10.034 ms. The installed comparison improved 276 of 288, raising compliance from 252 to 264. Mean time fell from 8.689 to 8.259 ms and the 95th percentile from 10.349 to 10.146 ms. The arrival route improved from 26 to 33 within budget, with the maximum falling from 12.016 to 10.523 ms. The pier improved from 34 to 39, though its maximum rose from 10.685 to 11.695 ms. Blocks 7 and 8 at arrival were over 10 ms in all four candidate runs. These are still the key angles for the next pass.

Across 60 installed comparisons, 166 pixels differed from the original by over 12 levels. The largest area was 36 pixels in the first pier view and the highest channel delta was 65. Check near-equal depth at seams during a stereo visit. Shader variants, camera distance selection and index ordering in a future SDK export still need client verification.

## Directional soft shadows at Lockwater and across the Keelhouse

Starting snapshot 47af1280 with 185 existing local scene records that differ from Git. Only the resolution field of the directional light changed. It now uses Unity's Medium setting instead of inheriting Very High from the editor quality preset. The light retains soft shadows, strength 0.82, the same bias, camera layers, time of day script and color. No renderer flags, camera range, geometry, water or fog were changed. The smaller shadow map can soften an edge or shift it on avatars, especially under moving light.

### What led to this setting

LockCost.cs.txt measures the cost of temporarily suppressing groups at three points on the approach and one view back from the market. QuayOrder.cs.txt compares orders for 495,611 triangles in 76 unshared opaque meshes. Run python -B Tools/Tenth/quay_order.py after both trials. None of the six new orders beat the original by median paired time. Keep the earlier ordering work confined to the watch room.

DrawCost.cs.txt measures material and pass costs using temporary variants. Run drawcost.py. The eligible pool is fixed to the mesh renderers enabled after settling at spawn, so some replacements at the other two positions are outside the pool. The simplified far shader saved a median 0.64 ms on the right turn. Omitting its caster pass as well saved 1.96 ms total. These variants intentionally change what is drawn and only served to locate the cost.

ShadowCost.cs.txt tests the light and camera independently. SunCost.cs.txt includes a temporary capsule that receives and casts shadows. Disabling receiver flags on custom surfaces saved nothing with the capsule in view. Dropping all realtime shadows saved 2.50 ms but altered over 42,000 pixels above 12 channel levels. Medium soft shadows saved 0.32 ms at this angle. All preliminary changes were reverted. The timing tables cover ten-render means in the Unity editor on D3D11 at 1920 × 1080 and 4× MSAA.

### Quality and movement comparisons

Beam.cs.txt uses the original scene. Run python -B Tools/Tenth/beam.py. The 113 empty-world image pairs differed by at most four channel levels. In a second comparison at 12 locations, a standard capsule stood in for a nearby shadow receiver. Four rotations of the key light use the directions from KeelDaywatch, holding brightness fixed to make edges easy to compare. These are lighting tests only. They do not simulate player avatars or the full sky cycle. Across 48 pairs, High differed from the inherited setting by up to two levels. Medium differed by over 12 levels in 10,575 pixels and over 48 in 689 pixels. WatchSea had the largest area of change at 3,740 pixels. Expect softer shadows on some receivers.

In the trial, Medium improved 289 of 384 moving blocks. Compliance rose from 351 to 369, with a 95th percentile of 9.927 ms against 10.199 ms. All 48 pier blocks passed and 46 at the descriptor spawn passed. Harp still missed ten. The groups of ten renders share a final readback. They can hide individual spikes.

### Verifying the saved scene

SaveBeam.cs.txt is a one-time change with Undo and a required byte-identical backup at Output/BeamBefore.unity. It checks the source light ID and shadow settings. Run beam_scene.py for the scene check. Its optional --stage-scene mode constructs a Git blob from the original tracked scene plus the single field change, leaving local serialized edits out of the index. The --committed check compares the Git scene with this expected version.

BeamTurns.cs.txt repeats each of 113 views in four randomized orders. Run beam.py --sweep. All medians passed and 448 of 452 blocks met budget. The 95th percentile was 8.788 ms. The first block of the entire run, ReverseSpill, took 22.195 ms. The same view took 5.704 to 5.900 ms in subsequent rounds. ReverseCrest, ReverseNursery and Rail0_9 each missed once.

BeamCheck.cs.txt reverses the moving route order and arm order compared with Beam.cs.txt. Run beam.py BeamCheck. The installed comparison raised passing blocks from 320 to 342 out of 384. All 48 arrival blocks passed and 42 pier blocks passed. The largest remaining loss of consistency was at Harp. There, 26 of 48 passed at Medium and 23 at the inherited resolution. The maximum was 15.456 ms with Medium. WatchSea fell from 46 to 42 passes and Rail2_1 from 43 to 41. Keep both runs in view when evaluating this change. Across both comparisons 711 of 768 blocks at Medium met budget, versus 671 with the inherited setting.

BeamFrames.cs.txt separately measures eight views for three rounds of 36 renders in two modes. The arrival and pier headings start at 25 degrees and move through a 21-degree sweep. Wait forces completion with a one-pixel readback after every render. This prevents normal CPU and GPU overlap. A second immediate read estimates overhead separately and is never subtracted. Stream waits only at the end of each sequence and reports the mean over 36 renders. These timings exclude VRChat, Udon, actual player avatars, stereo and headset overhead. Run beam_frames.py. The original order had 21 of 24 streaming averages and 557 of 864 individual synchronized renders within budget. The first timed wait at ReverseSpill reached 69.572 ms. With reorder set to true and beam_frames.py --reorder, WatchSea came first and took 72.355 ms on its first wait, while all 108 waits at ReverseSpill met budget. The second run had 20 of 24 streaming averages and 526 of 864 individual waits within budget. This points to a startup effect in these measurements. It does not prove that the client has the same spike.

The hardest reproducible test here remains the narrow sweep centered 25 degrees to the right, 1.35 m forward from the descriptor spawn. Four of six 36-render sequences there took more than 10 ms on average. Keep the arrival and pier samples distinct. Harp needs more margin and repeated runs, particularly following rail movement. The 10 ms target remains open.
