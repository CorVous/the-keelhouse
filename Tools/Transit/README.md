# Standing ride checks

Run `python -B Tools/Transit/check_ride.py` from the Nightjar root after Unity finishes compiling UdonSharp and saving the railway program. This checks the source branch, a translation model, both scenes’ references and the runtime calls in the saved program. It cannot reproduce headset tracking or VRChat locomotion.

## In a fresh local build of Keelhouse Trials

1. Walk onto a car without sitting. At the stop, look at one of the station clocks, then turn to face a side window. The stationary car should leave the view alone.
2. On departure, look left and right without moving your feet. Stop immediately if the view pulls back. With a second player, check that each person keeps independent control.
3. On the return bend, keep looking toward a fixed landmark. The floor should turn under you. Try a small physical step, a stick turn and a jump separately. The car should carry your point on the deck without forcing your heading.
4. Walk off, wait for the car to leave and reboard. Check a seat and the desktop controls separately. Both keep their earlier behaviour.
5. Watch the blue side panel, floor, end wall, station clock hands, lift gates and lift falls. Paint and wear should stay attached through turns. Highlights should respond to the surroundings.

## Editor comparison

An isolated copy of the six enamel renderers was photographed with fixed car-relative cameras at 0, 44, 46 and 90 degrees. Crossing 45 degrees used to switch projection planes. In the two-degree comparison the fraction of pixels changing by more than five levels of 8-bit luma fell from 2.73% to 0.09% on the side panel, 3.57% to 0.04% at the end wall, 1.12% to 0.07% in the aisle and 0.23% to 0.03% at the floor. These figures include changes in lighting, antialiasing and JPEG compression. They describe these editor views only.

