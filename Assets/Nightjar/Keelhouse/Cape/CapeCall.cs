using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class CapeCall: UdonSharpBehaviour {
    public Transform hoist,weight,handle,block;
    public AudioSource strain;
    public bool outAtSea;
    private Vector3 foot,head;
    private void Start(){
        foot=hoist.localPosition;
        head=weight.localPosition;
    }
    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=strain.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-strain.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Hoist the departure pennant, keep it flying through the flood, then lower it.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%132d)-2f,132f);
        outAtSea=phase<76f;
        float age=outAtSea?phase:phase-76f;
        float duration=9f;
        float t=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((outAtSea?76f:132f)-phase-.12f,0f,1f);
        float s=t*t*(3-2*t);
        float distance=(outAtSea?s:1-s)*9.6f;
        hoist.localPosition=foot+Vector3.up*distance;
        weight.localPosition=head-Vector3.up*distance;
        // Two equal 0.54 metre sheaves on the same continuous halyard.
        float angle=distance*Mathf.Rad2Deg/.54f;
        handle.localRotation=Quaternion.AngleAxis(angle,Vector3.right);
        block.localRotation=Quaternion.AngleAxis(angle,Vector3.right);
        if(t>=1||!InRange()){if(strain.isPlaying)strain.Stop();return;}
        float speed=4*t*(1-t);
        strain.volume=speed*.26f;strain.pitch=.65f+speed*.79f;
        if(!strain.isPlaying)strain.Play();
    }
 }
}
