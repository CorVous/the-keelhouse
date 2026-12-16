using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelPrint : UdonSharpBehaviour {
    public Transform drum,impression,feed,takeup;
    public Material cloth;
    public AudioSource turning,catchSound;
    private bool heard;
    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=turning.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-turning.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Feed one full pattern repeat, then allow the fresh print to set.
        float age=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%22d)-13f,22f);
        float t=Mathf.Clamp01(age/5.6f);
        if(t>=1)wake=Time.time+Mathf.Clamp(21.88f-age,0f,1f);
        float n=t*t*(3f-2f*t);
        // The cloth moves towards positive Z, one 0.9 m repeat. Equal-radius rolls.
        drum.localRotation=Quaternion.AngleAxis(-360*n,Vector3.right);
        impression.localRotation=Quaternion.AngleAxis(360*n,Vector3.right);
        feed.localRotation=impression.localRotation;
        takeup.localRotation=impression.localRotation;
        cloth.SetFloat("_Advance",n);
        if(t<1&&InRange()){
            if(!heard){turning.Play();heard=true;}
            turning.volume=.19f*4*t*(1-t);
            turning.pitch=.39f+2.55f*t*(1-t);
        }else{
            if(heard){turning.Stop();if(age>=5.6f&&age<5.85f&&InRange())catchSound.Play();}
            heard=false;
        }
    }
 }
}
