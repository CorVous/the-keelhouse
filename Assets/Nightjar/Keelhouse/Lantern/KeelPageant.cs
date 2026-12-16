using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
 public class KeelPageant:UdonSharpBehaviour {
    public VRC.SDK3.Components.VRCStation seat;
    public Transform tug,winch,mallet;
    public Transform[] pieces,rods;
    public AudioSource song,skin;
    // Retained for compatibility with the existing manual-sync scene objects.
    [UdonSynced] private double startTime;
    private bool live;
    private float lastTime;
    private int previous=-1;
    private const float duration=14.4f;

    public override void Interact(){
        if(seat!=null && Utilities.IsValid(Networking.LocalPlayer))seat.UseStation(Networking.LocalPlayer);
    }
    private void Update(){
        if(seat!=null||tug==null)return;
        // Eight bars at 1.8 seconds, followed by a two-bar intermission.
        // Reduce the shared clock in double precision before casting.
        float seconds=(float)(Networking.GetServerTimeInSeconds()%18.0);
        if(seconds<0)seconds+=18;
        if(seconds>=duration){
            if(!live)return;
            live=false;
            song.Stop();skin.Stop();
            seconds=duration;
        }else if(!live || seconds<lastTime-.5f){
            live=true;previous=-1;
            if(seconds<duration-.12f){
                song.time=seconds;
                song.Play();
            }
        }
        lastTime=seconds;
        float phase=seconds*(6.2831853f/duration);
        float active=Mathf.SmoothStep(0,1,Mathf.Min(seconds,duration-seconds)/1.36f);
        // Tug strains forward, slips back into the trough, then recovers.
        float advance=active*(.39f*Mathf.Sin(phase)+.058f*Mathf.Sin(phase*4));
        float swell=active*(.24f*Mathf.Sin(phase*2)+.089f*Mathf.Sin(phase*4));
        winch.localRotation=Quaternion.AngleAxis(-advance*Mathf.Rad2Deg/.118f,Vector3.forward);
        var point=new Vector3(1.396f+advance,1.68f+swell,-.72f);
        tug.localPosition=point;
        tug.localRotation=Quaternion.AngleAxis(active*5*Mathf.Sin(phase*4),Vector3.forward);
        // A second wave runs from the fish's jaw to its fan tail.
        for(int i=0;i<pieces.Length;i++){
            float angle=active*(12+i*1.85f)*Mathf.Sin(phase*3-i*.93f);
            var rotation=Quaternion.AngleAxis(angle,Vector3.forward);
            pieces[i].localPosition=point;
            pieces[i].localRotation=rotation;
            rods[i].localPosition=new Vector3(point.x,.164f,-.658f);
            rods[i].localScale=new Vector3(1,point.y-.164f,1);
            point+=rotation*new Vector3(-.49f,0,0);
        }
        int beat=Mathf.FloorToInt(seconds/1.8f);
        float dt=seconds-beat*1.8f-.36f;
        float stroke=1-Mathf.SmoothStep(0,1,Mathf.Abs(dt)/(dt<0?.262f:.463f));
        mallet.localRotation=Quaternion.AngleAxis(-32*(1-stroke),Vector3.forward);
        if(live && dt>=0 && beat!=previous){
            previous=beat;
            if(dt<.16f){skin.pitch=beat%4==0?.82f:1;skin.Play();}
        }
    }
 }
}
