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
    const string BathTrial="Nightjar.BathTrial";
    static double dipTime;
    static int phaseP;
    static float immersion,dipSpin,lineErrorP,wheelErrorP;
    static bool waterUp,waveUp,waveDown,nearP,waterDown,winchUp,winchDown;
    [MenuItem("Tools/Nightjar/Exercise salt gear")]
    static void BeginBath(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=PansScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Pans");
        SessionState.SetBool(BathTrial,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void BathTrialSetup(){
        EditorApplication.playModeStateChanged-=BathTrialWatch;
        EditorApplication.playModeStateChanged+=BathTrialWatch;
    }
    static void BathTrialWatch(PlayModeStateChange state){
        if(!SessionState.GetBool(BathTrial,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            dipTime=EditorApplication.timeSinceStartup;
            phaseP=0;immersion=dipSpin=lineErrorP=wheelErrorP=0;
            waterUp=waveUp=waveDown=nearP=waterDown=winchUp=winchDown=false;EditorApplication.update+=WatchDip;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=WatchDip;SessionState.EraseBool(BathTrial);
        }
    }
    static void WatchDip(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-dipTime;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            var room=GameObject.Find("/The Spare Room").transform;
            var key=room.Find("Dip the chair");
            if(t>4&&VRC.SDKBase.Utilities.IsValid(player)&&phaseP==0){
                player.TeleportTo(SB(1.23f,.43f,.06f),Quaternion.identity);phaseP=1;
            }
            if(t>5.7&&phaseP==1||t>11.3&&phaseP==2){
                bool can=Vector3.Distance(player.GetPosition(),key.position)<2.45f;
                nearP=phaseP==1?can:nearP&&can;
                if(can)key.GetComponent<VRC.Udon.UdonBehaviour>().Interact();
                phaseP++;
            }
            bool done=t>18.5;
            if(phaseP>=2){
                float h=BathCentre.y+.48f-room.Find("Salt chair").position.y;
                immersion=Max(immersion,h);
                var wheel=room.Find("Crab").localRotation;
                dipSpin=Max(dipSpin,Quaternion.Angle(Quaternion.identity,wheel));
                lineErrorP=Max(lineErrorP,Abs(room.Find("Fall").localScale.y-h-.99f));
                wheelErrorP=Max(wheelErrorP,Quaternion.Angle(wheel,Quaternion.AngleAxis(h*Rad2Deg/.167f,Z)),
                    Quaternion.Angle(room.Find("Lead sheave").localRotation,Quaternion.AngleAxis(-h*Rad2Deg/.116f,Z)),
                    Quaternion.Angle(room.Find("Fall sheave").localRotation,Quaternion.AngleAxis(-h*Rad2Deg/.116f,Z)));
                bool rings=room.Find("Crossing").gameObject.activeSelf;
                bool wet=room.Find("Brine").GetComponent<AudioSource>().isPlaying;
                bool run=room.Find("Ratchet").GetComponent<AudioSource>().isPlaying;
                if(phaseP==2){waterDown|=wet;winchDown|=run;waveDown|=rings;}
                else{waterUp|=wet;winchUp|=run;waveUp|=rings;}
                bool ok=done&&nearP&&phaseP==3&&Abs(immersion-1.29f)<.002f&&Abs(h)<.002f&&lineErrorP<.001f&&wheelErrorP<.18f&&dipSpin>163&&
                    winchDown&&winchUp&&waterDown&&waterUp&&waveDown&&waveUp&&!rings&&!wet&&!run;
                if(done||Time.frameCount%16==0)File.WriteAllText(PansOut+"/Playtest.txt",$"ClientSim {t:F2} s. In reach {nearP}. Phase {phaseP}. Pass {ok}.\nDip {immersion:F4} m. End {h:F4} m. Line error {lineErrorP:F5} m. Pulley error {wheelErrorP:F4} deg.\nWinch {winchDown}/{winchUp}, splash {waterDown}/{waterUp}, ripples {waveDown}/{waveUp}, settled {!run&&!wet&&!rings}.");
            }
            if(done||t>37)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=WatchDip;EditorApplication.isPlaying=false;}
    }
 }
}
