using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon.Common;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelTide : UdonSharpBehaviour {
    // Preorder tree. A missed node skips its whole subtree. A leaf holds one flat triangle.
    public Vector4[] boundsXZ;
    public int[] nextNode,face;
    public Vector3[] cornerA,cornerB,cornerC;
    [HideInInspector] public GameObject occupied;
    [HideInInspector] public bool swimming;
    [HideInInspector] public float level;
    private float across,along,releaseAt,jumpUntil;
    private bool hop,submerged,surfacing;
    private float heldDepth;
    private int oldFace=-1;
    private Vector3 stroke;

    private bool Covers(int id, float x,float z){
        Vector3 a=cornerA[id],b=cornerB[id],c=cornerC[id];
        double ax=(double)a.x-x,az=(double)a.z-z;
        double bx=(double)b.x-x,bz=(double)b.z-z;
        double cx=(double)c.x-x,cz=(double)c.z-z;
        return ax*bz-az*bx<=0.00001 && bx*cz-bz*cx<=0.00001 && cx*az-cz*ax<=0.00001;
    }
    public float Surface(float x,float z){
        // Most of the sound is a single layer. Only the two Lockwater pools can cover it.
        bool overlay=x>=37 && x<=109 && z>=-269 && z<=-26;
        if(oldFace>=0 && cornerA[oldFace].y>-.62f && (!overlay||cornerA[oldFace].y>-.56f) && Covers(oldFace,x,z))return cornerA[oldFace].y;
        float best=-999f;
        int i=0;
        oldFace=-1;
        while(i<face.Length){
            Vector4 b=boundsXZ[i];
            if(x<b.x||x>b.z||z<b.y||z>b.w){i=nextNode[i];continue;}
            int id=face[i];
            if(id>=0 && cornerA[id].y>best && Covers(id,x,z)){
                best=cornerA[id].y;oldFace=id;
                if(best>-.56f)break;
            }
            i++;
        }
        return best;
    }
    // The submerged gallery has a walkable air space under a swimmable roof.
    // Follow the two ramp grades and keep the exterior of the tube wet.
    public bool InDryGallery(Vector3 p){
        // Second Wash inspection caisson. Keep the water around and below it.
        if(p.z< -1444.19f&&p.z> -1462.52f){
            float dx=Mathf.Abs(p.x-998f);
            float run=-1444.2f-p.z;
            if(run<13f&&dx<1.32f){
                float deck=.329f-run*(6f/13f);
                return p.y>=deck-.19f&&p.y<=deck+3.09f;
            }
            if(run>=13f&&dx<2.65f)return p.y>=-5.86f&&p.y<=-2.57f;
        }
        if(p.x<218.72f||p.x>225.28f||p.z<225f||p.z>521f)return false;
        float floor=-12f+Mathf.Max(0f,Mathf.Max((274f-p.z)*(11.5f/44f),(p.z-470f)*(14f/58f)));
        return p.y>=floor-.55f && p.y<floor+4.39f;
    }
    // The dry trench removes the surface from the index, but the channel
    // below its foundation is still connected to the sea on both sides.
    public float WaterLevel(Vector3 p){
        if(InDryGallery(p))return -999f;
        float plane=Surface(p.x,p.z);
        // The viewing window bows out to Z 3219.6 in the centre.
        if(plane<-100f && p.y< -10f && p.x>=466f && p.x<=594f && p.z>=3206f && p.z<=3220f)return -.608f;
        return plane;
    }
    public override void InputMoveHorizontal(float value,UdonInputEventArgs args){across=value;}
    public override void InputMoveVertical(float value,UdonInputEventArgs args){along=value;}
    public override void InputJump(bool value,UdonInputEventArgs args){if(value&&swimming)hop=true;}
    public void Release(){
        swimming=false;hop=false;submerged=false;surfacing=false;heldDepth=0;stroke=Vector3.zero;oldFace=-1;
    }
    public void LeaveSeat(){Release();occupied=null;releaseAt=Time.time+.24f;}
    public override void OnPlayerRespawn(VRCPlayerApi p){
        if(!p.isLocal)return;
        LeaveSeat();across=0;along=0;jumpUntil=0;
    }
    public override void OnAvatarChanged(VRCPlayerApi p){if(p.isLocal)Release();}
    private void OnDisable(){Release();}
    private void FixedUpdate(){
        VRCPlayerApi p=Networking.LocalPlayer;
        if(!Utilities.IsValid(p)||occupied!=null||Time.time<releaseAt||Time.time<jumpUntil){
            if(swimming)Release();return;
        }
        Vector3 feet=p.GetPosition();
        if(feet.y>-.56f||feet.y< -105.9f){if(swimming)Release();return;}
        level=WaterLevel(feet);
        float depth=level-feet.y;
        if(depth<.18f){if(swimming)Release();return;}
        var head=p.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
        float eyes=Mathf.Clamp(head.position.y-feet.y,.45f,2.45f);
        float target=Mathf.Clamp(eyes-.22f,.29f,1.95f);
        Vector3 velocity=p.GetVelocity();
        if(!swimming){
            if(depth<Mathf.Min(target,.63f)||velocity.y>1f)return;
            if(p.IsPlayerGrounded()&&depth<=Mathf.Max(target+.1f,.88f))return;
            stroke=Vector3.ClampMagnitude(new Vector3(velocity.x,0,velocity.z),3.2f);
            swimming=true;
        }
        Vector3 gaze=head.rotation*Vector3.forward;
        Vector3 fwd=new Vector3(gaze.x,0,gaze.z);
        if(fwd.sqrMagnitude<.0025f)fwd=p.GetRotation()*Vector3.forward;
        fwd.Normalize();
        // A little pitch while looking around should not start a dive. Steeper
        // pitches direct part of the forward stroke vertically.
        float pitch=Mathf.InverseLerp(.30f,.76f,Mathf.Abs(gaze.y));
        float steer=Mathf.InverseLerp(.12f,1f,along)*pitch;
        float vertical=gaze.y<0?-steer:steer;
        float forwardScale=along>0?Mathf.Sqrt(Mathf.Max(0,1f-gaze.y*gaze.y)):1;
        Vector3 wish=Vector3.ClampMagnitude(fwd*(along*forwardScale)+Vector3.Cross(Vector3.up,fwd)*across,1);
        float dt=Time.fixedDeltaTime;
        stroke=Vector3.MoveTowards(stroke,wish*2.35f,dt*5.6f);
        // Short reach ahead of the chest. Lift over a submerged coping, then let the feet settle.
        int mask=1|(1<<11);
        RaycastHit hit;
        Vector3 top=new Vector3(feet.x,level+.12f,feet.z);
        if(depth<=target+.4f&&Physics.Raycast(top,Vector3.down,out hit,Mathf.Max(target+.22f,1.02f),mask,QueryTriggerInteraction.Ignore)
            && hit.normal.y>.55f && hit.point.y<=level+.095f && feet.y>hit.point.y-.11f){
            Release();return;
        }
        if(depth<=target+.4f&&wish.sqrMagnitude>.01f&&Physics.Raycast(top+wish.normalized*.85f,Vector3.down,out hit,target+.25f,mask,QueryTriggerInteraction.Ignore)
            &&hit.normal.y>.55f)target=Mathf.Min(target,Mathf.Max(.22f,level-hit.point.y-.15f));
        if(hop && (submerged||depth>target+.51f)){
            // A press starts the entire ascent, even if the swimmer is still
            // looking down. Re-arm diving once the forward dive input clears.
            surfacing=true;submerged=false;hop=false;
        }
        if(hop){
            hop=false;
            float takeoff=Mathf.Sqrt(2f*Mathf.Abs(Physics.gravity.y)*p.GetGravityStrength()*(depth+.63f));
            p.SetVelocity(stroke+Vector3.up*Mathf.Min(takeoff,7.7f));
            jumpUntil=Time.time+.38f;Release();return;
        }
        hop=false;
        float v=Mathf.Clamp((depth-target)*4.2f,-1.55f,2.55f);
        if(surfacing && depth<=target+.15f && vertical>-.04f)surfacing=false;
        if(!surfacing && !submerged && vertical<-.075f){
            submerged=true;
            heldDepth=Mathf.Max(target,depth);
        }
        if(submerged){
            // Shelf bottom -93.11, main respawn -106. The small Trials
            // basin retains its original -9 respawn and shorter dive.
            Vector4 pool=boundsXZ[0];
            float limit=Mathf.Min(pool.z-pool.x,pool.w-pool.y)<100f?6f:96f;
            heldDepth=Mathf.Clamp(heldDepth-vertical*2.25f*dt,target,limit);
            // Resist winding up a large command against the bed or a roof.
            heldDepth=Mathf.Clamp(heldDepth,depth-.52f,depth+.52f);
            v=Mathf.Clamp((depth-heldDepth)*5.4f,-2.3f,2.55f);
            if(vertical>.04f && depth<=target+.14f && heldDepth<=target+.02f)submerged=false;
        }
        // Velocity only. The SDK retains gravity, voice, land speed, jump and player ownership.
        p.SetVelocity(stroke+Vector3.up*v);
    }
 }
}
