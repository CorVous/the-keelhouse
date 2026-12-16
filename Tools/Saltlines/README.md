# The Six Draws

From the western gauging stairs take the lower path along the Salt Harp. The six windlasses carry sample cords at successive heights. Their plates use the Lettersea basket numbers from Tools/Saltern. On the way to North Point the channel side of the rail catches salt. The dry rail stays bare. None of the new equipment moves or has an interaction prompt.

## Sources and placement

The painting in Concepts/Keelhouse/Harp/Salt Harp.png, the hanging eaves in HarpSpine.cs and the original six grades in Tools/Saltern informed the design. The square faces refer to the [hopper salt specimen](https://collection.sciencemuseumgroup.org.uk/objects/co8875/specimen-hopper-crystals-of-salt) already used for that district. These are original models using one existing material. No external assets were imported.

The signed distance check in gaps.py uses the actual pitch in plan at each station. The initial placement failed the visible mesh sweep. Moving two windlasses, setting the cranks back and moving the bolts to the sides of the shoes cleared the path. There are 29 wet bays and six impact points per channel. Coarser deposits and simplified arms retain the distant silhouette.

## Reproduction

Run from Nightjar. The one-time installation targets the main scene at 29abdb84. The C# files are editor Roslyn bodies. Do not install on top of a later scene.

1. Run `python -B Tools/Saltlines/bays.py` for coordinates. Survey.cs.txt checks the hanging racks at both levels of detail. Before.cs.txt takes the original photographs.
2. Run `python -B Tools/Saltlines/cast.py` and `python -B Tools/Saltlines/gaps.py`. The generator reuses meshkit, menders, Lettersea and the route data from Tools/Horizon. Those files remain unchanged.
3. Put Pair.cs.txt at // PHASE in Layout.cs.txt for preview and forced far photographs. For installation only, use Save.cs.txt instead and set write to true. This requires a clean scene and a new asset directory. The one new root has no saved collision or logic.
4. For postflight use the original Layout.cs.txt with check set to true and write false. Insert Photo.cs.txt with @phase@ replaced by Saved. This compares asset channels, LOD membership and transforms and checks 9,983 points against physical contacts and both model levels. The contacts added for inspection exist only in the editor test.
5. Run `python -B Tools/Saltlines/verify.py` at the installation commit to confirm the single root addition. Run `python -B Tools/Saltlines/pack.py` after the camera runs and `node Tools/Saltlines/gallery_test.js` for the guide. The packer reads two earlier images from Six grades. Galleries and staging data live outside version control.

Walk the lower route in VR to assess detail transitions, edge clearance and visibility in stereo. The saved mesh data adds about 8.3 MiB before packaging. The upload size is unmeasured.
