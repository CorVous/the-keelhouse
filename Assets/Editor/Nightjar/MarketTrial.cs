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
    const string GillKey="Nightjar.Gill.Print";
    static double gClock,gStart,gNext;
    static int gState,gSteps;
    static bool gSound,gClick,gGuard;
    static float gError,gPrev,gPeak;
    [MenuItem("Tools/Nightjar/Test Market")]
    static void TestGill(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=GillScene||s.isDirty||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open saved Market");
        SessionState.SetBool(GillKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void HookGill(){
        EditorApplication.playModeStateChanged-=PlayGill;EditorApplication.playModeStateChanged+=PlayGill;
    }
    static void PlayGill(PlayModeStateChange state){
        if(!SessionState.GetBool(GillKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            gClock=EditorApplication.timeSinceStartup;gStart=gNext=0;
            gState=gSteps=0;gError=gPrev=gPeak=0;gGuard=gSound=gClick=false;
            EditorApplication.update+=TickGill;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=TickGill;SessionState.EraseBool(GillKey);
        }
    }
    static void TickGill(){
        double t=EditorApplication.timeSinceStartup-gClock;
        if(!EditorApplication.isPlaying||t<gNext)return;gNext=t+.049;
        try{
            var user=VRC.SDKBase.Networking.LocalPlayer;
            if(t<4||(!VRC.SDKBase.Utilities.IsValid(user)&&t<23))return;
            var rig=GameObject.Find("/"+GillRoot+"/Roll press").transform;
            var crank=rig.Find("Pull one length").GetComponent<VRC.Udon.UdonBehaviour>();
            var mat=rig.Find("Market Fresh impressions").GetComponent<MeshRenderer>().sharedMaterial;
            float n=mat.GetFloat("_Advance");
            if(gState==0){
                user.TeleportTo(GM(-47.53f,4.49f,.07f),Quaternion.LookRotation(-X));gState=1;gStart=t;
            }else if(gState==1&&t-gStart>1&&Vector3.Distance(user.GetPosition(),crank.transform.position)<2.4f){
                crank.Interact();gState=2;gStart=t;gPrev=0;
            }else if(gState==2||gState==4){
                if(gState==2&&n>.42f&&n<.92f&&!gGuard){crank.Interact();gGuard=true;}
                if(n>0&&n<1){
                    gSteps++;
                    if(n+.001f<gPrev)gError=999;
                    gPeak=Max(gPeak,n);
                    foreach(string part in new[]{"Pattern","Pad","Clean","Printed"}){
                        var expected=Quaternion.AngleAxis(360*n*(part=="Pattern"?-1:1),X);
                        gError=Max(gError,Quaternion.Angle(expected,rig.Find(part).localRotation));
                    }
                    gSound|=rig.Find("Bed").GetComponent<AudioSource>().isPlaying;
                }
                gClick|=rig.Find("Catch").GetComponent<AudioSource>().isPlaying;
                if(n>=.99999f&&t-gStart>6&&gPrev>.5f){gStart=t;gState++;}
                gPrev=n;
            }else if(gState==3&&t-gStart>.4){
                crank.Interact();gState=4;gStart=t;gPrev=0;
            }
            bool end=gState==5||t>50,ok=gState==5&&gGuard&&gSound&&gClick&&gError<.2f&&gSteps>14;
            File.WriteAllText(GillOut+"/Playtest.txt",$"ClientSim {t:F1} s. Step {gState}/5. Travel {n*.9f:F4} m. Samples {gSteps}. Peak {gPeak:F4}. Error {gError:F3} degrees. Motor {gSound}. Stop {gClick}. Repeated input {gGuard}. Complete {end}. Pass {ok}.");
            if(end)EditorApplication.isPlaying=false;
        }catch(Exception ex){
            File.WriteAllText(GillOut+"/Playtest.txt",ex.ToString());Debug.LogException(ex);EditorApplication.update-=TickGill;EditorApplication.isPlaying=false;
        }
    }
 }
}
