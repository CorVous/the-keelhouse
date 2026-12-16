# Standing ride checks

Run `python -B Tools/Transit/check_ride.py` from the Nightjar root after Unity finishes compiling UdonSharp and saving the railway program. This checks the source branch, a translation model, both scenes’ references and the runtime calls in the saved program. It cannot reproduce headset tracking or VRChat locomotion.

## Replaying the saved routes

From the project root, run `python -B Tools/Transit/Replay/replay.py` with Python 3 and the .NET 10 SDK. This reads both scenes, checks all four active seats on each car and runs the actual KeelRailway source against the serialized route points, stop times and offsets. All temporary data stays in the ignored Replay directories.

It follows the first car of every line for a full circuit at 30 Hz on desktop and at 72 and 90 Hz in VR. It checks the position on deck after a step and a jump, the requested room rotation, and quiet frames at stops. Separate tests inject an eight-second server correction in either direction on the frame of boarding, then exercise seats, dismounts, a long frame and recovery. An empty car must still return to schedule immediately. While a local rider is present, a large correction can temporarily put their car out of sync with a friend's until the clock catches up or the rider exits.

The tests use simplified yaw and position math and assume the client applies room translations exactly. They do not run Udon, model collision, simulate tracking latency or verify comfort. Use the fresh client test below for those.

## In a fresh local build of Keelhouse Trials

1. Walk onto a car without sitting. At the stop, look at one of the station clocks, then turn to face a side window. The stationary car should leave the view alone.
2. On departure, look left and right without moving your feet. Stop immediately if the view pulls back. With a second player, check that each person keeps independent control.
3. On the return bend, keep looking toward a fixed landmark. The floor should turn under you. Try a small physical step, a stick turn and a jump separately. The car should carry your point on the deck without forcing your heading.
4. Walk off, wait for the car to leave and reboard. Check a seat and the desktop controls separately. Both keep their earlier behaviour.
5. Watch the blue side panel, floor, end wall, station clock hands, lift gates and lift falls. Paint and wear should stay attached through turns. Highlights should respond to the surroundings.

## Editor comparison

An isolated copy of the six enamel renderers was photographed with fixed car-relative cameras at 0, 44, 46 and 90 degrees. Crossing 45 degrees used to switch projection planes. In the two-degree comparison the fraction of pixels changing by more than five levels of 8-bit luma fell from 2.73% to 0.09% on the side panel, 3.57% to 0.04% at the end wall, 1.12% to 0.07% in the aisle and 0.23% to 0.03% at the floor. These figures include changes in lighting, antialiasing and JPEG compression. They describe these editor views only.

