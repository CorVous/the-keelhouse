# Evenfall

The visible boards on a bend can remain individually detailed. Use a separate, continuous surface for feet. Check the start, the end and both flanks of each turn. Make crossbeams carry the deck from below.

The tools here document the single fitting from 6aa092bc. Start from Nightjar with only the clean main scene open. Use the local Unity Roslyn bridge for statement files. Do not run the install twice.

1. Query and Grades read the colliders into the local Undertow/Output folder. Run sample.py then Profile for the initial three-lane screen. Some sloping faces belong to structural elements. This is a candidate list. Run choose.py before switching editor sessions to resolve the instance IDs to object and asset names. Selection.tsv is the stable input.
2. Detail captures original views and the two Spindle climb meshes. Run treads.py to identify the separate decorative battens. The recipes assume the original topology.
3. Install.cs.txt takes @save@ and @check@ false to preview. It matches pairs of sloped triangles by shared diagonal, winding, width and gradient. Rebuild the surface between the two level edges with bilinear interpolation and adjust the subdivision count to the error. Retain other triangles and all existing boundary positions. Correct the concave corner in both the visible and physical Pools landing.
4. Save.cs.txt was substituted at // SAVE with @save@ true after reviewing the results and comparing the original snapshot at Output/Before.unity. To check the fitted scene use @check@ true with @save@ false. Camera.cs.txt records matched views. verify.py compares vertical ray hits with the interpolated height at 33 points on each of three lines per section. These are geometric tests. They do not reproduce VRChat locomotion.
5. scene.py checks the working snapshot immediately after installation. The pre-existing seat flags and regenerated Udon data are outside this change.

## Rain Comb

From dabc09c5, Deck and Bank capture the catwalk geometry and the original approach. Run detailing.py to generate the two new posts, bearing shoes and guard returns. Fit.cs.txt uses the same flags as Install. Use the camera block from Camera.cs.txt at // ACTION with the phase set to Fitted for the saved check. FitSave.cs.txt was used once in place of the camera for installation against the snapshot at Output/Step.unity. The second fit replaces the Menders mesh for Grade 058 and its visual deck. Do not use the first install's exact mesh comparison for that deck after this point.

landing.py checks the snapshot after fitting the abutment. The contact test follows nine parallel lines at 161 locations on each of nine spans. The last point on each line falls within a millimetre of the common edge. Either the copper platform or the board can return a hit there. pack.py and test.cjs package and check the eight camera comparisons.
