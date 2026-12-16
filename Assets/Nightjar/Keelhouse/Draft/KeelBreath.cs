using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelBreath : UdonSharpBehaviour {
    public Transform cowl,shaft,capstan;
    public Renderer vanes;
    public AudioSource gearing;
    public bool north;
    private Material cloth;
    private void Start(){cloth=vanes.material;}
    private void Pose(float t){
        cowl.localRotation=Quaternion.AngleAxis(-22+44*t,Vector3.right);
        shaft.localRotation=Quaternion.AngleAxis(-352*t,Vector3.right);
        capstan.localRotation=Quaternion.AngleAxis(704*t,Vector3.right);
        cloth.SetFloat("_Trim",t);
    }

    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=gearing.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-gearing.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Trim for each change of wind after the cape signal.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%132d)-5f,132f);
        north=phase<76f;
        float age=north?phase:phase-76f;
        float duration=13.5f;
        float f=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((north?76f:132f)-phase-.12f,0f,1f);
        float t=f*f*(3-2*f);
        Pose(north?t:1-t);
        if(f>=1||!InRange()){if(gearing.isPlaying)gearing.Stop();return;}
        float speed=4*f*(1-f);
        gearing.volume=.36f*speed;gearing.pitch=.51f+.63f*speed;
        if(!gearing.isPlaying)gearing.Play();
    }
 }
}
