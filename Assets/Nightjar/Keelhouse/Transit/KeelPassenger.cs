using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelPassenger:UdonSharpBehaviour {
    public VRC.SDK3.Components.VRCStation seat;
    public Transform exitPoint;
    public GameObject flag;
    public AudioSource bell;
    [System.NonSerialized] public bool riding;
    private bool cushion;
    private bool liftBell;
    public void LiftLanding(bool dock){
        if(!liftBell){
            liftBell=true;
            InteractionText="use";
            DisableInteractive=false;
        }
        if(dock){
            requested=false;
            flag.SetActive(false);
        }
    }
    private void Start(){cushion=gameObject.name.StartsWith("Seat ");}
    private bool requested;
    private bool boarding;
    private bool terminal;
    private bool outward;
    public void Platform(bool allow,bool last,bool dock){
        boarding=allow;terminal=last;outward=dock;
        DisableInteractive=!boarding&&!riding;
        exitPoint.localPosition=new Vector3(dock?-2.78f:-.84f,.08f,0);
        if(dock&&riding&&(requested||terminal))seat.ExitStation(Networking.LocalPlayer);
    }
    public override void Interact(){
        if(liftBell){
            bell.Play();
            requested=true;
            flag.SetActive(true);
            return;
        }
        if(cushion){
            if(!riding)seat.UseStation(Networking.LocalPlayer);
            else seat.ExitStation(Networking.LocalPlayer);
            return;
        }
        if(riding){
            if(outward)seat.ExitStation(Networking.LocalPlayer);
            else{
                requested=!requested;
                flag.SetActive(requested);
                if(requested)bell.Play();
            }
            return;
        }
        if(boarding&&!terminal)seat.UseStation(Networking.LocalPlayer);
    }
    public override void OnStationEntered(VRCPlayerApi player){
        if(!player.isLocal)return;
        riding=true;requested=false;DisableInteractive=false;
    }
    public override void OnStationExited(VRCPlayerApi player){
        if(!player.isLocal)return;
        riding=false;requested=false;flag.SetActive(false);DisableInteractive=!boarding&&!cushion;
    }
 }
}
