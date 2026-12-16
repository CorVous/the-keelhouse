# Three moons

The two-hour day uses the full VRChat network timestamp, converted to seconds from the Unix epoch before wrapping at the period for each body. Explicit Local values are converted, UTC and untagged network values are read as UTC. A zero timestamp uses the local UTC clock until a valid network sample arrives. The [VRChat Networking reference](https://creators.vrchat.com/worlds/udon/networking/network-components/) specifies a network DateTime. It does not guarantee a maximum cross-instance clock offset. The program has no owner or per-instance start state. Daywatch samples the time at roughly 0.17 s intervals. This change affects the sky, sun, moon, atmospheric colour and surface lighting. Local clocks for transport and performances are unchanged.

The chalk moon keeps its original path. Rust and Ice rotate on two inclined circular tracks with periods of 79,200 and 223,200 seconds, respectively. We chose 16 December 2026 at 01:00 UTC for a grouping over the cape. The full configuration repeats after 341 local days, or 28 days and 10 hours on Earth. This is an invented sky. The illumination uses the shared sun direction. The new discs appear behind Chalk and ahead of the stars. Local clouds still cross the discs. The two new bodies cast no separate lights or eclipse shadows.

## Recheck

Use python -B Tools/Syzygy/relief.py from the project root then dotnet run -c Release --project Ephemeris.csproj in Tools/Syzygy. This uses the existing noise library to create one 1024 by 512 linear BC7 relief atlas. Both images are original. Import is the one-time editor integration snippet. No external art, runtime requests or package edits.

In the local Roslyn bridge use Clock.cs.txt with Plates.cs.txt at // PHOTOS and only Keelhouse open. The temporary editor proxy checks 135 representations including UTC midnight, leap day and nine offsets, orbit closure for all four bodies and 7,201 one-second samples. Then run python -B Tools/Syzygy/pack.py and node Tools/Syzygy/test.cjs. The chart uses an independent vector rotation and compares its four bearings with the recorded Unity samples. Fixed photos are stamped UTC. Now reads the device clock.

The UTC test compares representations of the same instants in one editor. It cannot measure actual inter-client or inter-instance skew. In VRChat use two instances, different local time zones and a late join, then compare azimuth, altitude and phase at a common UTC instant. Test a wrap at an even hour and the discs in each eye. No build, bake or upload was used for this pass.
