using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
using UdonSharpEditor;
using UdonSharp;
using System.Reflection;
using Seat=VRC.SDK3.Components.VRCStation;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    const string QuPlayKey="Nightjar.Trials.Active";
    static double quStart;
    static List<string> quTrace;
    static int quPhase;
    static float quSince;
    static UdonSharpBehaviour[] quSet;
    static Dictionary<Transform,Matrix4x4> quRest;
    static HashSet<Transform> quMotion;
    static int quFailures;
    static KeelPassenger quRide;
    static Vector3 quBoard;
    static Transform[] quValve;
    static HashSet<Transform> quRemote;
    [MenuItem("Tools/Nightjar/Test trials")]
    static void QuTest(){
        if(QuSafe().path!=QuScene)throw new Exception("Open Trials");
        SessionState.SetBool(QuPlayKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void QuHook(){
        EditorApplication.playModeStateChanged-=QuState;
        EditorApplication.playModeStateChanged+=QuState;
    }
    static void QuState(PlayModeStateChange state){
        if(!SessionState.GetBool(QuPlayKey,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){
            quStart=EditorApplication.timeSinceStartup;quTrace=new List<string>();
            quPhase=quFailures=0;quSince=0;quRest=new Dictionary<Transform,Matrix4x4>();quMotion=new HashSet<Transform>();
            EditorApplication.update+=QuStep;
        }
        if(state==PlayModeStateChange.ExitingPlayMode||state==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=QuStep;SessionState.EraseBool(QuPlayKey);
        }
    }
    static void QuStep(){
        string log=QuOut+"/ClientSim.txt";
        void Done(string reason){quTrace.Add(reason);File.WriteAllLines(log,quTrace);EditorApplication.update-=QuStep;EditorApplication.isPlaying=false;}
        try{
            var elapsed=EditorApplication.timeSinceStartup-quStart;
            if(elapsed>100){Done("TIMEOUT");return;}
            var p=VRC.SDKBase.Networking.LocalPlayer;
            if(elapsed<4||!VRC.SDKBase.Utilities.IsValid(p)||!EditorApplication.isPlaying)return;
            float now=Time.time,age=now-quSince;
            void Next(){quPhase++;quSince=now;File.WriteAllLines(log,quTrace);}
            void Check(string name,bool ok){if(!ok)quFailures++;quTrace.Add((ok?"PASS ":"FAIL ")+name);}
            T One<T>() where T:UdonSharpBehaviour=>quSet.OfType<T>().First();
            VRC.Udon.UdonBehaviour U(UdonSharpBehaviour b)=>UdonSharpEditorUtility.GetBackingUdonBehaviour(b);
            void Go(Vector3 pt){p.TeleportTo(pt,Quaternion.identity);p.SetVelocity(Vector3.zero);}
            if(quPhase==0){
                quSet=QuPrograms(SceneManager.GetActiveScene());
                quTrace.Add($"ClientSim  |  gravity {p.GetGravityStrength()}  jump {p.GetJumpImpulse()}  walk {p.GetWalkSpeed()}  run {p.GetRunSpeed()}");
                Check("Jump enabled",p.GetJumpImpulse()>0);
                var bank=One<KeelChorus>();
                var watch=new List<Transform>{One<KeelAlmanac>().crank,One<KeelLay>().truck,One<KeelRake>().slats[0],
                    One<KeelPotence>().arm,One<KeelPrint>().drum,One<KeelKettle>().pot,One<CapeCall>().hoist,One<KeelLace>().pair,
                    One<KeelShade>().sail,One<KeelDip>().sling,One<KeelBreath>().cowl,One<KeelFlywheel>().axle,
                    quSet.OfType<KeelPageant>().Single(b=>!b.seat).tug,bank.drawer,One<KeelhouseHoist>().transform};
                watch.AddRange(bank.valves);watch.AddRange(quSet.OfType<KeelChime>().Select(b=>b.hammer));
                watch.AddRange(quSet.OfType<KeelRailway>().Select(b=>b.cars[0]));
                watch.AddRange(quSet.OfType<KeelCounterlift>().Select(b=>b.cars[0]));
                foreach(var t in watch)quRest.Add(t,t.localToWorldMatrix);
                foreach(var b in quSet.Where(b=>b.GetType().GetMethod("Interact").DeclaringType==b.GetType()&&!b.GetComponent<Seat>()&&!(b is KeelKey)))U(b).Interact();
                foreach(var k in quSet.OfType<KeelKey>().Where(k=>k.console).OrderBy(k=>k.number))U(k).Interact();
                Go(Q(0,-1.9f,-11));Next();return;
            }
            foreach(var t in quRest.Keys)if(quRest[t]!=t.localToWorldMatrix)quMotion.Add(t);
            var tide=U(One<KeelTide>());var active=(bool)tide.GetProgramVariable("swimming");
            var seat=quSet.OfType<KeelPageant>().First(b=>b.seat&&b.name.StartsWith("Seat"));

            var occupied=(GameObject)tide.GetProgramVariable("occupied");
            if(quPhase>=6)foreach(var v in quValve)if(v.localPosition.y>.05f)quRemote.Add(v);
            switch(quPhase){
                case 1:
                    if(age>2.6f){
                        Check("Low water",active&&Abs((float)tide.GetProgramVariable("level")+.608f)<.01f);
                        Go(Q(3.5f,-1.8f,-11));Next();
                    }break;
                case 2:
                    if(age>2.2f){
                        Check("High water",active&&Abs((float)tide.GetProgramVariable("level")+.41f)<.01f);
                        Go(seat.seat.stationExitPlayerLocation.position);Next();
                    }break;
                case 3:
                    if(age>.7f){U(seat).Interact();Next();}break;
                case 4:
                    if(age>1.1f){
                        Check("Shadow seat",!active&&occupied==seat.gameObject);
                        seat.seat.ExitStation(p);Next();
                    }break;
                case 5:
                    if(age>1.1f){
                        Check("Seat release",!occupied&&!active);
                        quValve=One<KeelChorus>().valves.Skip(1).ToArray();quRemote=new HashSet<Transform>();
                        foreach(var k in quSet.OfType<KeelKey>().Where(k=>!k.console))U(k).Interact();
                        Next();
                    }break;
                case 6:
                    if(age>2.1f){
                        Check("Remote keys "+quRemote.Count+"/10",quRemote.Count==10);
                        quRide=quSet.OfType<KeelRailway>().SelectMany(r=>r.passengers).FirstOrDefault(b=>!U(b).DisableInteractive&&b.transform.parent.position.z< -22f);
                        if(!quRide){if(age>8)Done("No open car");return;}
                        quBoard=quRide.transform.parent.position;
                        Go(quRide.exitPoint.position);Next();
                    }break;
                case 7:
                    if(age>.5f){
                        if(U(quRide).DisableInteractive){quPhase=6;quSince=now;return;}
                        U(quRide).Interact();Next();
                    }break;
                case 8:
                    if(age>1.1f){
                        Check("Board train",occupied==quRide.gameObject);
                        Next();
                    }break;
                case 9:
                    if(Vector3.Distance(quRide.transform.parent.position,quBoard)>1||age>19){
                        U(quRide).Interact();Next();
                    }break;
                case 10:
                    if(age>.36f){Check("Request stop",quRide.flag.activeSelf);U(quRide).Interact();Next();}break;
                case 11:
                    if(age>.36f){Check("Cancel stop",!quRide.flag.activeSelf);U(quRide).Interact();Next();}break;
                case 12:
                    if((!occupied&&age>1.2f)||age>11){
                        Check("Land on platform",!occupied&&Vector3.Distance(p.GetPosition(),quRide.exitPoint.position)<.55f);
                        if(occupied)quRide.seat.ExitStation(p);
                        Next();
                    }break;
                case 13:
                    if(age>.85f){Go(Q(0,-1.85f,-11));Next();}
                    break;
                case 14:
                    if(age>2.4f){
                        Check("Swim again after train",active&&!occupied);
                        Next();
                    }break;
                case 15:
                    if(now>42||elapsed>53){
                        foreach(var t in quRest.Keys)Check("Motion  "+t.name,quMotion.Contains(t));
                        Done("Failures "+quFailures);
                    }break;
            }
        }catch(Exception ex){Done(ex.ToString());}
    }
 }
}
