# Gale promenade

The road from Cape to North passes nine stations. The two advance discs at each stop face approaching pedestrians. A third disc at the bottom of the incline marks the turn. The archive has its own red drum on a two-sided post. Ten wind shelters face both the sea and the walk. Each pair of enamel panels points towards the preceding and following stops. A second installation adds eight seats per shelter. See ../Seats for the seat and Trials checks.

The symbols come from the front faces of the original Gale street lanterns. The second face on the opposite side of a shelter reverses the direction of the arrows on the page while retaining their direction in the world. Lettersea names come from Tools/Lockwater. The geometry uses the existing Foundry bronze material and adds no images, programmes or lights.

## Editor checks

Use Nightjar as the working directory. Track.tsv, Free.tsv and Enamel.json are the inputs to build.py. It writes models, contact boxes, paths and camera positions to Output. All scans use the Unity editor with the saved Keelhouse scene active.

1. Run `python -B Tools/Mile/build.py`. For an installed layout, use Layout.cs.txt with check true and write false. Substitute Check.cs.txt at the phase comment. This compares the saved models with the generated buffers and checks all the site boxes. It runs the two walking lines and records the Saved views in Concepts/Keelhouse/Mile.
2. Run `python -B Tools/Mile/verify.py` for a scene comparison with 3bd3c483. The record counts are specific to this installation. Run `python -B Tools/Mile/pack.py` with both sets of captures to assemble Walking Gale.zip.
3. To refresh the inputs for a different rail alignment, track.py takes the first half of the Gale circuit up to North. It follows a smoothed bearing six metres to the left of the outgoing track. Survey.cs.txt writes the site clearance list. Both write to Concepts/Keelhouse/Mile. Review both tables before copying to Tools/Mile. The station and shelter chainages in build.py use indices on this particular circuit. ReadLanterns.cs.txt and enamel.py resample the original front emblems if their designs change.
4. Only on the pre-installation revision, Layout.cs.txt with both flags false builds and removes a preview. Lanes.cs.txt and Photos.cs.txt can run at the phase comment. Replace @phase@ with a capture directory. For the original installation the editor ran the lane checks, captured Before with the temporary root inactive, then ran Save.cs.txt with write true and the root active. No asset folder is overwritten.

The approach checks sample points every 12 cm or closer. The continuous lines run at offsets of 4.13 m to either side of the road centre, with one line traversed in each direction and samples every 24 cm or closer. These tests check ground and capsule clearance. In-client testing is still needed for motion, visibility and stereoscopic comfort.
