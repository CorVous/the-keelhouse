# Carried measures

Copy InlayVisit.cs.txt into Assets/Editor/Nightjar as InlayVisit.cs. Run Nightjar.Keelhouse.BuildInlayVisit() with the single working scene open, or use Tools / Nightjar / Build Inlay Visit. The editor rebuilds Carried measures and reuses named mesh assets. Save the scene from the host. This works independently of HarbourVisit.

Follow the pierced gauges over the three Spatfall return trays into the five growing rooms. Both sides of room four have equipment. The counting frame separates handfuls of five. The four bell weights belong with the balance opposite. At the Button House the missing fifth sample is on the counter. The eighth space in the hut rack holds the plate after the seven scallops. Compare the colours on the receiver's spare chart drum and the three weighted cords on the western sight.

Each station uses the existing local materials, one renderer, a single cull threshold and the original alignment. Static geometry only. The counter, passage, bench, sight aperture and trigger footprints retain their original collision. No client timing or headset checks are implied.

Run `python -B Tools/InlayVisit/check.py` from Nightjar to verify 44 contacts against the eleven original saved meshes, including Transit subassets. Run with --views to write Views.tsv from the local coordinates and recorded poses. Confirm edge clearances, visual continuity in the build, close and far transitions, the hut camera and access from both sides of the receiver in the integrated scene.
