# The sounding line

At Salt Harp, enter open water on the west side of the north slip, around X 513.5, Z 3896. Swim forward with a downward gaze. Level out about 20 m down and swim south to the pipes at Z 3855. Follow the clear gap down the centre to the silt. Come back up along the same line and swim north before pressing Jump. Jump starts the ascent and an overhead beam can stop it. The ring itself has no interaction.

## Depth and comfort

The controller allows 96 m in open water. The bed under the shop is about 91.45 m below the surface. Its lowest surveyed elevation across the whole shelf is about Y = -93.1. Keelhouse now places respawn at Y = -106. Falling beyond the edge of a dry platform can therefore take longer to trigger respawn. The shallow Trials basin still has a 6 m limit and respawn at Y = -9. Swimming still uses player velocity. Gravity, tracking, voice and movement settings are unchanged.

The listener and swimmer now agree about water inside the pressure gallery and beneath the viewing window at Forewater. KeelWash continues to filter all three ambient layers below the old cutoff at Y = -35. The spatial water source stays at the surface. Depth naturally reduces its contribution.

## What the tests cover

The source replay links the production controller with test substitutes for tracking, input and physics. The route replay reads the main scene's actual 552 water faces and 1,103 index nodes. It runs four eye heights at five fixed update rates. The sample with a 1.75 m eye height and 90 updates per second supplies the camera positions and depth curve. Camera directions were chosen to show the surroundings. These are stills rendered in Unity at three Daywatch phases.

The round trip takes about two minutes with the simulated inputs. Unity tests the recorded feet with a capsule 70 cm wide, height at least 1.94 m or 20 cm above each eye height. The editor checked 31,519 moving segments with no contact. A separate set of nine horizontal sweeps crossed beneath Forewater at Y = -62. The lookup test covers 79,933 samples across its curved channel. The audio replay checks gains and filter cutoffs. Headset comfort, actual player collision, multiplayer and spatial audio levels still need a client test. No build or upload was made.

## Replay in the project

Use the project root. Survey.cs.txt exports the live water tree and snapshots the scene on the first run. Run the following from Nightjar.

    dotnet run --configuration Release --project Tools/Dive/Replay/Replay.csproj -- --route Tools/SoundingLine/Output

From Tools/Wash run Survey.cs.txt in Unity, then prepare.py and dotnet run --configuration Release in that folder. For the saved world, use Install.cs.txt with @PHASE@ set to Saved to repeat the PhysX checks. The Save stage was a one-time operation on the original scene. Compile and Persist are editor snippets for the Udon programs. The migration checks in programs.py and scene.py use the retained pre-edit assets and e54d1d65. Run views.py, Camera.cs.txt in Unity, then pack.py and test.cjs for the gallery.
