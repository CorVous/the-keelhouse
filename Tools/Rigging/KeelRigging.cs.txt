using UnityEngine;
using UdonSharp;
using VRC.SDKBase;
namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelRigging : UdonSharpBehaviour {
    public Transform[] rolls,pens;
    public float[] marks;
    public Transform pair,rod,shoe,thread;
    public Vector3 wrist,track,lead;
    public float rodLength,railHeight;
    private float check,last=-99;
    private bool logging,sewing;
    private void LateUpdate(){
        if(Time.time>=check){
            check=Time.time+.49f;
            var player=Networking.LocalPlayer;
            if(!Utilities.IsValid(player))return;
            Vector3 p=player.GetPosition();
            logging=(p-rolls[1].position).sqrMagnitude<625f;
            sewing=(p-pair.position).sqrMagnitude<14400f;
        }
        if(sewing){
            Vector3 a=pair.position+wrist;
            if(last!=a.y){
                last=a.y;
                float h=railHeight-a.y;
                Vector3 delta=track*Mathf.Sqrt(Mathf.Max(0,rodLength*rodLength-h*h))+Vector3.up*h;
                rod.position=a;
                rod.rotation=Quaternion.LookRotation(delta);
                Vector3 b=a+delta;
                shoe.position=b;
                Vector3 yarn=lead-b;
                thread.position=b;
                thread.rotation=Quaternion.LookRotation(yarn);
                thread.localScale=new Vector3(1,1,yarn.magnitude);
            }
        }
        if(!logging)return;
        float phase=Mathf.Repeat((float)(Networking.GetServerTimeInSeconds()%132d)-5f,132f);
        int stride=marks.Length/3;
        float x=(stride-1)*(phase/132f);
        int k=Mathf.Min(stride-2,Mathf.FloorToInt(x));
        Quaternion rotation=Quaternion.AngleAxis(phase*(360f/132f),Vector3.up);
        for(int i=0;i<3;i++){
            int j=k+i*stride;
            rolls[i].localRotation=rotation;
            pens[i].localPosition=Vector3.up*Mathf.Lerp(marks[j],marks[j+1],x-k);
        }
    }
 }
}
