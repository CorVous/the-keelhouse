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

    [MenuItem("Tools/Nightjar/Check trials")]
    static void QuCheck(){
        var s=SceneManager.GetActiveScene();if(s.path!=QuScene)throw new Exception("Open Trials");
        var events=s.GetRootGameObjects().FirstOrDefault(o=>o.name=="EventSystem"&&o.activeSelf);
        if(events&&!s.isDirty&&!EditorApplication.isPlayingOrWillChangePlaymode){
            events.SetActive(false);EditorSceneManager.MarkSceneDirty(s);
            if(!EditorSceneManager.SaveScene(s))throw new Exception("Cannot save Trials");
        }
        QuYard.SignType();
        Physics.SyncTransforms();
        var programs=QuPrograms(s);
        var report=new List<string>();var errors=new List<string>();
        var water=programs.OfType<KeelTide>().Single();
        var types=programs.Select(b=>b.GetType()).Distinct().Count();
        var controls=programs.Where(b=>b.GetType().GetMethod("Interact").DeclaringType==b.GetType()).ToList();
        var prompts=controls.Select(b=>UdonSharpEditorUtility.GetBackingUdonBehaviour(b).interactText).Distinct().Count();
        report.Add($"{programs.Length} bindings, {types} custom scripts, {controls.Count} controls, {prompts} prompts");
        if(types!=23||prompts!=37)errors.Add("Coverage");
        foreach(var b in programs){
            if(!UdonSharpEditorUtility.GetBackingUdonBehaviour(b))errors.Add(b.name+" no backing");
            if(controls.Contains(b)&&!b.GetComponent<Collider>())errors.Add(b.name+" collider");
            foreach(var field in b.GetType().GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.DeclaredOnly)){
                if(b is KeelTide||b is KeelPageant page&&(page.seat?field.Name!="seat":field.Name=="seat")||
                   b is KeelChime bell&&bell.sample&&field.Name!="hammer"&&field.Name!="voice")continue;
                var value=field.GetValue(b);
                if(typeof(Object).IsAssignableFrom(field.FieldType)&&!(Object)value)errors.Add(b.name+" missing "+field.Name);
                if(value is Object[] list&&list.Any(o=>!o))errors.Add(b.name+" lost "+field.Name);
            }
        }
        var approaches=new List<string>();
        foreach(var b in controls){
            var back=UdonSharpEditorUtility.GetBackingUdonBehaviour(b);
            var target=b.GetComponent<Collider>();if(!target)continue;
            Vector3 c=target.bounds.center;
            bool seen=false;
            for(int ring=0;ring<4&&!seen;ring++)for(int i=0;i<32&&!seen;i++){
                float theta=i*PI/16;
                var candidate=c+P(Cos(theta),0,Sin(theta))*(.79f+ring*.48f);
                if(!Physics.Raycast(candidate+Y*.29f,-Y,out var floor,2.85f,~0,QueryTriggerInteraction.Ignore)||floor.collider==target||floor.normal.y<.74f)continue;
                var foot=floor.point;
                if(foot.y<-.08f||Physics.CheckCapsule(foot+Y*.32f,foot+Y*1.56f,.263f,~0,QueryTriggerInteraction.Ignore))continue;
                var eye=foot+Y*1.61f;
                var line=c-eye;
                if(line.magnitude>back.proximity||!Physics.Raycast(eye,line,out var hit,back.proximity,~0,QueryTriggerInteraction.Collide)||hit.collider!=target)continue;
                approaches.Add($"{back.interactText}\t{b.name}\t{foot:F3}\t{hit.distance:F2}");
                seen=true;
            }
            if(!seen)errors.Add("No approach "+QuPath(b.transform));
        }
        report.Add(approaches.Count+" unobstructed control approaches at 1.61 m eye height");
        File.WriteAllLines(QuOut+"/Reach.tsv",approaches);
        var seats=Object.FindObjectsOfType<Seat>();
        foreach(var seat in seats){
            var link=seat.GetComponent<KeelTideSeat>();
            if(!link||link.water!=water||!seat.stationEnterPlayerLocation||!seat.stationExitPlayerLocation)errors.Add(seat.name+" seat link");
            else if(!Physics.Raycast(seat.stationExitPlayerLocation.position+Y*.37f,-Y,.86f,~0,QueryTriggerInteraction.Ignore))errors.Add(QuPath(seat.transform)+" exit");
        }
        report.Add(seats.Length+" stations");
        foreach(var r in Object.FindObjectsOfType<Renderer>()){
            if(r.bounds.size.magnitude>95||Vector3.Distance(r.bounds.center,Q(0,0,0))>92)errors.Add(r.name+" distant "+r.bounds);
        }
        if(water.Surface(60,-71)!=-.608f||water.Surface(64,-71)!=-.41f||water.Surface(60,-60)>-990)errors.Add("Pool lookup");
        report.Add("Issues "+errors.Count);report.AddRange(errors);
        File.WriteAllLines(QuOut+"/Check.txt",report);
        Directory.CreateDirectory(QuOut+"/After");
        CaptureDistrict(QuOut+"/After",shot=>{
            shot("01 Yard",Q(-7,36,-33),Q(0,0,10),63);
            shot("02 Instruments",Q(-2,1.65f,-1),Q(-3,1.55f,5),66);
            shot("03 Water",Q(3,2.5f,-2.2f),Q(0,-.3f,-11),64);
            shot("04 Lifts",Q(11,1.62f,3),Q(22,2,-2),67);
            shot("05 Rail",Q(-3,2.1f,14),Q(0,1.88f,25),65);
            shot("06 Workshop",Q(-14.6f,1.66f,-13.4f),Q(-19,1.52f,-9),65);
            shot("07 Stage",Q(7,1.5f,3.4f),Q(8.4f,1.74f,11),57);
            shot("08 Rope",Q(-7.77f,1.56f,-6),Q(-10.64f,1.13f,-8.1f),68);
        });
        Debug.Log("Trials "+string.Join(" ",report.Take(4)));
    }
 }
}
