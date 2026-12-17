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

        private Vector3 lastSurvey;
        private int cursor;
        private int remaining;
        private bool ready;
        private int inbound;

        private void Update()
        {
            VRCPlayerApi player = Networking.LocalPlayer;
            if (!Utilities.IsValid(player)) return;
            Survey(player.GetPosition());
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
