using UnityEngine;
using UdonSharp;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
 public class KeelReader : UdonSharpBehaviour {
    public Transform shaft,pointer;
    public Transform[] parts;
    public AudioSource pawl;
    [UdonSynced] private int selection;
    [UdonSynced] private double epoch;
    [UdonSynced] private float departure;
    private float current;
    private bool running;
    private int shown=-1;

    public void Choose(int slot){
        var visitor=Networking.LocalPlayer;
        if(!Utilities.IsValid(visitor))return;
        if(!Networking.IsOwner(gameObject))Networking.SetOwner(visitor,gameObject);
        departure=current;
        selection=slot;
        epoch=Networking.GetServerTimeInSeconds();
        RequestSerialization();
        Begin();
    }
    public override void OnDeserialization(){ Begin(); }
    private void Begin(){
        if(selection<0||selection>5)return;
        if(shown>=0)Pose(shown,0,0);
        shown=selection;
        if(!running)StepReader();
    }
    private void Pose(int i,float f,float t){
        Transform moving=parts[2*i];
        Transform other=parts[2*i+1];
        if(i==0){
            moving.localRotation=Quaternion.AngleAxis(25*Mathf.Sin(t*23)*Mathf.Exp(-t*3),Vector3.forward);
            other.localPosition=new Vector3(.163f,-.088f+.176f*f,-.048f);
        }else if(i==1){
            moving.localPosition=new Vector3(-.096f-.161f*f,0,-.041f);
            other.localPosition=new Vector3(.096f+.161f*f,0,-.041f);
        }else if(i==2){
            moving.localRotation=Quaternion.AngleAxis(102*f,Vector3.up);
            other.localRotation=Quaternion.AngleAxis(-102*f,Vector3.up);
        }else if(i==3){
            moving.localRotation=Quaternion.AngleAxis(-31*f,Vector3.forward);
            other.localScale=new Vector3(1,Mathf.Max(.001f,(f-.72f)/.28f),1);
        }else if(i==4){
            moving.localRotation=Quaternion.AngleAxis(720*f,Vector3.forward);
            other.localRotation=Quaternion.AngleAxis(-1440*f,Vector3.forward);
        }else {
            moving.localRotation=Quaternion.AngleAxis(30*f,Vector3.forward);
            other.localScale=new Vector3(1,Mathf.Max(.08f,f),1);
        }
    }
    public void StepReader(){
        if(shown<0)return;
        float age=Mathf.Max(0,(float)(Networking.GetServerTimeInSeconds()-epoch));
        float target=60*shown;
        float delta=Mathf.DeltaAngle(departure,target);
        float duration=.18f+.005f*Mathf.Abs(delta);
        float u=Mathf.Clamp01(age/duration);
        current=departure+delta*u*u*(3-2*u);
        shaft.localRotation=Quaternion.AngleAxis(current-16,Vector3.right);
        float t=Mathf.Max(0,age-duration);
        float f=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.08f)/.72f))*Mathf.SmoothStep(0,1,Mathf.Clamp01((2.84f-t)/.79f));
        if(u>=1){
            if(running&&pointer.localPosition.y<.01f&&t<.16f&&Utilities.IsValid(pawl))pawl.Play();
            pointer.localPosition=new Vector3((shown-2.5f)*.338f,.021f,0);
        }else pointer.localPosition=new Vector3(pointer.localPosition.x,0,0);
        running=t<2.84f;
        Pose(shown,f,running?t:0);
        if(running)SendCustomEventDelayedFrames(nameof(StepReader),1);
        else current=target;
    }
 }
}

