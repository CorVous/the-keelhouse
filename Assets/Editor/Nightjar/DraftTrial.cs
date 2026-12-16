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
    const string ScoopTrialTestKey="Nightjar.ScoopTrialTest";
    static double scoopBegan,nextScoopTrial;
    static int scoopTrialStage;
    static float angleError,driveError,deflect,clothError,stopError;
    static double trimStart;
    static bool heardCrank;
    // Euler X folds at 90 degrees. Follow a radial vector through every quadrant.
    static float AxleAngle(Transform part){
        Vector3 radial=part.localRotation*Vector3.up;
        return Atan2(radial.z,radial.y)*Rad2Deg;
    }
    static float lastSpoke,outStroke,backStroke;
    [MenuItem("Tools/Nightjar/Exercise cowl")]
    static void StartScoopTrialTest(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DraftScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)
            throw new Exception("Open saved Draft");
        SessionState.SetBool(ScoopTrialTestKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ArmScoopTrialTest(){
        EditorApplication.playModeStateChanged-=WatchScoopTrial;EditorApplication.playModeStateChanged+=WatchScoopTrial;
    }
    static void WatchScoopTrial(PlayModeStateChange change){
        if(!SessionState.GetBool(ScoopTrialTestKey,false))return;
        if(change==PlayModeStateChange.EnteredPlayMode){
            scoopBegan=EditorApplication.timeSinceStartup;nextScoopTrial=scoopTrialStage=0;lastSpoke=outStroke=backStroke=0;
            angleError=driveError=deflect=clothError=stopError=0;heardCrank=false;
            EditorApplication.update+=SampleScoopTrial;
        }
        if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=SampleScoopTrial;SessionState.EraseBool(ScoopTrialTestKey);
        }
    }
    static void SampleScoopTrial(){
        double t=EditorApplication.timeSinceStartup-scoopBegan;
        if(!EditorApplication.isPlaying||t<nextScoopTrial)return;
        nextScoopTrial=t+.083;
        try{
            var scene=GameObject.Find(DraftName).transform;
            var wheel=scene.Find("Set the wind");
            var cowl=scene.Find("Turning mouth");
            var shaft=scene.Find("Jackshaft");var turn=wheel.Find("Capstan");
            var drive=wheel.GetComponent<UdonBehaviour>();
            var sound=wheel.GetComponent<AudioSource>();
            var cloth=scene.Find("Loom samples/Draft Three offcuts").GetComponent<Renderer>().sharedMaterial;
            var player=Networking.LocalPlayer;
            var near=Utilities.IsValid(player)&&Vector3.Distance(player.GetPosition(),wheel.position)<2.54f;
            double now=Networking.GetServerTimeInSeconds();
            float a=AxleAngle(cowl);
            if(t>4&&scoopTrialStage==0&&Utilities.IsValid(player)){
                player.TeleportTo(Air(179.2f,Crank.z+1338,deckH+.077f),Quaternion.Euler(0,-90,0));
                scoopTrialStage=1;
            }
            if(near&&scoopTrialStage==1&&t>5.35){
                drive.Interact();trimStart=now;scoopTrialStage=2;
            }
            if(scoopTrialStage>=2){
                float f=Clamp01((float)(now-trimStart)/13.5f);
                float expected=44*f*f*(3-2*f)-22;
                if(scoopTrialStage>=3)expected=-expected;
                angleError=Max(angleError,Abs(a-expected));
                driveError=Max(driveError,Abs(DeltaAngle(-8*(a+22),AxleAngle(shaft))));
                driveError=Max(driveError,Abs(DeltaAngle(16*(a+22),AxleAngle(turn))));
                var spoke=AxleAngle(turn);
                if(scoopTrialStage==2)outStroke+=DeltaAngle(lastSpoke,spoke);
                else backStroke+=DeltaAngle(lastSpoke,spoke);
                lastSpoke=spoke;
                clothError=Max(clothError,Abs(cloth.GetFloat("_Trim")-(a+22)/44));
                heardCrank|=sound.isPlaying;
                if(scoopTrialStage==2&&now-trimStart>14){
                    deflect=a;drive.Interact();trimStart=now;scoopTrialStage=3;
                }else if(scoopTrialStage==3&&now-trimStart>14){
                    stopError=Abs(a+22);scoopTrialStage=4;
                }
            }
            bool ok=scoopTrialStage==4&&near&&deflect>21.98f&&stopError<.02f&&Abs(outStroke-704)<.1f&&Abs(backStroke+704)<.1f&&driveError<.08f&&clothError<.002f&&heardCrank&&!sound.isPlaying;
            File.WriteAllText(DraftOut+"/Playtest.txt",$"ClientSim {t:F2} s. Player in reach {near}. Stage {scoopTrialStage}. Pass {ok}.\n"+
                $"First trim {deflect:F2} deg. Now {a:F2} deg. Capstan {outStroke:F2} / {backStroke:F2} deg. Gear error {driveError:F4} deg. Cloth error {clothError:F5}. Time sample offset up to {angleError:F2} deg. Heard drive {heardCrank}. Stopped {!sound.isPlaying}.");
            if(t>67||scoopTrialStage==4)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=SampleScoopTrial;EditorApplication.isPlaying=false;}
    }
 }
}
