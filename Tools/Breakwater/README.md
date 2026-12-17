# Keelhouse pools

The desktop Mochie shader at Packages/com.mochie.shaders version 2.0.2 supplies the surface, lighting, stereo sampling, animation and depth code. The pool variant in Assets/Nightjar/KeelPools.shader shares one named refraction capture across queue 2900. Its 42 materials all have depth writes enabled and caustics, underwater processing and depth of field switched off. It omits those unused passes and the waterline passes that serve them. The six opaque materials and eight later flowing layers still use the package shader. Their underlying views can differ. No mesh changes or runtime scripts.

The variant includes the MochiesCode MIT notice. Keep this credit with the source. derive.py shows how to reproduce it from the installed package. Revisit the specialization when updating that package or changing any of the above material settings. Assign the package shader to any new surface that needs to refract another pool. Daywatch already holds direct references to these materials. Historical editor comparisons checking a literal shader name must include both desktop names.

## Measurements

Across 240 alternating pairs, the median paired render and readback reduction was 6.27%. The tuned view finished sooner in 202 pairs. The test used 1280 × 720, D3D11, 2× MSAA, depth enabled, one settling frame, two warmup pairs and 24 retained pairs per camera. See Pairs.tsv and Times.tsv. Individual column medians and median paired percentages measure different things. The GPU was an RTX 3060 Laptop. This timing includes editor overhead.

Pixels.tsv compares 44 positions before JPEG encoding. At Crest, 33 pixels had a channel change greater than 12 on an eight-bit scale. No other camera exceeded that threshold. No channel difference exceeded 24. Check overlapping water, the salt terraces, the home pools and the headset waterline during the next stereo visit. Named screen captures can change how overlapping transparent surfaces combine.

## Audit

The initial test used temporary material copies. After import all 42 specialized materials retained the original reflection and light volume keywords. The other 14 water materials kept the original shader. Run materials.py check and verify.py in the project root at this checkpoint. They use the original snapshots in Output and only apply to the pre-probe scene. The installer takes prepare then apply against the original source. Test.cs.txt uses POST true, FOLDER Saved and PAIRS 24 after installation. The timing control is a temporary clone with the original shader. Diagnostic.cs.txt and ProbeStudy.cs.txt are reversible editor diagnostics. No visibility switches are installed in the world.
