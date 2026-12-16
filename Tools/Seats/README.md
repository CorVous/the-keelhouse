# Seating on Gale

The ten existing Gale shelters each have four navy cushions facing the road and four green cushions facing the sea. The small scene uses the second shelter between the strings and the pipes on the music pier. To sit, aim at the cushion. Each cushion has an independent trigger, a station, a separate place to stand up, and the same lowercase prompt. A local entry pauses swimming. A local exit releases the swimmer only if this station still owns it. The script does no per-frame work.

From Nightjar, use `python -B Tools/Seats/verify.py` after saving both scenes. The test checks the compiled program, Udon bindings, seat and exit links, the Trials pier boxes and the scene deltas from 3830b1ce. The scene comparisons are specific to this installation. Run the standing ride check and full route replay under Tools/Transit separately.

## Reproduction

1. Run pads.py to write the shared mesh data. Its colour and position channels use the existing Foundry bronze material. The compiled KeelBench program belongs in the Tide folder.
2. The Unity editor snippets use the full scene. Layout.cs.txt defaults to a temporary preview. For an installed layout use check=true and write=false. Insert Photos.cs.txt at the PHOTOS comment with @phase@ set to Saved to update the shelter views in Concepts/Keelhouse/Mile. Only use write=true on the revision before fitting the seats. The check casts at each cushion from three offsets and two eye heights. The capsule and floor tests use solid colliders only.
3. On the original Trials revision only, `python -B Tools/Seats/verify.py --install` copies the second shelter and its seats from the saved world to the rehearsal pier. It checks the existing water links, reserves new file IDs and rotates the road side towards the brass line. The comparison checks that the original pier parent gained two children and preserves all other records.
4. Trials.cs.txt photographs isolated copies of the pier, instruments, shelter and cushions from the full editor scene. Run Tools/Mile/pack.py after those views and the full world views are available.

## Client check

Start at the string frame and walk towards the pipes. Take two adjacent seats with a friend. Look around, switch to another free place and stand up. Try both sides with tall and short avatars. Check swimming in the pool afterwards. The editor checks do not reproduce VR tracking, network occupancy or the client station pose.

