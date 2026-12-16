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
    const string WrackTrial="Nightjar.WrackTrial";
    static double wrackTime,wrackCycle;
    static float dispWr,rotWr,strokeWr,leadWr,lagWr,leverWr;
    static int frameWr;
    static bool arrivedWr,runsWr,heardWr,nearWr,aroundWr;
    [MenuItem("Tools/Nightjar/Exercise intake")]
    static void BeginIntake(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=NorthScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved North");
        SessionState.SetBool(WrackTrial,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void IntakeTrialSetup(){
        EditorApplication.playModeStateChanged-=IntakeTrialWatch;
        EditorApplication.playModeStateChanged+=IntakeTrialWatch;
    }
    static void IntakeTrialWatch(PlayModeStateChange state){
        if(!SessionState.GetBool(WrackTrial,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            wrackTime=EditorApplication.timeSinceStartup;
            dispWr=rotWr=strokeWr=leadWr=lagWr=leverWr=0;frameWr=0;
            arrivedWr=runsWr=heardWr=nearWr=aroundWr=false;
            EditorApplication.update+=WatchIntake;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=WatchIntake;SessionState.EraseBool(WrackTrial);
        }
    }
    static void WatchIntake(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-wrackTime;
        try{
            var p=Networking.LocalPlayer;
            var area=GameObject.Find("/Wrack Floor").transform;
            var key=area.Find("Run rake");
            if(t>4&&Utilities.IsValid(p)&&!arrivedWr){
                p.TeleportTo(Wr(102,-25.64f,-4.93f),Quaternion.Euler(0,180,0));arrivedWr=true;
            }
            if(t>5&&arrivedWr&&!runsWr){
                nearWr=Vector3.Distance(p.GetPosition(),key.position)<2.42f;
                if(nearWr)key.GetComponent<UdonBehaviour>().Interact();
                wrackCycle=Networking.GetServerTimeInSeconds();runsWr=true;
            }
            bool done=false;
            if(runsWr){
                var age=(float)(Networking.GetServerTimeInSeconds()-wrackCycle);
                var head=area.Find("Crown drive");var lower=area.Find("Intake roller");
                var handle=area.Find("Rake lever");var chain=area.Find("Chain").GetComponent<AudioSource>();
                var r=area.Find("Rake 00");
                SlatPose(0,out var start,out var startTurn);
                strokeWr=Max(strokeWr,Vector3.Distance(start,r.position));
                leverWr=Max(leverWr,Quaternion.Angle(Quaternion.identity,handle.localRotation));
                rotWr=Max(rotWr,Quaternion.Angle(head.localRotation,lower.localRotation));
                heardWr|=chain.isPlaying;
                leadWr=Max(leadWr,r.position.y);lagWr=Min(lagWr,r.position.y);
                aroundWr|=age>17&&age<36&&Vector3.Dot(r.forward,startTurn*Z)<-.95f;
                float worst=0,angle=0;
                done=age>43;
                if(frameWr++%11==0||done)for(int i=0;i<rakeCount;i++){
                    var obj=area.Find("Rake "+i.ToString("00"));
                    SlatPose(i/(float)rakeCount,out var a,out var q);
                    worst=Max(worst,Vector3.Distance(a,obj.position));angle=Max(angle,Quaternion.Angle(q,obj.rotation));
                    var next=area.Find("Rake "+((i+1)%rakeCount).ToString("00"));
                    dispWr=Max(dispWr,Vector3.Distance(obj.position,next.position));
                }
                bool ok=nearWr&&done&&strokeWr>28&&leadWr>20&&lagWr< -11&&rotWr<.1f&&leverWr>40&&heardWr&&aroundWr&&
                    dispWr<2.06f&&!chain.isPlaying&&worst<.006f&&angle<.2f&&Quaternion.Angle(handle.localRotation,Quaternion.identity)<.1f;
                if(done||t>64||frameWr%30==1)
                    File.WriteAllText(NorthOut+"/Playtest.txt",$"ClientSim {age:F2} s. In reach {nearWr}. Complete {done}. Pass {ok}.\nTop {leadWr:F3} m. Bottom {lagWr:F3} m. Reversed {aroundWr}. Lever {leverWr:F2} deg. Roller difference {rotWr:F3} deg. Sound {heardWr}. Stopped {!chain.isPlaying}.\nPeak link spacing {dispWr:F3} m. All {rakeCount} links final position error {worst:F4} m, angle error {angle:F3} deg.");
            }
            if(done||t>64)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=WatchIntake;EditorApplication.isPlaying=false;}
    }
 }
}
