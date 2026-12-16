using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelLace:UdonSharpBehaviour {
    public Transform pair,fall,flywheel,guide,crown;
    public AudioSource wind,pawl;
    public bool up;
    private int last=-1;
    private Vector3 rest;
    private void Start(){rest=pair.localPosition;}
    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=wind.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-wind.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // Raise the pair for the shuttle pass, then pay out on the return.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%33d)-4f,33f);
        up=phase<15f;
        float age=up?phase:phase-15f;
        float duration=up?6.8f:5.4f;
        float f=Mathf.Clamp01(age/duration);
        if(age>=duration)wake=Time.time+Mathf.Clamp((up?15f:33f)-phase-.12f,0f,1f);
        float travel=f*f*(3-2*f);
        float h=2.46f*(up?travel:1-travel);
        pair.localPosition=rest+Vector3.up*h;
        fall.localScale=new Vector3(1,4.26f-h,1);
        flywheel.localRotation=Quaternion.AngleAxis(-h*Mathf.Rad2Deg/.195f,Vector3.forward);
        guide.localRotation=Quaternion.AngleAxis(-h*Mathf.Rad2Deg/.352f,Vector3.forward);
        crown.localRotation=guide.localRotation;
        int tooth=Mathf.FloorToInt(travel*16);
        if(InRange()&&last>=0&&tooth>last&&f<1){pawl.pitch=up?1.05f:.81f;pawl.Play();}
        last=tooth;
        if(f>=1||!InRange()){if(wind.isPlaying)wind.Stop();return;}
        float speed=4*f*(1-f);
        wind.volume=.26f*speed;
        wind.pitch=(up?.69f:.92f)*(.68f+.61f*speed);
        if(!wind.isPlaying)wind.Play();
    }
 }
}
