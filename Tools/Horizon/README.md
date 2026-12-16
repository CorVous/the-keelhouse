# Salt Harp distance study

This change keeps the original 1,749 detailed fans. The low detail geometry for 812 of them is now in 225 local meshes. The remaining 937 plants still choose their level independently. Each group has a zero final threshold. There is no extra culling mechanism or runtime script.

## Reproducing the review

The recipe is specific to Nightjar at 1d441e04. Use a separate copy at that revision with this tool directory present to replay the installation. Run Python from the project root. The C# files are Unity editor Roslyn bodies using the same editor imports as Tools/Range. The D3D11 camera counter uses the existing Hidden/Nightjar/Horizon recorder shader.

1. With just the saved main scene open, run `python -B Tools/Horizon/verify.py --preflight`. Run Measure.cs.txt with @PHASE@ replaced by Before, then Inventory.cs.txt. The counters use a temporary material property and restore each block in a finally clause.
2. Run `python -B Tools/Horizon/cluster.py`. Execute Sim.cs.txt and then `python -B Tools/Horizon/motion.py`. Routes.tsv contains the original Harp paths. Motion uses a projected sphere approximation with vertical field of view and LOD bias. It does not test eye motion or stereo rendering.
3. In Layout.cs.txt replace both @NAME@ markers with the same candidate name and substitute Test.cs.txt for the // ACTION marker. Run once each with Fine, Tight and Wide. This switches temporary copies for the original renderers during the comparison only. Confirm Fine/Beds.tsv matches Selected.tsv.
4. The **one-time scene edit** substitutes Save.cs.txt for // ACTION in the Fine layout. This creates HarpBanks, reparents the close models, replaces the corresponding far models and saves Keelhouse.unity. The inspected before and after versions are in Git. Do not install twice.
5. Run Post.cs.txt in the saved project. This checks 132,078 vertices, normals, colours and triangle indices against the original models, then photographs the same 25 views. Run Measure.cs.txt again with After. Run `python -B Tools/Horizon/verify.py` for a source and saved scene comparison, then `python -B Tools/Horizon/pack.py` with the original measurements still in Output. These checks target this commit, before any subsequent scene edits.

## Results

The 15 m option changed 774 pixels by more than 12 levels across 25 matched 720p views. The 22 m and 34 m alternatives changed 5,355 and 18,871. In the 36-view selection study the mean fell from 4,025 to 3,685 mesh renderers. Average triangles rose by 101. No other selections changed. The new mesh data is about 3.78 MiB raw, excluding asset and runtime overhead.

The selected renderer count does not measure draw calls. The original material already supports instancing. The editor camera timings include readback. Some views were slower on the separate saved run. Confirm performance and detail changes from a moving viewpoint in the client.
