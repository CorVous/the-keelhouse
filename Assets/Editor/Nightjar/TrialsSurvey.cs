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

    const string QuOut=Out+"/Trials",QuDir=Dir+"/Trials",QuScene="Assets/Scenes/Keelhouse Trials.unity";
    static IEnumerable<(string name,Component obj)> QuDeps(UdonSharpBehaviour b){
        foreach(var field in b.GetType().GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.DeclaredOnly)){
            var value=field.GetValue(b);if(value==null)continue;
            if(value is Component obj&&obj)yield return (field.Name,obj);
            if(value is GameObject go&&go)yield return (field.Name,go.transform);
            if(value is Component[] arr)for(int i=0;i<arr.Length;i++)if(arr[i])yield return (field.Name+i,arr[i]);
        }
    }
    static string QuPath(Transform t)=>t.parent?QuPath(t.parent)+"/"+t.name:t.name;
    static UdonSharpBehaviour[] QuPrograms(Scene s)=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UdonSharpBehaviour>(true))
        .Where(u=>u&&u.GetType().Namespace=="Nightjar").ToArray();
    [MenuItem("Tools/Nightjar/Survey trials")]
    static void QuSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=NkScene||EditorApplication.isPlayingOrWillChangePlaymode||s.isDirty)throw new Exception("Open the saved Needle");
        var log=new List<string>();var parts=new List<string>();var roots=new List<string>();
        Directory.CreateDirectory(QuOut);
        foreach(var obj in s.GetRootGameObjects())roots.Add(obj.name+"  "+obj.transform.position.ToString("F2")+"  "+obj.transform.childCount);
        Physics.SyncTransforms();
        foreach(var b in QuPrograms(s).OrderBy(x=>x.GetType().Name).ThenBy(x=>x.name)){
            if(b is KeelTideSeat||b is KeelEarshot)continue;
            var who=b.GetType().Name;var t=b.transform;var back=UdonSharpEditorUtility.GetBackingUdonBehaviour(b);
            var col=t.GetComponent<Collider>();var c=col?col.bounds.center:t.position;
            string note=b is KeelKey key?$" key {key.number} {key.console}":b is KeelChime bell?$" sample {bell.sample}":b is KeelCounterlift lift?$" rise {lift.height}":b is KeelRailway rr?$" stops {rr.stopCount} cars {rr.cars.Length}":b is KeelPageant page?$" seat {page.seat!=null}":"";
            string label=who+" "+t.name+note;
            log.Add($"{label}\t{QuPath(t)}\t{t.position:F2}\t{c:F2}\t{(col?col.bounds.size:Vector3.zero):F2}\t{t.eulerAngles:F1}\t{back.interactText}");
            if(b is KeelPassenger)continue;
            foreach(var p in QuDeps(b)){
                var node=p.obj.transform;
                var rend=node.GetComponentsInChildren<Renderer>(true);
                var box=new Bounds(node.position,Vector3.zero);
                foreach(var r in rend)box.Encapsulate(r.bounds);
                parts.Add($"{label}\t{p.name}\t{QuPath(node)}\t{node.position:F2}\t{node.localPosition:F2}\t{box.center:F2}\t{box.size:F2}\t{rend.Length}");
            }
        }
        File.WriteAllLines(QuOut+"/Controls.tsv",log);
        File.WriteAllLines(QuOut+"/Parts.tsv",parts);File.WriteAllLines(QuOut+"/Roots.txt",roots);
    }
 }
}
