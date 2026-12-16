using UnityEngine;
using UdonSharp;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelEarshot : UdonSharpBehaviour {
    public AudioSource[] sources;
    public float[] enterSquared;
    public float[] leaveSquared;
    private int cursor;
    private float next;
    private AudioSource performance;
    private Material action;
    private float downbeat;
    private float duration;

    // The four instrument ranges are disjoint. Only the local one needs a moving score.
    // Interpolate between compressed packets so that hammers don't jump.
    void Update(){
        if(action!=null){
            float phase=(Time.time-downbeat)%duration;
            action.SetFloat("_Measure",phase/duration);
        }
        if(Time.time<next)return;
        var player=Networking.LocalPlayer;
        if(!Utilities.IsValid(player))return;
        var ear=player.GetPosition();
        int stop=Mathf.Min(sources.Length,cursor+8);
        for(int i=cursor;i<stop;i++){
            var sound=sources[i];
            float d=(sound.transform.position-ear).sqrMagnitude;
            if(d<enterSquared[i]){
                if(!sound.isPlaying){
                    // Join a local performance on the same bar as friends already
                    // there. Seek only on entry, while outside the audible radius.
                    if(sound.gameObject.name.StartsWith("Refrain - ") && sound.clip!=null){
                        float seconds=sound.clip.length;
                        if(seconds>.1f){
                            float phase=(float)(Networking.GetServerTimeInSeconds()%seconds);
                            if(phase<0f)phase+=seconds;
                            sound.time=phase<seconds-.01f?phase:0f;
                            var shell=sound.gameObject.GetComponent<MeshRenderer>();
                            if(shell!=null){
                                if(action!=null)action.SetFloat("_Measure",0f);
                                performance=sound;
                                action=shell.material;
                                duration=seconds;
                                downbeat=Time.time-(phase<seconds-.01f?phase:0f);
                            }
                        }
                    }
                    sound.Play();
                }
            }else if(d>leaveSquared[i]&&sound.isPlaying){
                sound.Stop();
                if(sound==performance){
                    action.SetFloat("_Measure",0f);
                    performance=null;
                    action=null;
                }
            }
        }
        cursor=stop;
        if(cursor>=sources.Length){cursor=0;next=Time.time+.08f;}
    }
 }
}
