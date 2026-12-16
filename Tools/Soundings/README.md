# Rushes · The wick fields

Unzip Rushes.zip and open Index.html. Start at the weirs, then compare the Reed and Plume walks at standing height. The divider compares two renders in one editor frame. Each page links to a separate capture after saving.

## Where the work goes

Rendering the Salt Harp view and reading its pixels back took a median of 22.43 ms with the original planting. Removing all small distant renderers temporarily brought that to 12.49 ms. Isolating just the wick fields' instanced plants brought it to 19.69 ms. The remaining cost includes many small, separately rendered structures across the central settlements. These isolation tests overlap. They cannot be added together. No temporary visibility settings are installed.

The new arrangement keeps the 3,523 original close models, including the tall seed heads and the downstream drifts. At distance 3,163 of their silhouettes now share 442 patches. Another 360 use individual models at both distances. All 802 final levels extend to zero screen height. This saves 2,721 renderer components and as many individual detail groups. It preserves every authored blade and the same material. It adds 15,843,944 bytes of raw vertex and index buffers before any packing or runtime overhead. The effect on compressed upload size has not been measured.

## Walking through the fields

The first trial used broad 36 m squares. From the weirs this changed 35,731 of 921,600 pixels by more than 12 levels in one or more colour channels. The chosen groups share a 29 m square and a similar detail transition distance. They contain 3 to 16 plants. This lowered the count at the weirs to 21,475. Across the ten eye-height path views, 13,464 of 9,216,000 pixels changed by that measure. A screen-space threshold holds close detail for at least nine metres beyond the patch's bounding sphere at 110 degrees vertical field of view and a detail bias of one. Check the transition in motion in a headset, especially when descending from the upper basins.

## Measurements

The table uses median milliseconds per 1280 × 720 Unity editor camera render with synchronous readback. Each series has 13 samples after three warmups. The original and chosen trial alternated within one run. The saved scene was measured in a later run. Host load and shader state vary between runs. The improvement at Salt Harp was smaller on the later run. These figures do not measure VRChat frame time.

| View | Original | Trial | Saved |
| --- | ---: | ---: | ---: |
| Lark | 22.48 | 20.67 | 20.75 |
| Salt Harp | 22.47 | 20.54 | 22.10 |
| Reed walk 3 | 10.89 | 10.24 | 10.20 |
| Upper terraces | 12.01 | 11.01 | 11.03 |
| Weirs | 16.46 | 15.38 | 15.00 |

## Reproduction

The source checkpoint is d6e1e912. Use python -B Tools/Soundings/verify_beds.py --preflight there with the new tools present. Diagnostic.cs.txt is the original editor isolation test. For temporary comparisons, substitute Trial.cs.txt at the ACTION comment in Beds.cs.txt or Fine.cs.txt. Install.cs.txt uses the same insertion point in Fine.cs.txt and requires Selected.tsv to match. It is a one-time installation on the original planting.

On the saved revision run Check.cs.txt through the Unity editor connection, then python -B Tools/Soundings/verify_beds.py from the project root. The editor check compares all 515,876 grouped vertices, transformed normals, colours and 233,236 triangles with the five original source meshes. The scene check compares all serialized objects to the source checkpoint. It checks original stem meshes and renderer settings, remaining light and collision objects, unrelated structures, the original hierarchy outside these plants, and the last detail level of every new patch. Run gallery.py with the local Output folder present to rebuild the ZIP.
