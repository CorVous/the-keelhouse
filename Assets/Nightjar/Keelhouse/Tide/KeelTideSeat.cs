using UdonSharp;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelTideSeat : UdonSharpBehaviour {
    public KeelTide water;
    public override void OnStationEntered(VRCPlayerApi player){
        if(!player.isLocal)return;
        water.occupied=gameObject;water.Release();
    }
    public override void OnStationExited(VRCPlayerApi player){
        if(player.isLocal && water.occupied==gameObject)water.LeaveSeat();
    }
 }
}
