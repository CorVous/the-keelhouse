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
    const string RidgeScene="Assets/Scenes/Keelhouse Ridge.unity",RidgeOut=Out+"/Ridge",RidgeDir=Dir+"/Ridge";
    [MenuItem("Tools/Nightjar/Survey Ridge")]
    static void SurveyPost(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||s.path!=SlingsScene)throw new Exception("Require saved Slings");
        Physics.SyncTransforms();
        var report=new List<string>();
        for(int z=2310;z<=2620;z+=5){
            var v=new List<string>();
            foreach(int x in new[]{420,440,460,480,490,500,510,520}){
                var hits=Physics.RaycastAll(P(x,942,z),-Y,378).OrderBy(h=>h.distance).Take(2).Select(h=>h.collider.name.Substring(0,Min(h.collider.name.Length,5))+" "+h.point.y.ToString("F1"));
                v.Add(x+" "+string.Join(",",hits));
            }
            report.Add(z+" | "+string.Join(" | ",v));
        }
        for(int z=2420;z<=2615;z+=2){
            var p=Physics.RaycastAll(P(406,935,z),-Y,161).Where(h=>h.collider.name.StartsWith("11  Walking")).FirstOrDefault();
            if(!p.collider)continue;
            var c=Physics.OverlapBox(p.point+P(20,1.97f,0),P(21,1.91f,2.31f)).Where(a=>!a.name.StartsWith("11  Walking"));
            report.Add("Road "+p.point.ToString("F2")+" "+string.Join(" ",c.Select(h=>h.name)));
        }
        File.WriteAllLines(RidgeOut+"/Site.txt",report);
        CaptureDistrict(RidgeOut,shot=>{
            shot("Before platform",P(396,814.32f,2650),P(500,805,2340),77);
            shot("Before bridge",P(407,807.7f,2606),P(500,805,2340),66);
            shot("Before west",P(500,807.62f,2340),P(-110,888,2288),70);
            shot("Before north",P(500,807.62f,2340),P(430,781,2580),70);
            shot("Before section",P(656,905,2440),P(462,778,2412),84);
        });
    }
 }
}
