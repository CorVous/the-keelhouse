using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDKBase;
using VRC.Udon;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string WheelTrialTestKey="Nightjar.WheelTrialTest";
    static double wheelBegan,nextWheelTrial;
    static int wheelTrialStage;
    static float firstRate,maxRate,turns,priorAngle;
    static double lastKick;
    static bool heardDrive;
    [MenuItem("Tools/Nightjar/Exercise flywheel")]
    static void StartWheelTrialTest(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=WitnessScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)
            throw new Exception("Open saved Witness Yard");
        SessionState.SetBool(WheelTrialTestKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ArmWheelTrialTest(){
        EditorApplication.playModeStateChanged-=WatchWheelTrial;EditorApplication.playModeStateChanged+=WatchWheelTrial;
    }
    static void WatchWheelTrial(PlayModeStateChange change){
        if(!SessionState.GetBool(WheelTrialTestKey,false))return;
        if(change==PlayModeStateChange.EnteredPlayMode){
            wheelBegan=EditorApplication.timeSinceStartup;nextWheelTrial=wheelTrialStage=0;
            firstRate=maxRate=turns=priorAngle=0;heardDrive=false;
            EditorApplication.update+=SampleWheelTrial;
        }
        if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=SampleWheelTrial;SessionState.EraseBool(WheelTrialTestKey);
        }
    }
    static void SampleWheelTrial(){
        double t=EditorApplication.timeSinceStartup-wheelBegan;
        if(!EditorApplication.isPlaying||t<nextWheelTrial)return;
        nextWheelTrial=t+.083;
        try{
            var baseFrame=GameObject.Find(WitnessName+"/Kick wheel");
            var wheel=baseFrame.transform.Find("Spindle and clay");
            var audio=baseFrame.GetComponent<AudioSource>();
            var drive=baseFrame.GetComponent<UdonBehaviour>();
            var player=Networking.LocalPlayer;
            var near=Utilities.IsValid(player)&&Vector3.Distance(player.GetPosition(),baseFrame.transform.position)<2;
            double now=Networking.GetServerTimeInSeconds();
            if(t>4&&wheelTrialStage==0&&Utilities.IsValid(player)){
                player.TeleportTo(Wt(9.32f,25.62f,.09f),Quaternion.Euler(0,90,0));wheelTrialStage=1;
            }
            if(near&&wheelTrialStage==1&&t>5.2){
                drive.Interact();lastKick=now;wheelTrialStage=2;
            }
            if(wheelTrialStage==2&&now-lastKick>.79){
                drive.Interact();lastKick=now;wheelTrialStage=3;
            }
            var angle=wheel.localEulerAngles.y;
            float rate=(audio.pitch-.43f)*408f/.86f;
            if(audio.isPlaying){
                heardDrive=true;
                if(wheelTrialStage==2)firstRate=Max(firstRate,rate);
                if(wheelTrialStage==3)maxRate=Max(maxRate,rate);
            }
            float delta=Abs(DeltaAngle(priorAngle,angle));turns+=delta/360;priorAngle=angle;
            bool end=wheelTrialStage==3&&now-lastKick>8.36;
            bool ok=end&&near&&firstRate>145&&firstRate<225&&maxRate>firstRate+85&&turns>3.4f&&heardDrive&&!audio.isPlaying&&delta<.01f;
            File.WriteAllText(WitnessOut+"/Playtest.txt",$"ClientSim {t:F2} s. Player in reach {near}. Stage {wheelTrialStage}. Pass {ok}.\n"+
                $"First peak {firstRate:F1}, second peak {maxRate:F1} deg/s from sound pitch. Axle travel {turns:F2} revolutions. Final step {delta:F4} deg. Heard bearing {heardDrive}. Stopped {!audio.isPlaying}.");
            if(end||t>47)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=SampleWheelTrial;EditorApplication.isPlaying=false;}
    }
 }
}
