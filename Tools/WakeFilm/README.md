# The Keelhouse walkthrough

The 144-second cut uses 29 camera moves and 3,456 separately rendered frames. Unity captures the saved scene in a separate editor batch session. The captures use the world’s sky clock, light clustering, water, native detail groups with LOD bias 3, 4× MSAA and no directional shadow maps. Transport shots position the carriage along its recorded rail spline. The camera alternates between eye-level walks and cinematic views. The server simulation, players, interactive controls and unrelated Udon animation are absent. The soundtrack combines the world’s music masters with spot effects in a stereo edit. Captions are fictional visitor notes.

## Edit

The FL Studio cut opens with the first 16 bars of `Music/Lockwater/Second take/Tow Song - Both Banks II.wav`. The bells enter at 15.25 s in the canal shot. Apron Strings takes over at 29.65 s on the crossing. The other five pieces use the same masters as the new Unity build. The shadow play in the world uses the shorter performance from The Long Fish.

The video and artwork are in the project’s Walkthrough folder. The edit stays local. The timing and camera moves are in sequence.py. The start time is the end time of the previous shot. The output directory holds the JPEG originals, shot order, title file and stereo WAV. These intermediates are excluded from Git.

From Nightjar run `python -B Tools/WakeFilm/mix.py` in an environment with NumPy, then `python -B Tools/WakeFilm/cut.py` with FFmpeg on PATH. Run qc.py for the frame-to-frame luminance check. To audition clips from a future VOD, keep the horn entry at 44.85 s and the answer in the Listening Pool at 121 s. The passage from 51 to 56.75 s can take a trolley reaction. The walk at 67 to 70.75 s is a second option. Check consent for any identifiable voices and avatars before posting.

## Recapture

For the cover still, run `python -B Tools/WakeFilm/poster.py` during the batch session below, before creating the finish file. Wait for print.done. After cut.py has created Titles.ass, run `python -B Tools/WakeFilm/cover.py poster/0000.jpg` to add the lettering.

Use an empty Output directory for a new run and preserve the earlier one outside Assets. Copy Cinema.cs.txt to Assets/Editor/Nightjar/KeelCinema.cs in a closed project. Run the Unity editor version in ProjectSettings/ProjectVersion.txt with `-batchmode -force-d3d11 -projectPath "<project>" -executeMethod Nightjar.KeelCinema.Run` and leave graphics enabled. Run `python -B Tools/WakeFilm/sequence.py master` once. Wait for master.done. Create a file named finish in Output to release the batch session. The renderer also exits after 22 idle minutes. Remove the temporary editor script and its .meta after Unity exits. No change to the scene is required.
