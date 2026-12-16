using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
    // Fixed seats share the water handoff. No timetable, ride motion or per-frame work.
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class KeelBench : UdonSharpBehaviour {
        public VRC.SDK3.Components.VRCStation seat;
        public KeelTide water;

        public override void Interact() {
            VRCPlayerApi player = Networking.LocalPlayer;
            if (!Utilities.IsValid(player) || !Utilities.IsValid(seat)) return;
            if (water.occupied == gameObject) seat.ExitStation(player);
            else seat.UseStation(player);
        }

        public override void OnStationEntered(VRCPlayerApi player) {
            if (!player.isLocal) return;
            water.occupied = gameObject;
            water.Release();
        }

        public override void OnStationExited(VRCPlayerApi player) {
            if (player.isLocal && water.occupied == gameObject) water.LeaveSeat();
        }
    }
}
