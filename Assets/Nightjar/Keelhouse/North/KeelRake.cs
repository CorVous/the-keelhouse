using UnityEngine;
using UdonSharp;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelRake:UdonSharpBehaviour {
    public Transform[] slats;
    public Transform head,foot,handle;
    public float radius;
    public AudioSource chain;
    private float revolutions;
    private bool resting;
    private float length,arc,cycle,tilt;
    private Quaternion slope;
    private Vector3 basePoint;
    private void Start(){
        var d=head.position-foot.position;
        length=d.magnitude;
        tilt=Mathf.Atan2(d.z,d.y)*Mathf.Rad2Deg;
        slope=Quaternion.AngleAxis(tilt,Vector3.right);
        basePoint=foot.position;
        arc=radius*Mathf.PI;
        cycle=(length+arc)*2;
        // Use the closest whole turn count at the chain pitch circle so that
        // both sprockets return to the same orientation after a complete pass.
        revolutions=Mathf.Round(cycle/(2f*arc));
    }

    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=chain.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-chain.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        if(cycle<=0)return;
        float t=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%66d)-10f,66f);
        if(t>=42f){
            wake=Time.time+Mathf.Clamp(65.88f-t,0f,1f);
            if(resting)return;
            resting=true;
            t=42f;
        }else resting=false;
        const float duration=42f,ramp=4;
        float speed=Mathf.Clamp01(Mathf.Min(t,duration-t)/ramp);
        float run=t-.5f*ramp;
        if(t<ramp)run=.5f*t*speed;
        if(t>duration-ramp)run=duration-ramp-.5f*(duration-t)*speed;
        float travel=cycle*run/(duration-ramp);
        handle.localRotation=Quaternion.AngleAxis(-41*Mathf.SmoothStep(0,1,Mathf.Min(t,duration-t)*.62f),Vector3.forward);
        head.localRotation=Quaternion.AngleAxis(-360f*revolutions*(travel/cycle),Vector3.right);
        foot.localRotation=head.localRotation;
        if(t>=duration||!InRange()){if(chain.isPlaying)chain.Stop();}
        else if(speed>0){
            chain.volume=.274f*speed;chain.pitch=.53f+.77f*speed;
            if(!chain.isPlaying)chain.Play();
        }
        for(int i=0;i<slats.Length;i++){
            float s=Mathf.Repeat(travel+cycle*i/slats.Length,cycle);
            float y,z,turn;
            if(s<length){y=s;z=radius;turn=0;}
            else if(s<length+arc){
                turn=(s-length)/radius;y=length+radius*Mathf.Sin(turn);z=radius*Mathf.Cos(turn);
            }else if(s<2*length+arc){turn=Mathf.PI;y=2*length+arc-s;z=-radius;}
            else{
                turn=Mathf.PI+(s-2*length-arc)/radius;y=radius*Mathf.Sin(turn);z=radius*Mathf.Cos(turn);
            }
            slats[i].SetPositionAndRotation(basePoint+slope*new Vector3(0,y,z),Quaternion.AngleAxis(tilt-turn*Mathf.Rad2Deg,Vector3.right));
        }
    }
 }
}
