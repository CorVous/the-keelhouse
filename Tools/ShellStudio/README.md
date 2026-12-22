# Shell Studio

The two partial Keelhouse editor scripts can be imported independently. Remove the final .txt in Assets/Editor/Nightjar and run **Tools → Nightjar → Build Shell Studio** and **Build Household Kites** on the single working Keelhouse scene in edit mode. Both update their generated mesh assets immediately. They replace just their named root and leave scene saving to the caller. Save other work before testing. Rebuilding does not retain manual edits under the generated roots.

## Shell Studio

The western Menders Loft is an industrial space. The berth goes at the quiet tail under the striped awning, opposite the bench. Its mended diamond turns up again at the upper lookout. Two people shared a pot and one left early. Across the bridge, a filled crock, five slices beside the empty sixth string and strings at successive stages show how the same two-tone fruit is kept between harvests. The central nursery well and the passage to the sampling ledge stay open.

Three meshes share the installed Slings/Flax material. The standing structures have simple box collision. No scripted interactions, sound, extra lights or textures. The existing table and floor colliders remain in place. All vertex data uses the same metre coordinates as the existing Slings geometry.

## Household Kites

Naku's window worktop carries a half-covered ray pattern between the reels and the folded cloth. Eight households in the long court show where a pattern goes next. At Torn leech it is a bare spine and bowed spars. At Offcuts the second wing needs its silk. At Striped lengths both eyes and the bridle are attached. At Home tide the old angles are being traced. In Children of the quay and Two new arrivals, smaller versions hang in family groups. The tall red and blue pennants belong to Storm warnings and Night crossing.

Each house uses the otherwise empty corner across from the lamp bench. The eight additions share the existing Lace material with Naku's prototype. Each mesh has one renderer, one draw per pass while visible, with a single cull threshold. The hanging pieces are static. Larger wooden furniture has simple colliders, while the silk and tabletop objects remain decorative.

## Saved source checks

Run `python -B Tools/ShellStudio/supports.py` from Nightjar. This read-only check uses saved Unity scene mesh GUIDs, the Lace survey coordinates and uncompressed mesh triangle data. It checks 12 Slings contact points, 36 shell floors, 32 corner supports and four corners of the Naku sample board. The Naku worktop is a two-sided visual mesh with reversed triangle winding. Its local coordinates use the recorded offset (-9, 6, 56). Other tested meshes use identity placement. The script reported all 84 samples supported. The highest static vertex in Pool margins was -0.548 m, 2.548 m below the shell floor. Naku's sleeping platforms stand on its 5 m floor, and the awning stands at 141 m. This test excludes animated water, route collision, visual intersections and build-time changes.

Both sources passed a C# 9 smoke compile against local Unity 2022.3.22f1 assemblies with extracted Keelhouse geometry helpers and stand-in project declarations. Full project compilation and scene tests remain separate.

## Repeatable views

Use a horizontal composition with a 62° vertical field of view. For the two tabletop views try 48°.

| Subject | Eye XYZ | Aim XYZ |
| --- | --- | --- |
| Awning approach | 456 142.62 -1657 | 456 143 -1662 |
| Watch berth | 454.5 142.44 -1662.7 | 452 142.03 -1663.6 |
| Infusions | 427 166.56 -1445.63 | 427 165.97 -1444.66 |
| Drying | 627 105.56 -964.45 | 627 105.25 -966.86 |
| Naku prototype | -10.45 6.55 57.28 | -11.58 5.98 57.28 |
| Torn leech | -126.52 3.58 181.4 | -126.52 3.26 183.56 |
| Offcuts | -119.836 3.58 247.311 | -119.836 3.26 249.471 |
| Children of the quay | -69.986 3.58 216.936 | -69.986 3.26 214.776 |
| Storm warnings | -67.51 3.58 309.945 | -67.51 3.26 312.105 |
| Night crossing | -93.814 3.58 340.676 | -93.814 3.26 338.516 |
| Striped lengths | -40.108 3.58 244.399 | -40.108 3.26 246.559 |
| Two new arrivals | 89.389 3.58 306.054 | 89.389 3.26 308.214 |
| Home tide | 81.872 3.58 341.88 | 81.872 3.26 339.72 |

## Unity acceptance checks

1. Run both commands twice. Confirm one root per command, three and nine renderer children respectively, stable mesh GUIDs and counts, preserved support colliders and no compiler or shader errors. Save, reload and repeat the views.
2. Walk the entire doorway width both ways, then circle through the middle of each room to the back window. Try seated and standing eye heights. Look for corner snags, blocked furniture, floating supports and shell intersections.
3. Check the nursery well on both approaches, the awning's centered view toward the water, and the route from the loft to the suspension bridge. Check Naku between the divider and the sleeping platforms. Observe the water during wave peaks.
4. Inspect the rod tips, quilt hem, kettle rim, wing seams and crock in motion at hand height. Recheck with the actual build's mesh processing and at cull distances. Verify the Frame Debugger, main-thread time and GPU time against the same unmodified views. No measured frame-time claim is assumed.
