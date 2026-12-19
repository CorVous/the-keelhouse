# Listening points

Two independent changes for the working Keelhouse scene. All music is reused from the shipped Refrain WAVs. No new recordings, Udon behaviours, clocks or texture assets are needed.

## Integration

1. Replace the contents of Assets/Nightjar/Keelhouse/Tide/KeelWash.cs with KeelWash.cs.txt and retain the existing .meta and programme asset. Recompile UdonSharp. This changes the mix in any scene using this behaviour, including the shared trials component. No serialized fields changed.
2. Import ListeningPoints.cs.txt as Assets/Editor/Nightjar/ListeningPoints.cs. Open Keelhouse alone in edit mode. Run Tools → Nightjar → Build Listening Points, or invoke Nightjar.Keelhouse.BuildListeningPoints(). The editor updates two mesh assets immediately and leaves the scene dirty for inspection and saving.
3. Run twice and confirm only one Three small performances root. Expect two renderer children using the existing Flax material and three separate 3D AudioSource children. The Earshot count should grow by three on first integration and remain stable on rebuild. In the historical survey that means 148 → 151. Save, reload and check the Udon backing object retains the source and threshold arrays.

## The three voices

| Point | FL Studio arrangement | Source XYZ | Listening eye XYZ | Radius |
| --- | --- | --- | --- | --- |
| Lessons after work | Apron Strings | −98.942 3.19 282.249 | −99.155 3.58 280.25 | 12 m |
| Far awning | The Leeward Branch | 461.33 144.15 −1664.76 | 458.7 142.60 −1663.43 | 17 m |
| Nursery | Plum Stones | 625.70 106.45 −961.43 | 626 105.58 −963.85 | 15 m |

At the first site the keys and pipe rank already exist. At the second, two straps carry a wind chest under the original outrigger. The eight pipe lengths follow the rising and falling Tow Song phrase in semitones from A. At the third, five ceramic bells echo local fruit and the clay cups of First Soil. These are static instruments. New sounds join KeelEarshot's shared clock at entry. The dedicated audio children avoid taking over the shader animation slot held by other instruments. They use linear rolloff, mono spatial output, fixed pitch and zero Doppler. Listen outside, at the doorway, directly beneath the pipe ends, then an arm's length from the instrument. Verify the visible cases stay on screen throughout audible range.

## Ambience

The saved source survey puts just the three KeelWash layers within range at the survey spawn. A railway sound could not be established from those records. Quay wash previously tracked the head 1.75 m right and 1.05 m behind it. Near Yera it now stays at the seaward face of the pile at X −4.7 Z 3, beside the tide gauge. Across the next 18 m it blends toward the water below the listener. The three settled source gain reductions at spawn are about 8.45 dB for the wash, 5.85 dB for the chamber and 3.48 dB for weather. These are gain changes, not measured headset loudness. Away from Yera, surface water loses up to 1.51 dB in shelter. Full exterior exposure retains its former gains. Full immersion retains its gains and low-pass response.

The eight Menders Loft edits reduce overlapping continuous wind, air and strained-cable loops. Root water and Beneath the beds are now distinct shorter fields at 19 and 11 metres. The windlass and pawl cues retain their original levels. The transcript does not establish which sound the group disliked.

## Checks

Run `python -B Tools/SoundRevision/audit.py` from Nightjar. This compares the three installed mono FL masters byte for byte with Music/Across the Keel, checks distances against Tools/Earshot/Output/Sounds.tsv with the later pool correction, and exercises a mathematical copy of the settled gain and position equations. The nearest other surveyed instrument field was over 130 m clear and the theatre over 722 m clear. These use surveyed positions, including parked railcars. The editor also checks current Refrain, Tow Song and Bronze Tide source positions when installing.

A standalone Roslyn compile passed with local Unity 2022.3.22f1, UdonSharp and VRChat libraries, extracted geometry helpers and declarations for the surrounding partial class. Verify full UdonSharp compilation, play mode, VRChat source attenuation, network phase and HMD levels separately. In particular, rotate in Yera without translating, walk through the door toward the gauge, dive then surface, teleport to the outer shell and visit both levels of the nursery. Check quiet conversation, shell/sea blend, entry timing at speed, end-of-loop tails and the moving clappers at the original performances.
