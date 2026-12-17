# Standing ride checks

## Trials pier landmarks

The outer end of the three short tracks has a triangle, a red roundel and a diamond, in order from Gale to Salt to Sound. They share one static mesh and the existing car enamel. The brackets grip the far edge of the deck. There are no new behaviours or collision surfaces. In the centre aisle of the outbound Salt car the roundel passes from the end window to the side gate and then the other end. The bell sign clears the centre of the roundel at the apex. Other uprights briefly pass in front.

Use `python -B Tools/Transit/sightlines.py` from Nightjar to check the scene link, sample the outer bend against the clamp plane and write the seven camera stations. The clearance estimate uses the car's horizontal bounding rectangle and the track headings at 101 fractions per segment. It omits player limbs and tracking offsets. The editor snippet in Sight.cs.txt photographs a temporary copy of the models at those points. It requires a clean Keelhouse scene. The cameras aim directly at the mark for comparison. The rider code never targets a mark. The photos and Sight.html form the first page of the Sighting guide. The other page is the Forest and rail comparison under Forest.

Run `python -B Tools/Transit/daymarks.py` only to regenerate the mesh. The generator takes its vertex layout from the saved Nest compass asset. The template and the test scene are separate from the live railway program.

Run `python -B Tools/Transit/check_ride.py` from the Nightjar root after Unity finishes compiling UdonSharp and saving the railway program. This checks the source branch, a translation model, both scenes’ references and the runtime calls in the saved program. It cannot reproduce headset tracking or VRChat locomotion.

## Replaying the saved routes

From the project root, run `python -B Tools/Transit/Replay/replay.py` with Python 3 and the .NET 10 SDK. This reads both scenes, checks all four active seats on each car and runs the actual KeelRailway source against the serialized route points, stop times and offsets. All temporary data stays in the ignored Replay directories.

It follows the first car of every line for a full circuit at 30 Hz on desktop and at 15, 72, 90 and 120 Hz with simulated VR inputs. It checks the position on deck after a step and a jump, the requested room rotation and quiet frames at stops. Separate tests inject an eight-second server correction in either direction on the frame of boarding, then exercise seats, dismounts, a long frame and recovery. An empty car must still return to schedule immediately. While a local rider is present, a large correction can temporarily put their car out of sync with a friend's until the clock catches up or the rider exits.

The replay also compiles KeelCrossing directly and runs both boats in both saved scenes at those five rates. It reads each berth and hull rotation, checks gate positions every frame and compares the boat with a fresh client on the same clock every five seconds. The correction cases test leaving a seat, stepping off the tapered bow and recovering from a 600 ms stall. The independent rider and room rotations exercise the distinction between body yaw and tracking space. For Windows candidate 622ee268 the 660 fresh clock samples include 500 main-world and 160 Trials comparisons. They assume no network latency.

The tests use simplified yaw and position math and assume the client applies room translations exactly. They do not run Udon, model collision, simulate tracking latency or verify comfort. Use the fresh client test below for those.

## In a fresh local build of Keelhouse Trials

1. Walk onto a car without sitting. At the stop, look at one of the station clocks, then turn to face a side window. The stationary car should leave the view alone.
2. On departure, look left and right without moving your feet. Stop immediately if the view pulls back. With a second player, check that each person keeps independent control.
3. On the return bend, keep looking toward a fixed landmark. The floor should turn under you. Try a small physical step, a stick turn and a jump separately. The car should carry your point on the deck without forcing your heading.
4. Walk off, wait for the car to leave and reboard. Check a seat and the desktop controls separately. Both keep their earlier behaviour.
5. Watch the blue side panel, floor, end wall, station clock hands, lift gates and lift falls. Paint and wear should stay attached through turns. Highlights should respond to the surroundings.

## Editor comparison

An isolated copy of the six enamel renderers was photographed with fixed car-relative cameras at 0, 44, 46 and 90 degrees. Crossing 45 degrees used to switch projection planes. In the two-degree comparison the fraction of pixels changing by more than five levels of 8-bit luma fell from 2.73% to 0.09% on the side panel, 3.57% to 0.04% at the end wall, 1.12% to 0.07% in the aisle and 0.23% to 0.03% at the floor. These figures include changes in lighting, antialiasing and JPEG compression. They describe these editor views only.

