using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.Udon;
using VRC.Udon.Common;
using VRC.SDKBase;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string tk="Nightjar.Tide.Trial";
    static double tideBegin;
    static float tideStep,tideNext,tideMin,tideMax,tideLast;
    static int tideStage,tidePass;
    static bool tideOn,tideSame;
    static string tideSettings;
    static VRC.SDK3.Components.VRCStation tideSeat;
    static List<string> tideLog;
    [MenuItem("Tools/Nightjar/Test Tide")]
    static void TideTest(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=TideScene||s.isDirty||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Need saved Tide");
        SessionState.SetBool(tk,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void HookTide(){
        EditorApplication.playModeStateChanged-=PlayTide;
        EditorApplication.playModeStateChanged+=PlayTide;
    }
    static void PlayTide(PlayModeStateChange state){
        if(!SessionState.GetBool(tk,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            tideBegin=EditorApplication.timeSinceStartup;tideStep=tideNext=tideLast=0;tideStage=tidePass=0;
            tideLog=new List<string>();tideSame=true;tideOn=false;tideSeat=null;
            EditorApplication.update+=TickTide;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=TickTide;SessionState.EraseBool(tk);
        }
    }
    static void TickTide(){
        string file=TideOut+"/ClientSim.txt";
        float t=Time.time;
        if(!EditorApplication.isPlaying||t<tideNext)return;
        tideNext=t+.045f;
        try{
            var p=Networking.LocalPlayer;
            double sec=EditorApplication.timeSinceStartup-tideBegin;
            if(sec<4||(!VRC.SDKBase.Utilities.IsValid(p)&&sec<25))return;
            var w=GameObject.Find("/"+TideName).GetComponent<UdonBehaviour>();
            var feet=p.GetPosition();
            var head=p.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
            var active=(bool)w.GetProgramVariable("swimming");
            string settings=$"gravity {p.GetGravityStrength()} jump {p.GetJumpImpulse()} walk {p.GetWalkSpeed()} run {p.GetRunSpeed()} strafe {p.GetStrafeSpeed()}";
            if(tideStage==0){tideSettings=settings;tideLog.Add(settings);}
            if(settings!=tideSettings)tideSame=false;
            float age=t-tideStep;
            void Input(float v)=>w.RunInputEvent(UdonManager.UDON_MOVE_VERTICAL,new UdonInputEventArgs(v,HandType.LEFT));
            void Begin(Vector3 pt,Vector3 dir){
                Input(0);p.TeleportTo(pt,Quaternion.LookRotation(dir));p.SetVelocity(Vector3.zero);
                tideStep=t;tideStage++;tideOn=false;tideMin=999;tideMax=-999;
            }
            void Check(string label,bool ok){
                tideLog.Add($"{label} {(ok?"PASS":"FAIL")} at {feet:F3} head {head.position.y:F3}");
                if(ok)tidePass++;
            }
            void Finish(){
                tideLog.Add($"End {tidePass}/10. Settings unchanged {tideSame}. Elapsed {sec:F1}.");
                EditorApplication.update-=TickTide;EditorApplication.isPlaying=false;
            }
            if(tideStage>0&&age>.15f&&active)tideOn=true;
            if(t>=tideLast+.25f){
                tideLast=t;tideLog.Add($"{tideStage} {age:F2} {feet:F3} head {head.position.y:F3} active {active} grounded {p.IsPlayerGrounded()}");
            }
            switch(tideStage){
                case 0:Begin(P(1025,6,-1432.5f),X);break;
                case 1:
                    if(age>2.62f){tideMin=Min(tideMin,head.position.y);tideMax=Max(tideMax,head.position.y);}
                    if(age>3.8f){
                        Check("Surface",active&&tideMin>-.61f&&tideMax<-.12f&&tideMax-tideMin<.12f);
                        w.RunInputEvent("_inputJump",new UdonInputEventArgs(true,HandType.LEFT));tideStage++;tideStep=t;tideMax=-999;
                    }break;
                case 2:
                    tideMax=Max(tideMax,feet.y);
                    if(age>2.2f){Check("Jump and settle",tideMax>-.57f&&active);Begin(P(1027,-1.82f,-1432.5f),X);}break;
                case 3:case 4:case 5:case 6:
                    Input(1);
                    if((tideOn&&!active&&p.IsPlayerGrounded())||age>7){
                        bool ok=tideOn&&!active&&p.IsPlayerGrounded();
                        if(tideStage==3){Check("Pontoon",ok&&feet.x>1031&&feet.x<1038.4f);Begin(P(86,-1.9f,-21),Z);}
                        else if(tideStage==4){Check("Lockwater",ok&&feet.z> -17&&feet.z< -8.6f);Begin(P(1031,-1.95f,-1457),X);}
                        else if(tideStage==5){Check("Outer shelf",ok&&feet.x>1035.7f);Begin(P(-209,-1.98f,-44),-X);}
                        else{Check("Reed bank",ok&&feet.x< -210);Begin(P(532.03f,-7.05f,3215.51f),Z);}
                    }break;
                case 7:
                    if(age>1.38f){Check("Dry desk",!active&&!tideOn&&p.IsPlayerGrounded()&&feet.y< -6f);Begin(P(1029,-2,-1432.5f),X);}break;
                case 8:
                    if(age>1.1f){
                        tideSeat=Object.FindObjectsOfType<VRC.SDK3.Components.VRCStation>().Where(x=>x.GetComponent<KeelTideSeat>()&&x.GetComponent<KeelPassenger>()).OrderBy(x=>Vector3.Distance(x.transform.position,feet)).First();
                        tideSeat.UseStation(p);tideStage++;tideStep=t;
                    }break;
                case 9:
                    if(age>1f){
                        Check("Station",tideOn&&!active&&(GameObject)w.GetProgramVariable("occupied")==tideSeat.gameObject);
                        tideSeat.ExitStation(p);tideStage++;tideStep=t;
                    }break;
                case 10:
                    if(age>.84f){Check("Disembark",!active&&!(GameObject)w.GetProgramVariable("occupied"));Begin(P(1025,-4,-1432.5f),X);}break;
                case 11:if(age>1.6f){p.Respawn();tideStage++;tideStep=t;}break;
                case 12:if(age>1.35f){Check("Respawn",tideOn&&!active&&Vector3.Distance(feet,P(1025,0,-1432.5f))>50);Finish();}break;
            }
            if(sec>135)Finish();
            File.WriteAllLines(file,tideLog);
        }catch(Exception ex){
            File.AppendAllText(file,"\n"+ex);Debug.LogException(ex);EditorApplication.update-=TickTide;EditorApplication.isPlaying=false;
        }
    }
 }
}
