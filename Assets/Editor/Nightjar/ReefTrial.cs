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
    const string HearthTrial="Nightjar.HearthTrial";
    static double kettleTime;
    static int phaseK;
    static float peakLiftK,peakWeightK,ropeErrorK,wheelErrorK,maxSpinK;
    static bool nearK,hearthSound,chainUp,chainDown;
    [MenuItem("Tools/Nightjar/Exercise hearth")]
    static void BeginHearth(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ReefScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Reef");
        SessionState.SetBool(HearthTrial,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void HearthTrialSetup(){
        EditorApplication.playModeStateChanged-=HearthTrialWatch;
        EditorApplication.playModeStateChanged+=HearthTrialWatch;
    }
    static void HearthTrialWatch(PlayModeStateChange state){
        if(!SessionState.GetBool(HearthTrial,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            kettleTime=EditorApplication.timeSinceStartup;
            phaseK=0;peakLiftK=peakWeightK=ropeErrorK=wheelErrorK=maxSpinK=0;
            nearK=hearthSound=chainUp=chainDown=false;EditorApplication.update+=WatchKettle;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=WatchKettle;SessionState.EraseBool(HearthTrial);
        }
    }
    static void WatchKettle(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-kettleTime;
        try{
            var player=Networking.LocalPlayer;
            var hearth=GameObject.Find("/Last Fire").transform;
            var key=hearth.Find("Tend the fire");
            if(t>4&&Utilities.IsValid(player)&&phaseK==0){
                player.TeleportTo(FP(0,2.96f,.06f),Quaternion.Euler(0,180,0));phaseK=1;
            }
            if(t>5.7&&phaseK==1||t>10.5&&phaseK==2){
                bool can=Vector3.Distance(player.GetPosition(),key.position)<2.28f;
                nearK=phaseK==1?can:nearK&&can;
                if(can)key.GetComponent<UdonBehaviour>().Interact();
                phaseK++;
            }
            bool done=t>15;
            if(phaseK>=2){
                var lift=hearth.Find("Kettle").position.y-FP(-2.68f,.06f,.783f).y;
                var weight=FP(.11f,.06f,2.57f).y-hearth.Find("Kettle weight").position.y;
                float hook=hearth.Find("Hook cord").localScale.y,pull=hearth.Find("Weight cord").localScale.y;
                peakLiftK=Max(peakLiftK,lift);peakWeightK=Max(peakWeightK,weight);
                ropeErrorK=Max(ropeErrorK,Abs(lift-weight),Abs(hook+pull-2.31f),Abs(hook+lift-1.37f));
                var wheel=hearth.Find("Handwheel").localRotation;
                maxSpinK=Max(maxSpinK,Quaternion.Angle(Quaternion.identity,wheel));
                wheelErrorK=Max(wheelErrorK,Quaternion.Angle(wheel,hearth.Find("Return sheave").localRotation),
                    Quaternion.Angle(wheel,hearth.Find("Hook sheave").localRotation),
                    Quaternion.Angle(wheel,Quaternion.AngleAxis(-lift*Rad2Deg/.153f,Z)));
                var chain=hearth.Find("Kettle chain").GetComponent<AudioSource>();
                if(phaseK==2)chainUp|=chain.isPlaying;else chainDown|=chain.isPlaying;
                hearthSound|=hearth.Find("Reed brazier").GetComponent<AudioSource>().isPlaying;
                bool ok=nearK&&done&&phaseK==3&&Abs(peakLiftK-.79f)<.002f&&Abs(peakWeightK-.79f)<.002f&&Abs(lift)<.002f&&Abs(weight)<.002f&&
                    ropeErrorK<.001f&&wheelErrorK<.16f&&maxSpinK>172&&chainUp&&chainDown&&!chain.isPlaying&&hearthSound;
                if(done||Time.frameCount%16==0)File.WriteAllText(ReefOut+"/Playtest.txt",$"ClientSim {t:F2} s. In reach {nearK}. Phase {phaseK}. Pass {ok}.\nRise {peakLiftK:F4} m. Descent {peakWeightK:F4} m. End {lift:F4} m. Line error {ropeErrorK:F5} m. Pulley error {wheelErrorK:F4} deg.\nHeard lift {chainUp}, lower {chainDown}, settled {!chain.isPlaying}, coals {hearthSound}.");
            }
            if(done||t>37)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=WatchKettle;EditorApplication.isPlaying=false;}
    }
 }
}
