using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDKBase;
using VRC.Udon;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string galeTestKey="Nightjar.Gale.Test";
    static double galeRailStart,galePhaseSet,galePoll;
    static bool galeEntered,galeRang,galeSawFlag,galeRode,galeGotOff;
    static Vector3 galeOtherStart;
    static float galeTravel,galeOtherTravel;
    [MenuItem("Tools/Nightjar/Ride Gale")]
    static void galeRideTrain(){
        var current=SceneManager.GetActiveScene();
        if(current.path!=GaleScene||current.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Windward");
        SessionState.SetBool(galeTestKey,true);
        EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void galeWatchRailTest(){
        EditorApplication.playModeStateChanged-=galeRailPlay;
        EditorApplication.playModeStateChanged+=galeRailPlay;
    }
    static void galeRailPlay(PlayModeStateChange change){
        if(!SessionState.GetBool(galeTestKey,false))return;
        if(change==PlayModeStateChange.EnteredPlayMode){
            galeRailStart=EditorApplication.timeSinceStartup;
            galePhaseSet=galePoll=galeTravel=galeOtherTravel=0;
            galeEntered=galeRang=galeSawFlag=galeRode=galeGotOff=false;
            EditorApplication.update+=galeMonitorRail;
        }
        if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=galeMonitorRail;SessionState.EraseBool(galeTestKey);
        }
    }
    static void galeMonitorRail(){
        double t=EditorApplication.timeSinceStartup-galeRailStart;
        if(t<galePoll||!EditorApplication.isPlaying)return;
        galePoll=t+.15;
        try{
            var player=Networking.LocalPlayer;
            var line=GameObject.Find(Tracks+"/Gale").transform;
            var program=line.GetComponent<UdonBehaviour>();
            var cabin=line.Find("Cabin 01");var bell=cabin.Find("Bell 0").GetComponent<UdonBehaviour>();
            var other=GameObject.Find(Tracks+"/Salt/Cabin 01").transform;
            bool valid=Utilities.IsValid(player);
            if(valid&&t>4&&galePhaseSet==0&&program.GetProgramVariable("period") is float period&&period>1){
                float arrive=((float[])program.GetProgramVariable("clock"))[4];
                program.SetProgramVariable("offset",arrive+9f-(float)(Networking.GetServerTimeInSeconds()%period));
                player.TeleportTo(Shore(-103,3.22f,9.61f)-Z*1.59f,Quaternion.Euler(0,90,0));
                galePhaseSet=t;galeOtherStart=other.position;
            }
            var pos=valid?player.GetPosition():Vector3.zero;
            float delta=Vector3.Distance(pos,cabin.Find("Stand 0").position);
            if(galePhaseSet>0&&t-galePhaseSet>.6){
                if(!galeEntered&&!bell.DisableInteractive&&Mathf.Abs(cabin.position.z+103)<.01f){galeEntered=true;bell.Interact();}
                if(galeEntered&&delta<1.65f){
                    galeRode=true;galeTravel=Mathf.Max(galeTravel,cabin.position.z+103);
                    if(!galeRang&&galeTravel>26){galeRang=true;bell.Interact();}
                }
                if(galeRang&&cabin.Find("Bell 0").GetChild(0).gameObject.activeSelf)galeSawFlag=true;
                if(galeSawFlag&&galeTravel>735&&Vector3.Distance(pos,Shore(640,3.22f,9.52f))<.52f)galeGotOff=true;
                galeOtherTravel=Mathf.Max(galeOtherTravel,Vector3.Distance(galeOtherStart,other.position));
            }
            bool end=t>98||galeGotOff;
            File.WriteAllText(GaleOut+"/Playtest.txt",$"Elapsed {t:F1} s. Simulation finished {end}. Local player {valid}.\n"+
                $"Boarded {galeRode}, max ride {galeTravel:F2} m, bell {galeRang}, request flag {galeSawFlag}, alighted at Comb {galeGotOff}.\n"+
                $"Cabin {cabin.position}, avatar {pos}, distance from grip position {delta:F2} m. Salt displacement {galeOtherTravel:F2} m.");
            if(end)EditorApplication.isPlaying=false;
        }catch(Exception ex){
            Debug.LogException(ex);EditorApplication.update-=galeMonitorRail;EditorApplication.isPlaying=false;
        }
    }
 }
}
