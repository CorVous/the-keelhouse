# Tow Song · Both Banks

The shadow theatre melody travels from one bank of Lockwater to the other. Eight bars in 3/4 at 100 BPM form each scene.

| Time | Section | Listen for |
|---|---|---|
| 0:00 | A lantern opens | The reed and the bottle share the call A–B–D–E. The answer is G–E–C♯–D. |
| 0:14.4 | Both banks | A glass bell takes the tune. A lower flute answers from the opposite bank. |
| 0:28.8 | Below the lock | The celesta plays all eight notes backwards over sustained chords. |
| 0:43.2 | Tow them home | The tune returns with passing notes, then breaks apart into individual plucks. |

Open **Tow Song - Both Banks.flp** in FL Studio 2026 in Song mode. The 12 instruments use Sytrus factory patches layered and arranged in the Piano roll. The mixer has a shared reverb send. The listening master adds gain, peak limiting and a tail fade in FFmpeg. The project plays more quietly than the master. No sound from the earlier Python renders is used.

## The Long Fish

Theatre contains separate FL projects and mono masters for the tune and the mallet. The timing preview combines them according to the KeelPageant code, including lower-pitched hits on bars 1 and 5. Only the separate parts are intended for Unity. The performance lasts 14.4 seconds with 80 ms of silent padding on the song file. No changes have been made to Unity.

## Sources

The FL projects contain the editable instruments, mixer and performance. Tow Song.cjs is the note and routing source for the local fLMCP builder. Master.ps1 documents the finishing steps for fresh raw FL renders named Take 2.wav, Stage.wav and Hide.wav in Studio. It refuses to overwrite existing masters. Studio is the local work folder and is excluded from Git.
