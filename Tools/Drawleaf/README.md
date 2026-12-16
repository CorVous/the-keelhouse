# Drawleaf

Eighteen low berths for the Lace. Rooms.tsv records the original room schedules from LaceRooms.cs. Eighteen have a bunk or cot. The other eighteen now have a bed in the fourth bay, opposite the lamp bench. The new boats share six meshes, the Exchange material, and existing timber, linen and metal textures. One box collider under each mattress keeps its walkable surface flat. These are furnishings without any new interaction or station.

## Procedure

Start from caf59862 with Keelhouse open in isolation and an empty local Output directory. Use the Unity editor bridge for Survey and Fit. The candidate boxes clear the shell, furnishings and the existing Unity light probe points. The doorway check samples the first 4.4 m from the room centre. It only tests the newly added obstacles.

Run python -B Tools/Drawleaf/model.py from the Nightjar root. For Berths replace @PHASE@ with Turn and insert Camera at // CAMERA. Inspect the captures. With phase Save omit Camera and insert Save at // SAVE to create the mesh asset and save the scene once. With phase Saved use Camera only. The saved pass checks all vertices, mesh references, four contacts per bed, room entry and light probe clearances. Unity names the first mesh Drawleaf after its asset. The other five keep their variant numbers.

Use python -B Tools/Drawleaf/scene.py and python -B Tools/Drawleaf/pack.py for the serialized delta and offline gallery. These are Unity editor checks. VRChat headset movement has not been verified.
