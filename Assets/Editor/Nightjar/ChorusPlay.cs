using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDKBase;
using VRC.Udon;
using System.IO;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string IntervalKey="Nightjar.TestInterval";
    static double concertStart,nextKey,nextTick;
    static int performed,strokes,heard,moved;
    static float drawerMove,openAngle;
    static readonly int[] score={3,8,1,2,4,5,6,7,9,10,11};
    [MenuItem("Tools/Nightjar/Test coral keys")]
    static void TestChorus(){
        var current=SceneManager.GetActiveScene();
        if(current.path!=ChoirScene||current.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Chorus");
        SessionState.SetBool(IntervalKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void RegisterChorusTest(){
        EditorApplication.playModeStateChanged-=MonitorStops;
        EditorApplication.playModeStateChanged+=MonitorStops;
    }
    static void MonitorStops(PlayModeStateChange state){
        if(!SessionState.GetBool(IntervalKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            performed=strokes=heard=moved=0;drawerMove=openAngle=0;
            concertStart=EditorApplication.timeSinceStartup;nextKey=4;nextTick=0;
            EditorApplication.update+=SampleStops;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=SampleStops;SessionState.EraseBool(IntervalKey);
        }
    }
    static void SampleStops(){
        double t=EditorApplication.timeSinceStartup-concertStart;
        if(!EditorApplication.isPlaying||t<nextTick)return;
        nextTick=t+.1;
        try{
            var group=GameObject.Find(ChoirRoot).transform;
            bool valid=Utilities.IsValid(Networking.LocalPlayer);
            if(valid&&t>=nextKey&&performed<score.Length){
                int j=score[performed++];
                group.Find("Stop "+j.ToString("00")).GetComponent<UdonBehaviour>().Interact();nextKey=t+1.16;
            }
            for(int j=1;j<=11;j++){
                if(group.Find("Return "+j).GetComponent<AudioSource>().isPlaying)heard|=1<<(j-1);
                if(group.Find("Stop "+j.ToString("00")).GetChild(0).localPosition.x<-.033f)strokes|=1<<(j-1);
                if(group.Find("Valve travel "+j).GetChild(0).localPosition.y>1)moved|=1<<(j-1);
            }
            float now=group.Find("Coral register").GetChild(0).localPosition.x;
            drawerMove=Mathf.Max(drawerMove,now);
            openAngle=Mathf.Max(openAngle,Quaternion.Angle(group.Find("Wing pivot 0").GetChild(0).localRotation,Quaternion.identity));
            bool end=t>49||(performed==11&&t>41&&now<.003f);
            File.WriteAllText(ChoirOut+"/Playtest.txt",$"ClientSim {t:F1} s, finished {end}, local player {valid}. Calls {performed}.\n"+
                $"Observed stops (11 bits), from eleven to one\nChest audio {Convert.ToString(heard,2)}\nKey travel  {Convert.ToString(strokes,2)}\nValve lift  {Convert.ToString(moved,2)}\n"+
                $"Register maximum {drawerMove:F3} m, wing maximum {openAngle:F2} deg, final offset {now:F4} m.");
            if(end)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=SampleStops;EditorApplication.isPlaying=false;}
    }
 }
}
