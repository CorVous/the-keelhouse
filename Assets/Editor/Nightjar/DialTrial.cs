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
    const string TideTestKey="Nightjar.DialTrial";
    static double dialClock;
    static int phaseT,framesT;
    static bool reachT,movedT,runningT,stopT;
    static float crankT,lagT,camT,throwT;
    [MenuItem("Tools/Nightjar/Exercise Dial")]
    static void DialExercise(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DialScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Dial");
        SessionState.SetBool(TideTestKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void DialRead(){
        EditorApplication.playModeStateChanged-=DialChange;EditorApplication.playModeStateChanged+=DialChange;
    }
    static void DialChange(PlayModeStateChange state){
        if(!SessionState.GetBool(TideTestKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            dialClock=EditorApplication.timeSinceStartup;phaseT=framesT=0;
            reachT=movedT=runningT=stopT=false;crankT=lagT=camT=throwT=0;
            EditorApplication.update+=DialTick;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=DialTick;SessionState.EraseBool(TideTestKey);
        }
    }
    static void DialTick(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-dialClock;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            var parent=GameObject.Find("/"+DialRoot).transform;
            var act=parent.Find("Advance half an hour");
            if(phaseT==0&&t>4&&VRC.SDKBase.Utilities.IsValid(player)){
                player.TeleportTo(CabinT(-1.18f,.06f,1.62f),Quaternion.LookRotation(-Z));phaseT=1;
            }
            if((phaseT==1&&t>6)||(phaseT==2&&t>10)){
                bool can=Vector3.Distance(player.GetPosition(),act.position)<2.31f;
                reachT=phaseT==1?can:reachT&&can;
                if(can)act.GetComponent<VRC.Udon.UdonBehaviour>().Interact();
                phaseT++;
            }
            if(phaseT>=2){
                Quaternion Rot(string name)=>parent.Find(name).localRotation;
                float d=Rot("Twice daily").eulerAngles.z;
                float slow=-Mathf.DeltaAngle(0,Rot("Daily").eulerAngles.z);
                camT=Max(camT,Abs((d-30)*.5f+60-slow));
                var sig=Rot("Tide signal");
                lagT=Max(lagT,Quaternion.Angle(sig,Rot("Sounding needle")));
                lagT=Max(lagT,Quaternion.Angle(sig,Quaternion.AngleAxis(ReadingT((d-30)/15f),Z)));
                crankT=Max(crankT,Quaternion.Angle(Quaternion.identity,Rot("Winding handle")));
                for(int j=0;j<2;j++){
                    var axis=parent.Find(j==0?"Twice daily":"Daily");
                    float expected=axis.position.y+(j==0?.148f:.052f)*Cos((j==0?d:slow)*Deg2Rad);
                    throwT=Max(throwT,Abs(expected-parent.Find("Follower "+j).position.y));
                }
                runningT|=parent.Find("Predictor chain").GetComponent<AudioSource>().isPlaying;
                stopT|=parent.Find("Detent").GetComponent<AudioSource>().isPlaying;
                movedT|=d>33&&d<42;framesT++;
                if(t>=19&&phaseT==3){
                    float reading=Mathf.DeltaAngle(0,sig.eulerAngles.z);
                    bool ok=reachT&&movedT&&runningT&&stopT&&Abs(d-45)<.02f&&Abs(slow-67.5f)<.02f&&Abs(reading-ReadingT(1))<.04f&&crankT>152&&lagT<.12f&&camT<.03f&&throwT<.0001f;
                    File.WriteAllText(DialOut+"/Playtest.txt",$"ClientSim {t:F2} seconds, {framesT} samples, in reach {reachT}, motion {movedT}, running sound {runningT}, latch {stopT}.\nGears {d:F3} and {slow:F3} degrees, ratio error {camT:F4}, stroke error {throwT*1000:F3} mm.\nHand {reading:F3}, expected {ReadingT(1):F3}. Needle error {lagT:F4} degrees. Mid-cycle turn rejected {Abs(d-45)<.02f}. Pass {ok}.");
                    EditorApplication.update-=DialTick;EditorApplication.isPlaying=false;
                }
            }
            if(t>47)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=DialTick;EditorApplication.isPlaying=false;}
    }
 }
}
