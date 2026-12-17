using UnityEngine;
using UdonSharp;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelCounterlift:UdonSharpBehaviour {
    public Transform[] cars;
    public Transform[] falls;
    public Transform[] shutters;
    public Transform[] markers;
    public Transform[] carDoors;
    public Transform sheave;
    public AudioSource[] motors;
    public KeelPassenger[] riders;
    public float height;
    public float travel;
    public float phase;
    private int last=-1;
    private float next;
    public float dwell=14f;
    private void Update(){
        if(Time.time<next)return;
        var p=Networking.LocalPlayer;
        if(Utilities.IsValid(p)){
            var delta=p.GetPosition()-transform.position;delta.y=0;
            float d=delta.sqrMagnitude;
            next=Time.time+(d>360000f?.6f:d>32400f?.2f:0);
        }
        float part=travel+dwell;
        float t=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%(4*part))+phase,4*part);
        int leg=Mathf.Min((int)(t/part),3);
        float local=t-part*leg;
        int floor=leg==3?1:leg;
        int state=local<1.51f||local>dwell-1.65f?0:(floor!=1&&local<2.51f?2:1);
        int key=leg*3+state;
        // Both cars, doors and direction signs have settled during boarding.
        // The leg and boarding state still change on a terminal or a time jump.
        if(state!=0&&key==last)return;
        float dir=leg<2?1:-1;
        float a=Mathf.Min(9f,travel*.45f);
        float seconds=Mathf.Max(0,local-dwell);
        float dist=seconds-.5f*a;
        if(seconds<a)dist=.5f*seconds*seconds/a;
        if(seconds>travel-a)dist=travel-a-.5f*(travel-seconds)*(travel-seconds)/a;
        float rise=height*.5f*(floor+dir*dist/(travel-a));
        float speed=Mathf.Clamp01(Mathf.Min(seconds,travel-seconds)/a);
        float open=Mathf.SmoothStep(0,1,Mathf.Min(local,dwell-local)/1.46f);
        // Turn the two-sided signs at the middle stop when the cars reverse at the ends.
        float heading=dir>0?0f:180f;
        if(floor!=1&&local<1.32f)heading=Mathf.SmoothStep(180f-heading,heading,local/1.32f);
        sheave.localRotation=Quaternion.AngleAxis(rise*27.546f,Vector3.right);
        for(int i=0;i<2;i++){
            float y=i==0?rise:height-rise;
            int landing=i==0?floor:2-floor;
            cars[i].localPosition=new Vector3(0,y,i==0?-2.08f:2.08f);
            falls[i].localScale=new Vector3(1,height+5.19f-y,1);
            carDoors[i].localPosition=Vector3.up*open*2.33f;
            motors[i].volume=.158f*speed;motors[i].pitch=.51f+speed*.44f;
            if(markers.Length>=8)markers[6+i].localRotation=Quaternion.AngleAxis(i==0?heading:180f-heading,Vector3.forward);
            if(key!=last){
                riders[i*2].Platform(state==1,state==2,state>0);
                riders[i*2+1].Platform(state==1,state==2,state>0);
            }
            for(int j=0;j<3;j++){
                shutters[j*2+i].localPosition=Vector3.up*(j==landing?2.33f*open:0f);
                markers[j*2+i].localPosition=Vector3.up*(1.54f*y/height);
            }
        }
        last=key;
    }
 }
}
