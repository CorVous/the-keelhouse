# Keelhouse frame budget

The target is 10 ms for a rendered frame. The local budget check is a 1920 × 1080 editor camera on D3D11 with 4× MSAA, depth texture, HDR, 18 km far plane and detail bias two. The measurements cover camera rendering only. They exclude avatars, gameplay, actual stereo projection and the rest of the client. Ten consecutive renders share one final single-pixel readback to wait for completion. Two untimed renders settle each view. Submit time can itself include stalls. It is not an isolated GPU measurement. Other studies that read back a complete image every frame have different overhead.

## First geometry pass

The saved scene has 864 native LOD groups in place of 3,263 separate groups. Near geometry remains individually referenced. The last level shows merged geometry at all distances beyond the switch. Each triangle was checked against the original in order, allowing two millimetres in anchor-local coordinates for transformed vertices. 93 more batches join fixed surfaces in identical world coordinates. Existing colliders and transforms are unchanged. Some plant transitions happen together now and can occur slightly earlier or later. Keep an eye on Rain Comb and views along the Salt Harp gardens. Groups under scripted or animated parents were excluded.

The new assets contain 957 meshes split across 14 files. These add storage for drawing efficiency. Size in the next compressed world bundle must be checked separately. These are ordinary native meshes and LOD groups. No new player scripts or far-plane changes.

## Checkpoint tools

The source is 9da0aee4 plus the editor's unrelated local serialization. Use the original scene and Tools/Tenth/Output/Before.unity snapshot for the one-time construction steps. The tools run from the Nightjar project root. The statement files run in the Unity editor connection.

1. Inventory.cs.txt exports the original groups and models. compact.py and solo.py form the proposed groups. Moving.tsv records excluded railway groups. Put a copy of it in Output.
2. Combine Group.cs.txt with Trial.cs.txt and End.cs.txt. PLAN is Compact. The first trial used STAGE Second before excluding the railway groups. SecondMesh and SecondIgnored in Output are the input to the saved pass. The installation checks the filtered plan, excludes scripted parents and verifies the original source file. Use Save instead of Trial with STAGE Install.
3. Run Route.cs.txt with STAGE Saved to check live material and LOD links and measure the saved scene. Use scene.py to verify serialized changes. It checks every near reference and all 957 distinct mesh references and excludes previously existing local differences for Git.
4. Diagnostic.cs.txt times temporary isolation controls. Those controls are never saved in the world.
