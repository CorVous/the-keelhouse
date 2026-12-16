using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using VRC.SDKBase;
using VRC.Udon;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string BellKey="Nightjar.BellCallTrial";
    static double beginBells,lastStepB;
    static double[] bellStarts;
    static float[] maxLift,minSwing,fall,firstSound;
    static bool[] wasNear,didReset;
    static int whichBell;
    static AudioSource remoteLoop;
    static int loopPhase;
    static bool woke,quiet;
    static int peakLoops;
    static bool arrivedAtBell;
    [MenuItem("Tools/Nightjar/Exercise foundry")]
    static void StartBellTrial(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=BellScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Bell");
        SessionState.SetBool(BellKey,true);
        EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ArmBellTrial(){
        EditorApplication.playModeStateChanged-=WatchBells;EditorApplication.playModeStateChanged+=WatchBells;
    }
    static void WatchBells(PlayModeStateChange state){
        if(!SessionState.GetBool(BellKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            remoteLoop=null;loopPhase=peakLoops=0;woke=quiet=false;
            beginBells=EditorApplication.timeSinceStartup;lastStepB=4;
            bellStarts=new double[8];maxLift=new float[8];minSwing=new float[8];fall=new float[8];firstSound=new float[8];
            wasNear=new bool[8];didReset=new bool[8];whichBell=0;arrivedAtBell=false;
            for(int i=0;i<8;i++)minSwing[i]=60;
            EditorApplication.update+=SampleBells;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=SampleBells;SessionState.EraseBool(BellKey);
        }
    }
    static void SampleBells(){
        double t=EditorApplication.timeSinceStartup-beginBells;
        if(!EditorApplication.isPlaying)return;
        try{
            var player=Networking.LocalPlayer;
            var scene=GameObject.Find("/Bell Foundry").transform;
            if(t>lastStepB&&whichBell<8&&Utilities.IsValid(player)){
                int n=whichBell%4;
                bool little=whichBell<4;
                if(!arrivedAtBell){
                    var pos=little?Found(53.4f+(n-1.5f)*1.37f,-66.25f,16.075f):Found(91.48f,StrikeZ(n),.075f);
                    player.TeleportTo(pos,Quaternion.Euler(0,little?0:-90,0));arrivedAtBell=true;lastStepB=t+.65;
                }else{
                    var key=scene.Find((little?"Try ":"Call ")+guild[n]);
                    bool near=Vector3.Distance(player.GetPosition(),key.position)<2.54f;
                    wasNear[whichBell]=near;
                    if(near)key.GetComponent<UdonBehaviour>().Interact();
                    bellStarts[whichBell]=Networking.GetServerTimeInSeconds();
                    whichBell++;arrivedAtBell=false;
                    lastStepB=t+(little?1.12:3.83);
                }
            }
            var loops=GameObject.Find("/Earshot").GetComponent<KeelEarshot>().sources;
            int sounding=0;
            foreach(var loop in loops){
                if(loop.isPlaying)sounding++;
                if(!remoteLoop&&loop.clip.name=="Lower air"&&Vector3.Distance(loop.transform.position,Found(93,142))>400)remoteLoop=loop;
            }
            peakLoops=Math.Max(peakLoops,sounding);
            if(whichBell==8&&t>lastStepB+10&&remoteLoop){
                if(loopPhase==0){
                    player.TeleportTo(remoteLoop.transform.position+Y,Quaternion.identity);
                    loopPhase=1;
                }else if(loopPhase==1&&t>lastStepB+11.65){
                    woke=remoteLoop.isPlaying;
                    player.TeleportTo(Found(93,142,.12f),Quaternion.identity);
                    loopPhase=2;
                }else if(loopPhase==2&&t>lastStepB+13.38){
                    quiet=!remoteLoop.isPlaying;loopPhase=3;
                }
            }
            bool complete=loopPhase==3;
            var summary=$"\nEarshot {loops.Length} sources. Peak {peakLoops}. Near {woke}. Released {quiet}.";
            bool ok=complete&&woke&&quiet&&peakLoops>0&&peakLoops<32;
            for(int j=0;j<whichBell;j++){
                int n=j%4;
                float age=(float)(Networking.GetServerTimeInSeconds()-bellStarts[j]);
                bool small=j<4;
                var hammer=scene.Find(guild[n]+(small?" tapping arm":" pendulum"));
                float angle=AxleAngle(hammer);
                float dy=small?0:walkH+rims[n]+.15f*flare[n]+9.1f-1.05f-2.09f-scene.Find(guild[n]+" descent").position.y;
                maxLift[j]=Max(angle,maxLift[j]);minSwing[j]=Min(angle,minSwing[j]);fall[j]=Max(fall[j],dy);
                var audio=scene.Find((small?"Try ":"Call ")+guild[n]+" tone").GetComponent<AudioSource>();
                if(audio.isPlaying&&firstSound[j]==0)firstSound[j]=age;
                didReset[j]=Abs(angle-8)<.02f&&Abs(dy)<.002f&&age>(small?1.1:10.6)&&!audio.isPlaying;
                bool good=wasNear[j]&&maxLift[j]>(small?20:25.7f)&&minSwing[j]<(small?6.4f:2.5f)&&didReset[j]&&
                     Abs(firstSound[j]-(small?.354f:3.35f))<.21f&&(small||Abs(fall[j]-3.2f)<.002f);
                ok&=good;
                summary+=$"\n{audio.name}. Near {wasNear[j]}. Range {minSwing[j]:F2} to {maxLift[j]:F2} deg. Drop {fall[j]:F3} m. Audio at {firstSound[j]:F3} s. Reset {didReset[j]}. Pass {good}.";
            }
            if(complete||t>76||Time.frameCount%9==0)
                File.WriteAllText(BellOut+"/Playtest.txt",$"ClientSim {t:F2} s. Strikes {whichBell}. Complete {complete}. Pass {ok}."+summary);
            if(complete||t>76)EditorApplication.isPlaying=false;
        }catch(Exception e){Debug.LogException(e);EditorApplication.update-=SampleBells;EditorApplication.isPlaying=false;}
    }
 }
}
