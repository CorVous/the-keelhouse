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
    const string PlayKey="Nightjar.ShadowTrial";
    static double lcTime;
    static int phaseL,playedBeatsL,heardBeatsL;
    static bool nearL,drumL,scoreL,lastL;
    static float maxYawL,travelL,gapL,closestL,leftL,stayL;
    [MenuItem("Tools/Nightjar/Exercise Lantern")]
    static void StageTrial(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LanternScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved Lantern");
        SessionState.SetBool(PlayKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ReadStage(){
        EditorApplication.playModeStateChanged-=StageTrialState;
        EditorApplication.playModeStateChanged+=StageTrialState;
    }
    static void StageTrialState(PlayModeStateChange state){
        if(!SessionState.GetBool(PlayKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            lcTime=EditorApplication.timeSinceStartup;
            phaseL=playedBeatsL=heardBeatsL=0;nearL=drumL=scoreL=lastL=false;
            travelL=gapL=maxYawL=0;closestL=leftL=stayL=99;
            EditorApplication.update+=StageSample;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=StageSample;SessionState.EraseBool(PlayKey);
        }
    }
    static void StageSample(){
        if(!EditorApplication.isPlaying)return;
        double t=EditorApplication.timeSinceStartup-lcTime;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            var house=GameObject.Find("/The Long Fish").transform;
            var seat=house.Find("Seat 5").GetComponent<VRC.SDK3.Components.VRCStation>();
            var target=seat.stationEnterPlayerLocation;
            var leave=seat.stationExitPlayerLocation;
            if(t>4&&phaseL==0&&VRC.SDKBase.Utilities.IsValid(player)){
                player.TeleportTo(LC(-4.88f,3.21f,.06f),Quaternion.Euler(0,180,0));phaseL=1;
            }
            if(t>5.7&&phaseL==1){
                var call=house.Find("Call the fish");
                nearL=Vector3.Distance(player.GetPosition(),call.position)<2.24f;
                if(nearL)call.GetComponent<VRC.Udon.UdonBehaviour>().Interact();
                phaseL=2;
            }
            if(t>7.75&&phaseL==2){player.TeleportTo(leave.position,leave.rotation);phaseL=3;}
            if(t>8.6&&phaseL==3){seat.GetComponent<VRC.Udon.UdonBehaviour>().Interact();phaseL=4;}
            if(phaseL==4&&t>9.4){
                closestL=Min(closestL,Vector3.Distance(player.GetPosition(),target.position));
                if(t>15.25){
                    stayL=Vector3.Distance(player.GetPosition(),target.position);
                    seat.ExitStation(player);phaseL=5;
                }
            }
            if(t>16.2&&phaseL==5)leftL=Min(leftL,Vector3.Distance(player.GetPosition(),leave.position));
            bool done=t>21.85;
            if(phaseL>=2){
                var g=house.Find("Shadow engine");var tug=g.Find("Lark in tow");
                var winch=house.Find("Hurdy wheel");
                var beat=house.Find("Beater");var source=house.Find("Hide").GetComponent<AudioSource>();
                var audio=house.Find("Tow song").GetComponent<AudioSource>();
                scoreL|=audio.isPlaying;
                if(!drumL&&source.isPlaying)heardBeatsL++;
                drumL=source.isPlaying;
                float a=Quaternion.Angle(beat.localRotation,Quaternion.identity);
                if(a<6&&!lastL)playedBeatsL++;lastL=a<6;
                var point=tug.localPosition;
                float delta=point.x-1.396f;
                travelL=Max(travelL,Abs(delta));
                gapL=Max(gapL,Abs(Quaternion.Angle(winch.localRotation,Quaternion.identity)*Deg2Rad*.118f-Abs(delta)));
                float drift=Abs(delta);
                for(int i=0;i<7;i++){
                    var part=g.Find("Reef link "+i);var slide=g.Find("Slide "+i);
                    gapL=Max(gapL,Vector3.Distance(part.localPosition,point),Abs(slide.localPosition.x-point.x),Abs(slide.localScale.y+.164f-point.y));
                    float theta=Quaternion.Angle(part.localRotation,Quaternion.identity);
                    maxYawL=Max(maxYawL,theta);drift=Max(drift,theta);
                    point-=part.localRotation*X*.49f;
                }
                bool ok=done&&nearL&&phaseL==5&&closestL<.23f&&stayL<.23f&&leftL<.23f&&scoreL&&heardBeatsL==8&&playedBeatsL==8&&
                    maxYawL>18&&travelL>.365f&&gapL<.001f&&!audio.isPlaying&&!drumL&&Abs(a-32)<.1f&&drift<.05f;
                if(done||Time.frameCount%15==0)File.WriteAllText(LanternOut+"/Playtest.txt",$"ClientSim {t:F2} s. In reach {nearL}. Phase {phaseL}. Pass {ok}.\nJoint angle {maxYawL:F2} deg. Travel {travelL:F4} m each way. Peak joint, winder or slide gap {gapL:F5} m. End offset {drift:F4}.\nSong {scoreL}. Beater {playedBeatsL}. Drum {heardBeatsL}. At rest {!drumL&&!audio.isPlaying}.\nStation 5 distance to seat {closestL:F4} m, before release {stayL:F4} m, exit {leftL:F4} m.");
            }
            if(done||t>34)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=StageSample;EditorApplication.isPlaying=false;}
    }
 }
}
