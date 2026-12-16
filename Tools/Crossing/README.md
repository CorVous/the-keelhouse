# Tide gate ferry

The crossing runs from the north slip at X 532, Z 3889 to a field station on the first shore at X 1489, Z 4556. Take the bend before the striped swimming ramp. One bar marks the teal berth and two mark the orange berth. Both launches serve both shores.

The haul is 1,046.6 m. A boat spends 24 s alongside and 102 s underway, giving both ends a departure every 126 s. The driver uses VRChat server time and winds each drum from distance travelled. The gates on boat and pier sink together during the stop. A standing rider follows translation only. Each launch also has six optional stations, and the field shelter has three. The dial and chart are fixed props.

## Authoring

The saved scene, Udon program and meshes are ready to use. The snippets here record a one-time migration from 4426731d and checks for this revision. They rely on the local Unity editor code runner with UnityEngine, UnityEditor, System, System.Linq and System.Collections.Generic imported. The output directory contains local review copies and is ignored.

- Survey the north lip and the beach, compile the driver and run Setup to record the clean state. Before records matching views.
- Assemble Stage by inserting Geometry, then Lighter and Field inside Geometry, followed by Dock, Cut, Build and Check in their named comment slots. Choose the phase with @PHASE@. Use Camera for previews and the Saved phase. Use Install for Save only.
- Final exercises the C# path for the full loop at 0.2 s intervals, checks both berth combinations and samples head clearance with a capsule on three tracks in each direction. It checks the lane down to 2.4 m below deck. Save repeats these checks and compares the live scene against the recorded copy. Saved reads back seat and controller bindings and rechecks the initial berth arrangement.
- Run package.py and test.cjs from the project root for the offline comparison. The scene.py check uses the original local snapshots and isolates the pre-existing SDK flags.

## Verification

The peak sampled speed was 11.895 m/s. All 22,788 approach samples and 3,186 lane samples passed. The steepest sampled grade was 5.45 degrees. These tests exclude VRChat networking, headset tracking and actual avatar collision response. Test late joining, turning freely in standing VR, seated exits, jumping and returning by water. Listen to both hauls passing from the two boats.

The wood and metal textures and Electric bogie audio come from the existing world. No external assets were added.
