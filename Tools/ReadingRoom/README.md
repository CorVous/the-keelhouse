# Ridge reading cabinet

The cabinet sits on the low drawers at the west window of the lower archive at Ridge. From the entrance, circle left around the relief table. A useful head position is (491, 799.57, 2339.567), looking toward (488.57, 799.86, 2339.567). The six ivory pictograms are the keys. Press any key to turn the two cylinders, then watch its model. Press the same key to see the demonstration again. A person can try all six alone or choose a mark for a friend to find elsewhere. The little red index shows the last selection.

## What the marks say

The phrases follow Concepts/Keelhouse/Lettersea/Signs.tsv and lettersea.py. The floating vowel marks are gold. Their consonant shells are ivory. Four key pictures reuse the paired stroke paths from Tools/Emblems/Trades.tsv. The bell and gate pictures were drawn for the cabinet.

| Reading | Demonstration | Where to compare |
| --- | --- | --- |
| kele ne ti | Ring for next. The bell swings and the cabin rises one stop. | Lift instruction. The verb kele and the bell noun kelo differ in the final vowel. |
| veda | The gate panels part. | Both trolley door directions use this open-gate mark. The cabinet follows the passenger key. |
| seyo | Lantern shutters open. | Storm lamps stall and lantern signs. |
| biyo | The kettle tips into a cup. | Steeping tea at the market and the final word of gaya biyo, hot tea. Compare po biyo at Last Tea. |
| wepi | A crossed belt spins the spindle. | Spindle sign and Waxed Thread stall. |
| nepi poku | A seed case opens and a shoot emerges. | Seed Case sign. Find the first word on Leaf Cuttings, then the second on Parcel Room. |

The cabinet teaches six entries through examples. It does not automatically translate every inscription. A growth scene for the case and shutters for the lamp are illustrative choices. The rotating drum, moving reliefs and small detent sound are local reconstructions of a shared selection.

## Installation and checks

Copy KeelReader.cs.txt and KeelReaderKey.cs.txt into a runtime Assets directory with the .txt extension removed. Put FitReader.cs.txt in Assets/Editor/Nightjar as FitReader.cs so it shares the partial Keelhouse editor assembly. Compile both UdonSharp programs before calling Nightjar.Keelhouse.FitReader() or choosing Tools/Nightjar/Fit reading cabinet. The active scene must be Keelhouse.unity in edit mode. The installer probes the existing cabinet top, replaces its own generated hierarchy, reuses its named meshes and the pebble material, and leaves the scene dirty. Save via the host build. No English label or popup is placed in the room. The six hover strings are lowercase use.

Run python -B Tools/ReadingRoom/check.py from the project root. The source check compares sixteen path strings, the six readings, four emblem pairs, inscription widths and twelve support points on the Spool collider.

For play testing, press the first key again at rest, change direction mid-turn and select all six from a standing and seated height. Confirm a second visitor sees the same selected model, including after joining late. Check simultaneous presses using two clients. Like a shared mechanical selector, the last accepted ownership update wins. The controller shares only a face, starting angle and server timestamp per press. It schedules pose updates during a turn and demonstration only. At rest it retains the selected pair. Check exterior visibility and the room frame time in the integrated scene.
