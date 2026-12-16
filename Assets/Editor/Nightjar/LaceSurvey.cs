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
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string LcScene="Assets/Scenes/Keelhouse Lace.unity",LcOut=Out+"/Lace",LcDir=Dir+"/Lace",LcName="The Exchange and the long court";
    [MenuItem("Tools/Nightjar/Survey Lace")]
    static void LcSurvey(){
        var s=SceneManager.GetActiveScene();if(s.path!=FlScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Flow");
        Physics.SyncTransforms();Directory.CreateDirectory(LcOut);
        var lines=new List<string>();var names=new Dictionary<string,int>();int id=0;
        for(int x=-252;x<=446;x+=2)for(int z=60;z<=590;z+=2){
            foreach(var c in Physics.OverlapBox(P(x,13,z),P(1,15,1),Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){
                string v=c.transform.root.name+" > "+c.name;
                if(!names.ContainsKey(v))names[v]=++id;
                lines.Add($"{x} {z} {names[v]}");
            }
        }
        File.WriteAllLines(LcOut+"/Blocks.txt",lines);File.WriteAllLines(LcOut+"/Keys.txt",names.Select(o=>o.Value+" "+o.Key));
        var objects=new List<string>();
        var box=new Bounds(P(91,13,333),P(700,32,540));
        foreach(var r in s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>())){
            var b=r.bounds;if(!b.Intersects(box)||r.name==FarTag)continue;
            objects.Add($"{r.transform.root.name}\t{r.name}\t{b.min.x:F2}\t{b.min.y:F2}\t{b.min.z:F2}\t{b.max.x:F2}\t{b.max.y:F2}\t{b.max.z:F2}");
        }
        File.WriteAllLines(LcOut+"/Visible.tsv",objects);
        LcViews("Before");
    }
    static void LcViews(string dir){
        Directory.CreateDirectory(LcOut+"/"+dir);
        CaptureDistrict(LcOut+"/"+dir,shot=>{
            shot("01 Looking north",P(36,55,72),P(36,6,235),69);
            shot("02 From Gauge",P(89,23,436),P(2,8,193),69);
            shot("03 Over the beds",P(332,51,105),P(104,4,220),69);
            shot("04 Cloth gate",P(65.85f,6.62f,126),P(65.85f,5,184),73);
            shot("05 Net loft",P(-43,6.62f,128),P(-43,6,206),69);
            shot("06 Back of town",P(-21,6.62f,138),P(-84,6,213),71);
            shot("07 The last fork",P(164,1.93f,128),P(170,4,163),72);
            shot("08 West water",P(-176,11,290),P(2,5,230),64);
            shot("09 Side gate",P(85,7.61f,160),P(28,5,203),68);
            shot("10 Approach",P(105,100,498),P(109,4,204),69);
            shot("11 High from town",P(-81,75,41),P(104,6,210),77);
            shot("12 Across the fork",P(262,3.4f,131),P(168,4,235),68);
        });
    }
 }
}
