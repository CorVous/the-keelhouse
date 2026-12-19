# Towing Song feedback pass

Windows v6 · local base 61aa36d3 · [43 reports, VOD cues and acceptance checks](Tasks.tsv) · [case assignments](Cases.tsv)

## Independent checks · E01

Run `python -B Tools/ThirdVisit/cases.py` before changing a family. This verifies the frozen roster against the fieldbook. The 989 views split into 197 working and 792 reserved views. For a repeated item that appears in several images, split by the parent site or object first, so two angles on the same item do not count as independent examples. Use the corresponding VOD view to diagnose the report. Hold back other objects or poses until the repair is in place. Log any new failure and keep it as a regression case. Once reviewed it cannot count as fresh evidence again. An earlier visit may have used these sites for other purposes. This pass cannot reproduce a player withholding a genuinely unknown problem.

## B01 · Three moons · editor checked, headset outstanding

[Original](Evidence/before.png) · [New](Evidence/after.png) · [Cape grouping](Evidence/Trio.jpg) · [Render measurements](Evidence/Sky.txt) · [Clock](Evidence/Clock.tsv)

Chalk-0 was the working camera. All three existing relief maps now use stereographic coordinates on a hemisphere with tangents transported over its surface. A circular crater at 98% of the radius has a local radial width of 20% of its transverse width. Central landmarks look larger. The disc sizes, texture files and orbital clocks are unchanged. In the other views the star field showed through the companions. Occlusion now uses the atmosphere before adding stars, and mip footprints are limited at the atlas join.

Capture Moons.cs.txt through the project bridge once on v6 and once on this shader. Run orbit.py and its generated Output/Orbit.cs.txt with Keelhouse open. It uses the active Daywatch bindings. The earlier Syzygy script assumed historical counts of water slots and light volumes. Run check_sky.py with NumPy and Pillow. The clock test checked 135 UTC forms, full orbital returns and 7,201 samples. Six setups per body were matched with v6. Two additional views per body came from the cape.

The strict one-level RGB tolerance failed on a few channels in the near translated cameras, including the original shader. Bounding the light response near shadow reduced the peak difference for Rust from 19 to 6 of 255. The independent cape pair had a maximum difference of one for Chalk and zero for the others. These are translated desktop cameras. Check through an actual headset during a crossing, both eyes, especially Rust at the shadow edge and Ice at normal field of view. Two shader import warnings referenced BasinWetPath and BasinWaterLight. The shader compiled and rendered.

## Open checks

All IDs in Tasks.tsv remain open unless a result here states otherwise. Existing changes are only leads until checked. The 124-location performance comparison comes after the changes. The v6 upload was 599,956,850 bytes. This pass has no new package measurement.

## C01 · Counterlift arrival bells · editor checked, listening test outstanding

At 02:11:59 the requested event was the sill meeting the landing. These cars stop automatically. The old manual cord and flag suggested a request that changed nothing. The existing bell on the inboard jamb now rings on a forward arrival. When both cars meet at the middle only one bell sounds. A join into open doors, clock correction or immediate recrossing should stay silent. No changes to the arrows, seats, player tracking or trolley requests.

[Lift inventory](Evidence/Lifts.txt) · Lift.cs.txt exercised the actual crossing function on 13 shafts, four legs, six intervals and eight decisions per combination. All 2,496 checks passed. The farthest sampled deck corner was 5.62 m from a source with a 9 m range. Check in VRChat by standing on opposite cars with two riders, waiting for the middle crossing, then joining during open doors. Verify one audible cue per landing, no extra cue on join and no interaction prompt on the old cords. A03 and A09 stay separate.

## A01 · Conch Baths and the Lee Landings · location matched, live cause open

At 01:34:42 the striped posts read 03. The [linen frame](Evidence/Green.jpg), [joint](Evidence/Linehouse.jpg), [upper view](Evidence/OverLinen.jpg) and [return](Evidence/Return03.jpg) match the recording. The camera operator and people reporting the trap were in different places. The original recording predates the Spatway landing repairs.

The current bath walks passed [264 movement runs](Evidence/Spat.tsv). Across all 20 numbered exits we tested four eye heights, three aim lines and two entry directions. [27 of 480 first approaches](Evidence/LeeWalk.tsv) hit a threshold, including a tall approach to 03. The [end post](Evidence/Toe.txt) at (169.57, −2.04, 76.89) comes within reach of tall swimmers. All [480 continued approaches](Evidence/Recover.tsv) and [320 independent approaches](Evidence/Shoulder.tsv) reached the deck without a jump. The controller steers back towards its line. A person pushing directly against a post may get a different result. This models buoyancy with real colliders and the KeelTide water index. It does not run the client swimming controller.

Separately, 13 other ramps passed the 156 legacy lanes. The [wider sweep](Evidence/V7Tracks.tsv) flagged all eight ±76 cm cases at Raft. Its half-width is 99 cm, narrower than the chosen offset plus a 27 cm controller radius. [Both 62 cm lanes](Evidence/SweepTracks.tsv) cleared all 13 at four heights. The Raft result is outside this VOD location. Keep the warning for small swimmers tending to the rails. In client, enter from either side of the Line House, check under both adjoining shell entries, climb back at 03 and 04, and independently check for a disconnected edge on the dock.

## A02 · Long Gauge · no sustained trap reproduced in the editor

[Striped poles and relief table](Evidence/Archive1142.jpg) match the view at 03:27:44. Two sets of straight test loops deliberately challenge the furniture. [26 of 48](Evidence/Terrace.tsv) and [13 of 48](Evidence/TerraceInside.tsv) deviate more than 14 cm or meet another limit, including the tripod and the shelving on the last terrace. The 2.83 m bypass works in both directions at the Long Gauge at all three heights.

A separate [8 cm connectivity grid](Evidence/Pockets.tsv) over all four terraces and three heights flagged a single isolated cell between a tripod and rod on two decks. [32-direction recovery](Evidence/Escape.tsv) at radii 24, 27 and 30 cm found 108 entries and zero failures on reversing out. Some headings lead straight into legs. Leave the solid legs intact. Try the table, rail and tripod in a pair, with and without stations, at (208.06, 254.83, −1144.16). Also check the second arrangement at (228.96, 151.98, −1499.16).

## A05, C10 and C11 · partial tests only

The Slings [contact exceptions](Evidence/Shells.tsv) are empty across 23,628 samples. The probe found no gaps or steps above 148 mm. Check reverse travel with different heights and verify the visible surfaces and LODs separately. The [six reader poses](Evidence/Reader.tsv) return to rest, the rig has 1,587 samples and no enabled, solid mesh collider was missing or empty. Real visitors still need to recognize a mark, predict another one and see a shared event.

## C09 · Train of weather kites · editor checked

[Winch](Evidence/LiftedWire.jpg) · [First sail](Evidence/LiftedRay0.jpg) · [Last rail](Evidence/LiftedLastRail.jpg) · [Long Gauge](Evidence/ArchiveGauge.jpg)

The existing cloth ripple had a zero weight on all five distant meshes. The line now carries a delayed gust across the bridle, frame and silk. The fixed point is the WsLead eye. The visual and depth passes use the same function, and the texture stays in the original coordinates. This is a visual response. The high airborne mesh colliders stay at rest. Added displacement is bounded by 33 cm, so flying up to stand directly on a moving sail can show an offset. The indoor samples and deck are fixed.

Ray0 was the working view. Across [54 mesh filters](Evidence/Weather.tsv), only the ten flight meshes, four merged long views and Quarter 512 enter the outboard volume above the eye. The archive roof hid the first sightline. Checked again just outside on the walk. [Two phase differences](Evidence/Motion.tsv) show movement from all five aim points and the archive. The sheltered view stayed identical. Motion is intentionally small at range. Confirm the fine tether stays readable through LOD transitions in the headset.

## Replay

Use returns.py and routes.py to prepare scripts under Output. Run the .cs.txt checks through the local project bridge with only a clean Keelhouse open. Run Lee then LeeWalk, Recover and Shoulder. Use Terrace, Inside, Pockets and Escape for the chart decks. Run the generated Returns, Sweep, Shells, Spat and Reader checks. For kite renders run Kites, copy RayCameras.tsv to Output/camera.tsv and run generated Lifted and Released on different frames in new output folders. The renderer skips existing captures. Keep earlier evidence to compare.

## B14 · Desktop timing at 20ac09f6

[Three runs](Evidence/GustTiming.txt) · [Area deltas](Evidence/Change.tsv) · [All initial waits](Evidence/FirstWaits.tsv) · [Motion breakdown](Evidence/Motions.tsv)

Same 1920 × 1080 desktop course as the 4.17767 ms v6 result. No new export. Each run returned 22,244 built objects, zero reverts, restored visibility and a clean scene. Over 62,388 renders the weighted mean was 4.20171 ms, up 0.02404 ms or 0.58%. 122 of 124 areas were below 5 ms, the same count as v6. ReverseCrest rose from 5.032 to 5.082 ms, Water_Backwash from 4.998 to 5.040 ms. Backwash moved down from 5.544 to 4.996 ms. 265 of 274 motion means and 1,020 of 1,086 individual turns were below 5 ms. The steady interval p95 rose from 5.097 to 5.152 ms. Slow frames remain.

Lark starts every sweep. Initial readback waits of 47.0, 55.9 and 56.0 ms are included. Even the next two reads took 35.6 and 41.2 ms in A and 40.8 and 36.4 ms in C. The last intervals at that view were 4.14, 3.91 and 3.88 ms. Keep this startup cost separate in diagnosis. The first two runs averaged 4.168 and 4.178 ms and C was slower across the course. No causal attribution to the shader changes yet. Revisit ReverseCrest, Water_Backwash and the opening turn after the remaining repairs. Run timing.py prepare, execute Output/GustA, GustB and GustC through the bridge, then timing.py. Record the revision with every run.

## C02 to C04 · Scene audio audit, client listening open

[Sound positions, gains and listener coverage](Evidence/Sound.tsv) · 378 clip-bearing sources checked. The report records loops, music and the 151 managed sources. All managed thresholds include the audible radius and a wider release radius. No pair of the 11 identified music fields overlaps. Radius alone cannot establish the perceived mix. The final column is the list of matching listener indices in Sound.cs.txt.

Only Quay wash, Vault draft and Weather side cover listener 0 near spawn in the recorded set. The awake watch room source targets the seaward pile and does not use head rotation. Listeners 1 to 3 pick up Apron Strings, The Leeward Branch and Plum Stones respectively. Check the change through a doorway with one friend outside. All eight managed wind fields at the Loft use reduced settings. There is also a separate Wind source playing Cable strain at (421.517, 156.81, −1491), radius 16 m. Check the mechanism and the other loops separately before reducing more volume.

## C06 to C08 · Physical connections

[Inspection results](Evidence/Rig.tsv) · [Fish in its basket](Evidence/Well.jpg) · [Pens](Evidence/Bench.jpg) · [Contact](Evidence/Pen0.jpg) · [Shuttle](Evidence/Pin.jpg)

Rig.cs.txt reads live meshes and fields, then replays the production equations. The weight raises the fish 0.933 m across the 66 s cycle. The near-side slot and the arm are visible. The three paper drums each carry 528 segments. The maximum sampled distance between the closest tip vertex and the centre of its 11 mm ink band is 2.001 mm. All three trace ends meet the start. The 2.48 m connecting rod stays within 0.028 mm of that length at 2,001 positions, and the calculated thread ends on the next pin. Check legibility from the arrival path, the knot comparison and the stitch result with two visitors. These calculations do not test Udon execution, network timing or subjective clarity.

## C05 · Night light at the water surface

[Day before](Evidence/OldDayBelow.jpg) · [day after](Evidence/DayBelow.jpg) · [night before](Evidence/OldNightBelow.jpg) · [night after](Evidence/NightBelow.jpg) · [cape](Evidence/NightCape.jpg) · [linen](Evidence/NightLinen.jpg) · [conditions](Evidence/Dive.tsv)

The upturned view under the caisson still showed blue daytime light at night. KeelDaywatch now sets the full-night multiplier for the underwater sky window to 0.055, previously 0.56. Full day remains 1. The mean RGB level on the 8-bit rendered view at night fell from 71.58 to 29.00. In daylight it changed from 111.94 to 112.07. Water moves between captures, so individual pixels differ. Checked 13 camera positions by day and night. The cape and linen dock were secondary checks. At the gallery 6,825 dry and 1,842 immersed evaluations matched expectations. This checks the production inputs in the editor. Verify the waterline in motion, in both eyes and in the client.

## A04 · Horns

[Full sample counts](Evidence/Horns.tsv) · [Turnmouth](Evidence/End0.jpg) · [Lee trumpet](Evidence/End1.jpg) · [Scallop](Evidence/End2.jpg)

All three deck ends returned floor to the outer sill at every sampled point (10,824). All 123 forward guard rays hit. In 44 Turnmouth poses and two fixed horns the shell caught all 9,338 outside probes, with no overhead obstruction detected in the sampled passage. This does not prove moving contact response. Both visible side rails end short of the return on all three walks.

### Six return joints · A04, part of A07

[Before](Evidence/BeforeCorner0Inner.jpg) · [Turnmouth](Evidence/Corner0Inner.jpg) · [Lee trumpet](Evidence/Corner1Inner.jpg) · [Scallop from outside](Evidence/Corner2Outer.jpg) · [Side tests before](Evidence/BeforeSides.txt) · [after](Evidence/Sides.txt) · [All endpoint edits](Evidence/Corners.tsv)

The front rail passed. A lateral test found only 11 of 80 hand-height hits at each end, plus a gap large enough to admit a capsule. Both rails now continue to the existing end posts with close-view sockets and an intermediate stanchion. Ten meshes in nine assets carry the extension, including the grouped distant representations. No additional renderers or materials. The first fit used the two Turnmouth corner cameras. Both other walks and the external angles were checked after fitting. Their wide views and dimensions were already known.

After refreshing, all 480 side rays hit. The number of blocked capsule paths rose from 834 to 1,170 of 1,170, including starts already occupied by the front guard. All 540 inside points stayed clear. Radii 17, 22 and 30 cm. Rerun the horn checks on a moving client. LOD geometry is present, but the transition timing still needs a moving camera check.

For original v6 assets use corners.py, Jambs, Output/Preview, Output/Fit, Recheck, Rebind and Sides in order. The repair rejects a second application. Unity initially kept old rendering and physics data after saving the native meshes. The first post-save shots and casts failed. Reimport and explicitly refresh vertex buffers and collision mesh references before measuring. The Unity scene remained clean.

## A06 · Towpath toward the lift

[Approach](Evidence/Tow0.jpg) · [road](Evidence/Tow1.jpg) · [lift direction](Evidence/Tow2.jpg) · [opposite road](Evidence/Arm0.jpg) · [drain](Evidence/RoadA.jpg) · [station](Evidence/Ramp1.jpg)

At 02:02:13 the white trees lie left of the yellow edge and the suspended shell is on the right. The tower appears ahead. This matches the road from Lark along X 202 with Z increasing. The harbour arm puts the shell on the other side. The apparently level 340 m section actually climbs 10 m. The Causeways shader draws the slots, paint, rivets, slab seams and expansion plates from fixed course coordinates. Two back-to-back views matched exactly in the left 330 columns. On a later capture the mean absolute difference was 0.005 per colour channel out of 255, with a maximum of 43. No sliding pattern evident.

[Height and normal samples](Evidence/Road.tsv) · [Controller measurements](Evidence/Cadence.tsv). Seven lanes to the lift, with a separate test at the station where the 43 cm height change corresponds to the guarded side of the stair. On the long gentle grade, 24 runs in both directions with step distances of 23, 45 and 79 mm made 151,064 controller moves. The largest vertical deviation per move after subtracting grade was 1.007 mm. Only one exceeded 1 mm. The worst run p95 was 0.011 mm. No loss of contact or side hits. No tuning to the measured lane. Test VRChat on the yellow side near the drain and through the easing curves at Z −3110, −2770 and −2310. The above tests cannot settle client smoothing or aliasing during head motion.

## B09 · Inspection markers

[Old offset](Evidence/OldMarker00.jpg) · [fitted](Evidence/Marker00.jpg) · [evening](Evidence/DuskMarker10.jpg) · [underside](Evidence/DuskMarker21.jpg) · [approach](Evidence/DuskMarker02.jpg)

The lights were on a separate 13 m rhythm with bases 65 mm inboard of the rail. The support pitch changes per span. All 36 now bear on actual post heads. The maximum move was about 1.45 m. The metal gland on the outside feeds the caged lens. The overhanging enamel cap protects the seal. A short trace of verdigris runs below the exposed cable fasteners outboard of the throat. Retained the existing cyan emission and shared material. No extra renderers. The original layout had no independent light transforms at the old coordinates in the surveyed volume.

[Measured offsets](Evidence/LensCheck.txt) · [placement data](Evidence/Beacons.tsv) · [evening sample](Evidence/MarkerDusk.tsv). The Turnmouth preview informed the treatment. The other two walks were checked after fitting, using their existing post geometry. The independent lens check found 72 near and intermediate centres within 0.173 mm of the post heads. The first version grouped by the nearest metre and split six octagons into two at 177.5 m. Clustering contiguous vertices fixed that measurement error. Existing distant simplifications retain only 19 marker stems across their merged meshes. All surviving stems were moved. Check transition visibility on the route. The wider criticism of unrelated bolt weathering remains open.

To reproduce from bf3ec88e use LampSurvey, python -B beacons.py, Output/Trial, Output/Save, LensCheck, Output/Markers, Output/Dusk. These tools target a specific set of original meshes. Do not reapply to fitted lamps.

## B02 and B05 · Long Splice

[First landing before](Evidence/Apron00.jpg) · [after](Evidence/FlushApron00.jpg) · [second approach](Evidence/FlushApron12.jpg) · [surface audit](Evidence/Boards.tsv)

Both lift aprons extended 40 mm into the bridge at exactly Y 575. The overlap was 0.88 square metres across two sites for each representation. End the upper vertices at Z −2523. The short bearing below remains. Six surfaces corrected across individual, long view and combined meshes. [Before](Evidence/ApronsBefore.tsv) and [after](Evidence/ApronsAfter.tsv) list world triangles. [Seat probes](Evidence/SeatCheck.txt) found support at all 17,794 positions. On 434 positions 3 mm back, Unity reported both colliders at identical height. The mesh edges coincide exactly. Negative barycentric weight on the extra ray hit puts it outside the face. Keep monitoring controller passage without intentionally reopening the joint.

The old missing-coordinate fallback tagged the two inboard vertices of each adjacent apron. Interpolating this flag made a false band. Restrict the replacement to the boardwalk sections. The [first attempt](Evidence/BoardYawFirst.tsv) preserved direction but failed appearance checks in the other two bays because the authored boards were numbered from zero in every bay. Use the same continuous numbering with or without channel 3. Both [15 original angles](Evidence/BoardYaw.tsv) and [18 new offsets](Evidence/OffsetYaw.tsv) now have zero pixels out of 42,000 per view above the 36 summed RGB difference threshold on the sampled patch. Offsets simulate eye positions in a mono camera. These comparisons do not establish that the original directional change on a headset is resolved.

Run Aprons, Butt with save false for preflight, switch save to true only on the original 1435b96b meshes after checking the six targets, then run ApronVerify, SeatCheck and BoardYaw. For the independent test substitute Tools/ThirdVisit/Offsets.tsv for Tools/SurfaceReview/Yaw.tsv and OffsetYaw.tsv for BoardYaw.tsv. The terminal trim and turn at a different VOD time remain separate tasks.

## A08 and B06 · Between the shells

[Old diagonal grid](Evidence/Decks/Elm0.jpg) · [transverse boards](Evidence/Sling/Elm0.jpg) · [side](Evidence/Sling/Lip0.jpg) · [another approach](Evidence/Sling/Elm2.jpg) · [independent walkway](Evidence/Sling/Elm7.jpg)

The VOD at 03:15 shows the cross bridge between the large mending shell and the nursery. The Slings vertex shader passes through the actual vertices. The deck has a static transform, renderer, filter, collider and LOD group. There is no local sway animation. Elm applied both a global grid and a surveyed timber pattern to the same planks. Now the global seams and fibre texture only affect untagged wood. The tagged decks retain a similar base tint. One bridge view guided the change. Matched 11 deck and 11 edge camera pairs across the material, including the approach to both ends and seven other sites.

[Surface inventory](Evidence/Elm.tsv) · [contact runs](Evidence/WireWalk.tsv). Initial test incorrectly paired vertices by texture coordinates and produced 148 sections with spurious 15 m course jumps. Rebuilt from 140 real transverse edges shared by the top triangles. Across 35,242 positions on five lanes in both directions, maximum collision discrepancy was 6.26 mm. No missing floor or airborne moves. The two outer lanes each contacted the side in three steps per direction, with at most 48 mm of lateral deviation. The three interior lanes stayed clear. A separate collider mesh is in use. Recheck with real head motion and other visitors. The double pattern was real but cannot establish the cause of reported discomfort.

The seven very distant merged meshes still carry mixed tags on 736 triangles in total, while the 28 closer surveyed representations have no mixed tags. A forced far-state check is pending. Deep fascia, end grain and other bridges remain separate work. Run SlingDeck followed by Decks with a new camera output directory for a new test.

## D04 · Shell suspension

[Road before](Evidence/Decks/FromEast1.jpg) · [road after](Evidence/Live/FromEast1.jpg) · [old attachment](Evidence/Decks/Socket0R.jpg) · [paired blades](Evidence/Live/Socket0R.jpg) · [opposite side](Evidence/Live/G1Opposite.jpg) · [upper bearing](Evidence/Live/G0Pin.jpg)

At 03:07:28–03:08:06 the group discussed solid rectangular steelwork. The actual top beams were each 1,350 × 48 × 48 m. Four pairs of open Warren trusses now carry the straps. The swept lower chords deepen toward the span centre. At each suspension point a transverse yoke passes the load between the webs. Twin tension blades sit on pins between cast cheek plates. The brackets follow the eight different shell profiles. Bearings, colour, geometry and collider live in one shared mesh in the original renderer. No new materials or draw calls. The change adds 18,064 triangles. This is visual structural design. The dimensions are fictional.

The initial pilot used the first span of the large shell. Close inspection showed its right blade passed into a nacre ridge. A clearance survey then informed the positions of all eight mounts. No other shoe was blind after this survey. The second shell views and opposing broadside were separate appearance checks. All four trusses use one non-LOD mesh. The older visibility and lighting fields still need a route and timing check.

[Survey](Evidence/Sockets.tsv) · [endpoints](Evidence/Girder4.tsv) · [clearance](Evidence/Clearance.tsv) · [coplanar check](Evidence/Plate.txt). The first prototype gave 1,568 pairs within 2 mm and over 0.002 square metres, including opposite faces. Sharing chord sections and adjusting intersecting web stock reduced the count to 24 and then zero on the installed mesh. The check is internal to that mesh. Of 7,902,645 vertical clearance samples on overlapping road, salt kerb and Slings colliders, none hit the new assembly. All 6,384 transverse rays caught the tension blades. Each lower shoe had at least two sampled depths intersecting the collar. The checks do not prove all moving vehicle or body clearances.

Run SlingBay, Clasp and Pins on the source. With python -B girder.py the generated GPilot, GAssembly and GTest scripts use temporary meshes. GInstall targets only the original mesh. GCheck and GLive verify the installed geometry. For face overlap use dotnet run --project Plate.csproj --artifacts-path Output/PlateBuild -- Output/Plate.bin from this directory.

## B04 · Slings profiles

[03:08:11](https://www.twitch.tv/videos/2962663559?t=3h8m11s) is a view from the east lock road. The deck just below the trolley was a useful failure case. At close range every one of 1,946 vertical rays hit Between the shells. At its last local and district levels 218 and 522 missed. The test used this span for tuning, with the other nine deck and landing meshes reserved for the first coverage comparison. They were known to the earlier material inventory. The second pass used all ten.

| Forced index | Points | Misses before | Misses installed |
|---|---:|---:|---:|
| 0 | 8,610 | 0 | 0 |
| 1 | 8,610 | 0 | 0 |
| 2 | 8,610 | 17 | 0 |
| 3 | 8,498 | 985 | 0 |
| 4 | 8,498 | 1,614 | 0 |

Each row of [before](Evidence/ElmBefore.tsv) and [installed](Evidence/ElmLive.tsv) records group, source, index, point count, differences above 25 mm, above 180 mm and misses. Both distance counts include misses. Seven points per mapped, upward near triangle. A temporary collider holds the visible mesh at each distance, probed from 27 cm above to 143 cm below the sample. Group 648 has fewer levels. Each level still has two height offsets over 18 cm on Bobbin landing and two over 25 mm on From the nursery where sampled. They also occur on the original near surface. This measures coverage of the rendered decks, not avatar traversal.

Eight intermediate meshes keep their fittings with exact deck faces. Five far groups and two district meshes keep continuous decks and substantial connected braces. The first trial selecting isolated large faces left stray fragments below the deck. The installed version keeps the entire connected brace across split normals. The 736 mixed material faces on the seven merged meshes are gone in the [repeat inventory](Evidence/ElmAfter.tsv). [Mesh changes](Evidence/ChangesInstall.tsv) sum to 9,471 additional triangles across alternate levels. No added renderer. Force each level with BankViews to exaggerate differences. Fine rails still fall away at range. Ordinary moving transitions and the horn approach remain open.

[Side before](Evidence/ProfileBefore/Side4.jpg) · [side after](Evidence/ProfileLive/Side4.jpg) · [road before](Evidence/ProfileBefore/Sight4.jpg) · [road after](Evidence/ProfileLive/Sight4.jpg) · [upper landing](Evidence/ProfileLive/Finish4.jpg)

Run python -B Tools/ThirdVisit/profiles.py to prepare the scratch scripts. ElmInstall requires the previous assets. Run ViewsLive on the current assets.

## B14 · After Slings, eb1d11ab

[Timing](Evidence/Spar/SparTiming.txt) · [changes from v6](Evidence/Spar/Change.tsv) · [first waits](Evidence/Spar/FirstWaits.tsv) · [42 large surfaces](Evidence/Spar/Bays.tsv)

Three editor passes at 1920 × 1080 with 4× MSAA. The original 41/199 precondition correctly stopped the first attempts before measurement. The four trusses increased the Chalk source from 576 to 18,640 triangles, crossing the 6,500 threshold. KeelBays now sections 42 sources into 203 parts. The updated guard verifies 983,588 triangles both before and after sectioning. Run timing.py prepare Spar then the three generated Spar scripts in order and timing.py audit Spar from the project root. All three restored bindings and visibility. The scene stayed clean.

Weighted mean 4.21265 ms over 62,388 timed renders including waits. Changes of +0.03498 ms from the 4.17767 baseline and +0.01094 from the previous Gust runs combine edits and system variability. Of 124 locations 121 averaged under 5 ms. ReverseCrest measured 5.106 ms, Water_Backwash 5.087 and Backwash 5.082. Backwash crossed back over since Gust, though improved from 5.544 in v6. The worst individual turn mean was 5.376 ms at ReverseCrest in reverse. 1,018 of 1,086 turns passed. Of 59,130 steady intervals 6,571 took at least 5 ms. The 95th percentile was 5.123 and the longest was 32.272. Worst first wait separately was 27.212 at Sound. Last known Windows bundle was 599,956,850 bytes. No fresh build, upload, headset or group result.

## B04 · Looking back from Gale

[Before](Evidence/Ride/In3633Prev.jpg) · [installed](Evidence/RideLive/In3633Prev.jpg) · [opposite approach before](Evidence/Ride/Out574Prev.jpg) · [opposite approach installed](Evidence/RideLive/Out574Prev.jpg) · [walk out](Evidence/RideLive/WalkOut18.jpg) · [walk back](Evidence/RideLive/WalkIn16.jpg)

The largest jumps in the first replay were the two district meshes. Green outer copper showed red interior faces across the horn. The first horn and sleeve informed the island selection. At the first reserved check the other two horns also lost the brass strip at the rim. A full detail version exceeded the 65,000 vertex safety threshold. The final six distance meshes keep the continuous outer and inner sheets and the actual curved brass edge. Narrow bands and bolt heads drop out. No changes to the rotation, deck or collider. Across alternate levels the change adds 22,667 triangles.

[Radial checks before](Evidence/CopperBefore.tsv) · [first trial](Evidence/CopperFirst.tsv) · [installed](Evidence/CopperLive.tsv) · [mesh counts](Evidence/CopperInstall.tsv). Samples at 92 axial positions and 96 angles per horn. Columns are horn, mesh, rays, empty rays, valid near references, misses or depth losses over 50 cm, and green to red changes using the first vertex of the struck face. Rays past the mouth or beside the curved throat can also see empty space in the near original. Of 20,740 near hits, 15,175 changed from green to red on the old district meshes and 11,236 on the last local levels. Zero did after the change at either distance. In each set the depth losses fell to 48. Differences on small fittings remain.

Run Gale then python -B Tools/ThirdVisit/ride.py RideLive. Use Output/RideLive in Unity. The [404 poses](Evidence/Ride/Route.tsv) follow Gale control points and paired walking surface centroids both ways. KeelArrival ranges, survey logic with forceRenderingOff, editor bias 2 and the scene LODs were used. These are sampled, settled views. They omit the car interior, running Udon, per-frame scheduling and the extra build-time KeelAspect thresholds. At changes the harness repeats the same camera pose with the previous estimated levels across [25 groups](Evidence/Ride/Groups.txt) and nine associated districts. Pixel changes above a summed RGB difference of 60 are a visual screening measure at 640 × 360. Animated shaders can affect it. [Old](Evidence/Ride/Changes.tsv) and [new](Evidence/RideLive/Changes.tsv) columns include pose, changed pixels, summed delta, affected levels, group states, district states and survey frames. At In3633 the count dropped from 2,483 to 74 and at Out574 from 1,726 to 79. Worst across the fixed route dropped from 2,483 to 141, now on a black iron switch. The sampled walking route had a worst change of six pixels. Open items include gear occlusion, the earlier 02:29 exterior approach and client settings.

Run python -B Tools/ThirdVisit/copper.py to prepare the diagnostic scripts. CopperLive only checks the installed meshes. CopperInstall targets the earlier six meshes and verifies original counts before writing.

## C02 · The rustle at Yera

At [01:30:07](https://www.twitch.tv/videos/2962663559?t=1h30m7s) one listener describes a train underwater. The next person mentions a rustle behind them. The clearest gap between voices is at 01:30:12. The recorded rise and fall sound like the repeated swishes in Quay wash when auditioned on their own. Vault draft is a low rumble. Weather side sounds like wind. No train has been identified.

[Phase alignment](Evidence/Wash.tsv) compares three isolated original recordings with 18 two-second windows. After downmix and resampling to 8 kHz, the independent offsets at second 12 are 158,467 samples for Quay wash and 158,001 for Vault draft. Both recur within two samples in disjoint windows including second 28. The peaks at second 12 are 40.2 and 20.9 times the correlation RMS. Weather side has only one comparable match and is uncertain. The table measures alignment, not perceived loudness or which participant heard which sound. See wash.py. No visitor audio is copied to the repository.

KeelWash already anchors the surface sound near the gauge pile when dry, blending out beyond 12 m. The two stereo sources have zero spatial blend. This revision keeps them unchanged. Next check the fixed direction and the water rhythm in headphones on the way to the pile, and separate the rustle from the low rumble.

## C03 · High Lip

The [Loft whistle](https://www.twitch.tv/videos/2962663559?t=3h19m53s) rose as the group came under the landing. The expected High Lip partials of 237, 356, 474, 593, 830, 1067 and 1304 Hz match the tone. High Lip played High wind at 1.21 speed with Doppler on. The same clip at Storm light was much lower. [Original and v6 settings](Evidence/LoftSources.tsv) · [measured matches](Evidence/LoftSpectrum.tsv).

listen.py ranks the nine source hypotheses against the mono VOD around 03:20:00. Each half-second window measures seven peaks and their adjacent bands with a small common frequency shift allowed for movement. The statistic is the median across windows of the mean peak prominence in decibels. The approach at −5 to +2 s suggested the identification. The +2 to +14 and +60 to +70 ranges were reserved from the initial spectrum check. High Lip scored 13.32 and 19.84 dB respectively. The next best scored 5.67 and 5.77. At +82 to +92 it still scored 16.81, falling to 6.20 after departure. These comparisons are evidence for the source, not a measure of in-world loudness.

The v6 reduction still left the full-strength radius over the wind chest at 6.78 m. I tuned only this lip so the first audible partial sits at about 147 Hz and removed Doppler on the stationary opening. Full gain is 0.064 out to 2.25 m and tapers linearly to the same 28 m boundary. [Settings confirmed in Unity](Evidence/LipCheck.tsv) · [exact scene delta](Evidence/LipChange.txt). The scene save was compared byte for byte with a pre-save backup. Four scalar fields changed. The separate commit carries just those fields over the project base, excluding existing local SDK differences.

[Estimated levels](Evidence/LoftMix.tsv) use full loop RMS, mono, linear distance and source gains. The floor of −120 dB marks silence. In mix.py the old and proposed loops can be heard separately or against the same passage from The Leeward Branch. At the chest the estimated separation grew from 4.16 to 11.65 dB. The in-client spatializer, filter, music rests and speech are outside this estimate. Test a full song cycle with one person at the rim and another below it.

## C04 · Three music sites

[Evening lesson](Evidence/Song0.jpg) · [At the hem](Evidence/Song1.jpg) · [Fruit bells](Evidence/Song2.jpg) · [distance checks](Evidence/Performers.tsv)

Performance probes the renderer bounds and the nearest group and district switches. At 90° vertical field of view and bias 1 the near levels cover the 12, 17 and 15 m audio radii. The score locations lie inside their associated renderer bounds. Across the four renderers there were 20,136 in-range distance checks at 1.5 and 3 m/s, sampled at 30, 60 and 90 Hz. All covered. A million in the table stands for no applicable cutoff. The keyboard shares the household and joinery groups, so both are included. This is a geometric check using authored group thresholds and build district ranges. Listening at low world volume, testing client settings and checking occlusion through walls remain open.

## B14 · Copper profiles and follow-up

[All three Bell runs](Evidence/Bell/BellTiming.txt) · [changes](Evidence/Bell/Change.tsv) · [clean repeat](Evidence/Quiet/QuietTiming.txt) · [turns](Evidence/Quiet/QuietDTimes.tsv) · [first waits](Evidence/Quiet/FirstWaits.tsv)

Immediately after 0b532491, Bell A–C averaged 4.27272 ms across 62,388 renders. 119/124 locations and 971/1,086 individual turns below 5 ms. Slow locations were Backwash 5.535, Water_Backwash 5.288, Down 5.147, Pier 5.115 and ReverseCrest 5.091. Worst turn Backwash 7.940. Steady interval p95 5.268 and maximum 128.370. I ran unrelated offline analysis during some of the samples. The runs do not isolate the cost of the horn fix.

Following the High Lip change I repeated the entire visual course without other analysis running. The benchmark does not play the sounds. Quiet D averaged 4.17435 ms over 20,796 renders, 0.00332 ms below the 4.17767 baseline. All 124 location means passed on this run. Water_Down was the slowest at 4.9977. 350/362 individual turns and 267/274 grouped motions passed. Worst turn was Orchard at 5.949 ms including a 95.846 ms first readback. Steady p95 was 5.026 ms with 1,204/19,710 intervals at or above 5. The worst was 100.391 at Pier_0_4. The editor timing includes CPU waits. It does not prove stable 5 ms frames, headset or client results. Retain the runs together. Recheck the tails, especially Pier and Orchard, and repeat after further edits. The last known bundle size still predates this work.

## B07 · The two derricks at the Towpath

At [01:59:24](https://www.twitch.tv/videos/2962663559?t=1h59m24s), looking back from Lark, the port truss entered the roof. The bridge of the crane is fixed. The moving components are the cars, falls, doors, pulleys and indicators. The original sloping legs and their footings remain in place.

[Road before](Evidence/ThroatBefore/RoadCross.jpg) · [road after](Evidence/ThroatLive/RoadCross.jpg) · [inside port](Evidence/ThroatLive/ThroatA.jpg) · [inside starboard](Evidence/ThroatLive/ThroatS1.jpg) · [upper lip](Evidence/ThroatLive/ThroatB.jpg) · [seaward boot](Evidence/ThroatLive/PierHeel2.jpg)

The port leg at positive local Z informed the first cut. The other three were reserved for the first detailed axis survey. Both legs by the sea enter through the very edge of the shell. A uniform collar would leave over 300 m of exposed penetration on one side. The final cut follows the leg axis through both layers of the roof. Short bolted collars follow the curved skin on the inboard pair. Longer housings tie the roof edge to the caisson shoes on the other pair. The transverse ribs, secondary steel and roof seams terminate in the castings. The nine existing mesh assets include both transverse LODs and two dedicated physics meshes. Six collider bindings refreshed. No scene or material addition.

[First survey](Evidence/BoomPilot.tsv) · [all four](Evidence/BoomAll.tsv) · [bindings](Evidence/BoomLinks.tsv) · [installed counts](Evidence/ThroatInstall.tsv) · [panel fit](Evidence/Fit.tsv) · [original tests](Evidence/ThroatBeforeTests.tsv) · [installed tests](Evidence/ThroatLiveTests.tsv) · [production sectioning](Evidence/Partition.tsv)

Of 129,248 two-way probes through the apertures, 32,984 hit roof or reinforcement in the original and zero did after. All 12,672 separate probes into the collars hit. The axial windows exclude the seated ends. The fit check used truss triangles inside the 99 by 84 m half-width search window and the core arm intervals. Minimum margin to the sleeve in that sample was 1.147 m. The two lift bounds include the full rise, falls, extra door room and a sphere swept around the sheave. No triangle bounds in the edited meshes entered either swept box. These tests do not certify rail, car or foundation contact outside the search volumes.

[Overlap comparison](Evidence/BearingAudit.txt) uses the detailed roof, seam, arch and transverse meshes in the crane region. At 2 mm tolerance and 0.002 square metres, 3,884 earlier pairs became 3,506. All 278 pairs involving changed triangles came from cuts through pre-existing transverse or arch contacts. At 1 mm containment tolerance every remaining pair is within an earlier pair. Retain those pre-existing contacts for B02 triage. The visible triangle stream in the installed test was byte-identical to the trial. KeelBays preserved all 996,133 triangles across 42 sources and 203 sections.

From this directory run derrick.py. ThroatBefore and ThroatPilot need the d92027ad inputs. ThroatTest previews the new geometry and ThroatInstall guards the original counts. ThroatLive, Fit and Partition check the current assets. Use Plate on the Before and Live binary snapshots, then bearing_delta.py Live and bearing_match.py Live.

## B02 • Lark rescue pier, 01:59:44 through 02:00:15

Cor points out the ceiling and stairs as the camera descends beside the clock and orange life jackets. Matched all three landmarks. Compared the central flight and roof against the cue, then extended the check to the opposite approach, six lower flights and the flight entering the water. Their source dimensions were available while fitting the fix. The separate market, drain, wheel and shell sites were left out of tuning. The lower flights count as a family check. A blind playtest is still outstanding.

- [Before](Evidence/LarkBefore/Trim.jpg) and [installed](Evidence/LarkLive/Trim.jpg) show the brass edge competing with the timber and then staying continuous. All 182 edges now stand 12 mm forward and 7 mm above each board. Single posts replace overlapping pairs at 34 landings in both detail tiers. No collider, lamp, material, transform or scene edit.
- [Ceiling](Evidence/LarkLive/Rake.jpg), [ridge](Evidence/LarkLive/Peak.jpg) and [approach](Evidence/LarkLive/Wide.jpg). Two opposite faces shared the same plane in all 72 panels of a two-sided shader. The skins are now 42 mm apart and the ribs meet at 161 mitres. The distant deck had a second 207 m² top face just 2 mm above 300 m² of boards. Interpolating the shade on the deck itself retains a single 300 m² floor.
- [Installed measurements](Evidence/LarkReport.tsv) come from world-space geometry exported after saving. The near and distant triangle positions match the trial byte for byte. The changes remove 1,224 detailed and 412 simplified triangles across eight meshes in five assets. The regional scan still finds 272 same-direction close pairs near and 333 far. That count includes incidental fittings, overlaps inside solids and neighboring meshes. It cannot establish how many still flicker. Keep those candidates, the other eight B02 cues, further distance tiers and headset motion open.
- Reproduce from a9c52bc2 with watch.py and run the generated LarkBefore and LarkTest scripts, then Plate on both sets of near and Far .bin files and watch_audit.py Test. After LarkInstall, export LarkLive and repeat Plate and watch_audit.py Live. Rung and Watch record original owners. Joints is the regional exporter shared by those generated scripts.

## B14 • After the derrick and Lark

Milane reported that the large world ran on her lower-performing computer without crashing on entry. That applies to the version she visited. Preserve this as a visitor outcome alongside the desktop timing checks. No hardware specification, memory measurement or frame timing on her machine is available.

| Run | Mean ms incl. first waits | Locations under 5 | Turns under 5 | Interval p95 ms | Maximum ms |
|---|---:|---:|---:|---:|---:|
| [LarkD](Evidence/Lark/LarkTiming.txt) | 4.17142 | 123/124 | 351/362 | 5.0065 | 97.134 Water_Foam_2_1 |
| [LarkRepeatD](Evidence/LarkRepeat/LarkRepeatTiming.txt) | 4.18757 | 121/124 | 346/362 | 5.0382 | 101.777 Harp_4 |

20,796 renders per run. Combined 4.17950 ms against v6 at 4.17767. The editor confirmed 42 sources, 203 splits, 996,133 source and partition triangles and restored both times with a clean scene. The first pass missed ReverseCrest at 5.135 ms. On the repeat it measured 4.998 ms, with 27/36 reverse intervals above threshold. Diving measured 5.132 ms after a single 83.945 ms interval. Water_Backwash averaged 5.084 ms with 46/72 intervals at least 5 ms, Arc 5.004 ms with 24/36 reverse intervals at least 5 ms.

The course starts on Lark. Its opening three waits were 63.221, 33.207 and 89.175 ms, then 30.569, 3.977 and 52.159 ms in the repeat. Both return passes were below 5 ms throughout. Rotate the first site in a diagnostic run to separate initial work from a location effect. Keep the unchanged course as the comparison. Editor readback waits do not establish client stalls. No new package, upload, client, headset or multiuser check. Last known v6 Windows package was 599,956,850 bytes.

### First-view control

[Arrival results](Evidence/Arrival.tsv) use the same rendering setup on 23b0a276. Start at Intake instead of Lark, then rotate the order of six sites across six laps in one session. The long three waits moved to Intake (45.9, 31.2 and 47.4 ms). Lark averaged 3.997–4.408 ms on all six visits. This supports an initial pipeline cost. One different first site cannot identify the root cause. Keep the wait in the normal course. ReverseCrest exceeded 5 ms twice, Water_Backwash and Arc once each, with medians above 5 ms in each of those four samples, so these remain the sustained cost targets. No first-view adjustment to the reported results. Generate LarkD, run arrival.py prepare, Output/Arrival in Unity, then arrival.py audit. Unity reported all 1,404 renders, same original meshes, restored settings, unchanged undo count and clean scene.

## A07 • Gallery approaches at 02:30:04–11

The paired bars on the dark portal, the pale deck and the view back to the crane locate the cut-off rail at Reef. The change from 6.10 m to 13.86 m left 3.88 m of unguarded edge on each side. [Original](Evidence/CoveBefore/ReefReverse.jpg) and [installed](Evidence/CoveLive/ReefReverse.jpg). Tested Reef first. Applied the same rail shape to Draft, Pools, Clay and Bell without fitting to individual results. North enters a narrow walled tunnel. Comb and Loom have receiving floors. These three entrances were checked visually and excluded from this change.

Top and intermediate rails meet the old posts through brass elbows with a footed stanchion halfway along each return. The [first sleeve](Evidence/CoveTrial.jpg) left a visible gap. The [final elbow](Evidence/CoveLive/CuffA.jpg) uses continuous rings across the bend. An initial preview retained the old vertices when shrinking the mesh. Clear the trial mesh first, remove old indices before installation and check the installed vertex counts. Added 1,560 detailed and 112 intermediate triangles per entrance with no extra renderer or material. Very distant tiers that omit the approach rails remain unchanged.

[Baseline](Evidence/CoveBefore.tsv) · [Reef trial](Evidence/CovePilot.tsv) · [installed checks](Evidence/CoveLive.tsv). Columns are site, attempts to leave across the drop, escapes, through walks, blocked walks, peak floor offset in metres, rail rays, misses and result. Both character heights (0.92 and 1.72 m) could leave at all 360 test positions before the change. Zero could after installation. All 1,520 probes hit at rail height. All 70 through walks passed both before and after, including the two outside lanes. Floor offset unchanged at 20 mm, the controller skin. Sixteen preview versus installed camera pairs differed by at most 0.54 mean absolute RGB levels per image. These checks do not cover jumping, headset scale or group crossings.

From 159abe0a run SillSurvey, generate scripts with cove.py and use CoveBefore, CovePilot, CoveTest, CoveFit and CoveLive in order. Repeat only CoveLive on the fitted assets.

## A07 • Road shoulders at 02:28:34–41

[Reef before](Evidence/PaleBefore/ReefFeed.jpg) · [after](Evidence/PaleLive/ReefFeed.jpg) · [Bell from the bridge](Evidence/PaleLive/BellBack.jpg)

The visible corner of the yellow stripe, two lamps, twin pipes on the sloped wall and the crane matched Harbour Arm at Reef. Level feeder decks projected into inclined roads. The crossing exposed a lip at one edge and buried the opposite one. At Reef, the visible road and its collider also had slightly different slopes. One vertical face inside the join was stopping the controller when returning to the road. Removing the adjacent traffic or feeder collider separately in a temporary trial left the catch in place. Removing the buried side of the road alone cleared all three return catches.

The first 12 m now match the road edge across the bridge width and gradually return to level. A recessed bearing carries the expansion strip, which is part of the top surface. Frame posts, side members and the combined distant surfaces follow the new grade. Four openings trim only the buried upper strip of the road's side collision mesh over 5.98 m of each 6.1 m junction. Aligned the outer pair of collision vertices on either side of each landing to the visible road height. The gate fixtures, actual main road surface, gravity and controller settings in the world remain unchanged.

Tested Reef first. Draft, Clay and Bell were comparison sites. Bell exposed an additional 5.8 mm collision height difference in the first test, so it was part of the final fitting. Reserved a separate set of angled crossings until after correcting that issue. Pools already had a level, fitted joint and stayed unchanged. This is a physics test with simulated controllers.

| Landing | Initial peak error at seam | Installed peak error | Angled crossings failed before | Failed after |
|---|---:|---:|---:|---:|
| Reef | 253.2 mm | 0.145 mm | 45 | 0 |
| Draft | 133.1 mm | 0.065 mm | 27 | 0 |
| Pools | 0.141 mm | 0.141 mm | 0 | 0 |
| Clay | 111.1 mm | 0.063 mm | 20 | 0 |
| Bell | 259.6 mm | 0.122 mm | 35 | 0 |

[Baseline](Evidence/PaleBefore.tsv) and [installed](Evidence/PaleLive.tsv) include 4,275 downward rays, 90 straight walks and 320 angled walks. Columns give site, rays, holes, height error within 5 mm of the join, largest adjacent height change, largest ray normal angle, walks, stalls, airborne trials, largest vertical move, angled walks, failures, maximum position error, maximum vertical move and result. Lengths in metres. The extreme normal at Pools is a ray landing on a side face at the exact seam in both runs. At the other sites the recessed bearing is steeper than the walk. No missing support, stalls or loss of grounding on the installed run. Angled tests vary walking increment (21 or 83 mm), body radius (190 or 320 mm), direction, side and offset. Reject any loss of ground after settling, a jump over 24 mm or a position error over 55 mm. Worst final position error stayed under 0.34 mm.

[Mesh verification](Evidence/PaleVerify.tsv) checked all 22 meshes. The 792 new near and distant positions matched exactly and all 436 successful contact samples on the new grids matched their face heights. [Towpath control](Evidence/PaleRoad.tsv) reran twelve longer walks on the same road collision mesh. No side hits or airborne moves. Peak residual movement stayed at 2.461 mm. Retest comfort in the client.

From 8b98cbf6 use PaleSurvey, PaleBinds and PaleWalls for the inputs. Generate with pale.py, then run PaleBefore, PalePilot, PaleTest, PaleFit, PaleLive and PaleVerify. Only the last two are needed on the saved version. The installation checks source counts, trial results and exact selected assets.

### B14 • After landings

[PaleD](Evidence/Pale/PaleTiming.txt) used the unmodified route and weights after installing both the returns and bridge approaches. Mean 4.16873 ms across 20,796 renders versus 4.17767 at v6. 122/124 locations, 267/274 motions and 344/362 individual turns under 5 ms. Interval p95 5.0584 ms, max 75.9165 ms on the opening Lark sweep. ReverseCrest missed at 5.1759 ms and Water_Backwash at 5.0394 ms. Arc remained borderline at 4.9801 ms. Unity reported restored settings, 42 sources, 203 splits and a clean scene. No new Windows package measurement or VRChat test.

## A07 • Second Wash baseline, 02:55:12–02:56:37

The [turn from the DRAFT feeder](Evidence/WashStart/StationMouth.jpg), [return view](Evidence/WashStart/ReturnStair.jpg), [bend beside the white trees](Evidence/WashStart/StationCurve.jpg) and [low fork](Evidence/WashStart/NearSoup.jpg) match the winding descent. The party liked the shape, then questioned the grade and wet footing. Keep the wind through the trees, the long sightline and the bends.

[Profile](Evidence/WashStart/WashProfile.tsv) uses the four original [route centrelines](Evidence/WashStart/Paths.tsv), extending to the road or meeting point at either end. Grade is vertical change over horizontal run. Offset grades are geometric estimates at the specified lane, independent of collision normals. Station descent drops 50.66 m on 250.4 m of timber. On the full 257.05 m approach, 155.51 m exceed 20% grade on centre. The highest centre grade is 28.0%, reaching 31.9% on a bend 1.23 m off centre. South bend has a 39.3% inside line, North bend reaches 24.3% and the low boardwalk reaches 8.5%.

All 118,823 rays hit. [Forty traversals](Evidence/WashStart/WashController.tsv) in both directions on five lines produced 141,960 controller moves, zero lost ground and zero stalls. This does not resolve the criticism. Adjacent heights relative to the proposed route jumped up to 97 mm at the upper entry and 75 mm on South bend. The largest single vertical controller increments there were 46 and 48 mm. The camera shows the first transverse board disappearing halfway into the sloped landing. Match the entry crossfall, then test traction, drainage and resting opportunities while retaining the curve. The low boardwalk provides a control. [Mesh ownership](Evidence/WashStart/WashBindings.tsv) shows separate board tags and a shader-specific vertex stream. Preserve them. No edits to these timber routes yet.

### A07 · Upper timber joints

[Station](Evidence/WashStart/StationMouth.jpg) and [South bend](Evidence/WashJoints/SouthStart.jpg) both started with timber piercing the receiving deck. An earlier pass had already fitted [North bend](Evidence/WashJoints/NorthStart.jpg). Keep that one intact. JoinSurvey.cs.txt locates the outer edges in deck coordinates. JoinFit.cs.txt fits the first board to each sloping edge and carries that change through the rail, underside, stringers and distant mesh over eight metres. Six meshes, no additional vertices or triangles. Use the tag in the script in order JoinStart, JoinPilot, JoinTrial, JoinSave and JoinEnd on the original assets. JoinSave checks the trial and refuses a second application. Use JoinEnd on the saved revision. Render JoinViews.tsv with Decks.cs.txt. [Station after](Evidence/WashJoints/TrialStationMouth.jpg) · [South bend after](Evidence/WashJoints/TrialSouthStart.jpg) · [Reverse](Evidence/WashJoints/TrialSouthBack.jpg).

[Baseline](Evidence/WashJoints/JoinStart.tsv) → [station trial](Evidence/WashJoints/JoinPilot.tsv) → [same rule on both](Evidence/WashJoints/JoinTrial.tsv) → [saved](Evidence/WashJoints/JoinEnd.tsv). In order, columns measure rays, holes, maximum absolute difference from the edge height out to 50 mm, walks, airborne moves, stalled walks and largest vertical move. Two radii, straight and diagonal lines, seven lanes in either direction. Maximum discrepancy fell from 122 to 2.90 mm and 108 to 2.45 mm. Maximum controller increments fell from 45.7 to 6.49 mm and 41.3 to 3.85 mm. Both were known defects. The new diagonals and sizes supplied independent tests.

The [full walks](Evidence/WashJoints/WashController.tsv) remained grounded, though several turns were still rough. [OakCheck](Evidence/WashJoints/OakCheck.tsv) tests 36 points per board top against actual physics hits. At 235 boards the surface was over 1.5 mm higher than the oak at one or more points. Worst case 44 mm near the inside of the last southern bend. Keep north and station turns out of initial tuning and verify with fresh sampling after the fix.

### A07 · Timber turns and grip

[South turn before](Evidence/Wash/OakBend.jpg) · [after](Evidence/Wash/DoneOakBend.jpg) · [station before](Evidence/Wash/OakDown.jpg) · [after](Evidence/Wash/DoneOakDown.jpg) · [north](Evidence/Wash/DoneOakNorth.jpg) · [level control](Evidence/Wash/DoneLowPiles.jpg). Use OakViews.tsv with Decks.cs.txt. The support ran on a long diagonal between two crossbeams. On a descending curve it could rise through a fan of short boards. All 3,076 offending measurements hit substrate tag 1 on the very same mesh as the plank.

OakFit.cs.txt compares the heights of both diagonals at their projected intersection. Where the ridge exceeds 9 mm, divide the panel at the pitch of the boards and orient each diagonal to follow the top. [South trial](Evidence/Wash/OakPilot.tsv) first, then [unchanged rule on all four walks](Evidence/Wash/OakTrial.tsv). Run tags OakPilot, OakTrial and OakSave on 97ec362b. The save checks the trial defect list and mesh manifest. [Ten near meshes](Evidence/Wash/OakSaveMeshes.tsv) gained 1,098 vertices and 1,098 triangles total without additional renderers. Separate far geometry stays unchanged here. Wash.shader shades recessed grit strips on sloped 3.49 m boards with clear ends and breaks for water. Uses the current wear sample. No new textures, physics changes to friction or simulated fluid flow.

[OakCheck](Evidence/Wash/OakCheck.tsv) on saved geometry found no excess over 1.5 mm at 93,276 samples on 2,591 boards. [OakEdges](Evidence/Wash/OakEdges.tsv) reserved 186,552 distinct sites including the outermost 1.4% and near the board ends. No excess or missing hits. These tests cover points rather than a continuous proof. [Profile](Evidence/Wash/WashProfile.tsv) still sees narrow spaces between boards up to 57 mm below adjacent hits. [Controller](Evidence/Wash/WashController.tsv) stayed grounded in 141,960 moves over 40 traversals, with a largest vertical increment of 29.8 mm on South bend, previously 38.1 mm after the joint fix. The tight turn still has closely grouped rail posts. Assess human comfort, rest stops and the steep approach on a return walk. No gravity, path or camera change.

### B14 · Second Wash desktop pass

[WashD](Evidence/Wash/WashTiming.txt) averaged 4.16686 ms across 20,796 renders, compared with v6 at 4.17767. 121/124 locations, 269/274 motions and 352/362 individual turns under 5 ms. Water_Backwash 5.0975 ms, ReverseCrest 5.0799 and Water_Down 5.0126. Slowest turn 5.1434 ms on ReverseCrest returning. Interval p95 5.0334 ms, worst 39.5581 at Start during Sweep. Includes [opening waits](Evidence/Wash/FirstWaits.tsv). Clean scene, unchanged undo count, restored settings and meshes. A player on lower-performing hardware appreciated being able to enter during the earlier group visit. This gives no measured timing or memory figure for this revision. No new Windows package or headset result.

### B10 · Three Draft ducts and the collector

The [finish change](https://www.twitch.tv/videos/2962663559?t=2h51m43s) and [pipe](https://www.twitch.tv/videos/2962663559?t=2h53m15s) line up with the Landward collector above Draft. The forest, elevated planks, three pipes and covered junction match the camera sequence. The exact finish change in the footage could be either end of the bronze span. Works.Span chose bronze every third span, with no difference in service. Keep the material variation and give it a mechanical joint. [Original](Evidence/Draft/HeadJoin.jpg) · [fitted](Evidence/Draft/DraftHeadJoin.jpg) · [opposite side](Evidence/Draft/DraftHeadJoinB.jpg).

[Survey](Evidence/Draft/DraftFaces.tsv) and [bindings](Evidence/Draft/DraftBindings.tsv) isolate a separate overhead gallery beam passing through the existing bored hull and duct liners. DraftArch.cs.txt raises the full section of the beam over each rim. It also moves one lower brace bearing along the wall. No hull, sleeve or moving scoop changes. Run ArchBefore, ArchPilot (Lee trumpet), ArchTrial (same section rule on Turnmouth and Scallop), ArchSave, ArchAfter as the tag on the pre-change revision. The original 58 overlapping triangles on the visible gallery and another 58 on its separate collider are clear in the [saved check](Evidence/Draft/ArchAfter.tsv). The test projects the whole triangle in the plane normal to the pipe axis and compares to the outside radius including the lip. [Before](Evidence/Draft/ArchBefore.tsv) · [approach after](Evidence/Draft/DraftCrossDraft.jpg) · [Scallop before](Evidence/Draft/RouteScallop.jpg) · [after](Evidence/Draft/DraftRouteScallop.jpg) · [return](Evidence/Draft/DraftReverseScallop.jpg). All three openings have 2.85 m minimum radial clearance to this support. The original geometry survey included the whole family. The other two openings were reserved for transfer of the fit, with [new independent probes](Evidence/Draft/DraftBores.tsv) in both directions on the saved collider. None of 2,568 rays to 106% of the outer radius hit. Upward rays still find the gallery over each pipe.

DraftCaps.cs.txt locates [original butt joints](Evidence/Draft/RailEnds.tsv). DraftRail.cs.txt uses RailBefore, RailPilot, RailTrial, RailSave and RailAfter on those same four routes. On the collector, then on all three runways, remove paired internal faces and install a dark socket with two brass ferrules at every colour transition. 51 sockets in total. The collector end rails also stopped about 67 cm short of the crossbars. Extend the two levels at all four corners, seat them in corner fittings and add both missing end posts. [Before](Evidence/Draft/LeeEnd.jpg) · [after](Evidence/Draft/DraftLeeEnd.jpg) · [far side](Evidence/Draft/DraftFirstPier.jpg). [Original](Evidence/Draft/RailBefore.tsv) missed 508/520 corner probes. [Saved](Evidence/Draft/RailAfter.tsv) missed none, and all 102 collar probes hit. Small hardware belongs to the near meshes only. The reserved [walks](Evidence/Draft/DraftWalk.tsv) cover 195,270 grounded moves across five lines both ways on all four routes. 24 saved views in DraftViews.tsv. These are editor results. Client lighting, motion and the distant transition still need human review.

### B14 · Draft timing and alternate return order

[Partition](Evidence/Draft/Partition.tsv) retained all 996,917 triangles across 42 sources and 203 pieces. [DraftD](Evidence/Draft/DraftTiming.txt) averaged 4.19747 ms compared with 4.17767 at v6 and 4.16686 on WashD, with 120/124 areas, 263/274 motions and 338/362 individual turns under 5 ms. ReverseCrest 5.073, Arc 5.041, Pier 5.0254 and Water_Backwash 5.014. Sweep Lark was the slowest turn at 7.0274. Interval p95 5.1084 ms, maximum 84.1898 ms at Ivory returning. ReverseHarp also reached 82.4838 on return. Both waits and the initial Lark delay are counted.

Run arrival.py prepare Draft, Output/DraftReturn in Unity and arrival.py audit Draft to rotate eight sites through eight starting positions, alternating direction each lap. [2,496-render control](Evidence/DraftReturn.tsv) recorded maxima of 9.76 ms at Ivory and 5.60 at ReverseHarp. Only one of 64 view means was over 5 ms (Arc 5.0437). Shorter exposure and a different rendering order could mask stalls. These repeats neither replace the full course nor establish a cause. Clean scene, same undo count, meshes and settings restored on both runs. Package size remains unmeasured for this revision.

### B12 · Coast archive returns

[Original obstruction](https://www.twitch.tv/videos/2962663559?t=3h24m6s) · [different cast](https://www.twitch.tv/videos/2962663559?t=3h25m33s) · [table without an arm](https://www.twitch.tv/videos/2962663559?t=3h27m42s). The version watched predates ArchiveCradles. The last comment is at a tabletop with red and white poles, like [Long gauge](Evidence/CoastBefore/Study1.jpg). Two of four desks have a brass pantograph. The existing charts and their children have no Animator or Animation component. They are mounted on pivots, with no motion cycle observed. Keep this distinct from the later A02 player report.

CoastSurvey.cs.txt produces [52 views](Evidence/CoastBefore/CoastViews.tsv) via Decks.cs.txt. CoastCheck.cs.txt uses the [original support inventory](../SurfaceReview/Evidence/Cradles.tsv) and exports only the replaced faces from 21 live meshes along with both levels of all 14 large plate assemblies and four cabinets. Run coast.py with NumPy from the project root. It checks 23,744 steel triangles against all 36 assemblies using bounding boxes, triangle normals, edge cross products and in-plane axes. [Support points](Evidence/CoastBefore/CoastSupports.tsv) reached deck, elbow, foot and railway at 53 stations, to within 1 mm across 112 station instances. [Intersections](Evidence/CoastBefore/CoastOverlaps.tsv) were confined to the Long Sands frame at z -1380.5. The diagonal and upper tie terminate in the railway post. No contact with the chart face or tabletop arms. [Blue strait](Evidence/CoastBefore/Coast3.jpg) · [Three rivers](Evidence/CoastBefore/Coast11.jpg) · [Bird tide return](Evidence/CoastBefore/Return13.jpg).

[100 controller walks](Evidence/CoastBefore/CoastWalk.tsv) completed. One run drifted 161 mm at a crossing on bay 6. CoastTurns.cs.txt isolated the contact to [crossing 2](Evidence/CoastBefore/CoastGate2A.jpg). A wider pass drifted 349 mm. CoastPosts.cs.txt found the same pair of separate end posts at all four junctions. Leave the outer junctions as transfer checks on a single fitted joint design.

### B12 · Archive junctions

[Crossing 2 before](Evidence/CoastBefore/CoastGate2A.jpg) and [after](Evidence/Coast/PostCoastGate2A.jpg) · [crossing 4](Evidence/Coast/PostCoastGate4A.jpg). CoastFit.cs.txt uses GatePilot on crossing 2, GateTrial on all four then GateSave on f926eff2. After fitting, use CoastTurns and CoastCheck rather than the one-shot edit. Keep the post on the rising walk, discard each duplicate post and its spare collar where present, and fit both crossing rails to the surviving centre. 808 triangles removed across 20 near, distant and combined meshes. No new material or renderer. Crossing 2 was the known bad lane, the other three were withheld from the fitting trial. The first horizontal ray test missed 59 points on crossing 1 and 19 on crossing 4. Those rail runs slope. Replacing the fixed height with the actual line from the joint to the next original ByLink station gave 1,120 hits across the eight corners in the preview. Same trial geometry required for save.

[96 saved crossing runs](Evidence/Coast/CoastTurns.tsv) and [100 full-bay runs](Evidence/Coast/CoastWalk.tsv) with 184,030 full-bay moves, no detected lateral displacement or lost ground. The [contact report](Evidence/Coast/CoastOverlaps.tsv) retains only the Long Sands connection to the post. Check the rail in headset and the LOD changes while moving. No cabin furniture moved.

### D08 · Survey collars

At 03:26:13 the visitors compare a small survey to the suspended casts. Leave the interpretation open. The earlier work already used the same seed, with different proportions. At each end of the copper rim a red reference socket now leads a brass strap with one to four ivory sockets. [Chartmakers](Evidence/Coast/PlateTestStudyOther0.jpg) and [Ochre spit](Evidence/Coast/PlateTestReturn1.jpg) were the first test. The first version looked like loose dots, so the final version connects the collars. Checked the other three pairs and reverse views, including [Tea in the lee](Evidence/Coast/PlateTestStudy2.jpg) and [Narrows](Evidence/Coast/PlateTestCoast9.jpg). Some low collars sit behind a railing from the ramp. The pattern repeats on the upper edge.

[Plate.cs.txt](Plate.cs.txt) defaults to checking the saved meshes. On 9bb4bd76 use PlatePilot, PlateTest, PlateSave in order. The small copper rim has reverse winding, so verify its bearing from below. [All 56 sockets](Evidence/Coast/PlateCheck.tsv) passed lip and floor checks after save. Independently, run CoastCheck before the edit, copy coast.bin and CoastGeo.tsv to BeforeSockets.bin and BeforeSockets.tsv in Output, rerun CoastCheck after saving and run plates.py. The [actual ring positions](Evidence/Coast/PlateRings.tsv) match pairwise. 49 other geometry groups identical including ten unpaired charts and all distant meshes. 6,288 near triangles added across eight meshes with existing materials. Repeated 100 walks and the support test with no new failures. Check the change of detail during approach and let two new visitors try matching them. Fork cranes remain separate.

### B14 · Coast

[Desktop report](Evidence/Coast/CoastTiming.txt) and [first waits](Evidence/Coast/FirstWaits.tsv). 42 sources and 203 split meshes each carry 996,917 triangles. Editor state restored. 20,796 renders averaged 4.152 ms weighted against 4.178 on v6. Treat this difference as within run variation. All 124 site means below 5 ms with only 0.013 ms to spare at ReverseCrest. 270 of 274 motions and 352 of 362 turns below 5. Slowest turn Pier_6_4 at 5.229. Interval p95 5.051 and max 8.273 ms. Separately the largest initial wait was 15.870 ms at Harp_4, included in route accounting. Cor relayed Milane's positive experience visiting the earlier version with a lower-performing computer. This gives no hardware timings or assurance on a new build. The last measured Windows package was v6 at 599,956,850 bytes. No package or upload in this pass.

### B08 · Rope guides and suspension clamps

At 02:20:53 and 02:21:09 Cor and Milane describe the coloured lines through the wood. At 02:21:29 Ceri mentions the horizontal stays on a curve. The footage does not centre a single stay during that sentence. The rising overhead cable is a strong match. The [original collar on the west pitch](Evidence/Stay/StayPreHeel.jpg) cuts across the cable at 24.83 degrees. [Same view after](Evidence/Stay/StayTrialHeel.jpg), [opposite end](Evidence/Stay/StayTrialOther.jpg), [level centre](Evidence/Stay/StayTrialLow.jpg), [along the curve](Evidence/Stay/StayTrialAway.jpg). Use the bisector of the two chords, or the one existing chord at a tower. Keep the suspenders vertical. The first trial used one collar at index 5 on the negative Z side. The remaining 65 stayed out of that trial. Both levels verified with [132 actual sleeve axes](Evidence/Stay/StayAngles.tsv). Each axis is within 0.01 degrees of the bisector. The maximum difference to either adjoining straight segment is 1.206 degrees rounded up. All triangles outside the sleeves retained their original positions.

The 744 m ropewalk is parked under tension. The training sample is a separate moving mechanism. The horizontal wooden teeth are outside the inclines. Slice each strand at the two edges and centre of each sill and include interior vertices. [All 86 stations at two levels](Evidence/Stay/Reeds.tsv) clear the teeth by 2.9 mm or more. The sill below has 2.4 to 15.0 mm clearance. The rope rides on rollers at the changes in pitch. The old distant drums reduced to triangular cross sections. Retained 16 sides up close and eight at distance with a vertex at the contact point. Compared to the original this saves 16 near triangles and adds 96 distant triangles. The trial used the upper roller at x=521, reserving the other three. [Lower](Evidence/Stay/RollTrialUnder.jpg) and [other upper](Evidence/Stay/RollTrialPeak.jpg). Over 171 slices per turn each of the [24 strand and drum combinations](Evidence/Stay/RollerGap.tsv) reaches the roller with about 0.05 mm of overlap. This checks geometry at rest. Confirm how the distance changes look in motion.

To reproduce from 9701d035 use StayDump and copy Output/stay.bin to Output/stayPre.bin. In StayFit and RollFit replace Pilot with Trial then Save in the tag assignment. Run StayDump again and run stays.py. SpliceSpan and SpliceRopery also carry the pitch and radius corrections. The saved distant asset has a specific eight-sided profile. If the automatic distant mesh simplifier is run again check this profile before accepting its output. No scenes, draw calls, texture assets or materials added.

### B14 · Stay

[Desktop course](Evidence/Stay/StayTiming.txt) after the suspension and roller change, editor state restored. 4.19234 ms weighted against v6 at 4.17767 and Coast at 4.15199. All 124 site averages under 5 ms. Water_Backwash reached 4.9874 and Pier 4.9521. 268/274 motions and 348/362 turns under 5. Lark averaged 7.122 on the opening sweep with an initial 54.005 ms [wait](Evidence/Stay/FirstWaits.tsv). Interval p95 5.0391. Worst completion intervals were 140.1375 ms at ReverseFleece and 125.9476 at LineReturn_2. These occurred during turns, after submission, at sample indices 13 and 30 respectively. The corresponding submission times were 0.49 and 2.63 ms. This does not isolate a hardware, editor or game cause.

[Eight alternating laps](Evidence/StayReturn.tsv) rotated the starting view. Largest wait 22.274 ms, both long stalls absent. 57/64 means under 5. ReverseFleece at the first start, ReverseCrest three times, Water_Backwash twice and Arc once exceeded the target. Do not pool those runs with the normal route. Leave the spikes and thin margin open. No new Windows package, client or headset measurement.

### B03 · White Forest trunk profiles

Reviewed the pier at 01:31:29, road at 01:41:50, Lockwater station stairs at 01:43:21 and road at 02:03:44. The first remark does not pin down a unique object. The forest changes behind the cranes include a per-stand LOD switch and a separate district replacement. The existing shelf fix remains in place. The stand 60 test uses the prior gallery camera and two approach angles for design. Reserve other stands for transfer. The two initial district directions used x positive at z −140 and +90. The final tests include the opposite half of the ship and both distance thresholds.

- Each of nine stands derives its two reduced versions from the same rings, retaining the lips, hollow bowls and curved leaves. Both levels retain the same outline through the previous second switch. The separate district mesh uses fewer rings plus six percent radial allowance around the average axis of each ring. The entire district goes from 6,395 to 20,328 triangles in the effective build preview. The two closer versions replace existing draws and the full meshes and colliders remain unchanged.
- [84 rooted stems](Evidence/Grove/Roots.tsv) found by welding identical exported positions and tracing connected surfaces from below −0.99 to above 12 metres. All match distinct original bases. Root ring centroid displacement at most 0.482 m in the far district version and below 0.1 mm in the next two levels. [Screen masks](Evidence/Grove/Masks.tsv) use the exported triangles at 1152 by 648 and 70 degree vertical FOV. Compare the area of the symmetric difference divided by the union with the detailed silhouette. All 108 angular comparisons improved for the nine individual stands, with median mismatch down from 7.786% to 4.250%. In the 16 district tests it fell from 26.465% to 5.711%. Median projected area relative to the detailed geometry went from 74.4% to 97.5%. These are geometry comparisons with other structures removed from the measurement. The scene renders include everything. They cannot establish perfect visibility or lighting at every viewpoint.
- [Inward](Evidence/Grove/GroveSaved/Gate-1_-1.jpg) and [outward](Evidence/Grove/GroveSaved/Gate-1_1.jpg) side of the inbound threshold. [Old district](Evidence/Grove/GroveOld/Gate-1_1.jpg) · [station approach](Evidence/Grove/GroveSaved/Approach.jpg) · [through the roots](Evidence/Grove/GroveSaved/Root.jpg) · [pier](Evidence/Grove/GroveSaved/Pier.jpg). First preview entered the listening room and another camera hit foreground trees. Replaced those tests with pier and alternate side views. The 0.72 m camera step originally stayed inside the survey's eight metre movement window. Restart the survey on each diagnostic pose so we can see geometry either side of a nominal threshold. Normal timing retains movement gating. The checks use editor bias 2 and do not cover all client settings.
- Reproduce from 2d9b8322 with timing.py prepare Stay and grove.py GroveBefore. Execute Output/GroveBefore.cs.txt. Run Stem.cs.txt for the roster. In Rings.cs.txt replace RingPilot in the tag assignment with RingTrial and execute. Then grove.py GroveTrial trial, run the generated code and canopy.py GroveTrial. RingSave requires the recorded trial geometry digest for all 19 meshes. After save generate and run GroveSaved without the trial argument and use canopy.py GroveSaved. All 19 position arrays after triangle expansion match the preview and the other 113 groups in the export are unchanged. The raw buffers are local in Output. Use the same editor instance for comparisons because the export serial depends on hierarchy order.
- Still open for B03. The surrounding 605 trees belong to a different generator. The catchment trees lose curled shelves between the Whorls and Crown levels. The arches crossing the paths are separate too. The first VOD remark may also refer to another mesh on the pier. Check in a populated client at different quality settings.

### B14 · Grove

[124-location timing](Evidence/Grove/GroveTiming.txt). 4.19883 ms weighted versus 4.17767 on v6 and 4.19234 on Stay. 120/124 site means, 262/274 motions and 332/362 turns under 5 ms. Arc 5.123, Pier 5.047, Backwash 5.032 and ReverseCrest 5.026 ms. Longest turn mean 5.276 at Orchard_5. Interval p95 5.1502 and max 21.1839. Longest [first wait](Evidence/Grove/FirstWaits.tsv) was Lark at 31.52 ms. Editor restored, no new package. The known Windows v6 measurement remains 599,956,850 bytes.

In the separate [eight alternating laps](Evidence/GroveReturn.tsv), 59/64 site turns came in below 5. [Bounds check](Evidence/Grove/TrunkViews.tsv) at −11, 0 and +11 degrees during each arrival. At Arc and Pier none of the nine trunk groups was in the frustum at the three sampled headings, and all 16 turns averaged below 5 ms. At Backwash and ReverseCrest the district bounds intersected the frustum, with one and two over-budget means respectively. Water_Backwash had one and West had a slow initial turn including a 50.455 ms first wait. The bounds check cannot tell whether an individual tree was occluded or how expensive it was. Keep these data separate from the full course. The 5 ms margin is unresolved.

## B03 · White Forest shoreline, 605 more trees

[Spawn before](Evidence/Reef/Before/Pier.jpg) · [Saved](Evidence/Reef/Saved/Pier.jpg) · [Station stairs](Evidence/Reef/Saved/Approach.jpg) · [Catchments](Evidence/Reef/Saved/Catchments285_0_1.jpg) · [Views](Evidence/Reef/Summary.tsv) · [Intersections](Evidence/Reef/Contacts.tsv) · [Unity output checks](Evidence/Reef/Checksums.tsv)

Revisited the VOD at 1:31:29, 1:41:50, 1:43:21 and 2:03:44. The pier comment still lacks a unique object. From the station and road the curled ledges disappear abruptly while a straight shaft stays. The earlier central trunk fix covers a different set of 84 trees.

I used one catchment profile, c18, for the first experiment. The other eleven profiles and mixed stands without c18 were held back. The replacement takes the folded rim, colours, grain, normals and curve directly from each full tree. It keeps the existing middle crown, restores its missing lower curls and buttresses and uses progressively lighter folds on distant trees. It leaves the full-detail meshes, materials, routes, water, colliders and scene file intact. All 1,255 affected renderer references still share 212 meshes. No extra renderers or textures.

Two failed trials changed the solution. A wider foot broke one static batch at the vertex limit. A narrower foot retained the 1,370-entry manifest. In the first district test 352 of 3,842 curls missed the old shaft. Some old shafts narrowed to two faces or ended below the lip. A six-sided core follows four original growth rings through the waterline and flared rim. The second district check used six new azimuths. Previously examined sites count as regression tests. The 15,476 checks include repeated distances. They test face contact, including each distant curl against its own core, and do not certify watertight meshes.

The saved build preview and trial gave identical world-space triangles across 1,682 parts. Added positions agree within 0.25 mm of the independent transform calculation. The expanded bounds at Long view 1532 keep 151 extra triangles on one member. All original faces there were accounted for. The 208 new simplification entries and 73 covered-face entries preserve old records and only reuse exclusions with identical source geometry. The temporary preview and persistent assets have different vertex packing. The final timing uses persistent assets.

All 5,346 projected outline comparisons passed at 640 × 360. The held catchment groups went from 34.91% mismatch to 10.36% at their second switch. Other held families at that switch average under 10%. The district comparison went from 52.20% to 40.31%. It compares the entire proxy including neighboring objects to trees alone, so it also measures unrelated silhouettes. These masks test geometry independently of lighting or surrounding occlusion. Some wide in-world cameras are obstructed by the hull. Check popping, arches and the ambiguous spawn report in the client.

Reproduce from a2d475b1 with TineBase and ReefOld before any edits. Run folds.py install with the original exports, preview via reef.py ReefTrial trial, then tines.py ReefTrial before using FitReef in ReefSave mode. The table generator uses the local pre-edit backups on repeat runs. Re-export ReefSaved and compare both geometry and mesh digests before the timing run. Never append the new geometry to an already revised source.

## B14 · Shoreline timing

Two full runs with the saved geometry against Windows v6 at 4.17767 ms and the previous Grove checkpoint at 4.19883 ms. [Reef](Evidence/Reef/ReefTiming.txt) averaged 4.25249 ms weighted, with 118/124 site means, 259/274 motions and 322/362 turns under 5. [Tine](Evidence/Tine/TineTiming.txt) averaged 4.22789 ms with 121/124 sites, 264/274 motions and 343/362 turns under 5. Backwash, Water_Backwash and ReverseCrest failed both passes. Pier, Rain and Arc failed only the first. The 5 ms goal remains open.

[Lark](Evidence/Reef/Lark.tsv) opens both sweeps. The first two measured intervals were 31.62 and 29.71 ms on Reef and 40.07 and 38.04 ms on Tine, after the first completion wait. Intervals 6 through 38 averaged 3.948 and 4.004 ms respectively. The entire slow turns are retained in the reported numbers. Recheck with a different opening site to distinguish startup work from location cost. Milane's account of joining the earlier uploaded world on her lower performance PC is encouraging. It does not measure these changes or guarantee headset, multiuser, or lower-end performance. No export or upload. Last known v6 package was 599,956,850 bytes.

## D01 and D02 · VOD identification in progress

At [1:39:10](https://www.twitch.tv/videos/2962663559?t=1h39m10s) the keyboard stands inside a nacre shell beside the burgundy and ivory striped walk. There is a bookcase, a light-coloured keyboard with raised dark keys, a row of simple vertical pipes increasing in height, and two lamps to the right. The problem is visible at eye level even though the lengths differ. The small rack at Vela (HarbourVisit050) is a different instrument. LaceRooms, Use.Organ, is a closer match. Check the Song school bay against the footage first. Keep the other residences and the upstairs instrument in reserve until the prototype is ready.

At [1:39:32](https://www.twitch.tv/videos/2962663559?t=1h39m32s) the group is climbing toward the next device near the open rows of orange shells. At 1:39:46–1:40:02 an upper frame holds yellow loops with a moving horizontal rail, a curved dark top member, side wheels, and a bottle and two cups on a round table a few steps away. Match the whole assembly, including the paired frames, before choosing the purpose. A loom and a dryer are both guesses in the conversation. The newly praised stair run is an explicit keep-out. No design edits to either site yet.

## D01 · The Song school and three more organs

[Before](Evidence/Reeds/Before/B0.jpg) · [Same view](Evidence/Reeds/Saved/B0.jpg) · [Mouths and stops](Evidence/Reeds/Saved/Key0.jpg) · [Treadles](Evidence/Reeds/Saved/Foot0.jpg) · [Other rooms](Evidence/Reeds/Saved) · [Checks](Evidence/Reeds/Check.tsv)

Confirmed the shell in the [1:39:10 footage](https://www.twitch.tv/videos/2962663559?t=1h39m10s) by the lamps, basket, keyboard and canopy. At the Song school I built a small two-rank organ. Eleven broad speaking pipes have dark mouths, cut lips and open rolled rims. Seven narrow pipes stand behind them. Stop pulls, a wind chest and a pleated red bellows link the keys to two foot treadles. The original lamp and the small practice instrument stay in place. This is a visual repair. It does not add a playable keyboard.

Kept Lessons after work, its loft and the Sounding room in reserve until the Song school looked legible. They use the same construction in the existing household renderer, with the key pattern reversed in mirrored rooms and different workshop colours. The gross incline and all eleven front heights still match the old distant rank. No added renderers, materials, lights, textures or colliders. The four near meshes add 3,996 triangles each. No change to grouped distant meshes.

The first pass exposed 55 close face pairs within each assembly plus 16 against its bench including buried contact surfaces. The shared cheek, bed and felt joints were refitted. The repeated check found zero coplanar overlaps within 0.55 mm using 0.08 mm projected penetration against the instrument, surviving room mesh or its separate bench. This check does not include other renderers or camera depth precision. [Triangle dumps](Evidence/Reeds/Compare.tsv) matched exactly after saving. Views include both sides, doorway, key and pedal heights. Recognition by fresh visitors and in-client distance change still need a test.

Reed.cs.txt in ReedTrial mode previews from 4312a4b2. Use reeds.py ReedTrial before ReedSave. ReedSaved.cs.txt checks the saved triangles against that local trial. The performance check follows the yard pass.

## D02 · Molt silk yard

[Original view](Evidence/Silk/Before/Steps.jpg) · [After](Evidence/Silk/Saved/Steps.jpg) · [Silk](Evidence/Silk/Saved/Close1.jpg) · [Grade card](Evidence/Silk/Saved/Swatch0.jpg) · [Spooling](Evidence/Silk/Saved/Spools2.jpg) · [Sample book](Evidence/Silk/Saved/Samples.jpg) · [Contacts](Evidence/Silk/Check.tsv)

The [1:39:46 view](https://www.twitch.tv/videos/2962663559?t=1h39m46s) matches the Last rinse frame beside the seat, two cups, flask and open book. At 1:40:00 Fratal identified the likely use. The original MoltYard code confirms a winch, overhead pole, counterweight, folded silk hanks and shade comparisons. The pole is shown raised and stationary. This is an equipment-reading change. The footage and the geometry do not establish an active lift, and no animated cycle was added.

Used Last rinse to establish the design. Held First wash and Long staple for an independent check. The rack nearest the stairs grades the six hanks from rust to cream. The other two carry seven and thirteen. Each tied loop ends in loose fibres, with a bare hook opposite a hanging shade card, a travel scale and an index by the rail. A bracket on the fixed post holds an empty spindle, a part-wound bobbin and finished silk. The existing sample book and matching six swatches link the work to the seat. No English labels or new texture payload.

One bracket cut through the counterweight on every rack. The first small card also hit the bundle at First wash. Narrowing and shifting it failed on another neighbour, so the final hook projects forward with a diagonal brace. The gauge edge and bracket hardware also needed separation. The final regression test checks each new binding against its own loop, both hooks against the rail, the shelf against the post and the spools against the shelf. No new piece crosses the drive or counterweight at rest. No near-coplanar overlaps detected with the D01 tolerances. Original triangle order was preserved. No changes to the trestle colliders, paths, stairs or seat, and no additional renderers. The small fixtures are visual details within the trestle footprint. The reach test covers the modelled position, not a simulated full stroke.

Rack.cs.txt previews from 8e4f60ad. Run silk.py RackTrial before RackSave, then RackSaved.cs.txt for [saved triangle comparison](Evidence/Silk/Compare.tsv) and both directions. A new visitor pair still needs to explain the operation at the steps without prompting.

## D03 · Two distinct reports

At [1:49:29](https://www.twitch.tv/videos/2962663559?t=1h49m29s) what appears to be a grey patch on the approach from the corridor meets a larger floor in front of the round dark chamber. The group turns right at the rail to the lit snack kiosk. Check the stack on the glowing counter and the orange cylindrical container separately. The stool, counter, sloped awning, back shelf and horizontal rail should all match before identifying this site.

At [2:32:05](https://www.twitch.tv/videos/2962663559?t=2h32m05s) the player turns toward a bench of five graduated dark caps beside an opening. Boat frames hang overhead. The existing Visit161 and Visit162 captures and GalleryBuild.GcBoatyard match both the setting and geometry. Six tall workbenches have a row, with four low resting benches deliberately skipped by the original loop. A new clue should show the use of this family of five pieces even when no one recognizes the overhead activity. A modelled tool demonstration should coexist with the existing six hand props on the corners. No geometry edits for this ID yet.

## B14 · Saved organs and Molt racks

The [standard course](Evidence/Yarn/YarnTiming.txt) averaged 4.234 ms over 20,796 renders compared with 4.178 ms on v6. 121/124 site means, 259/274 motions and 326/362 passes met 5 ms. ReverseCrest, Pier and ReverseArc missed. [Individual waits](Evidence/Shunt/Start.tsv) include a 193.96 ms interval during the third Water_Foam revisit. Intervals over 50 ms also occurred at Thread, Water_LowRain, ReverseHomes and Pier.

For [a diagnostic repeat](Evidence/Shunt/ShuntTiming.txt) only Rain and Lark exchanged slots in the outbound and reversed routes. The first wait at Lark had been 54.73 ms. This time the first wait at Rain was 67.60 ms, and Lark later took 9.44 ms to start and averaged 4.13 ms on approach. Both first waits count in the pass means. Startup contributes to this effect. The cause of later stalls is undetermined. The same Water_Foam revisit peaked at 4.09 ms after the opening wait. The largest interior interval anywhere on this repeat was 31.40 ms. [Selected absolute samples](Evidence/Shunt/Poses.tsv) include both runs. openers.py extracts the samples from local raw files.

The repeat averaged 4.202 ms with 121/124 sites, 267/274 motions and 346/362 passes under budget. Rain, ReverseCrest and Backwash missed. ReverseCrest missed both times. Keep the original course for comparison. These Unity desktop readbacks cannot predict a slower PC or a live instance. Milane reported being able to visit the large world on a lower-performing PC in the previous release. No client measurement accompanied that report. No new bundle was exported. The last measured Windows v6 size was 599,956,850 bytes.

## B02 and D03 · Galley threshold

The seven lamps, four stools, two urns, token loops and fifteen mugs at [1:49:33](https://www.twitch.tv/videos/2962663559?t=1h49m33s) locate the Grease Cup in the Heel. [Before](Evidence/Sill/Before/Entry.jpg) · [Saved](Evidence/Sill/Saved/Entry.jpg) · [Low](Evidence/Sill/Saved/Low.jpg) · [Other side](Evidence/Sill/Saved/Side.jpg) · [Geometry](Evidence/Sill/Saved/Geometry.tsv). The floor fault is real. The speaker’s exact target four seconds earlier remains uncertain.

The two rectangular top faces crossed 26.247 m² of the annular deck in each of the close and horizon variants. Replaced them with six panels following the measured rim. The five interior joints use the exact deck coordinates. Endpoints at the walls deviate by at most 0.077 mm. The opposite end and distant mesh were retained for the second check. Both tiers agreed and only the original two faces per tier changed. The ordinary collision layer still follows the y=25 m walking surface.

Original collider checks found 1,891 simultaneous hits in 3,048 rays. The trial gave 762. All 762 were confined to the pair of probes at ±1 mm on every station, with no double hits at ±12, 120 or 650 mm, and no holes. After saving, the live collider still returned the original result even though the triangle dump matched. Reassigning its same mesh refreshed the cached collision. The subsequent independent read returned the trial counts. Scene remained clean. A moving client check and a check of the preceding entrance are open.

Sill.cs.txt from ce86d508 uses SillBefore, SillTrial, SillSave, SillRefresh and SillSaved. Run sill.py SillTrial before saving and sill.py SillSaved to repeat the geometric audit. Check.tsv fields are mode, rays, holes, dual hits and (after the baseline) dual hits within 1 mm.

## D03 · Grease Cup and REEF

[Original counter](Evidence/Trade/Before/Dish.jpg) · [Served](Evidence/Trade/Saved/Cut.jpg) · [Cups](Evidence/Trade/Saved/Cup.jpg) · [Original bench](Evidence/Trade/Before/Use1.jpg) · [Work in progress](Evidence/Trade/Saved/Line3.jpg) · [Coil](Evidence/Trade/Saved/In6.jpg) · [Bound eye](Evidence/Trade/Saved/Eye5.jpg) · [Geometry](Evidence/Trade/Saved/Check.tsv)

HeelCanteen.ShiftCanteen confirmed two urns, a till, fifteen stacked mugs, a sixteenth by the tap, and seven anonymous servings. Kept that arrangement. Replaced the intersecting mug liners with open turned cups. The food now has crimped pastry, a cut fruit filling, the missing quarter on a separate plate and a server. The two-tone mugs and blue dishes help separate food from equipment at the counter.

The REEF posts had no documented operating function. Interpreted them as graduated pins for laying out line under tension below the hull frames. Each table takes a coil around five shafts, through four coloured bindings and out to an eye secured with three turns. Rope gauge, feed direction, coil and binding colour vary. These are stationary examples, with no interaction added. The original hand pieces remain. Kept the four resting benches free of line.

Prototyped bays 1 and 2. Reserved 4, 5, 7 and 8. Initial coil crossed the little shell, and early plate undersides coincided with other surfaces. Rerouted the feed, turned recessed feet, and refitted the cup stack. All 30 shafts now touch their line. Checks include each coil and hand piece, line and bindings, food, counter and both urns, using the D01 tolerances. All seven saved triangle arrays matched the trial in world coordinates. No new renderers, materials, textures or collision. Net increase 22,224 close triangles. The existing four dark leg tops visible at some table corners are a separate B02 issue. A blind visitor test, client and headset checks remain open.

From 09581595, run galley.py and use Trade.cs.txt in TradeBefore, TradePilot, then TradeTrial mode. Run tradecheck.py TradeTrial before TradeSave. Use TradeSaved and tradecheck.py TradeSaved to compare. The original and checked binary dumps are local working files.

## B02 · Post ends on seats and worktables

[Dark corners](Evidence/Leg/Before/Reverse.jpg) · [Same view](Evidence/Leg/Saved/Reverse.jpg) · [Coil](Evidence/Leg/Saved/Cord.jpg) · [Sloped gallery](Evidence/Leg/Saved/LOOM.jpg) · [Baths](Evidence/Leg/Saved/POOLS.jpg) · [All checks](Evidence/Leg/Saved/Check.tsv)

The D03 test exposed the post-through-slab defect reported after the visit. Used the REEF boatyard as the example, with the other seven galleries reserved. The GcBench builder terminated all four legs exactly at plank height. End the legs 60 mm lower, inside the 80 mm near or 100 mm distant boards. Left the surface and walk heights, cross beams, normals and triangle counts unchanged. Updated GalleryBuild.cs so future authoring uses the same joint.

Inspected the 198 Passage enamel renderers. Identified 159 instances, each with four posts modelled twice, in 77 close meshes and 77 distant meshes. The first template checked 18 top vertices per leg. It skipped 30 meshes because the slope at LOOM uses 13 and the distant CLAY meshes use 24. Verified each still had the same five unique positions, four cap triangles and a matching plank over the centre. Updated the guard and reran. LOOM needed a camera on the aisle side of the fabric. [Original LOOM](Evidence/Leg/Before/LOOM.jpg) is occluded.

Legs.cs.txt from 1b28dce2 uses LegPilot, LegBefore and LegTrial. Run legcheck.py LegTrial before LegSave, which compares all edited triangle dumps to the trial and refreshes the 55 colliders sharing those meshes. LegSaved and legcheck.py LegSaved repeat the comparison on the loaded assets. Physically stored y and the unsloped height attribute were both checked. All 1,272 ends moved together with their sides. 5,622 coplanar cap/plank triangle pairs became zero at the 0.55 mm tolerance. Scope is this specific joint on both profiles. Other unrelated contacts, compressed views without intact bench geometry, moving cameras in the client and headset tests remain outside that result.

## B14 · Post-gallery repeat

[Original order](Evidence/Plank/PlankTiming.txt) · [All passes](Evidence/Plank/PlankDTimes.tsv) · [Against v6](Evidence/Plank/Change.tsv)

Weighted mean 4.187 ms, compared with 4.178 ms for v6. The same 20,796 renders gave 122/124 sites, 265/274 motions and 340/362 passes under 5 ms. ReverseCrest at 5.225 and Rain at 5.031 missed the site goal. ReverseCrest missed on both approaches. P95 across 19,710 interior intervals was 5.099 ms. 1,461 reached 5 ms. PEast saw a single 99.623 ms stall on approach, with a 2.637 ms median. Lark started with waits of 48.387, 40.488 and 37.335 ms. Water_Foam_2_1 peaked at 4.090 ms after its initial wait. Keep all samples. No cause established for the isolated waits. Total variation between runs exceeds the mean difference from v6. The editor reported restored state and a clean scene. No headset, multiplayer or new package measurements.

## B11 · Draft rail markers

[2:46:23](https://www.twitch.tv/videos/2962663559?t=2h46m23s) shows the same two glyphs as [Turnmouth](Evidence/Signs/Before/Turn0.jpg), with repeating amber lamp hangers inside a round duct. The footage does not establish which 28 m interval. [Side before](Evidence/Signs/Before/TurnSide0.jpg) · [saved](Evidence/Signs/Saved/TurnSide0.jpg) · [Lee](Evidence/Signs/Saved/Lee3.jpg) · [High](Evidence/Signs/Saved/HighSide-5.jpg) · [33 positions](Evidence/Signs/Saved/Check.tsv)

The lamp standard visible behind the plate gave a false impression of contact. In each duct eight plates had no rail contact. Three intersected railing posts. Tested Turnmouth first, reserved the other two ducts for transfer. Moved the plates 46 mm inboard with their script. Four bent metal tabs per plate now join to the upper and lower rails. The first bolt washers came within half a millimetre of the plate edge. Moved them 11 mm inward and checked the full set. All 132 mounts reach the rail, all plates clear the posts. No near-coplanar contacts detected among the new hardware, plate and rail triangles. No collision or floor stripe change. This resolves a mounting defect. A separate loading problem cannot be inferred from the audio. Check motion at night in client.

Signs.cs.txt from b38c186d uses SignsBefore, SignsPilot, SignsTrial, SignsSave and SignsSaved. Run signs.py SignsTrial before saving, then signs.py SignsSaved against the actual loaded assets. The comparison checks all three groups including each plate, fastener and bent strap. Three original renderers retained.

## B11 · Switchback patches and split rails

At [2:56:02](https://www.twitch.tv/videos/2962663559?t=2h56m2s) the group looks down over a series of ragged dark patches that end in steps at the planks. The skyline, posts, left turn and stairs of dark material match [the original station bend](Evidence/Wash/OakDown.jpg) and [reverse](Evidence/Wash/OakRise.jpg). A07 traced them to support faces rising through the oak. [Saved bend](Evidence/Cord/Saved/Bend.jpg) shows the short grip inlays instead. They have straight ends with a drainage gap on each plank. The camera and light differ from the night visit. No second dark covering was added.

At [2:57:21](https://www.twitch.tv/videos/2962663559?t=2h57m21s), the right-hand rail and nearby trunk precede a striped canopy on the left. [Matched approach](Evidence/Cord/Before/Canopy.jpg) · [original bend in the line](Evidence/Cord/Before/Piles.jpg) · [saved](Evidence/Cord/Saved/Piles.jpg) · [connection](Evidence/Cord/Saved/Moor.jpg) · [simplified geometry in close-up](Evidence/Cord/Saved/Simplified.jpg) · [canopy after](Evidence/Cord/Saved/Canopy.jpg).

WashWalk.SrWays used two straight bars with a fixed 125 mm dip for low ropes. The pilot at The piles 1 reserved the other two sections, both bends and the station descent. Fitted a parabolic sag under gravity between actual bearings, varying with the square of horizontal length up to 148 mm. The loaded line is stationary. Close geometry uses three twisting ridges and bound ends. The short inner spans on South bend put posts as close as 15 cm. Kept the middle and outer supports of the six-span fan, retired four intervening posts, and joined each half in one sweep. A preliminary position-only filter also selected 20 triangles on the edge or adjacent post. Replaced it with a radial and endpoint-height check. Exactly the intended 224 post triangles were removed in addition to the old lines. The original 184 low runs became 180.

Distant inspection exposed isolated rope faces, missing supports and incomplete planks. Rebuilt all seven matching Gossamer profiles from the original near top triangles, substrate, edge and transverse beams, with a lower resolution rope and posts. One section of South bend has no separate Gossamer profile in this group. The first attempt left out the transverse supports. The independent width comparison caught those missing faces. [Final geometry](Evidence/Cord/Saved/Check.tsv) includes tests for them. [Simplified bend](Evidence/Cord/Saved/SimpleBend.jpg) forces this geometry into the near slots to expose errors. That view is not an actual client transition.

[180 near spans](Evidence/Cord/TrialSpans.tsv), 178 separate far spans. Every end intersected support geometry. Maximum centreline error against the design at 121 samples per span was 0.99 mm near and 9.25 mm far. Maximum change of tangent between chords was 1.92° and 5.86°. No detected near-coplanar overlaps of rope and supports. All 15 [mesh dumps](Evidence/Cord/TrialMesh.tsv) matched after saving. 49,660 → 104,958 triangles summed across both levels. Eight collision meshes refreshed. No new renderer or texture.

[40 walks](Evidence/Cord/Saved/WashController.tsv) and [surface heights](Evidence/Cord/Saved/WashProfile.tsv) were byte-identical to the A07 results, with no ground losses or stalls in 141,960 moves. [Interior](Evidence/Cord/Saved/OakCheck.tsv) and [edge samples](Evidence/Cord/Saved/OakEdges.tsv) over 2,591 boards also match. These checks do not measure human comfort or every possible viewing direction. Night and headset tests remain open.

Run Cord.cs.txt from 6de41b72 with CordPilot then CordTrial. Use cord.py CordTrial before CordSave and cord.py CordSaved after running CordSaved in Unity. The saved check requires the prior local trial manifest, knots and binary dumps. Use WashProfile.cs.txt, OakCheck.cs.txt and OakEdges.cs.txt on the saved assets. The changes apply to the current meshes, and a fresh generator rebuild would need this fitting step again.

### B14 · Rope and signs

[Full course](Evidence/Cordage/CordageTiming.txt) · 20,796 renders, 4.222 ms weighted against 4.178 ms original and 4.187 ms on Plank. 119/124 location means under 5 ms. Arc (5.290), ReverseCrest (5.153), Water_Backwash (5.065), Pier (5.042) and Rain (5.034) missed. P95 interval 5.159 ms, worst 28.517 ms at Harp_3. 333/362 turns under 5 ms. No controlled attribution of the differences. A visitor reported that the uploaded version ran on her lower performing computer. That is a compatibility observation for the previous build only. The current editor run does not measure client memory, frame pacing on her machine, a headset or a group.

## B13 · Read the signs both ways

At [3:13:15](https://www.twitch.tv/videos/2962663559?t=3h13m15s), coming into the nursery from East Lock, the group saw [this side](Evidence/Pass/Before/Entrance.jpg). The panel had a name only when leaving the trees. The iron post also broke through the paint. [Arrival](Evidence/Pass/Saved/Entrance.jpg) · [night](Evidence/Pass/Saved/NightEntrance.jpg) · [departure](Evidence/Pass/Saved/Front5.jpg) · [short panel](Evidence/Pass/Saved/NightFront1.jpg).

Reserved the other five standards for the general rule. Retained the local lettering on departure. Paired it with a seedling, weaver’s shuttle or lock gates. Reused the glyphs for the opposite destination on approach, rotating through 180° without mirroring. The two end panels now point back into the nursery. Capped the post within the enamel body. The far check failed on the first reserved panel. Simplification had flattened boards and removed the shaft entirely from four of six signs. Reinstated their posts and lamps using the close geometry. The first dark render was too dim. Used the existing Shellworks light response on the inlay with reduced intensity. No new light, material, collider or renderer.

[All 36 comparisons](Evidence/Pass/Saved/Check.tsv) passed on the three saved profiles, including pole coverage, face separation and comparison with original script coordinates. [Trial](Evidence/Pass/TrialFaces.tsv) and saved geometry matched byte for byte. The image check counts pixels brighter than 52/255 in a central crop at each lighting phase and only tests basic visibility. Recognition, particularly while moving with a group, needs a fresh visitor. The 03:19 exit and 03:20 landing are separate checks.

Reproduce on abb03ca4 with Pass.cs.txt (tag PassPilot uses the entrance only, PassTrial uses all), passcheck.py PassTrial, PassSave and PassSaved followed by passcheck.py PassSaved. Save requires the exact checked trial. A full rebuild from source meshes would need the fitting step again.
