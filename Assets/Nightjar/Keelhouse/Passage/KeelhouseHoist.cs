using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.SDK3.Components;

namespace Nightjar
{
    // One slow service car, mechanically balanced. Every client uses the same cycle.
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class KeelhouseHoist : UdonSharpBehaviour
    {
        public Transform weight;
        public Transform cable, returnLine;
        public VRC.SDK3.Components.VRCStation chair;
        public float stroke = 25.155f;
        public Vector3 lower;
        public Vector3 balance;
        private float phase;
        private bool inCar;
        private bool fromBelow;
        void Update()
        {
            phase = (float)(Networking.GetServerTimeInSeconds() % 64.0);
            if (phase < 0) phase += 64;
            float t = phase < 32 ? Mathf.Clamp01((phase-12)/20) : 1-Mathf.Clamp01((phase-44)/20);
            float rise = stroke * t * t * (3-2*t);
            transform.localPosition = lower + Vector3.up * rise;
            weight.localPosition = balance + Vector3.down * rise;
            cable.localScale = new Vector3(1,31.58f-rise,1);
            returnLine.localScale = new Vector3(1,5.1f+rise,1);
            DisableInteractive = !(phase < 10 || (phase >= 32 && phase < 42));
            if (inCar && ((fromBelow && phase >= 32 && phase < 44) || (!fromBelow && phase < 12)))
            {
                inCar=false;
                chair.ExitStation(Networking.LocalPlayer);
            }
        }
        public override void Interact()
        {
            if (inCar || DisableInteractive) return;
            fromBelow=phase < 12;
            chair.UseStation(Networking.LocalPlayer);
        }
        public override void OnStationEntered(VRCPlayerApi player)
        {
            if (player.isLocal) inCar=true;
        }
        public override void OnStationExited(VRCPlayerApi player)
        {
            if (player.isLocal) inCar=false;
        }
    }
}
