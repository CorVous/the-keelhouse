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
    const string LanternScene="Assets/Scenes/Keelhouse Lantern.unity",LanternOut=Out+"/Lantern",LanternDir=Dir+"/Lantern";
    static Vector3 LC(float x,float z,float h=0)=>P(320+x,617+h,105+z);
    [MenuItem("Tools/Nightjar/Survey Lantern")]
    static void ReadLantern(){
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||scene.path!=PansScene||scene.isDirty)throw new Exception("Survey saved Pans");
        Physics.SyncTransforms();
        var report=new List<string>();
        for(int z=70;z<=146;z+=2){
            float x=285+(z-90)*(z>90?65f/515:27f/609)+9.55f;
            var h=Physics.RaycastAll(P(x,680,z),-Y,118,~0,QueryTriggerInteraction.Ignore);
            var deck=h.Where(i=>i.collider.name.StartsWith("11  Walking")).OrderByDescending(i=>i.point.y).ToArray();
            report.Add(z+" "+(deck.Length==0?"Missing":deck.First().point.ToString("F3")+" to "+deck.Last().point.ToString("F3"))+" "+string.Join(", ",h.Where(i=>!i.collider.name.StartsWith("11  Walking")).Select(i=>i.collider.name)));
        }
        foreach(var b in new[]{new Bounds(LC(0,0,3),P(25,9,29)),new Bounds(LC(-14,1,4),P(12,19,48)),new Bounds(LC(-7,20,9),P(26,15,15))}){
            report.Add(b+" | "+string.Join(", ",Physics.OverlapBox(b.center,b.extents).Select(i=>i.name)));
        }
        foreach(float z in new[]{96,104,112,116}){
            var p=P(320,619+(z-90)*170/515-25,z);
            var a=Physics.RaycastAll(p,-X,38,~0,QueryTriggerInteraction.Ignore);
            report.Add($"Shoe {z} | "+string.Join(", ",a.Select(i=>i.collider.name+" "+i.point.ToString("F3"))));
        }
        File.WriteAllLines(LanternOut+"/Truss.txt",report);
        CaptureDistrict(LanternOut,shot=>{
            shot("Site station",P(285,641.62f,90),P(310,617,105),72);
            shot("Site row",LC(-2,7,2),LC(1,0,1.9f),78);
            shot("Site lagoon",LC(7,1,1.61f),LC(69,1,-38),73);
            shot("Site truss",LC(9,5,1.63f),LC(-24,3,6),78);
            shot("Site overhead",LC(26,56,48),LC(-8,0),66);
        });
    }
 }
}
