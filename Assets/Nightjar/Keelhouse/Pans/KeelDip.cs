using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelDip:UdonSharpBehaviour {
    public Transform sling,rope,drum,guide,head,rings;
    public AudioSource running,water;
    public bool soaking;
    private Vector3 high;
    private float prior=-1;
    private void Start(){high=sling.localPosition;}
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
        // Submerge, soak, then drain above the brine until the next pass.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%44d)-16f,44f);
        soaking=phase<11f;
        float age=soaking?phase:phase-11f;
        float duration=soaking?4.2f:5.1f;
        float t=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((soaking?11f:44f)-phase-.12f,0f,1f);
        float f=t*t*(3-2*t);
        float depth=1.29f*(soaking?f:1-f);
        sling.localPosition=high-Vector3.up*depth;
        rope.localScale=new Vector3(1,.99f+depth,1);
        // Cable moves up the left return, across the fixed beam and down to the chair.
        drum.localRotation=Quaternion.AngleAxis(depth*Mathf.Rad2Deg/.167f,Vector3.forward);
        guide.localRotation=Quaternion.AngleAxis(-depth*Mathf.Rad2Deg/.116f,Vector3.forward);
        head.localRotation=guide.localRotation;
        float speed=4*t*(1-t);
        if(prior>=0&&InRange()&&t<1&&((prior<.64f&&depth>=.64f)||(prior>=.64f&&depth<.64f)))water.Play();
        prior=depth;
        float wave=Mathf.Clamp01((soaking?depth-.61f:.71f-depth)/.57f);
        float envelope=Mathf.SmoothStep(0f,1f,Mathf.Min(wave/.14f,(1f-wave)/.18f));
        float r=(.31f+.61f*wave)*envelope;
        rings.localScale=new Vector3(r,1,r);
        rings.gameObject.SetActive(t<1&&r>.001f);
        if(t>=1||!InRange()){
            if(running.isPlaying)running.Stop();return;
        }
        running.volume=.187f*speed;
        running.pitch=(soaking?1.33f:1.06f)*(.62f+.51f*speed);
        if(!running.isPlaying)running.Play();
    }
 }
}
