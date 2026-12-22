# The Keelhouse

Open [Keelhouse](Assets/Scenes/Keelhouse.unity) for the world. Use **Tools → Nightjar → Open trials** for [Keelhouse Trials](Assets/Scenes/Keelhouse%20Trials.unity), then **Leave trials** to return. Save edits before switching. The third scene, Nightjar, is retained for its baked lighting reference. Keep adjacent data directories intact. Use commits for revisions of the two working scenes.

## History

- `upload/keelhouse-v1` preserves the scene bytes from the private upload and the separate Recital Trials scene under their stable paths. The two scenes have distinct world IDs.
- `archive/scene-shelf` contains all 107 earlier scene files and their original metadata with the shared assets present at migration time. Historical scene files do not reconstruct every past version of a dependency. The original files called Keelhouse and Keelhouse Trials on this tag are early studies. The uploaded sources on the tag were Keelhouse Yoke and Keelhouse Recital Trials.
- List earlier files with `git ls-tree -r --name-only archive/scene-shelf -- Assets/Scenes`. To inspect a snapshot, run `git archive --format=zip --output="../Yoke-review.zip" archive/scene-shelf -- "Assets/Scenes/Keelhouse Yoke.unity" "Assets/Scenes/Keelhouse Yoke.unity.meta"` from this directory with an unused output filename. Extract outside Unity. Keep duplicate GUIDs out of Assets.
- Some one-off editor generators refer to historical scenes. Use the working scenes directly for normal editing and testing.

The Keelhouse is a VRChat world set in a working reef yard. Folders and code keep its earlier working name, Nightjar. Lockwater sits along the interior waterline. Start with the [creative brief](Concepts/Keelhouse/Creative%20brief.md), [first playable route](Concepts/Keelhouse/First%20walk.md) and [asset ledger](Concepts/Keelhouse/Asset%20ledger.md).

## Lockwater

The [waterfront source](Tools/Lockwater/README.md) includes the generators for the listening station, Mender’s Slip, market, instrument maker, crane fittings, dye yard, homes and kitchen. The [creative brief](Concepts/Keelhouse/Creative%20brief.md) captures the principles for further work. Local playtest notes and camera galleries are kept in Concepts/Keelhouse.

## Opening the project

This branch is for Unity 2022. The `unity-6` branch has the Unity 6 version with the VRChat SDK beta.

Use Unity **2022.3.22f1**, and Git. The files are stored directly in Git, without Git LFS. The full clone is about 3 GB. Walkthrough videos and some review captures are kept outside this repository. Commit hashes quoted in older notes may refer to the history before the move away from Git LFS.

Restore VRChat Worlds 3.10.6 and VRC Light Volumes 3.0.1 with the VRChat Creator Companion using [vpm-manifest.json](Packages/vpm-manifest.json). Restore Mochie’s Unity Shaders 2.0.2 to Packages/com.mochie.shaders and install licensed copies of Bakery and RED_SIM Volumetric Fog before opening the project for editing. The [Unity manifest](Packages/manifest.json) also pins Unity MCP. See [dependency and artwork notices](THIRD_PARTY.md) for details.

VRChat world IDs are blank in this repository. To upload your own copy, let the VRChat SDK assign a new ID.

## License and attribution

Original code and original world content, to the extent the contributors can license them, are offered under the [GNU Affero General Public License version 3 only](LICENSE) (AGPL-3.0-only). Keep the [credits](CREDITS.md), license and applicable third-party notices with distributions. Third-party tools, media and supplied artwork retain their own terms.

