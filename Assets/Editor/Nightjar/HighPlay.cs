using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using VRC.SDKBase;
using VRC.Udon;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string UpperRideKey="Nightjar.Counterlift.Test";
    static double liftStart,liftSet,liftNext;
    static int liftStep;
    static float balanceErr,peakRide;
    static bool signsUp,signsDown;
    [MenuItem("Tools/Nightjar/Test counterlift")]
    static void RideLift(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=LiftScene||scene.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)throw new Exception("Open saved High Water");
        SessionState.SetBool(UpperRideKey,true);
        EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ArmLiftTest(){
        EditorApplication.playModeStateChanged-=RunLift;
        EditorApplication.playModeStateChanged+=RunLift;
    }
    static void RunLift(PlayModeStateChange change){
        if(!SessionState.GetBool(UpperRideKey,false))return;
        if(change==PlayModeStateChange.EnteredPlayMode){
            liftStart=EditorApplication.timeSinceStartup;liftNext=liftSet=balanceErr=peakRide=liftStep=0;
            signsUp=signsDown=false;
            EditorApplication.update+=CheckLift;
        }else if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=CheckLift;SessionState.EraseBool(UpperRideKey);
        }
    }
    static void CheckLift(){
        double t=EditorApplication.timeSinceStartup-liftStart;
        if(!EditorApplication.isPlaying||t<liftNext)return;
        liftNext=t+.13;
        try{
            var player=Networking.LocalPlayer;
            var shaft=GameObject.Find(LiftRoot+"/"+calls[5]+"/Lift 06").transform;
            var drive=shaft.GetComponent<UdonBehaviour>();
            var car=shaft.Find("Tern car");var other=shaft.Find("Oyster car");
            var grip=car.Find("Cord 0").GetComponent<UdonBehaviour>();
            bool valid=Utilities.IsValid(player);
            if(t>4&&valid&&liftStep==0&&drive.GetProgramVariable("travel") is float sec&&sec>1){
                drive.SetProgramVariable("phase",9f-(float)(Networking.GetServerTimeInSeconds()%(4*(sec+14))));
                liftSet=t;liftStep++;
            }
            var pos=valid?player.GetPosition():Vector3.zero;
            float y=car.localPosition.y;
            float h=liftStep>0?(float)drive.GetProgramVariable("height"):0;
            float d=Vector3.Distance(pos,car.Find("Stand 0").position);
            float exit=Vector3.Distance(pos,car.TransformPoint(P(-2.78f,.08f,0)));
            if(liftStep>0&&t>liftSet+.9){
                balanceErr=Mathf.Max(balanceErr,Mathf.Abs(y+other.localPosition.y-h));
                var signA=shaft.Find("Landing 1 bay 0/Next direction");
                var signB=shaft.Find("Landing 1 bay 1/Next direction");
                float facingA=Vector3.Dot(signA.up,Y),facingB=Vector3.Dot(signB.up,Y);
                if(liftStep==4&&Mathf.Abs(y-h*.5f)<.01f)signsUp=facingA>.999f&&facingB<-.999f;
                if(liftStep>=7&&Mathf.Abs(y-h)<.01f&&facingA<-.999f&&facingB>.999f)signsDown=true;
                if(d<1.3f)peakRide=Mathf.Max(peakRide,y);
                switch(liftStep){
                    case 1: if(!grip.DisableInteractive&&y<.015f){grip.Interact();liftStep++;}break;
                    case 2: if(d<1.3f&&y>20){grip.Interact();liftStep++;}break;
                    case 3: if(grip.transform.GetChild(0).gameObject.activeSelf)liftStep++;break;
                    case 4: if(exit<.62f&&Mathf.Abs(y-h*.5f)<.01f){liftSet=t;liftStep++;}break;
                    case 5: if(!grip.DisableInteractive){grip.Interact();liftStep++;}break;
                    case 6: if(d<1.3f&&y>h*.72f)liftStep++;break;
                    case 7: if(exit<.62f&&Mathf.Abs(y-h)<.01f)liftStep++;break;
                }
            }
            bool end=t>155||liftStep>=8;
            File.WriteAllText(LiftOut+"/Spindle ride.txt",$"The Lung. Elapsed {t:F1} s. Simulation finished {end}. Local player {valid}. Step {liftStep}/8.\n"+
                $"Matched opposite travel directions at Spindle {signsUp}. Both signs reversed at rim {signsDown}.\n"+
                $"Rode {peakRide:F2} m of {h:F2} m. Maximum counterweight error {balanceErr:F5} m. Requested stop {liftStep>=4}. Landed midway {liftStep>=5}. Reboarded {liftStep>=7}. Automatic exit {liftStep==8}.\n"+
                $"Car at {y:F2}, avatar {pos}, distance to grip {d:F2}, to landing {exit:F2}.");
            if(end)EditorApplication.isPlaying=false;
        }catch(Exception ex){
            File.WriteAllText(LiftOut+"/Spindle ride.txt",ex.ToString());Debug.LogException(ex);EditorApplication.update-=CheckLift;EditorApplication.isPlaying=false;
        }
    }
 }
}
