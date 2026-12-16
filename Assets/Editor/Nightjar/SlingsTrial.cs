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
    const string LaceTrial="Nightjar.LaceTrial";
    static double laceClock;
    static int lacePhase;
    static float liftM,crankAngleM,fallErrorM,wheelErrorM;
    static bool pawlUp,inReachM,pawlDown,windUpM,windDownM;
    [MenuItem("Tools/Nightjar/Exercise Slings")]
    static void BeginLace(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=SlingsScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Slings");
        SessionState.SetBool(LaceTrial,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void LaceTrialSetup(){
        EditorApplication.playModeStateChanged-=LaceTrialWatch;
        EditorApplication.playModeStateChanged+=LaceTrialWatch;
    }
    static void LaceTrialWatch(PlayModeStateChange state){
        if(!SessionState.GetBool(LaceTrial,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            laceClock=EditorApplication.timeSinceStartup;
            lacePhase=0;liftM=crankAngleM=fallErrorM=wheelErrorM=0;
            pawlUp=inReachM=pawlDown=windUpM=windDownM=false;EditorApplication.update+=WatchPairM;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=WatchPairM;SessionState.EraseBool(LaceTrial);
        }
    }
    static void WatchPairM(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-laceClock;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            var room=GameObject.Find("/The Menders Loft").transform;
            var key=room.Find("Draw the first pair");
            if(t>4&&VRC.SDKBase.Utilities.IsValid(player)&&lacePhase==0){
                player.TeleportTo(RackM(.93f,-10.05f,.05f),Quaternion.LookRotation(-Z));lacePhase=1;
            }
            if(t>5.7&&lacePhase==1||t>13.6&&lacePhase==2){
                bool can=Vector3.Distance(player.GetPosition(),key.position)<2.45f;
                inReachM=lacePhase==1?can:inReachM&&can;
                if(can)key.GetComponent<VRC.Udon.UdonBehaviour>().Interact();
                lacePhase++;
            }
            bool done=t>21.6;
            if(lacePhase>=2){
                float h=room.Find("Tension pair").position.y-165.14f;
                liftM=Max(liftM,h);
                var wheel=room.Find("Turn the rim").localRotation;
                crankAngleM=Max(crankAngleM,Quaternion.Angle(Quaternion.identity,wheel));
                fallErrorM=Max(fallErrorM,Abs(room.Find("Fall").localScale.y+h-4.26f));
                wheelErrorM=Max(wheelErrorM,Quaternion.Angle(wheel,Quaternion.AngleAxis(-h*Rad2Deg/.195f,Z)),
                    Quaternion.Angle(room.Find("Leading sheave").localRotation,Quaternion.AngleAxis(-h*Rad2Deg/.352f,Z)),
                    Quaternion.Angle(room.Find("Head sheave").localRotation,Quaternion.AngleAxis(-h*Rad2Deg/.352f,Z)));
                bool wet=room.Find("Pawl").GetComponent<AudioSource>().isPlaying;
                bool run=room.Find("Wind").GetComponent<AudioSource>().isPlaying;
                if(lacePhase==2){pawlUp|=wet;windUpM|=run;}
                else{pawlDown|=wet;windDownM|=run;}
                bool ok=done&&inReachM&&lacePhase==3&&Abs(liftM-2.46f)<.002f&&Abs(h)<.002f&&fallErrorM<.001f&&wheelErrorM<.18f&&crankAngleM>163&&
                    windDownM&&windUpM&&pawlDown&&pawlUp&&!wet&&!run;
                if(done||Time.frameCount%16==0)File.WriteAllText(SlingsOut+"/Playtest.txt",$"ClientSim {t:F2} s. In reach {inReachM}. Phase {lacePhase}. Pass {ok}.\nLift {liftM:F4} m. End {h:F4} m. Line error {fallErrorM:F5} m. Pulley error {wheelErrorM:F4} deg.\nWinch {windDownM}/{windUpM}, pawl {pawlDown}/{pawlUp}, settled {!run&&!wet}.");
            }
            if(done||t>37)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=WatchPairM;EditorApplication.isPlaying=false;}
    }
 }
}
