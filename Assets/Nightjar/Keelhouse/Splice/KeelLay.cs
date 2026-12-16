using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelLay:UdonSharpBehaviour {
    public Transform flyer,truck,pull,fall,weight,pulley;
    public Material cords;
    public AudioSource chain,click;
    private bool wound,heard;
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
        // Lay under tension, hold for inspection, then unwind.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%66d)-21f,66f);
        wound=phase<32f;
        float age=wound?phase:phase-32f;
        float duration=12f;
        float t=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((wound?32f:66f)-phase-.12f,0f,1f);
        float a=t*t*(3-2*t);
        float angle=20*Mathf.PI*(wound?a:1-a);
        // Each strand is 4.2 m long and its centre follows a helix of radius 42 mm.
        float around=.042f*angle;
        float span=Mathf.Sqrt(4.2f*4.2f-around*around);
        float rise=4.2f-span;
        flyer.localRotation=Quaternion.AngleAxis(angle*Mathf.Rad2Deg,Vector3.right);
        truck.localPosition=Vector3.right*span;
        pull.localScale=new Vector3(.84f+rise,1,1);
        fall.localScale=new Vector3(1,1.31f-rise,1);
        weight.localPosition=Vector3.up*(rise-1.31f);
        pulley.localRotation=Quaternion.AngleAxis(rise*Mathf.Rad2Deg/.116f,Vector3.forward);
        cords.SetFloat("_Arc",angle);
        if(t<1&&InRange()){
            if(!heard){chain.Play();heard=true;}
            chain.volume=.23f*4*t*(1-t);
            chain.pitch=.36f+2.9f*t*(1-t);
        }else{
            if(heard){chain.Stop();if(InRange()&&age<12.24f&&age>=12f)click.Play();}
            heard=false;
        }
    }
 }
}
