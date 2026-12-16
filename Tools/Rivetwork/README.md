# Rivetwork

The committed scene and assets already contain this work. The following is for reproduction in a clean copy of the prior scene at 01708501 only. Use the Nightjar root for the Python working directory. Run editor snippets from the Unity editor's Roslyn runner with Keelhouse as the only loaded scene. Output is local and ignored.

1. Run Export.cs.txt and Heads.cs.txt. The inputs include the original gallery frame layers and a second rail in The Keys.
2. Run python -B Tools/Rivetwork/fit.py, then Survey.cs.txt. The box survey cuts around protruding geometry at the sides of the ribs and matches the original climbing bolt locations to within the width of a plate.
3. Run forge.py, gallery.py, unbar.py and surface.py from this folder by relative path using Python 3. The last file derives the specialized shader from Keelhouse.shader. It preserves distance haze, baked exposure and stereo setup.
4. Replace both phase tokens in Apply.cs.txt with Final for the reversible preview. Review cameras and the 994 floor and capsule samples. Save writes new mesh and material assets and saves the scene. Saved compares those assets and the bindings with the inputs and captures the cameras again.
5. Run scene.py to check the intended scene delta, then pack.py and node Tools/Rivetwork/test.cjs for the offline viewer.

The high and low mesh sets for the pillars and wall fittings total 245,960 and 25,620 triangles respectively. Only one level per group is rendered. Low geometry is also used for static collisions. The Rain Comb bay has a separate collision mesh. Profile transitions in VR before publishing.
