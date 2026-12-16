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
    const string MusterKey="Nightjar.MusterCheck";
    static double callBegan,waitCall,firstCall;
    static int musterStep;
    static float highestBall,ropeError,callSpin,returnSpin,oldCall,turnError;
    static bool sounded;
    [MenuItem("Tools/Nightjar/Exercise muster")]
    static void StartMuster(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=CapeScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Cape");
        SessionState.SetBool(MusterKey,true);
        EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ArmCallTest(){
        EditorApplication.playModeStateChanged-=WatchMuster;EditorApplication.playModeStateChanged+=WatchMuster;
    }
    static void WatchMuster(PlayModeStateChange state){
        if(!SessionState.GetBool(MusterKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            callBegan=EditorApplication.timeSinceStartup;waitCall=musterStep=0;
            highestBall=ropeError=callSpin=returnSpin=oldCall=turnError=0;sounded=false;
            EditorApplication.update+=SampleMuster;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=SampleMuster;SessionState.EraseBool(MusterKey);
        }
    }
    static void SampleMuster(){
        var t=EditorApplication.timeSinceStartup-callBegan;
        if(!EditorApplication.isPlaying||t<waitCall)return;
        waitCall=t+.067;
        try{
            var scene=GameObject.Find("Cape").transform;
            var g=scene.Find("Three out");
            var command=g.GetComponent<UdonBehaviour>();
            var sound=g.GetComponent<AudioSource>();
            var player=Networking.LocalPlayer;
            bool near=Utilities.IsValid(player)&&Vector3.Distance(player.GetPosition(),g.position)<2.48f;
            if(musterStep==0&&t>4&&Utilities.IsValid(player)){
                player.TeleportTo(CP(-6.44f,20,.09f),Quaternion.Euler(0,-90,0));
                musterStep=1;
            }
            if(musterStep==1&&t>5.4&&near){command.Interact();musterStep=2;firstCall=t;}
            var rise=scene.Find("Outward crew").position.y-CallHub.y-.969f;
            var drop=CallHub.y+12.93f-.866f-scene.Find("Return weight").position.y;
            if(musterStep>=2){
                sounded|=sound.isPlaying;
                highestBall=Max(highestBall,rise);ropeError=Max(ropeError,Abs(rise-drop));
                var crankAngle=AxleAngle(g.Find("Halyard crank"));
                var blockAngle=AxleAngle(scene.Find("Head block"));
                turnError=Max(turnError,Abs(DeltaAngle(crankAngle,blockAngle)),Abs(DeltaAngle(rise*Rad2Deg/.54f,crankAngle)));
                if(musterStep==2)callSpin+=DeltaAngle(oldCall,crankAngle);else returnSpin+=DeltaAngle(oldCall,crankAngle);
                oldCall=crankAngle;
                if(musterStep==2&&t-firstCall>9.67){command.Interact();musterStep=3;firstCall=t;}
                else if(musterStep==3&&t-firstCall>9.67)musterStep=4;
            }
            bool ok=musterStep==4&&near&&sounded&&!sound.isPlaying&&Abs(highestBall-9.6f)<.01f&&Abs(rise)<.01f&&ropeError<.001f&&turnError<.01f&&Abs(callSpin-9.6f*Rad2Deg/.54f)<.06f&&Abs(callSpin+returnSpin)<.06f;
            File.WriteAllText(CapeOut+"/Playtest.txt",$"ClientSim {t:F2} s. Player in reach {near}. Stage {musterStep}. Pass {ok}.\n"+
                $"High {highestBall:F3} m. Now {rise:F3} m. Halyard difference {ropeError:F5} m. Crank {callSpin:F2} / {returnSpin:F2} degrees. Pulley error {turnError:F5} deg. Sound {sounded}. Stopped {!sound.isPlaying}.");
            if(t>60||musterStep==4)EditorApplication.isPlaying=false;
        }catch(Exception e){Debug.LogException(e);EditorApplication.update-=SampleMuster;EditorApplication.isPlaying=false;}
    }
 }
}
