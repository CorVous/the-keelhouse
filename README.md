# The Keelhouse

A VRChat world set in a working reef yard. Lockwater sits along the interior waterline. Start with the [creative brief](Concepts/Keelhouse/Creative%20brief.md) and [asset ledger](Concepts/Keelhouse/Asset%20ledger.md).

## Local project

Use Unity **2022.3.22f1**, Git and Git LFS. Install Git LFS before checkout and ensure all large objects are available before opening Unity. This local repository has no configured remote. A copy of the working tree alone omits older scenes. A Git bundle alone omits the LFS media. Back up the project with its hidden Git directory, including the LFS objects, and keep the separately licensed tools available.

Restore VRChat Worlds 3.10.6 and VRC Light Volumes 3.0.1 with the VRChat Creator Companion using [vpm-manifest.json](Packages/vpm-manifest.json). Restore Mochie’s Unity Shaders 2.0.2 to Packages/com.mochie.shaders and install licensed copies of Bakery and RED_SIM Volumetric Fog before opening the project for editing. The [Unity manifest](Packages/manifest.json) also pins Unity MCP. See [dependency and artwork notices](THIRD_PARTY.md) for details.

The saved scenes include private VRChat world associations. Keep those intact in this project. Review IDs and asset permissions before sharing a copy. Only the world owner should initiate uploads.

## License and attribution

Original code and original world content, to the extent the contributors can license them, are offered under the [GNU Affero General Public License version 3 only](LICENSE) (AGPL-3.0-only). Keep the [credits](CREDITS.md), license and applicable third-party notices with distributions. Third-party tools, media and supplied artwork retain their own terms.

