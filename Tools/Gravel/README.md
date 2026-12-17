# By the bend

Keelhouse · 17 December 2026

The full Windows test bundle at 01339ef7 predates these edits. They are in the Unity scene for the next build. The 19 camera positions include four unchanged views of the approach from Post to Seed. Unzip the entire folder and open Index.html. Drag the slider to reveal the original path or use Before and After.

## Rain Comb

The south towpath turns past Shingle, Bend and Basket. Each sign moved 60 cm back into the verge. The bases follow the peat surface. Thirty-five stones were moved outward and seated lower in the bank. The near mesh supplies collision. The 24 matching distant pieces follow the same displacements. The index buffers are unchanged.

## Walking tests

Each run covers nine original survey sites, both full towpaths from X 1000 to 1464 and the approach at Post. A ray survey placed the end of the Post ramp at Z 144 and Y 6. The crossing passed without edits.

For each short stretch the Unity controller followed 15 lines spaced 10 cm apart. The long runs use the middle and offsets of 52, 60 and 70 cm on both sides. Each line was walked both ways at heights of 1.05, 1.85 and 2.35 m with a 30.8 cm radius. The second pass adds temporary collision to selected visible meshes to catch clipping.

Of 1,968 original runs, 184 exceeded a limit. All 1,968 passed in the preview and on the saved geometry. These are repeated tests of the same routes. The limits are 12 cm lateral deviation, 14 cm from expected elevation and 6.5 cm vertical change per sample. The highest readings after the edit were 6.83, 6.28 and 2.60 cm respectively.

In VR, try the outside of the north turn at X 1335, Z 792. The stair support gave the largest sideways deflection with the tallest avatar at 70 cm off centre. Walk under all three arrows on the south bank at night. Check for visible changes in the rocks when walking away. These editor tests cannot measure comfort, headset frame time or multiplayer behaviour.

## Reproducing the audit

The project keeps the Unity editor snippets in Tools/Gravel. Run from the project root. The original capture used the local Loquat survey outputs and a clean editor with only Keelhouse open. Keep Output local. The supplied routes, camera tables and Moves.tsv preserve the inputs.

1. On the original scene run Export.cs.txt once to snapshot the source. Use routes.py and rocks.py to regenerate tables if needed. Read.cs.txt samples Post. Insert View.cs.txt at // VIEW with Views.tsv in place of All.tsv for the complete baseline gallery. Sweep.cs.txt records CheckWalk.
2. In Layout.cs.txt replace @phase@ with Preview, Save or Saved. Insert Walk.cs.txt at // WALK. For Preview and Saved, insert View.cs.txt in a block with stage set to phase and Views.tsv as above. Only the Save phase uses Save.cs.txt at // SAVE. It writes the asset and scene after comparing the preview and rechecking the original scene bytes. Do not repeat Save on an updated project.
3. Run python -B Tools/Gravel/scene.py against the captured editor baseline. The audit pins that snapshot, excludes existing SDK changes and allows only the two mesh references, one collider and three sign positions. Run python -B Tools/Gravel/pack.py and node Tools/Gravel/test.cjs to check results and gallery navigation.
