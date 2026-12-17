# The rain collector

Open Index.html locally after extracting the ZIP. The slider compares the same twenty camera positions before and after the work, in daylight or at night.

## Three stops

Rain Comb, X 1540 Z 628. The green pipe terminates in a flanged drain with a red handwheel. Check the pressure dial from the gallery and the level tube from behind the tank. The gauge, level and handwheel are static mechanical details. New cast posts close the ends of the two handrails. The collector fittings have simplified collision.

West Return, X 96 Z -244. Four stays now hold the cradle 1.34 m higher. The upper ends stay fixed. The shell, both distance meshes, collision, lens and RED_SIM point light move together in this edit. The lift is permanent. At 589 sampled points beneath the cradle and lens, the smallest measured vertical gap from the walkway rose from 2.00 to 3.34 m. These samples cover the centre and two offsets on the curved part of the walk. See Clearance.tsv for the individual readings.

Gale, X 1947 Z 684. The station lantern and sign assembly stand 66 cm higher at the foot of the stair. The smaller direction sign moved across the stripe to leave the passing lane clear. Its new base sits on the same concrete deck.

## Local checks

Each of 11 routes was walked both ways along three tracks at three controller heights (1.05, 1.85 and 2.35 m). The first pass uses Unity collision. The second adds temporary colliders for selected visible objects including the lens and lantern. The temporary objects are removed after testing. The 16 original failures on scene collision and 25 on the second pass fell to zero after saving. These figures describe simulations, not headset trials.

Routes.tsv includes the positions of the largest lateral and height deviations. Limits were 12 cm horizontally, 14 cm vertically from the predicted path and 6.5 cm of vertical movement in one simulation step. The Pitch ramp, Windlass, the West Lock turns and the Slings connection were checked on their actual walking lanes. They needed no additional geometry changes along those tracks.

Check the overhead clearance in VR and the blue light while walking uphill. Check the gauge in stereo and step off the Gale stair while turning toward the sea. Editor captures cannot establish comfort, frame time or multiplayer lighting.

## Project notes

Tools/Companion contains the local editor fragments. Export and West record the original geometry and view positions. routes.py follows the deck edges, casting.py generates the new fittings and clearance.py samples the shell and lens over the original walking surface. Layout uses the Walk, Plates and Save fragments. The Save phase writes the edits. Light synchronizes the raised point light to its Udon backing after saving. scene.py compares the resulting scene to the snapshot. Output contains the large temporary files and is ignored by Git.
