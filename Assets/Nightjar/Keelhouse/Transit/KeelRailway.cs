using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelRailway:UdonSharpBehaviour {
    public Transform[] cars;
    public Vector3[] route;
    public float[] clock;
    public int[] starts;
    public KeelPassenger[] passengers;
    public Transform[] gates;
    public AudioSource[] motor;
    public Transform[] pointers;
    public float period;
    public int stopCount;
    public float offset;
    private int[] leg;
    private int[] states;
    private bool walkOn;
    private bool sampled;
    private float phase;
    private int aboard=-1;
    private Vector3 deckPoint;
    private Vector3 lastDestination;
    private KeelPassenger[] benches;
    private int[] segment;
    private Vector3[] railStep;
    private Vector3[] railEntry;
    private Vector3[] railExit;
    private float[] lastSpeed;
    private float[] lastOpen;
    private int[] restingAt;
    private Vector3[] rear;
    private Vector3[] nose;
    private Vector3[] turnHeading;
    private Vector3[] bearings;
    private bool[] bearingReady;
    private float[] legDuration;
    private float[] legRamp;
    private Vector3 Chord(int j,int first,int end,int radius){
        int span=Mathf.Min(radius,Mathf.Min(j-first,end-j));
        return (route[j+span]-route[j-span]).normalized;
    }
    private Vector3 Heading(int j,int first,int end,bool practice,bool terminal,int k){
        if(j==first||j==end){
            int legNumber=j==first?k:(k+1)%(2*stopCount);
            return Vector3.forward*(legNumber<stopCount?1f:-1f);
        }
        if(practice)return Chord(j,first,end,1);
        if(terminal)return Chord(j,first,end,4)*.25f+Chord(j,first,end,8)*.45f+Chord(j,first,end,12)*.30f;
        Vector3 bearing=Chord(j,first,end,1)*.15f+Chord(j,first,end,2)*.30f+Chord(j,first,end,3)*.30f+Chord(j,first,end,5)*.25f;
        // The first twelve metres are alongside the straight platform lip.
        // Do not let a look-ahead sample swing a corner into that lip.
        float w=Mathf.Clamp01((Mathf.Min(j-first,end-j)-4)*.2f);
        return Vector3.Lerp(Vector3.forward*(k<stopCount?1f:-1f),bearing,w*w*(3f-2f*w));
    }
    // All cars share the same fixed route. Compute a point's bearing only
    // when reached, avoiding a full track scan on join. Shared endpoints
    // have the same axial heading from either adjacent leg.
    private Vector3 Bearing(int j,int first,int end,bool practice,bool terminal,int k){
        if(!bearingReady[j]){
            bearings[j]=Heading(j,first,end,practice,terminal,k);
            bearingReady[j]=true;
        }
        return bearings[j];
    }
    void Start(){
        segment=new int[cars.Length];
        railStep=new Vector3[cars.Length];
        railEntry=new Vector3[cars.Length];
        railExit=new Vector3[cars.Length];
        lastSpeed=new float[cars.Length];
        lastOpen=new float[cars.Length];
        restingAt=new int[cars.Length];
        rear=new Vector3[cars.Length];
        nose=new Vector3[cars.Length];
        bearings=new Vector3[route.Length];
        bearingReady=new bool[route.Length];
        legDuration=new float[clock.Length-1];
        legRamp=new float[clock.Length-1];
        for(int k=0;k<legDuration.Length;k++){
            float duration=clock[k+1]-clock[k]-16f;
            legDuration[k]=duration;
            legRamp[k]=Mathf.Min(.49f,10f/duration);
        }
        if(stopCount==3){
            turnHeading=new Vector3[route.Length];
            for(int k=2;k<6;k+=3){
                for(int j=starts[k];j<=starts[k+1];j++)
                    turnHeading[j]=Heading(j,starts[k],starts[k+1],true,true,k);
            }
        }
        for(int i=0;i<cars.Length;i++)segment[i]=-1;
        walkOn=cars[0].Find("Seat A")!=null;
        if(walkOn){
            benches=new KeelPassenger[cars.Length*4];
            for(int i=0;i<cars.Length;i++){
                var rows=cars[i].GetComponentsInChildren<KeelPassenger>();
                if(rows.Length!=4){walkOn=false;break;}
                for(int j=0;j<4;j++)benches[i*4+j]=rows[j];
            }
        }
        leg=new int[cars.Length];states=new int[cars.Length];
        for(int i=0;i<leg.Length;i++){leg[i]=0;states[i]=-1;}
        Sample();
    }
    void Update(){Sample();}
    // Called only on a discontinuity. Check the OLD deck before moving any
    // car. 'aboard' alone misses the first frame of boarding and all seats.
    private bool ProtectRider(){
        if(!walkOn)return false;
        for(int b=0;b<benches.Length;b++)if(benches[b].riding)return true;
        var player=Networking.LocalPlayer;
        if(!Utilities.IsValid(player))return false;
        Vector3 feet=player.GetPosition();
        for(int i=0;i<cars.Length;i++){
            if((feet-cars[i].position).sqrMagnitude>=21f)continue;
            Vector3 p=cars[i].InverseTransformPoint(feet);
            if(Mathf.Abs(p.x)<1.751f&&Mathf.Abs(p.z)<3.105f&&p.y>=-.115f&&p.y<(aboard==i?2.45f:.155f))return true;
        }
        return false;
    }
    private void Sample(){
        float baseTime=(float)(Networking.GetServerTimeInSeconds()%period);
        baseTime=Mathf.Repeat(baseTime+offset,period);
        // Ease small clock corrections. A late join starts on the right track sample.
        float delta=Time.deltaTime;
        bool seek=!sampled||delta>.45f;
        // Hold through a stalled frame. On resume take the normal eased path.
        if(sampled&&seek&&ProtectRider())return;
        if(seek){phase=baseTime;aboard=-1;}
        else{
            phase=Mathf.Repeat(phase+delta,period);
            float error=Mathf.Repeat(baseTime-phase+period*.5f,period)-period*.5f;
            if(Mathf.Abs(error)>1.5f&&aboard<0&&!ProtectRider()){phase=baseTime;seek=true;}
            else phase=Mathf.Repeat(phase+Mathf.Clamp(error*delta*2f,-.08f*delta,.08f*delta),period);
        }
        baseTime=phase;
        var player=Networking.LocalPlayer;
        bool follow=!seek&&walkOn&&Utilities.IsValid(player);
        Vector3 feet=Vector3.zero;
        if(follow)feet=player.GetPosition();
        int nextCar=-1;
        float spacing=period/cars.Length;
        for(int i=0;i<cars.Length;i++){
            float t=baseTime+i*spacing;
            if(t>=period)t-=period;
            int k=leg[i];
            if(t<clock[k]||t>=clock[k+1]){
                k=0;
                while(k<clock.Length-2&&clock[k+1]<=t)k++;
                leg[i]=k;
            }
            float local=t-clock[k];bool last=(k==stopCount-1||k==2*stopCount-1);
            // Only a fully open, stationary car can repeat its previous pose.
            // Always sample a nearby passenger, including the first step aboard.
            if(walkOn&&local>=1.25f&&local<14.5f){
                if(!seek&&restingAt[i]==k+1&&aboard!=i&&(!follow||(feet-cars[i].position).sqrMagnitude>=21f))continue;
                restingAt[i]=k+1;
            }else restingAt[i]=0;
            float duration=legDuration[k];
            float u=Mathf.Clamp01((local-16f)/duration);
            int from=starts[k];int end=starts[k+1];
            float d,speed;
            // The long returns have twelve metres of straight rail on each side
            // of a six metre radius bend. Coast through that bend, with the
            // faster part of the run on the two straights. Integrate the same
            // velocity envelope for distance and for the sound of the motor.
            bool practice=stopCount==3&&end-from<=20;
            if(last){
                float lead=practice?.24f:.26f;
                float cruise=practice?1f/(1f-lead):.94f;
                float hump=practice?0f:(.5f*(1f-cruise)/lead+.5f*cruise);
                float s=Mathf.Min(u,1f-u);
                float ease=Mathf.Clamp01(s/lead);
                float t2=ease*ease;
                float bell=ease*(1f-ease);
                float rate=cruise*t2*(3f-2f*ease)+30f*hump*bell*bell;
                float distance=lead*t2*ease*(cruise*(1f-.5f*ease)+hump*(10f-15f*ease+6f*t2));
                if(s>=lead)distance=.5f+(s-.5f)*cruise;
                d=u<=.5f?distance:1f-distance;
                speed=Mathf.Clamp01(rate/(practice?cruise:1.64f));
            }else{
                float a=legRamp[k];
                if(u<a)d=u*u/(2*a*(1-a));
                else if(u>1-a)d=1-(1-u)*(1-u)/(2*a*(1-a));
                else d=(u-.5f*a)/(1-a);
                speed=Mathf.Clamp01(Mathf.Min(u,1-u)/a);
            }
            float index=(end-from)*d;
            int j=Mathf.Min(end-1,from+(int)index);
            float f=index-(j-from);
            // Hermite segments have a common velocity at the join. Evaluate
            // the displacement close to zero even on the outermost railway.
            // Endpoints and tangents only change as the bogie crosses a joint.
            // Reuse the previous nose bearing only within the same leg.
            if(segment[i]!=j){
                Vector3 span=route[j+1]-route[j];
                railStep[i]=span;
                railEntry[i]=j==from?span:(route[j+1]-route[j-1])*.5f;
                railExit[i]=j==end-1?span:(route[j+2]-route[j])*.5f;
                if(practice&&last){
                    if(j==from)railEntry[i]=Vector3.forward*((k==stopCount-1?1f:-1f)*span.magnitude);
                    if(j==end-1)railExit[i]=Vector3.forward*((k==stopCount-1?-1f:1f)*span.magnitude);
                }
                rear[i]=j>from&&segment[i]==j-1?nose[i]:Bearing(j,from,end,practice,last,k);
                nose[i]=Bearing(j+1,from,end,practice,last,k);
                segment[i]=j;
            }
            Vector3 step=railStep[i],entry=railEntry[i],exit=railExit[i];
            Vector3 curve=step*(f*f*(3f-2f*f))+(entry*(1f-f)-exit*f)*(f*(1f-f));
            // Use cubic B-spline weights on open track. The two corrections
            // vanish on straight platform rails. Return loops use interpolation
            // to keep the tight radius and the short practice stops exact.
            if(!last&&!practice){
                float g=1f-f;
                curve=curve+((step-entry)*(g*g*(1f+2f*f))+(exit-step)*(f*f*(1f+2f*g)))*(1f/3f);
            }
            Vector3 position=route[j]+curve;
            Vector3 facing=Vector3.Lerp(rear[i],nose[i],f);
            if(practice&&last&&duration>10f){
                // Round the changes of angular speed as the bogie enters and
                // leaves the bend. Duplicate the axial bearings on the straights.
                float g=1f-f;
                Vector3 prev=turnHeading[Mathf.Max(from,j-1)];
                Vector3 after=turnHeading[Mathf.Min(end,j+2)];
                facing=facing+((prev-rear[i])*(g*g*g)+(after-nose[i])*(f*f*f)
                    +(nose[i]-rear[i])*(g*g*g-f*f*f))*(1f/6f);
            }
            facing.y=0;
            var car=cars[i];
            Quaternion rotation=Quaternion.LookRotation(facing);
            // Sample the player in the PREVIOUS car frame. Walking, crouching and
            // real room movement therefore change the local point every frame.
            if(follow && nextCar<0 && (aboard<0||aboard==i) && (feet-car.position).sqrMagnitude<21f){
                Vector3 localFeet=car.InverseTransformPoint(feet);
                if(aboard==i)localFeet=deckPoint+Quaternion.Inverse(car.rotation)*(feet-lastDestination);
                bool seated=false;
                for(int b=0;b<4;b++)if(benches[4*i+b].riding)seated=true;
                bool overDeck=Mathf.Abs(localFeet.x)<1.751f&&Mathf.Abs(localFeet.z)<3.105f;
                bool atFloor=localFeet.y>=-.115f&&localFeet.y<.155f;
                bool jumping=aboard==i&&localFeet.y>=.155f&&localFeet.y<2.45f;
                if(!seated&&overDeck&&(atFloor||jumping)){
                    nextCar=i;
                    Vector3 dest=position+rotation*localFeet;
                    Quaternion turn=rotation*Quaternion.Inverse(car.rotation);
                    // Do not write the player's pose while the deck is still.
                    bool moved=(position-car.position).sqrMagnitude>0.00000001f||Mathf.Abs(turn.y)>.00001f;
                    deckPoint=localFeet;
                    lastDestination=moved?dest:feet;
                    car.SetPositionAndRotation(position,rotation);
                    if(moved){
                        if(player.IsUserInVR()){
                            // Carry the contact point around the bend, but never steer
                            // tracking space. Body yaw can lag behind the headset.
                            var origin=player.GetTrackingData(VRCPlayerApi.TrackingDataType.Origin);
                            player.TeleportTo(origin.position+(dest-feet),origin.rotation,
                                VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint,true);
                        }else{
                            player.TeleportTo(dest,turn*player.GetRotation(),VRC_SceneDescriptor.SpawnOrientation.Default,true);
                        }
                    }
                }
            }
            if(nextCar!=i)car.SetPositionAndRotation(position,rotation);
            float open=Mathf.Clamp01(Mathf.Min(local,16f-local)*.8f);
            open=open*open*(3f-2f*open);
            int state=local>=1.25f&&local<14.5f?(last?2:1):0;
            if(!walkOn&&states[i]!=state){
                states[i]=state;
                passengers[i*2].Platform(state==1,last,state!=0);
                passengers[i*2+1].Platform(state==1,last,state!=0);
            }
            if(seek||lastSpeed[i]!=speed){
                lastSpeed[i]=speed;
                motor[i].volume=.21f*speed;
                motor[i].pitch=.64f+.65f*speed;
            }
            if(seek||lastOpen[i]!=open){
                lastOpen[i]=open;
                gates[i].localPosition=new Vector3(0,0,2.26f*open);
            }
        }
        aboard=nextCar;sampled=true;
        // Each station has an analogue hand for the next inbound car in each direction.
        for(int j=0;j<pointers.Length;j++){
            float remain=Mathf.Repeat(clock[j]-baseTime,spacing);
            pointers[j].localRotation=Quaternion.AngleAxis(-360*remain/spacing,Vector3.forward);
        }
    }
 }
}
