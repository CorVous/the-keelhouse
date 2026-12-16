# Sounding pool

Keelhouse Trials has a stepped pool for checking the handoff between two
water levels. The low surface ends at x = 62 m, where it turns up 198 mm
to the high side. Both use the existing desktop Mochie materials.
The mosaic and gauges share one non-colliding renderer. The arrows lead
to the two striped exits. Read each gauge from its local waterline.

## Checking an existing checkout

Run from Nightjar. Run `python -B Tools/Fathom/bindings.py` to compare the
enabled Udon records directly serialized in both scenes. This checks sets
of program references, prompts and reach values. It skips the three
RED_SIM lighting programs. It does not test prefab overrides, event
handling, swimming, or how the transitions feel in a headset.

For a geometry check, create Tools/Fathom/Output and run depth.py.
Use `python -B Tools/Fathom/job.py Saved` to print the C# statements for
the local Unity editor Roslyn runner. Start with only a saved, idle
Keelhouse scene open. The job opens Trials additively, isolates its
renderers on layer 30, inspects the stored meshes, renders ten views and
closes Trials. Check for automatic Mochie bakes or unsaved scene changes
after each run. Keep any unrelated edits separate.
Run `python -B Tools/Fathom/water.py Saved` on the exported faces.
The 5 cm sampling grid tests geometry before shader displacement.

## Reproducing the original edit

Use the Trials scene from bafca33f before the Sounding pool asset exists.
Keep an exact copy as Output/Before.unity. Generate Depth.fit with depth.py.
Run the Fit job for the original and preview views and check water.py Fit.
Run the Make job once to create the asset and record its local IDs.
Run install.py --install once with Trials closed. The installer requires
the original bytes. Without --install it checks the resulting scene using
the original snapshot and Make export. Then run the Saved job and checks
above. With Original and Saved captures available, run pack.py followed
by `node Tools/Fathom/test.cjs` to verify the offline comparison guide.
