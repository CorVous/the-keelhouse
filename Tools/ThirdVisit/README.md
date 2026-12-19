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
