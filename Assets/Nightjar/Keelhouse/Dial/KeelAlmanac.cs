using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelAlmanac:UdonSharpBehaviour {
    public Transform crank,fast,slow,fastYoke,slowYoke,indicator,signal,register;
    public AudioSource rewind,latch;
    private bool heard;
    private Vector3 zeroA,zeroB;
    private void Start(){zeroA=fast.position;zeroB=slow.position;}
    private float checkEar;
    private bool nearby;
    private bool InRange(){
        if(Time.time>=checkEar){
            checkEar=Time.time+.31f;
            var listener=Networking.LocalPlayer;
            float range=rewind.maxDistance+12f;
            nearby=Utilities.IsValid(listener)&&
                (listener.GetPosition()-rewind.transform.position).sqrMagnitude<range*range;
        }
        return nearby;
    }

    private float wake;
    private void Update(){
        if(Time.time<wake)return;
        // The register advances four half-hour slots per pressure cycle.
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%1584d)-16f,1584f);
        int slot=1+Mathf.FloorToInt(phase/33f);
        float t=phase-(slot-1)*33f;
        if(t>=10.5f)wake=Time.time+Mathf.Clamp(33f-t-.12f,0f,1f);
        float u=Mathf.Clamp01(t/10.5f);
        float blend=u*u*(3-2*u);
        float h=slot-1+blend;
        float a=30+h*15,b=60+h*7.5f;
        float p=Mathf.Cos(a*Mathf.Deg2Rad),q=Mathf.Cos(b*Mathf.Deg2Rad);
        Vector3 axis=Vector3.forward;
        crank.localRotation=Quaternion.AngleAxis(-360*blend,axis);
        fast.localRotation=Quaternion.AngleAxis(a,axis);
        slow.localRotation=Quaternion.AngleAxis(-b,axis);
        fastYoke.position=zeroA+Vector3.up*(.148f*p);
        slowYoke.position=zeroB+Vector3.up*(.052f*q);
        register.localRotation=Quaternion.AngleAxis(-h*7.5f,axis);
        Quaternion output=Quaternion.AngleAxis(-57*(.74f*p+.26f*q),axis);
        signal.localRotation=output;
        indicator.localRotation=output;
        if(u>=1||!InRange()){
            if(heard){rewind.Stop();if(t>=10.5f&&t<10.75f&&InRange())latch.Play();}
            heard=false;
        }else{
            rewind.volume=.225f*4*u*(1-u);
            if(!heard){heard=true;rewind.Play();}
        }
    }
 }
}
