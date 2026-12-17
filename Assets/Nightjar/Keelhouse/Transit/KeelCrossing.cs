using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class KeelCrossing : UdonSharpBehaviour
    {
        // The two hulls wind on opposite sides of the same haul.
        public Transform[] launches;
        public Transform[] bars;
        public Transform[] shores;
        public Transform[] drums;
        public AudioSource[] winches;
        public Vector3[] piers;
        public KeelPassenger[] seats;
        private float clock;
        private bool sampled;
        private bool placed;
        private bool lastBack;
        private float lastAlong;
        private float lastOpening;
        private float lastSpeed;
        private int riding = -1;
        private float passage = 102f;
        private float alongside = 24f;
        private float turns = 98f;

        private void Start()
        {
            // The practice basin keeps both 14 s acceleration curves and
            // the same line speed. Only the cruise and dwell are shorter.
            float distance = Vector3.Distance(piers[0], piers[1]);
            if (distance < 200f)
            {
                passage = 30f;
                alongside = 12f;
                turns = 18f;
            }
        }

        // Integrate a smoothstep for a soft start with a constant cruise.
        private float Travel(float t)
        {
            float s = Mathf.Clamp(t, 0f, passage);
            float u = Mathf.Min(s, passage-s);
            float v = u / 14f;
            float run = u < 14f ? 14f*v*v*v*(1f-.5f*v) : u-7f;
            float fraction = run/(passage-14f);
            return s < passage*.5f ? fraction : 1f-fraction;
        }

        private float Door(float t)
        {
            float u = Mathf.Clamp01((Mathf.Min(t,alongside-t)-.7f)/1.8f);
            return u*u*(3f-2f*u);
        }

        private void SetBar(Transform gate, float opening)
        {
            Vector3 a=gate.localPosition;
            float y=-1.24f*opening;
            if (a.y==y) return;
            a.y=y;
            gate.localPosition=a;
        }

        private void Place(float at)
        {
            float leg=passage+alongside;
            bool back=at>=leg;
            float time=back ? at-leg : at;
            float t=time-alongside;
            float along=Travel(t);
            float opening=Door(time);
            float start=back ? 0f : opening;
            float end=back ? opening : 0f;
            float speed=Mathf.SmoothStep(0,1,Mathf.Min(t,passage-t)/14f);
            // The hulls rest while the gates move. The winches hold a
            // constant pitch in cruise. Keep those writes independent.
            bool move=!placed||back!=lastBack||along!=lastAlong;
            bool gates=!placed||back!=lastBack||opening!=lastOpening;
            bool sound=!placed||speed!=lastSpeed;
            if(!move&&!gates&&!sound)return;
            for (int i=0;i<2;i++)
            {
                int j=2*i;
                if(move)
                {
                    float fraction=back ? 1f-along : along;
                    if (i==1) fraction=1f-fraction;
                    launches[i].position=Vector3.Lerp(piers[j],piers[j+1],fraction);
                    drums[i].localRotation=Quaternion.AngleAxis(360f*turns*fraction,Vector3.right);
                }
                if(gates)
                {
                    SetBar(bars[j],i==0?start:end);
                    SetBar(bars[j+1],i==0?end:start);
                    SetBar(shores[j],i==0?start:end);
                    SetBar(shores[j+1],i==0?end:start);
                }
                if(sound)
                {
                    winches[i].volume=.17f*speed;
                    winches[i].pitch=.42f+.48f*speed;
                }
            }
            placed=true;
            lastBack=back;
            lastAlong=along;
            lastOpening=opening;
            lastSpeed=speed;
        }

        private int Contact(Vector3 feet)
        {
            for(int i=0;i<2;i++)
            {
                Vector3 local=launches[i].InverseTransformPoint(feet);
                float z=Mathf.Abs(local.z);
                float edge=3.13f-Mathf.Max(0,z-5.8f)*.72f;
                if(z<=7.005f && Mathf.Abs(local.x)<edge && local.y>-.13f &&
                    local.y<(riding==i?2.46f:.16f)) return i;
            }
            return -1;
        }

        private void Update()
        {
            VRCPlayerApi p=Networking.LocalPlayer;
            if(!Utilities.IsValid(p))return;
            float leg=passage+alongside;
            float cycle=2f*leg;
            float target=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%(double)cycle),cycle);
            Vector3 feet=p.GetPosition();
            int contact=-1;
            if(!sampled)clock=target;
            else
            {
                float dt=Time.deltaTime;
                float advanced=Mathf.Repeat(clock+dt,cycle);
                float diff=Mathf.Repeat(target-advanced+leg,cycle)-leg;
                bool seek=Mathf.Abs(diff)>1.5f||dt>.45f;
                contact=Contact(feet);
                // A seat only affects carrying or a clock discontinuity.
                // Always check it before either, including while seated
                // above the normal deck contact band.
                bool seated=false;
                if(contact>=0||seek)
                {
                    for(int i=0;i<seats.Length;i++)
                    {
                        if(seats[i].riding){seated=true;break;}
                    }
                    if(seated)contact=-1;
                }
                bool protectedDeck=seated||contact>=0;
                if(dt>.45f&&protectedDeck)return;
                if(!protectedDeck&&seek)clock=target;
                else clock=Mathf.Repeat(advanced+Mathf.Clamp(diff*2f,-.08f,.08f)*dt,cycle);
            }
            sampled=true;
            riding=contact;
            Vector3 old=contact<0 ? Vector3.zero : launches[contact].position;
            Place(clock);
            if(contact<0)return;
            Vector3 delta=launches[contact].position-old;
            if(delta.sqrMagnitude<.00000001f)return;
            // Translate the tracking origin without steering the user's head.
            if(p.IsUserInVR())
            {
                var origin=p.GetTrackingData(VRCPlayerApi.TrackingDataType.Origin);
                p.TeleportTo(origin.position+delta,origin.rotation,VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint,true);
            }
            else p.TeleportTo(feet+delta,p.GetRotation(),VRC_SceneDescriptor.SpawnOrientation.Default,true);
        }
    }
}
