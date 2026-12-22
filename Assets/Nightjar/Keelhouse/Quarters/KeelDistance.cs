using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar
{
    // Every group has one distant mesh and a contiguous set of original
    // renderers. Only the drawing changes. All objects, colliders and scripts
    // stay active. Start with the original scene until the local player exists.
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class KeelDistance : UdonSharpBehaviour
    {
        [HideInInspector] public Renderer[] details;
        [HideInInspector] public Renderer[] distant;
        [HideInInspector] public int[] starts;
        [HideInInspector] public Vector3[] centers;
        [HideInInspector] public float[] enterSquared;
        [HideInInspector] public float[] leaveSquared;

        // Only the built scene has these long-range versions. The two meshes
        // share bounds, renderer state and material. Neither is a collider.
        [HideInInspector] public MeshFilter[] skylineFilters = new MeshFilter[0];
        [HideInInspector] public Mesh[] skylineDetailed = new Mesh[0];
        [HideInInspector] public Mesh[] skylineReduced = new Mesh[0];
        [HideInInspector] public int[] skylineDistricts = new int[0];
        [HideInInspector] public float[] skylineEntry = new float[0];
        [HideInInspector] public float[] skylineExit = new float[0];
        private int skylineCursor;
        private int skylineRemaining;
        private Vector3 skylineOrigin;
        private bool skylineReady;

        private void Skyline(Vector3 eye)
        {
            int n = skylineFilters.Length;
            if (n == 0) return;
            float delta = (eye - skylineOrigin).sqrMagnitude;
            bool reset = !skylineReady || delta > 40000f;
            if (reset || delta >= 64f)
            {
                skylineReady = true;
                skylineOrigin = eye;
                skylineRemaining = n;
            }
            int work = reset ? n : 1;
            while (work > 0 && skylineRemaining > 0)
            {
                int k = skylineCursor;
                skylineCursor++;
                if (skylineCursor == n) skylineCursor = 0;
                skylineRemaining--;
                work--;
                float d = (eye - centers[skylineDistricts[k]]).sqrMagnitude;
                MeshFilter filter = skylineFilters[k];
                if (d < skylineEntry[k])
                {
                    if (filter.sharedMesh != skylineDetailed[k]) filter.sharedMesh = skylineDetailed[k];
                }
                else if (d > skylineExit[k])
                {
                    if (filter.sharedMesh != skylineReduced[k]) filter.sharedMesh = skylineReduced[k];
                }
            }
        }

        private Vector3 lastSurvey;
        private int cursor;
        private int remaining;
        private bool ready;
        private int inbound;

        private void Update()
        {
            VRCPlayerApi player = Networking.LocalPlayer;
            if (!Utilities.IsValid(player)) return;
            Vector3 eye = player.GetPosition();
            Skyline(eye);
            Survey(eye);
        }

        private void Survey(Vector3 eye)
        {
            int count = distant.Length;
            float movement = (eye - lastSurvey).sqrMagnitude;
            if (!ready || movement >= 64f)
            {
                // On fast travel, recover close geometry before spending
                // any work on the horizon at the new position.
                if (ready && movement > 40000f) inbound = count;
                ready = true;
                lastSurvey = eye;
                remaining = count;
            }
            if (remaining == 0) return;

            int work = inbound > 0 ? 32 : 12;
            for (int step = 0; step < work; step++)
            {
                int i = cursor;
                cursor++;
                if (cursor == count) cursor = 0;
                remaining--;
                Renderer proxy = distant[i];
                bool far = proxy.enabled;
                float distance = (eye - centers[i]).sqrMagnitude;
                bool change = far ? distance < enterSquared[i] :
                    (inbound == 0 && distance > leaveSquared[i]);

                if (inbound > 0)
                {
                    inbound--;
                    if (inbound == 0) remaining = count;
                }

                if (change)
                {
                    // At most one replacement per frame. The construction
                    // check caps each range at 48 renderers. Restore first.
                    if (!far) proxy.enabled = true;
                    int end = starts[i + 1];
                    for (int j = starts[i]; j < end; j++) details[j].enabled = far;
                    if (far) proxy.enabled = false;
                    return;
                }
                if (remaining == 0) return;
            }
        }
    }
}
