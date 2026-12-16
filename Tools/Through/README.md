# Nursery crossing
The two sculpted growing rooms with curved galleries now clear their stair supports. Room one also has a south arch aligned with the dark boardwalk and a bench to the side. The full-resolution meshes carry collision. Both distant meshes use the same profile, with the original vertex colors and UVs.

Use the local Unity editor bridge with Keelhouse alone at 1b6858ad. Read captures the original snapshot for verification. For Layout substitute Before or Final for @phase@ and insert Walk at // TEST and Camera at // CAMERA. The one-time Save operation runs with Walk and Save at // SAVE without a camera. Saved repeats the walk and camera checks and compares the saved meshes to the preview. Use scene.py for the serialized delta and pack.py to compare the pictures. Output is local only.

The editor CharacterController samples both directions with a 28 cm radius at three heights. It follows seven lanes on each approach, three lines around the turn and three up each gallery. Stair routes stop before the end rail. This does not test a VRChat client.

Lighting and Coverage are independent read-only checks of the loaded scene. Pool.tsv records camera poses for the water question.
