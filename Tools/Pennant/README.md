The players’ door
Keelhouse, 17 December 2026

Open Index.html offline and use the slider to compare the two sides of each joint. The day and night views come from Unity. The last three stops show existing approaches where the old navigation line crossed the display or grazed an end post.

The timber entrance and the blue Slings bridge follow the sloping road edges. The Head Reach spur ends at the main deck. The spur and three northern approaches have metal expansion joints. Existing renderer slots carry the plates. The kites and the north feeder are unchanged.

Routes.tsv covers 12 lines on ten approaches, three heights from 1.05 to 2.35 m, centre and two lateral offsets of 52 cm, both ways. One run uses scene collision. A second adds temporary collision to selected visible features to catch clipping. On the two Salt aprons the closed decorative strips have inward faces, so the check compares their top surface to the real floor every 5 cm instead of giving the buried edges extra collision. The largest measured gap at the trim was under 6 cm.

The old entrance crossed the road plane at an angle. 30 checks exceeded the expected height envelope on the theatre turn before the work. All 432 passed after saving. These are local CharacterController checks. Headset comfort, networking and performance still need a client pass.

Sources in Tools/Pennant. Run Export with Plates at VIEW on the original scene, then routes.py, joints.py and Old. Layout includes Walk at WALK. Include Close at VIEW inside a block with stage set to phase for Preview and Saved. Insert Save at SAVE for the Save pass only. Run pack.py and node test.cjs from the project root. Output is local scratch space. The input scene must match the original snapshot before Save.
