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
        private int riding = -1;

        // Integrate a smoothstep for a soft start with a constant cruise.
        private float Travel(float t)
        {
            float s = Mathf.Clamp(t, 0f, 102f);
            float u = Mathf.Min(s, 102f-s);
            float v = u / 14f;
            float run = u < 14f ? 14f*v*v*v*(1f-.5f*v) : u-7f;
            return s < 51f ? run/88f : 1f-run/88f;
        }

        private float Door(float t)
        {
            float u = Mathf.Clamp01((Mathf.Min(t,24f-t)-.7f)/1.8f);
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
            bool back=at>=126f;
            float time=back ? at-126f : at;
            float t=time-24f;
            float along=Travel(t);
            float opening=Door(time);
            float start=back ? 0f : opening;
            float end=back ? opening : 0f;
            float speed=Mathf.SmoothStep(0,1,Mathf.Min(t,102f-t)/14f);
            for (int i=0;i<2;i++)
            {
                int j=2*i;
                float fraction=back ? 1f-along : along;
                if (i==1) fraction=1f-fraction;
                launches[i].position=Vector3.Lerp(piers[j],piers[j+1],fraction);
                SetBar(bars[j],i==0?start:end);
                SetBar(bars[j+1],i==0?end:start);
                SetBar(shores[j],i==0?start:end);
                SetBar(shores[j+1],i==0?end:start);
                drums[i].localRotation=Quaternion.AngleAxis(360f*98f*fraction,Vector3.right);
                winches[i].volume=.17f*speed;
                winches[i].pitch=.42f+.48f*speed;
            }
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
            float target=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%252d),252f);
            Vector3 feet=p.GetPosition();
            bool seated=false;
            for(int i=0;i<seats.Length;i++)if(seats[i].riding)seated=true;
            int contact=sampled&&!seated ? Contact(feet) : -1;
            float dt=Time.deltaTime;
            bool protectedDeck=seated||contact>=0;
            if(!sampled)clock=target;
            else
            {
                if(dt>.45f&&protectedDeck)return;
                clock=Mathf.Repeat(clock+dt,252f);
                float diff=Mathf.Repeat(target-clock+126f,252f)-126f;
                if(!protectedDeck&&(Mathf.Abs(diff)>1.5f||dt>.45f)) clock=target;
                else clock=Mathf.Repeat(clock+Mathf.Clamp(diff*2f,-.08f,.08f)*dt,252f);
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
