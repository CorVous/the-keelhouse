using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string PotenceTrial="Nightjar.PotenceTrial";
    static double postClock;
    static int postPhase;
    static float armDeltaD,gearDeltaD,lagD,brakeOpenD;
    static bool catchD,reachD,unlockD,runningD,brakedD;
    [MenuItem("Tools/Nightjar/Exercise Ridge")]
    static void BeginPotence(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=RidgeScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Ridge");
        SessionState.SetBool(PotenceTrial,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void PotenceTrialSetup(){
        EditorApplication.playModeStateChanged-=PotenceTrialWatch;
        EditorApplication.playModeStateChanged+=PotenceTrialWatch;
    }
    static void PotenceTrialWatch(PlayModeStateChange state){
        if(!SessionState.GetBool(PotenceTrial,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            postClock=EditorApplication.timeSinceStartup;
            postPhase=0;armDeltaD=gearDeltaD=lagD=brakeOpenD=0;
            catchD=reachD=unlockD=runningD=brakedD=false;EditorApplication.update+=WatchPostD;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=WatchPostD;SessionState.EraseBool(PotenceTrial);
        }
    }
    static void WatchPostD(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-postClock;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            var room=GameObject.Find("/The Return Post").transform;
            var key=room.Find("Wind the potence");
            if(t>4&&VRC.SDKBase.Utilities.IsValid(player)&&postPhase==0){
                player.TeleportTo(PostPt(3.31f,0,.057f),Quaternion.LookRotation(-X));postPhase=1;
            }
            if(t>5.7&&postPhase==1||t>9.2&&postPhase==2||t>14.2&&postPhase==3){
                bool can=Vector3.Distance(player.GetPosition(),key.position)<2.43f;
                reachD=postPhase==1?can:reachD&&can;
                if(can)key.GetComponent<VRC.Udon.UdonBehaviour>().Interact();
                postPhase++;
            }
            bool done=t>23;
            if(postPhase>=2){
                var rot=room.Find("Revolving ladder").localRotation;
                var gear=room.Find("Hand gear").localRotation;
                var brake=room.Find("Brake").localRotation;
                float a=rot.eulerAngles.y,b=Quaternion.Angle(Quaternion.identity,brake);
                if(a>359.99f)a=0;
                armDeltaD=Max(a,armDeltaD);gearDeltaD=Max(gearDeltaD,Quaternion.Angle(Quaternion.identity,gear));
                lagD=Max(lagD,Quaternion.Angle(gear,Quaternion.AngleAxis(-a*6,Y)));
                brakeOpenD=Max(brakeOpenD,b);
                bool clunk=room.Find("Catch").GetComponent<AudioSource>().isPlaying;
                bool run=room.Find("Bearings").GetComponent<AudioSource>().isPlaying;
                if(postPhase<4){runningD|=run;unlockD|=clunk;}
                else{brakedD|=run;catchD|=clunk;}
                bool ok=done&&reachD&&postPhase==4&&Abs(a-60)<.02f&&armDeltaD<60.04f&&gearDeltaD>164&&lagD<.18f&&brakeOpenD>32&&
                    b<.05f&&runningD&&brakedD&&catchD&&unlockD&&!clunk&&!run;
                if(done||Time.frameCount%16==0)File.WriteAllText(RidgeOut+"/Playtest.txt",$"ClientSim {t:F2} s. In reach {reachD}. Phase {postPhase}. Pass {ok}.\nArm {a:F3} deg. Gear error {lagD:F4} deg. Brake travel {brakeOpenD:F2} deg. Brake end {b:F2} deg.\nBearings {runningD}/{brakedD}, latch {unlockD}/{catchD}, settled {!run&&!clunk}.");
            }
            if(done||t>38)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=WatchPostD;EditorApplication.isPlaying=false;}
    }
 }
}
