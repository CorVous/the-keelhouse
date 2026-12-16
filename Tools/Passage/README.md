# Wickspan

Wickspan joins Gauge walk to Spring arcade across the north basin at Z 1480. The longer straight run is a ropewalk. Its four inspection stops show how reed fibre becomes cord. The spiral around the drum leads to Rain Lip, beside the existing swimming ramp. The gates, canopy, winding cage, braided sample and lamps use the existing Foundry bronze material and vertex colours.

## Reproducing the design

Work from the Nightjar project root. Keep the Unity snippets out of Assets. They run as editor statements in the project's Roslyn bridge. This is a record of a single installation against 1cbbd5de.

1. Generate the Meridian output first with `python -B Tools/Meridian/build.py` if missing. The survey and build share the original route definitions. Run the scripts in Tools/Passage as separate Python processes.
2. For the original survey run survey.py, cross.py and tips.py. Sightlines, Envelope, Ends and Scan are optional editor inspections of the pre-installation scene.
3. Run ports.py then yard.py. The first writes the two opened road sections at both detail levels, nine chart revisions and the joined road collider. The second writes the crossing, descent, path samples, rail probes and cameras. lengths.py measures the polylines. delta.py reports the prior contact triangles removed and added.
4. For original pictures replace @CHECK@ with false in Prior.cs.txt and substitute Photo.cs.txt at // PHOTO with @phase@ set to Before. Retain PriorOriginal.txt. All editor passes require the clean main scene alone.
5. On the original scene Layout.cs.txt defaults to a temporary preview. For the historical installation only, write was true and Save.cs.txt replaced // PHASE. Never combine write and check. The save requires a clear run and an unused destination. Do not run installation on the current scene.
6. On the fitted scene set check to true in Layout.cs.txt, leave write false, and substitute Photo.cs.txt at // PHASE with @phase@ set to Saved. Run Prior.cs.txt separately with @CHECK@ true and no photo substitution. Run verify.py to compare this revision against its immediate predecessor. This comparison is deliberately specific to the installation commit.
7. Run pack.py and `node Tools/Passage/test.cjs` after both photosets and the baseline checks. The local guide and ZIP live under Concepts/Keelhouse/Passage. Generated intermediate data stays in Output.

## Limits

The two old road openings and the lower junction are built into the walkable geometry. Samples check physical support, a clearance capsule, contact with the detailed models and the side rails. The old Meridian survey records pre-existing flags, including extreme lateral samples. Stereo comfort, swimming transitions, client performance and compressed upload size require separate testing.
