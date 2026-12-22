# The Keelhouse · Red Sail

[Watch the second cut](../../Walkthrough/The%20Keelhouse%20-%20Red%20Sail.mp4) · [View the shot samples](../../Walkthrough/Red%20Sail%20-%20preview.jpg)

A 144-second cut with five new camera moves captured in the saved Windows version 6 scene, revision 61aa36d3. The other 3,089 frames come from the [original shoot](README.md). The FL Studio edition supplies the audio directly. This local edit uses no footage or voices from the group visit.

|Time in seconds|New material|
|---|---|
|18.75–21.90|The four notes in the market lead to the two fish whistles.|
|24.25–26.65|Shears hang beside a bolt of striped cloth.|
|26.65–29.65|The camera moves down the warp and into the two pale stripes.|
|29.65–33.50|The stripes reappear on a toy sail. The cut lands on the entrance of Apron Strings.|
|107.00–109.86|From the birds on the ground to a nest above the First Soil beds.|

The cuts round to the nearest 24 fps frame. The captions about the school come in a little later to give the sail time to register.

## Local edit files

From Nightjar, use `python -B Tools/WakeFilm/inserts.py` to write the camera data. Run [Inserts.cs.txt](Inserts.cs.txt) through the local Unity bridge with the clean Keelhouse scene open. It renders 367 frames into Output/RedSail and releases the temporary camera. It leaves the current editor lighting in place.

Run `python -B Tools/WakeFilm/sailcut.py check` to count missing frames. Omit check to encode when the destination is free. The script uses the original JPEGs, caption styles and grading, and copies the AAC track from the FL Studio edition. The existing movies are protected against overwrites. Use `python -B Tools/WakeFilm/sailcheck.py` with NumPy, FFmpeg and FFprobe available to decode every frame, compare the audio, inspect the new shots for abrupt changes and produce the preview.

