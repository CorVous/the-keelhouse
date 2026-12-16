using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelChorus:UdonSharpBehaviour {
    public AudioSource[] pipes;
    public AudioSource[] chest;
    public Transform[] valves;
    public Transform[] keys;
    public Transform[] wings;
    public Transform drawer;
    public Transform tongue;
    public AudioSource echo;
    public float[] pressure;
    private bool[] sounded;
    private bool[] moving;
    private bool opening;
    private void Start(){
        moving=new bool[11];
        sounded=new bool[11];
        for(int j=0;j<11;j++)moving[j]=true;
        opening=true;
    }
    private bool Audible(AudioSource source){
        var listener=Networking.LocalPlayer;
        float range=source.maxDistance+12f;
        return Utilities.IsValid(listener)&&
            (listener.GetPosition()-source.transform.position).sqrMagnitude<range*range;
    }
    private void PlayStop(int index){
        if(Audible(chest[index]))chest[index].Play();
        if(Audible(pipes[index]))pipes[index].Play();
        if(index==3&&echo!=null&&Audible(echo))echo.PlayDelayed(.37f);
    }
    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // The pressure wave follows the existing two rows down to Lockwater.
        // During the lull, the coral stop and the seventh-index stop answer
        // five seconds apart. Their second note releases the drawer.
        float tide=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%132d),132f);
        float rest=.45f;
        for(int i=0;i<11;i++){
            float age=Mathf.Repeat(tide-pressure[i],132f);
            float until=132f-age;
            if(i==2||i==7){
                float reply=Mathf.Repeat(tide-(i==2?105f:110f),132f);
                age=Mathf.Min(age,reply);
                until=Mathf.Min(until,132f-reply);
            }
            if(age<.2f&&!sounded[i]){
                sounded[i]=true;
                PlayStop(i);
            }
            if(age>1f)sounded[i]=false;
            rest=Mathf.Min(rest,until-.1f);
            if(age>=5.6f&&!moving[i])continue;
            moving[i]=age<5.6f;
            if(moving[i])rest=0f;
            float lift=Mathf.SmoothStep(0,1,age/1.1f)*Mathf.SmoothStep(0,1,(5.6f-age)/3.7f);
            keys[i].localPosition=Vector3.left*(lift*.05f);
            valves[i].localPosition=Vector3.up*(lift*1.56f);
            if(i==0)tongue.localRotation=Quaternion.AngleAxis(lift*2.8f,Vector3.forward);
        }
        float since=Mathf.Repeat(tide-110f,132f);
        if(since<34||opening){
            float open=Mathf.SmoothStep(0,1,Mathf.Min(since/2.7f,(34f-since)/3.7f));
            drawer.localPosition=Vector3.right*(.486f*open);
            wings[0].localRotation=Quaternion.AngleAxis(67*open,Vector3.forward);
            wings[1].localRotation=Quaternion.AngleAxis(-67*open,Vector3.forward);
            opening=since<34;
            if(opening&&(since<2.7f||since>=30.2f))rest=0f;
            else if(opening)rest=Mathf.Min(rest,30.2f-since);
        }
        if(rest>0f)wake=Time.time+rest;
    }
 }
}
