# Holdfast

The White Beds sit over a shelf that falls sharply away beneath the sounding run. These nine groups support the existing town without changing its dry walkways. A timber end meets a socket. A deeper crossing forks from one pier into two. Shallow shell feet reach the ground separately. Deep ones share a fluted trunk with open windows for swimming. Under the bath, the pearl sits in a spiral modelled on the chambers of an ammonite. There is no new texture dependency.

## How to reproduce

Use Python 3.11+ in the project root. The C# blocks expect Unity 2022, main thread execution and imports for UnityEngine, UnityEditor, System, generic collections and LINQ. Run them separately. To recreate the original comparison use a project copy with the scene from 3a04a380, Holdfast tools present, no Holdfast asset installed and Keelhouse open alone. Save the original scene first. Have the Spatway Output data from that pass available for the walking comparison.

1. Run Survey.cs.txt and Network.cs.txt to export the sources. Depth.cs.txt is the independent list of deep geometry. Check the generated Source.tsv against the archived Selection.tsv before using its numeric keys. The Holdfast authoring code reads World XYZ and colour. It does not write to the original mesh library.
2. Run Before.cs.txt in the editor to take the baseline captures and copy the scene bytes into Output. Use `python -B Tools/Holdfast/chamber.py` to rebuild all geometry including bent.py and reef.py. The .dat files each contain int32 vertex and index counts, float XYZ with RGBA bytes, then int32 triangle indices. The C suffix denotes the low detail mesh, shared with the physical surface.
3. Use `python -B Tools/Holdfast/job.py Final` to print the preview block. Run that C# in the editor. Check pictures and run `python -B Tools/Holdfast/verify.py Final`. The Save block is the only one that creates the asset or writes the scene. It requires unmodified scene bytes and matching test outputs. Use Saved for readback and validation of the installed data.
4. Run scene.py to compare serialized records, pack.py to test the saved results and prepare the local review folder, and `node Tools/Holdfast/test.cjs` to exercise navigation.

## Evidence and limits

The depth measurement samples the intended footing envelope at eight angles and compares it to Unity shelf hits. The upper test checks proximity to a foundation collider at each measured attachment point. The 29 shell sweeps test a single straight passage each. A grid search with continuous swept capsule segments checks a route to the dial. None of these simulates buoyancy or the VRChat runtime. The two mesh levels retain the town at distance. Their aggregate triangle counts are geometry counts, not a measurement of frame time.
