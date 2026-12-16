using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelChime: UdonSharpBehaviour {
    public Transform hammer,drum,weight,lever;
    public AudioSource voice;
    public bool sample;
    private Vector3 startWeight;
    private float cue;
    private bool sounded;
    private bool parked;
    private void Start(){
        if(!sample)startWeight=weight.localPosition;
        // Tern, Skate, Gull and Ray are installed in order along each rack.
        // A small pilot answers the big bell four seconds after the strike.
        Vector3 rack=transform.localPosition;
        int rank=sample?Mathf.RoundToInt((rack.x-2040.345f)/1.37f):
            (rack.z<1730f?0:(rack.z<1800f?1:(rack.z<1860f?2:3)));
        cue=rank*16.5f+(sample?7.35f:3.35f);
    }
    private void Pose(float angle,float wound,float draw){
        hammer.localRotation=Quaternion.AngleAxis(angle,Vector3.right);
        if(sample)return;
        lever.localRotation=Quaternion.AngleAxis(draw*39,Vector3.forward);
        weight.localPosition=startWeight-Vector3.up*(wound*3.2f);
        drum.localRotation=Quaternion.AngleAxis(wound*3.2f*Mathf.Rad2Deg/.83f,Vector3.right);
    }
    private float Ease(float x){x=Mathf.Clamp01(x);return x*x*(3-2*x);}

    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=voice.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-voice.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        float pull=sample?.138f:1.84f;
        float free=sample?.216f:1.51f;
        float age=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%66d)-cue+pull+free,66f);
        if(age>=(sample?1.03f:10.48f)){
            wake=Time.time+Mathf.Clamp(65.8f-age,0f,1f);
            if(!parked)Pose(8,0,0);
            sounded=false;parked=true;return;
        }
        parked=false;
        float since=age-pull-free;
        float take=Ease(age/pull);
        float angle;
        if(age<pull)angle=8+18*take;
        else if(since<0)angle=26*Mathf.Cos((age-pull)*1.5707963f/free);
        else{
            float rebound=Ease(since/(free*1.18f));
            angle=8*rebound+10*Mathf.Sin(Mathf.PI*rebound);
        }
        if(since>=0&&!sounded){
            sounded=true;
            if(since<.18f&&InRange())voice.Play();
        }
        Pose(angle,take*(1-Ease((since-1.2f)/5.74f)),Ease(age/.18f)*(1-Ease((age-.25f)/.57f)));
    }
 }
}
