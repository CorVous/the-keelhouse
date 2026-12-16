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
    const string TestKey="Nightjar.Transit.Test";
    static double railStart,phaseSet,poll;
    static bool entered,rang,sawFlag,rode,gotOff;
    static Vector3 otherStart;
    static float travel,otherTravel;
    [MenuItem("Tools/Nightjar/Test railway")]
    static void RideTrain(){
        var current=SceneManager.GetActiveScene();
        if(current.path!=RailScene||current.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Transit");
        SessionState.SetBool(TestKey,true);
        EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void WatchRailTest(){
        EditorApplication.playModeStateChanged-=RailPlay;
        EditorApplication.playModeStateChanged+=RailPlay;
    }
    static void RailPlay(PlayModeStateChange change){
        if(!SessionState.GetBool(TestKey,false))return;
        if(change==PlayModeStateChange.EnteredPlayMode){
            railStart=EditorApplication.timeSinceStartup;
            phaseSet=poll=travel=otherTravel=0;
            entered=rang=sawFlag=rode=gotOff=false;
            EditorApplication.update+=MonitorRail;
        }
        if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=MonitorRail;SessionState.EraseBool(TestKey);
        }
    }
    static void MonitorRail(){
        double t=EditorApplication.timeSinceStartup-railStart;
        if(t<poll||!EditorApplication.isPlaying)return;
        poll=t+.15;
        try{
            var player=Networking.LocalPlayer;
            var line=GameObject.Find(Tracks+"/Sound").transform;
            var program=line.GetComponent<UdonBehaviour>();
            var cabin=line.Find("Cabin 01");var bell=cabin.Find("Bell 0").GetComponent<UdonBehaviour>();
            var other=GameObject.Find(Tracks+"/Salt/Cabin 01").transform;
            bool valid=Utilities.IsValid(player);
            if(valid&&t>4&&phaseSet==0&&program.GetProgramVariable("period") is float period&&period>1){
                float arrive=((float[])program.GetProgramVariable("clock"))[2];
                program.SetProgramVariable("offset",arrive+9f-(float)(Networking.GetServerTimeInSeconds()%period));
                phaseSet=t;otherStart=other.position;
            }
            var pos=valid?player.GetPosition():Vector3.zero;
            float delta=Vector3.Distance(pos,cabin.Find("Stand 0").position);
            if(phaseSet>0&&t-phaseSet>.6){
                if(!entered&&!bell.DisableInteractive&&Mathf.Abs(cabin.position.z+263)<.01f){entered=true;bell.Interact();}
                if(entered&&delta<1.65f){
                    rode=true;travel=Mathf.Max(travel,cabin.position.z+263);
                    if(!rang&&travel>26){rang=true;bell.Interact();}
                }
                if(rang&&cabin.Find("Bell 0").GetChild(0).gameObject.activeSelf)sawFlag=true;
                if(sawFlag&&travel>350&&Vector3.Distance(pos,P(210.22f,19.6f,100))<.52f)gotOff=true;
                otherTravel=Mathf.Max(otherTravel,Vector3.Distance(otherStart,other.position));
            }
            bool end=t>70||gotOff;
            File.WriteAllText(RailOut+"/Playtest.txt",$"Elapsed {t:F1} s. Simulation finished {end}. Local player {valid}.\n"+
                $"Boarded {rode}, max ride {travel:F2} m, bell {rang}, request flag {sawFlag}, alighted at Lockwater {gotOff}.\n"+
                $"Cabin {cabin.position}, avatar {pos}, distance from grip position {delta:F2} m. Salt displacement {otherTravel:F2} m.");
            if(end)EditorApplication.isPlaying=false;
        }catch(Exception ex){
            Debug.LogException(ex);EditorApplication.update-=MonitorRail;EditorApplication.isPlaying=false;
        }
    }
 }
}
