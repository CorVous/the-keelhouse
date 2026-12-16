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
    const string LayKey="Nightjar.Splice.Play";
    static double layClock,layEpoch,layNext;
    static int stepLay,samplesLay;
    static float layError,layLift,layNear,layFar;
    static bool layFwd,layReverse,layBell,layWind,layGuard;
    [MenuItem("Tools/Nightjar/Ride Splice")]
    static void TestLay(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LayScene||s.isDirty||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open saved Splice");
        SessionState.SetBool(LayKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void HookLay(){
        EditorApplication.playModeStateChanged-=OnPlayLay;EditorApplication.playModeStateChanged+=OnPlayLay;
    }
    static void OnPlayLay(PlayModeStateChange state){
        if(!SessionState.GetBool(LayKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            layClock=EditorApplication.timeSinceStartup;layNext=layEpoch=0;
            layFwd=layReverse=layBell=layWind=layGuard=false;
            stepLay=samplesLay=0;layError=layLift=layNear=layFar=0;
            EditorApplication.update+=TickLay;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=TickLay;SessionState.EraseBool(LayKey);
        }
    }
    static void TickLay(){
        double t=EditorApplication.timeSinceStartup-layClock;
        if(!EditorApplication.isPlaying||t<layNext)return;
        layNext=t+.075;
        try{
            var player=VRC.SDKBase.Networking.LocalPlayer;
            if(t<4||(!VRC.SDKBase.Utilities.IsValid(player)&&t<20))return;
            var yard=GameObject.Find("/"+LayRoot).transform;
            bool west=stepLay<6;var shaft=yard.Find(west?"Port lift":"Starboard lift");
            var drive=shaft.GetComponent<VRC.Udon.UdonBehaviour>();
            var car=shaft.Find("Tern car");
            var key=car.Find("Cord 0").GetComponent<VRC.Udon.UdonBehaviour>();
            var rig=yard.Find("Sample winder");
            var crank=rig.Find("Lay and unlay").GetComponent<VRC.Udon.UdonBehaviour>();
            float along=rig.Find("Tailstock").localPosition.x;
            float arc=rig.Find("Three yarns/Splice Training rope").GetComponent<MeshRenderer>().sharedMaterial.GetFloat("_Arc");
            float rise=rig.Find("Lead/Deadweight").localPosition.y+1.31f;
            float angle=Quaternion.Angle(rig.Find("Flyer").localRotation,Quaternion.AngleAxis(arc*Rad2Deg,X));
            if(stepLay>=7&&stepLay<=10){
                layError=Max(layError,Abs(Sqrt(along*along+Pow(arc*.042f,2))-4.2f),Abs(4.2f-along-rise),Abs(rig.Find("Lead/Drop").localScale.y+rise-1.31f),Abs(rig.Find("Pull").localScale.x-.84f-rise));
                layWind|=rig.Find("Chain").GetComponent<AudioSource>().isPlaying;layBell|=rig.Find("Clutch").GetComponent<AudioSource>().isPlaying;
                if(angle>.11f)throw new Exception("Flyer differs from twist");
                layFwd|=arc>12&&arc<42&&stepLay==8;
                layReverse|=arc>12&&arc<42&&stepLay==10;
            }
            Vector3 pos=player.GetPosition();
            float height=layY-shaft.position.y;
            float y=car.localPosition.y;
            float ride=Vector3.Distance(pos,car.Find("Stand 0").position);
            float exit=Vector3.Distance(pos,car.TransformPoint(P(-2.78f,.08f,0)));
            if(stepLay>=1&&stepLay<=5||stepLay>=12){
                layLift=Max(layLift,Abs(y+shaft.Find("Oyster car").localPosition.y-height));
                if(ride<1.3f){if(west)layNear=Max(layNear,y);else layFar=Max(layFar,height-y);}
            }
            void Sync(bool up){
                float travel=(float)drive.GetProgramVariable("travel");float loop=4*(travel+14);
                drive.SetProgramVariable("phase",loop+(up?0:loop*.5f)+5f-(float)(VRC.SDKBase.Networking.GetServerTimeInSeconds()%loop));
                player.TeleportTo(shaft.TransformPoint(P(-2.978f,up?.1f:height+.1f,-2.08f)),Quaternion.LookRotation(Z));
                layEpoch=t;stepLay++;
            }
            switch(stepLay){
                case 0:Sync(true);break;
                case 1:if(t>layEpoch+1&&exit<.65f&&!key.DisableInteractive){key.Interact();stepLay++;}break;
                case 2:if(ride<1.3f&&y>24){key.Interact();stepLay++;}break;
                case 3:if(exit<.65f&&Abs(y-height/2)<.01f){layEpoch=t;stepLay++;}break;
                case 4:if(t>layEpoch+1.4&&!key.DisableInteractive){key.Interact();stepLay++;}break;
                case 5:if(exit<.65f&&Abs(y-height)<.01f&&layNear>height*.85f)stepLay++;break;
                case 6:player.TeleportTo(LP(774.96f,.05f,1.81f),Quaternion.LookRotation(X));layEpoch=t;stepLay++;break;
                case 7:if(t>layEpoch+1.2&&Vector3.Distance(pos,keyLay)<2.62f){crank.Interact();layEpoch=t;stepLay++;}break;
                case 8:
                    if(!layGuard&&t>layEpoch+5){crank.Interact();layGuard=true;}
                    if(t>layEpoch+12.7&&arc>62.82f&&rise>.9f)stepLay++;break;
                case 9:crank.Interact();layEpoch=t;stepLay++;break;
                case 10:if(t>layEpoch+12.75&&arc<.01f&&Abs(along-4.2f)<.001f)stepLay++;break;
                case 11:Sync(false);break;
                case 12:if(t>layEpoch+1&&exit<.65f&&!key.DisableInteractive){key.Interact();stepLay++;}break;
                case 13:if(ride<1.3f&&y<height*.36f)stepLay++;break;
                case 14:if(exit<.65f&&y<.01f&&layFar>height*.85f)stepLay++;break;
            }
            bool end=t>215||stepLay==15;
            bool ok=stepLay==15&&layLift<.002f&&layError<.001f&&layFwd&&layReverse&&layGuard&&layWind&&layBell;
            samplesLay++;
            if(samplesLay%12==0||end)File.WriteAllText(LayOut+"/Playtest.txt",
                $"ClientSim {t:F1} s. Stage {stepLay}/15. Samples {samplesLay}. Complete {end}. Pass {ok}.\n"+
                $"West ascent {layNear:F2} m. Middle exit {stepLay>=4}. Reboarded to rim {stepLay>=6}. East descent {layFar:F2} m. Counterbalance error {layLift:F5} m.\n"+
                $"Forward {layFwd}, reverse {layReverse}, repeated input {layGuard}, running {layWind}, catch {layBell}. Length error {layError*1000:F3} mm.\n"+
                $"Car {y:F3}, avatar {pos}, ride {ride:F2}, exit {exit:F2}. Angle {arc:F3}, span {along:F3}, weight rise {rise:F3}.\n");
            if(end)EditorApplication.isPlaying=false;
        }catch(Exception ex){
            File.WriteAllText(LayOut+"/Playtest.txt",ex.ToString());Debug.LogException(ex);EditorApplication.update-=TickLay;EditorApplication.isPlaying=false;
        }
    }
 }
}
