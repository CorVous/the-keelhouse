# First crossing

Keelhouse Windows test candidate, 17 December 2026. World content is at Git checkpoint `622ee268`. The upload history is separate. This export stayed local.

## Results

The SDK finished in 37 minutes and 28 seconds from dispatch. The .vrcw is 552,215,212 bytes. SHA-256 is `553f268556a7e0594087c15682800488002137d5dd742a624970cdf5764ae938`. Unity reopened one scene at `Assets/Scenes/Keelhouse.unity`. Both new Gravel mesh records appear in the packed asset list. Their combined packed size before bundle compression is 4,312,224 bytes.

The SDK report recorded zero errors. Six warnings were editor bridge timeouts during export. Three shader warnings concern the RED_SIM fog ray and mirror detection. Four concern texture gradients inside the point shadow filter. The Unity log also prints an intermediate failure during the scene bundle step. The SDK returned a file, the matching final report says Succeeded and the bundle loaded. The log for the preceding successful build showed the same intermediate line.

The editor reported one RED_SIM manager, 25,371 active probes and 56 distinct active Mochie/Water materials. All 32 trolley cabins in the main scene and all 18 in Trials have four seats. The four Nightjar scripts that implement Interact use lowercase “use” on the 308 and 105 active controls with their own colliders. Reach settings match by control type. The clock driving the shadow theatre has no clickable collider. The lifts still use cords. Both scenes have their own world IDs.

## Local evidence

The [walk guide](../../Concepts/Keelhouse/First%20crossing/Index.html) includes a corrected version of the Lockwater survey with every trolley instruction updated for walk-on boarding. The graph has 283 destinations. A recorded route in both directions does not establish that a player can traverse every leg in the current client. See the [report](../../Concepts/Keelhouse/First%20crossing/Build.txt) and [test package](../../Concepts/Keelhouse/First%20crossing/First%20crossing.zip) in the local project. The review galleries and large binaries stay outside Git.

1. The Unity editor snippets document this particular local run. Build.cs.txt schedules only the SDK Build method. Verify.cs.txt selects its in-memory report by timestamp and checks the exported bundle. Neither snippet publishes. Keep each run's log separate and update the timestamp only for a new export.
2. From Nightjar run `python -B Tools/Departure/audit.py` to measure the current main and Trials scenes. The saved controls, prompt strings, station references, scene identities and Gravel asset must match. Then run `python -B Tools/Departure/source.py` to classify SDK reserialization against the pinned revision. This snapshot has 184 known working differences in Keelhouse and zero in Trials. The latest scene descriptor update only reordered its existing material references. Scene changes stayed outside the documentation commit.
3. With the recorded local galleries present, `python -B Tools/Departure/pack.py --preview` assembles the preview under Output. Run `node Tools/Departure/test.cjs --preview` to exercise routing, UTC views and notes using a simulated DOM. Omit --preview on both commands for the final kit. The final pack requires the recorded export and asserts its checksum. It checks archive contents against the extracted files.
4. For a headset session start with free head turning on a moving trolley and the ferry. Check water exits and the low pass, stereo lighting, the theatre screen, late joins and frame times. No headset or multiplayer results are implied by the editor tests.
