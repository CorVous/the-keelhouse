# Fog and reflections

Windows desktop candidate 622ee268, Unity 2022.3.22f1, Direct3D 11. No scene, material or vendor shader edits. The checked .vrcw is unchanged.

## What the warnings mean in this scene

Three compiler warnings name early returns in the RED_SIM froxel resolve shader. The two mirror predicates explicitly return booleans on their branches. The ray setup assigns its outputs before the cull return. The editor test exercises ordinary and reflected views but does not prove all generated stereo variants are correct.

The fog manager disables the extra volume for world mirrors. Unity reported no enabled VRC mirror component on any active scene object. The shader clips reflected draws when there is no mirror volume. This explains the nearly unchanged reflected images. A user’s personal mirror may omit the haze and the lens glow. This test does not simulate the VRChat personal mirror.

The four shadow warnings concern implicit texture gradients in the low quality adaptive point shadow blur pass. The package source documents the need for implicit gradients to preserve the anisotropic footprint. All 72 active PointLightVolumeInstance components reported Shadows and AutoUpdateShadowMap off and no shadow texture. Their light can still illuminate the fog. Do not infer that other kinds of shadows are disabled.

## Measurement

Five 1200 × 900 views were rendered first with the fog renderer suppressed and then with it enabled. Each pair was repeated 32 mm left and right of centre with parallel camera directions, plus a centre view with the horizontal camera basis reversed and winding corrected. All 30 renders used the SDK thumbnail target so the fog preview built a fresh grid at each camera. The test checked the camera and grid origins during rendering and restored the target and render state afterwards. The Unity scene stayed clean.

Mean change is the sum of absolute 8-bit red, green and blue channel differences divided by the channel count across the image. The largest difference between the two offset cameras’ mean changes was under 0.004 on the 0–255 scale. The blue sling appeared at both offsets. No reflected pixel changed by more than three channel levels. These are whole-image checks. They cannot establish pixel alignment or comfort on an actual headset.

In the headset compare the edge of the blue light under the shell with one eye at a time. Turn toward the distant water at Seed and look for haze that jumps, goes black or disappears in just one eye. Check a personal mirror separately if you use one.

## Local workflow

The project keeps the source under Tools/Reflections. Run Read.cs.txt in the Unity editor bridge with only the clean main scene open. Run Camera.cs.txt with @n@ replaced by 5. Run Compare.ps1 from Nightjar with PowerShell 7 on Windows, then python -B Tools/Reflections/verify.py. The images and raw logs live in the local Output folder. The test kit builder copies them into Fog.
