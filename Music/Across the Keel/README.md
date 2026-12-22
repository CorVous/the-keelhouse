# Across the Keel

These six FL Studio projects follow the regional scores in `Concepts/Keelhouse/Refrain/Masters`. The original masters there are archival. The live Unity clips are in `Assets/Nightjar/Keelhouse/Refrain`.

Open the FLPs with FL Studio 2026. Render in song mode, stereo WAV at 44.1 kHz with the effect tails. Save each in Renders under its title. Use School.wav for the corrected Apron Strings bounce. Its six quarter-note pulses at 198 BPM give two groups of three per bar at 66 BPM.

`python finish.py` uses FFmpeg to master the bounces. It restores the 180 ms pickup, matches the original mono playback windows and checks the level of each piece. The first run backs up the installed Unity WAVs to Renders/before. After listening, run `python finish.py --install` to verify all six files and copy them into Unity without touching their GUIDs.

`node Arrangements.cjs` writes the fLMCP build specifications under Renders. It does not change the FLPs. These reference the local Sytrus and reverb presets shipped with FL Studio. No preset library is included here.
