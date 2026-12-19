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
