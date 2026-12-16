# The cape turn

The port walk at X 1167.13, Z -3651 has a 22 percent slope. Tide crossing met this with a flat slab and two hanging rail pairs. Across their 2.88 metre joint this produced 31.6 cm of height difference at the edges. The crossing now continues the port walk plane, carries the cap rails into two braced posts, and opens the inside corner an extra 58 cm before turning uphill. Both colliders and the distant rails use the new geometry. No additional renderer or material.

## Checks

Begin with 2def6977. Use Survey and Decks in the editor bridge on a clean Keelhouse scene. In Corner replace @PHASE@ with Baseline, Proof, Save or Saved. Insert Camera at // CAMERA only for Proof and Saved. Insert Save at // SAVE only during Save. Run Weather after the saved pass. Use the Landfall comparison captures for the previous sky and the local Before captures for the joint. Run scene.py, pack.py and test.cjs from the project root.

The joint check samples 289 rows at six positions. The turn check samples the original 29 lines through three spans, each at 126 points with 29 cm capsule radius. The baseline had eight misses, a peak 316 mm step and 401 capsule contacts. In the saved scene, 12,696 samples hit deck, no capsules touched a rail, and the highest residual to the intended plane was below 0.01 mm. These results come from scripted Unity physics queries. The turning corridor and the ship's distant skyline still warrant a headset check.
