# The archive of storms

Between Reef and Draft the Gale line follows the sea walk for about 1.25 km. Two original routes into the outer galleries pass the wheel and wind stair. This crossing makes the middle of the gallery loop accessible from the sea walk. Start near (1675.6, 68.5, −1946.5). The recorder and the public exhibit describe a past storm and stay still. The diagram above each gate, the drum, the table and the clay slip sample the same curve. The gate faces carry teku and vaha from Lettersea.

The bridge has two ramps and a landing on top of a tide well. Its clear route through the recorder apron stays on the centre line. The 35.35 m span takes about 18 seconds at 2 m/s. The deck clears the old railings. The arch and all hardware use the existing Foundry bronze shader material. The two mesh levels total 25,748 close triangles and 10,132 distant triangles. The long well casing stays visible from the sea.

## Editor procedure

Use Nightjar as the working directory. The installed models are in Assets/Nightjar/Keelhouse/Gull. Regenerating the source buffers leaves the scene alone.

1. Run `python -B Tools/Gull/build.py`. The geometry helpers live under Tools/Lockwater.
2. For the saved installation, put Views.tsv in Concepts/Keelhouse/Gull. In Layout.cs.txt set check true, leave write false and replace the phase comment with Check.cs.txt. Execute the assembled snippet through the Unity editor in a clean Keelhouse scene. This validates both mesh levels, probes the deck and writes the Saved views and circuit log.
3. Run `python -B Tools/Gull/verify.py` for a direct comparison with 1130b4c7. This check describes the installation commit. Future scene additions will change its record counts.
4. The Before captures are from the original site, with the new root inactive. With both sets present, `python -B Tools/Gull/pack.py` builds the offline gallery.

For the original installation on 1130b4c7 only, the layout snippet with both flags false creates a disposable preview. The camera block in Check.cs.txt can run separately at the phase comment for pictures. To install, set write true and use Save.cs.txt at that comment. The save checks the walking samples and will refuse to overwrite an existing asset directory. Survey.cs.txt records original geometry near the roof and hall. The probes approximate a visitor and cannot measure headset comfort or the behaviour of the VRChat client.
