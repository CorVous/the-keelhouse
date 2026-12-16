using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelPotence:UdonSharpBehaviour {
    public Transform arm,drive,brake;
    public AudioSource running,stop;
    private bool released;
    private Quaternion shut;
    private void Start(){shut=brake.localRotation;}
    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=running.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-running.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Release, slew to the next bay, lock, and dwell.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%264d)-8f,264f);
        int bay=1+Mathf.FloorToInt(phase/22f);
        float t=phase-(bay-1)*22f;
        if(t>=7.2f)wake=Time.time+Mathf.Clamp(22f-t-.12f,0f,1f);
        float disengage=Mathf.Clamp01(Mathf.Min(t,7.2f-t)/.46f);
        disengage=disengage*disengage*(3-2*disengage);
        brake.localRotation=shut*Quaternion.AngleAxis(-33*disengage,Vector3.forward);
        float u=Mathf.Clamp01((t-.51f)/6.18f);
        float blend=u*u*(3-2*u);
        float angle=(bay-1+blend)*30;
        arm.localRotation=Quaternion.AngleAxis(angle,Vector3.up);
        drive.localRotation=Quaternion.AngleAxis(-angle*6,Vector3.up);
        if(t>=7.2f||!InRange()){
            if(running.isPlaying)running.Stop();
            if(released&&t>=7.2f&&t<7.45f&&InRange())stop.Play();
            released=false;return;
        }
        if(!released){if(t<.23f)stop.Play();released=true;}
        float speed=4*u*(1-u);
        running.pitch=.48f+.51f*speed;running.volume=.31f*speed;
        if(!running.isPlaying&&speed>.008f)running.Play();
    }
 }
}
