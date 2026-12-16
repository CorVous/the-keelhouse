using UnityEngine;
using UdonSharp;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelFlywheel : UdonSharpBehaviour {
    public Transform axle;
    public AudioSource hub;

    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=hub.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-hub.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Two seconds of drive and six of drag. Integrate a smooth speed curve:
        // 360 degrees/s at peak, four whole turns before the next impulse.
        float t=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%22d)-3f,22f);
        bool drive=t<2f;
        float u=drive?t*.5f:Mathf.Clamp01((t-2f)/6f);
        float area=u*u*u*(1f-.5f*u);
        float turns=drive?2f*area:1f+6f*(u-area);
        axle.localRotation=Quaternion.AngleAxis(turns*360f,Vector3.up);
        if(t>=8f)wake=Time.time+Mathf.Clamp(21.88f-t,0f,1f);
        if(t>=8f||!InRange()){if(hub.isPlaying)hub.Stop();return;}
        float ramp=u*u*(3f-2f*u);
        float rate=drive?ramp:1f-ramp;
        hub.volume=.17f*rate;hub.pitch=.43f+.86f*rate;
        if(!hub.isPlaying)hub.Play();
    }
 }
}
