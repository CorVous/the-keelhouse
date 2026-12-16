using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelKettle:UdonSharpBehaviour {
    public Transform pot,lead,left,right,bail,cord,pull;
    public AudioSource pulley;
    public bool raised;
    private Vector3 low,high;
    private void Start(){
        low=pot.localPosition;
        high=lead.localPosition;
    }
    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=pulley.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-pulley.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Lift clear for a short rest between longer spells on the fire.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%44d)-10f,44f);
        raised=phase<13f;
        float age=raised?phase:phase-13f;
        float duration=2.74f;
        float t=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((raised?13f:44f)-phase-.12f,0f,1f);
        float d=t*t*(3-2*t);float rise=.79f*(raised?d:1-d);
        pot.localPosition=low+Vector3.up*rise;
        lead.localPosition=high-Vector3.up*rise;
        cord.localScale=new Vector3(1,1.37f-rise,1);
        pull.localScale=new Vector3(1,.94f+rise,1);
        Quaternion spin=Quaternion.AngleAxis(-rise*Mathf.Rad2Deg/.153f,Vector3.forward);
        left.localRotation=spin;right.localRotation=spin;bail.localRotation=spin;
        if(t>=1||!InRange()){if(pulley.isPlaying)pulley.Stop();return;}
        float speed=4*t*(1-t);
        pulley.volume=.16f*speed;pulley.pitch=.86f+.79f*speed;
        if(!pulley.isPlaying)pulley.Play();
    }
 }
}
