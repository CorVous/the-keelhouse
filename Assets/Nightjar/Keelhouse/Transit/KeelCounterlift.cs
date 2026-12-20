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
    private int aboard=-1;
    private float clock;
    private float clearance;
    private float quietUntil;
    private int waiting=-1;
    private float sweep;
    private float previousOpen;
    private void GuardSill(int i,int landing,float open,float remaining,Vector3 feet){
        var inner=carDoors[i].GetComponent<BoxCollider>();
        // Older copies of the trials scene contain only the landing barrier.
        if(!Utilities.IsValid(inner))return;
        var outer=shutters[2*landing+i].GetComponent<BoxCollider>();
        if(!Utilities.IsValid(outer))return;
        Vector3 atDoor=cars[i].InverseTransformPoint(feet);
        // The two leaves meet at one contact plane. Keep its lower edge at
        // the sill so a lowering screen cannot drive a capsule into the floor.
        float gap=atDoor.x+1.74f;
        bool crossing=Mathf.Abs(gap)<.45f&&Mathf.Abs(atDoor.z)<1.4f&&atDoor.y>-.45f&&atDoor.y<2.25f;
        if(waiting==i&&(!crossing||remaining<=0f||remaining>1.46f)){
            waiting=-1;
            sweep=0f;
        }
        if(open>=.86f&&remaining>0f&&remaining<=1.46f&&crossing){
            waiting=i;
            sweep=0f;
        }
        // Let the current walker clear the threshold. For someone stopped
        // across it, ease the contact in from the opposite side at the end.
        bool blocking=open<.86f;
        float offset=0f;
        if(waiting==i){
            blocking=remaining<=.52f;
            if(blocking){
                if(sweep==0f)sweep=gap>0f?-.40f:.40f;
                offset=sweep*Mathf.SmoothStep(0f,1f,remaining/.52f);
            }
        }
        float y=.53f-2.33f*open;
        inner.center=new Vector3(-.16f+offset,y,0);
        outer.center=new Vector3(.157f+offset,y,0);
        inner.enabled=blocking;
        outer.enabled=blocking;
    }
    // A landing is a forward crossing of one sill, never a snapshot of
    // an already open door. Ignore late joins, resyncs and clock jitter.
    private bool CrossedSill(int leg,float local,float step,float now){
        if(last<0||leg!=(last/3+1)%4||local>.85f||step<=0f||step>.85f||now<quietUntil)return false;
        quietUntil=now+2f;
        return true;
    }
    // Sample before either car moves. The 3.38 x 3.36 deck is level even
    // in the rotated shafts. A newcomer must be at floor level, while an
    // existing rider may jump. Never pick up someone passing below a car.
    private int Deck(Vector3 feet){
        for(int i=0;i<2;i++){
            if((feet-cars[i].position).sqrMagnitude>13f)continue;
            Vector3 point=cars[i].InverseTransformPoint(feet);
            if(Mathf.Abs(point.x)>=1.69f||Mathf.Abs(point.z)>=1.68f)continue;
            if(point.y<(aboard==i?-.24f:-.075f)||point.y>(aboard==i?2.45f:.12f))continue;
            clearance=point.y;
            return i;
        }
        return -1;
    }
    private void Update(){
        if(Time.time<next)return;
        var p=Networking.LocalPlayer;
        Vector3 feet=Vector3.zero;
        int rider=-1;
        if(Utilities.IsValid(p)){
            feet=p.GetPosition();
            var delta=feet-transform.position;delta.y=0;
            float d=delta.sqrMagnitude;
            next=Time.time+(d>360000f?.6f:d>32400f?.2f:0);
            if(d<25f&&last>=0)rider=Deck(feet);
        }
        aboard=rider;
        float part=travel+dwell;
        float period=4*part;
        float t=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%period)+phase,period);
        // A stalled client must not move an occupied car several storeys in
        // one frame. Follow the shared clock exactly under normal conditions,
        // recovering missed time gradually until everyone has stepped off.
        if(rider>=0){
            float dt=Mathf.Min(Time.deltaTime,.08f);
            float error=Mathf.Repeat(t-clock-dt+period*.5f,period)-period*.5f;
            if(Mathf.Abs(error)>dt*.1f)
                t=Mathf.Repeat(clock+dt+Mathf.Clamp(error,-dt*.1f,dt*.1f),period);
        }
        int leg=Mathf.Min((int)(t/part),3);
        float local=t-part*leg;
        bool chime=CrossedSill(leg,local,Mathf.Repeat(t-clock,period),Time.time);
        clock=t;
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
            float previous=cars[i].position.y;
            cars[i].localPosition=new Vector3(0,y,i==0?-2.08f:2.08f);
            if(rider==i&&cars[i].position.y!=previous){
                // Anchor contact to the actual new floor, not an accumulated
                // displacement. Leave horizontal motion and tracking yaw alone.
                float lift=cars[i].position.y-previous;
                // During the last few centimetres of a jump the rider is
                // still airborne. Correct drift only at floor contact.
                if(clearance<.04f&&p.GetVelocity().y<.5f&&(clearance<=0f||p.IsPlayerGrounded()))
                    lift=cars[i].position.y-feet.y;
                Vector3 shift=Vector3.up*lift;
                if(p.IsUserInVR()){
                    var origin=p.GetTrackingData(VRCPlayerApi.TrackingDataType.Origin);
                    p.TeleportTo(origin.position+shift,origin.rotation,VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint,true);
                }else p.TeleportTo(feet+shift,p.GetRotation(),VRC_SceneDescriptor.SpawnOrientation.Default,true);
            }
            falls[i].localScale=new Vector3(1,height+5.19f-y,1);
            carDoors[i].localPosition=Vector3.up*open*2.33f;
            motors[i].volume=.158f*speed;motors[i].pitch=.51f+speed*.44f;
            // Avoid touching the eight boxes on every frame of a long ride.
            if(last<0||last/3!=leg||open>0f||previousOpen>0f){
                // A client skipping an entire stop must leave its gates safe.
                if(last>=0&&last/3!=leg&&previousOpen>0f){
                    int oldFloor=last/3==3?1:last/3;
                    GuardSill(i,i==0?oldFloor:2-oldFloor,0f,0f,feet);
                }
                GuardSill(i,landing,open,dwell-local,feet);
            }
            if(markers.Length>=8)markers[6+i].localRotation=Quaternion.AngleAxis(i==0?heading:180f-heading,Vector3.forward);
            if(key!=last){
                // At mid-height the cars share a landing. Sound a single
                // bell on the inboard jamb, within earshot of both decks.
                if(last<0){
                    riders[i*2].LiftLanding(false);
                    riders[i*2+1].LiftLanding(false);
                }
                if(chime&&(i==0||floor!=1))riders[i==0?1:2].LiftLanding(true);
            }
            for(int j=0;j<3;j++){
                shutters[j*2+i].localPosition=Vector3.up*(j==landing?2.33f*open:0f);
                markers[j*2+i].localPosition=Vector3.up*(1.54f*y/height);
            }
        }
        previousOpen=open;
        last=key;
    }
 }
}
