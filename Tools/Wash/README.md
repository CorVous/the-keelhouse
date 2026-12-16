# Under the vault

KeelWash follows the local listener in Assets/Scenes/Keelhouse.unity. The three original loops were synthesized in Field.cs from a fixed seed. Quay wash lasts 43 s, Vault draft 47 s and Weather side 53 s. Unity imports the 24 kHz sources as compressed Vorbis. No samples or plugins are needed for synthesis.

The sea is the one spatial source. It follows the listener horizontally at the surface returned by KeelTide. At height its gain falls away, leaving the overlapping stereo air layers. Exposure is a continuous approximation based on the hull cross section. Keep Exposure in sync with Keelhouse.cs when reshaping the hull. There is no room occlusion simulation.

The low-pass follows tracked head depth, including the raised Lockwater pools. Its three filters affect only this ambience. The component has no network state and never sets player tracking, movement, music or voice levels.

## Replay

From a clean Keelhouse scene run Survey.cs.txt in the Unity editor script runner to export the water triangles. From Tools/Wash run

    python prepare.py
    dotnet run --configuration Release -- audio
    python listen.py

The .NET 10 test runs KeelTide and KeelWash with substitute VRChat and Unity APIs. The replay builds a linear tree of the exported faces. The audio argument also renders the original loops under Output. listen.py compares them to the imported WAV sources, then makes a stereo audition and ZIP in Concepts/Keelhouse/Wash. The preview uses the measured gain and cutoff envelopes with an approximate filter and no headset spatialization.

Register, Import and Install record the original editor setup. Use Install.cs.txt with @check@ replaced by true to verify the scene without changing it. scene.py checks the original installation against the local before and recovery snapshots. These large files are excluded from Git.

## Listen in client

Check the quay, both pools, a deep swim, Forewater Dry below sea level, the roof and a quiet interior. Check for loop clicks and voice masking. Compare two listeners while only one dives. The offline replay cannot measure voice balance, spatializer behavior or voice stealing in VRChat.
