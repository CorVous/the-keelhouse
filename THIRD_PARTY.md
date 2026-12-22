# The Keelhouse third-party notices

The Keelhouse’s GNU Affero General Public License version 3 applies to the original work its contributors license under it. Third-party software, art and reference materials retain their own terms. No rights in those materials are granted by listing them here.

## Project dependencies

The project records Unity **6000.0.67f1** in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). Use the [Unity manifest](Packages/manifest.json) and [VPM manifest](Packages/vpm-manifest.json) to identify the packages they manage. Installed packages and the Unity package cache are local dependencies.

| Component | Source and terms |
| --- | --- |
| Unity Editor, modules and Post Processing 3.4.0 | Unity Technologies. Use the editor and package licenses accompanying the installed versions. |
| VRChat Base and Worlds 3.11.0-beta.3, including UdonSharp | VRChat. Both installed SDK license files point to the [VRChat SDK terms](https://hello.vrchat.com/legal/sdk). Obtain the SDK through VPM. Treat imported UdonSharp example utilities as SDK material. |
| [VRC Light Volumes](https://github.com/REDSIM/VRCLightVolumes) 3.0.1 | RED_SIM, MIT. VPM package `red.sim.lightvolumes`. |
| [Mochie’s Unity Shaders](https://github.com/MochiesCode/Mochies-Unity-Shaders) 2.0.2 | MochiesCode, MIT. Install `com.mochie.shaders` separately. The VPM manifest omits it. The desktop water setup uses Water, Normal 2, Normal 3 and Foam 4. |
| [MCP for Unity](https://github.com/CoplayDev/unity-mcp/tree/81542a7e86292b5c4c21b1782c5af23b567f45ce) 10.3.0 | CoplayDev. The Unity manifest pins the editor bridge dependency to a Git revision. See the [upstream license at that revision](https://github.com/CoplayDev/unity-mcp/blob/81542a7e86292b5c4c21b1782c5af23b567f45ce/LICENSE). |

## Separately licensed Unity assets

**RED_SIM Volumetric Fog** is a paid asset. The local `Assets/RED_SIM/VRCLV Fog/License_EN.md` permits compiled builds under its terms and prohibits sharing or uploading the editable asset files, including modified copies. Each person working with the asset needs their own copy. Keep the entire folder and its Unity metadata out of Git. The MIT license on the Light Volumes library covers that library alone.

**Bakery GPU Lightmapper** is installed under `Assets/Bakery` and `Assets/Editor/x64/Bakery`. Keep the tool, examples, binaries and associated metadata out of Git. Obtain a licensed copy separately. Review any extracted or modified vendor files before distributing a project snapshot.

## Supplied artwork

The following paths are relative to `Assets/Nightjar/Keelhouse/`. They identify supplied or derived material in the working project. These images were made with AI image generators (Google Gemini and Nano Banana) or derive from such images. The project owner chose to include them here. The AGPL applies to them only to the extent the project owner holds rights in them.

| Folder | Material and provenance |
| --- | --- |
| `Voices` | First Voice uses Gemini finishes for salt oak, foundry bronze, growing nacre and shell lime, plus painted projections for the chest and Ebb instruments. |
| `Outer Works` and `Chorus` | The Keepers sheet, Tide records painting and packed Tide surface atlas come from the instrument and surface batches. The atlas derives from three source maps. |
| `Swifts` and `Wood` | Eight Gemini finishes and two Walking Wood images. The [returns list](Concepts/Keelhouse/Swifts/Returns.tsv) pairs imported textures with original filenames and hashes. |
| `Witness Yard`, `Ridge` and `Mat` | Nano Banana supplied `Kiln brick.jpg`, the pigeon’s `Return paint.jpg` and `Reed screen.jpg`. See the [asset ledger](Concepts/Keelhouse/Asset%20ledger.md) for the returns and processing notes. |

Keep private handoff archives, unrelated reference images and original input batches separate from release files. Check the galleries in `Concepts` for supplied artwork, external photographs and local paths before sharing. The [CC0 texture credits](CREDITS.md#poly-haven-textures) apply only to the listed maps. The local catalog carries multiple licenses.

## MIT notices

The installed `LICENSE.md` files for Mochie’s Unity Shaders and VRC Light Volumes give the following respective copyright lines and identical permission and warranty text. Preserve the applicable notices with copies or substantial portions of either package.

```text
MIT License

Copyright (c) 2020 MochiesCode
Copyright (c) 2025 RED_SIM

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
