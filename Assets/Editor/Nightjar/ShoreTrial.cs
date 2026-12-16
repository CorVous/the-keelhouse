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
    void WindowSeats(){
        foreach(int s in sides)for(int k=0;k<2;k++){
            var pos=Atoll(s*3.56f,4.86f+k*.94f,well+.51f);
            var chair=ChildAt(root,"Manta watch "+s+" "+k,pos,-s*37);
            var box=chair.gameObject.AddComponent<BoxCollider>();box.size=P(.515f,.22f,.58f);box.isTrigger=true;
            var st=chair.gameObject.AddComponent<VRC.SDK3.Components.VRCStation>();
            st.seated=true;st.disableStationExit=false;
            st.PlayerMobility=VRC.SDK3.Components.VRCStation.Mobility.Immobilize;
            st.stationEnterPlayerLocation=ChildAt(chair,"Seat",P(0,.012f,0));
            st.stationExitPlayerLocation=ChildAt(chair,"Footwell",P(0,-.458f,0));
            st.stationExitPlayerLocation.position=Atoll(s*2.49f,5.61f+.37f*k,well+.052f);
            var sit=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelPageant>(chair.gameObject);
            sit.seat=st;UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(sit);
            var udon=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(sit);
            udon.proximity=1.83f;udon.interactText="Sit by the glass";EditorUtility.SetDirty(udon);
        }
    }
    const string ShoreTestKey="Nightjar.ShoreTrial";
    static double shoreTime,shoreStep;
    static int shorePhase;
    static List<string> reportBay;
    static float shoreNear;
    [MenuItem("Tools/Nightjar/Exercise Shore")]
    static void ShoreTrial(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ShoreScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Shore");
        SessionState.SetBool(ShoreTestKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ShoreRead(){
        EditorApplication.playModeStateChanged-=TrialSeaChange;
        EditorApplication.playModeStateChanged+=TrialSeaChange;
    }
    static void TrialSeaChange(PlayModeStateChange state){
        if(!SessionState.GetBool(ShoreTestKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            shoreTime=EditorApplication.timeSinceStartup;shoreStep=shoreTime+4;shorePhase=0;reportBay=new List<string>();
            EditorApplication.update+=TrialSeaTick;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=TrialSeaTick;SessionState.EraseBool(ShoreTestKey);
        }
    }
    static void TrialSeaTick(){
        if(!EditorApplication.isPlaying)return;
        double now=EditorApplication.timeSinceStartup;
        if(now<shoreStep)return;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            int i=shorePhase/4;
            if(i==4||now-shoreTime>49){
                reportBay.Add($"ClientSim {(now-shoreTime):F2} s. Pass {i==4&&reportBay.All(line=>line.EndsWith("pass"))}");
                File.WriteAllLines(ShoreOut+"/Playtest.txt",reportBay);
                EditorApplication.update-=TrialSeaTick;EditorApplication.isPlaying=false;return;
            }
            if(!VRC.SDKBase.Utilities.IsValid(player))return;
            var chair=GameObject.Find("/The Visitors Book/Manta watch "+(i<2?-1:1)+" "+(i%2));
            var st=chair.GetComponent<VRC.SDK3.Components.VRCStation>();var exit=st.stationExitPlayerLocation;
            switch(shorePhase%4){
                case 0:player.TeleportTo(exit.position,exit.rotation);shoreStep=now+1.12;break;
                case 1:chair.GetComponent<VRC.Udon.UdonBehaviour>().Interact();shoreStep=now+1.59;break;
                case 2:shoreNear=Vector3.Distance(player.GetPosition(),st.stationEnterPlayerLocation.position);st.ExitStation(player);shoreStep=now+1.27;break;
                default:
                    float d=Vector3.Distance(player.GetPosition(),exit.position);
                    reportBay.Add($"{chair.name} seat error {shoreNear:F3} m exit error {d:F3} m "+(d<.23f&&shoreNear<.23f?"pass":"fail"));
                    shoreStep=now+.18;break;
            }
            shorePhase++;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=TrialSeaTick;EditorApplication.isPlaying=false;}
    }
 }
}
