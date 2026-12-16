# The pressure gallery

At X 222, follow the tube between Z 225 and 521. An analytical air pocket follows its two grades. KeelTide uses the feet, KeelWash uses the tracked head and BasinAir uses the camera. Check all three after changes to the tube. The inner profile uses a rectangular approximation of the roof. Keep the water mesh continuous over the submerged section.

The central floor uses a separate collision mesh. A short curved transition blends the grate into either approach. The pressure frames and seabed use the same geometry for rendering and collision. The previous shelf and frame assets remain intact.

## Local replay

Use the water triangles exported by Tools/Wash/Survey.cs.txt. Run python prepare.py from Tools/Wash, then dotnet run --configuration Release from Tools/Culvert. The replay exercises KeelTide and KeelWash directly with stand-ins for player and audio APIs. It checks 18 simulated passages, wet re-entry at three heights and the water directly over the pressure gallery.

## Installation record

Unity 2022.3.22f1 on 7dd02b60 with only Keelhouse loaded. Survey captured the original meshes and disk snapshot. Import saved the Udon programs after compilation. In Layout, insert Motion at // WALK and Camera at // CAMERA except during Save. Replace @phase@ throughout with Before, Preview, Save or Saved. Preview restores the original bindings after measurement. Save requires a clean scene, a matching snapshot and passing tests. Saved reads back the seven bindings. The large Output files stay local.

From the Nightjar root run python -B Tools/Culvert/scene.py and python -B Tools/Culvert/pack.py then node Tools/Culvert/test.cjs. The comparison uses eight editor views and the existing Wash preview. For a client check walk both grades, stop alongside the bunk, swim at the windows and listen above the roof. Check the level against voices in a populated instance.
