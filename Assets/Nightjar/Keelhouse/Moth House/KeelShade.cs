using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelShade : UdonSharpBehaviour {
    public Transform sail, wheel, weight, pinion, idler;
    public Renderer boards;
    public AudioSource tension;
    public bool raised;
    private Material floor;
    private void Start(){floor=boards.material;}
    private void Pose(float t){
        float angle=62f-45f*t;
        sail.localRotation=Quaternion.Euler(0,0,angle);
        wheel.localRotation=Quaternion.Euler(0,0,-720f*t);
        pinion.localRotation=wheel.localRotation;
        idler.localRotation=Quaternion.Euler(0,0,180f*t);
        weight.localPosition=Vector3.up*(7.4f-5.4f*t);
        floor.SetFloat("_Pitch",angle);
    }

    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=tension.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-tension.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Ease the sail after the cowl turns, then shelter it on the return.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%132d)-19f,132f);
        raised=phase<72f;
        float age=raised?phase:phase-72f;
        float duration=7.6f;
        float t=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((raised?72f:132f)-phase-.12f,0f,1f);
        float blend=t*t*(3-2*t);
        Pose(raised?blend:1f-blend);
        if(t>=1||!InRange()){if(tension.isPlaying)tension.Stop();return;}
        tension.volume=.31f*4*t*(1-t);
        if(!tension.isPlaying)tension.Play();
    }
 }
}
