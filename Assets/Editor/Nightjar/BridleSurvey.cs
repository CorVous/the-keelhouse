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

    const string BhScene="Assets/Scenes/Keelhouse Bridle.unity",BhDir=Dir+"/Bridle",BhOut=Out+"/Bridle",BhName="The nursery bridle";
    static Vector3 BhLip(int side,float z,float radius=0){
        var op=Opening(z);
        return Roof(z,side<0?op.Item2:op.Item1,radius);
    }
    static void BhCompare(string folder){
        HazePhotos(folder,BhOut,s=>{
            s("01 The windlass",WsP(1,21,-.75f,1.61f),WsP(1,46,15,15),87);
            s("02 Above the reels",WsP(1,41,-3.81f,1.62f),P(72,490,-84),69);
            s("03 From the archive",ByWalk(-456,-2,1.63f),P(88,417,-79),67);
            s("04 Over the vault",P(73,689,-512),P(86,399,-87),78);
            s("05 From the south",P(110,336,-564),P(155,394,-82),73);
            s("06 Along the eye",P(-145,438,-86),P(94,350,-86),81);
            s("07 Through the crowns",P(73.64f,1.64f,-17),P(71,94,-90),76);
            s("08 Looking up",P(73.64f,1.64f,-17),P(73,331,-75),72);
            s("09 West shore",P(-296,180,86),P(125,335,-79),75);
            s("10 From Lantern",WsBed(62,-8,1.66f),P(78,397,-76),73);
            s("11 The full chord",P(210,564,532),P(220,361,-81),82);
            s("12 Below the line",P(185,272,132),P(105,375,-86),75);
        },12);
    }
    static void BhMeasure(){
        var rows=new List<string>{"name\tmin x\tmin y\tmin z\tmax x\tmax y\tmax z\tcollider"};
        var box=new Bounds(P(250,443,-91),P(1250,486,440));
        foreach(var r in Object.FindObjectsOfType<MeshRenderer>()){
            if(!r.enabled||!r.bounds.Intersects(box)||r.name==FarTag||r.name==GsTag)continue;
            var a=r.bounds.min;var b=r.bounds.max;
            rows.Add($"{r.name}\t{a.x:F1}\t{a.y:F1}\t{a.z:F1}\t{b.x:F1}\t{b.y:F1}\t{b.z:F1}\t{(r.GetComponent<Collider>()?1:0)}");
        }
        File.WriteAllLines(BhOut+"/Bounds.tsv",rows);
        var rig=GameObject.Find("10 Pearl arcade");
        var report=new List<string>();
        foreach(var f in rig.GetComponentsInChildren<MeshFilter>()){
            var m=f.sharedMesh;var v=m.vertices.Select(p=>f.transform.TransformPoint(p)).ToArray();
            report.Add($"{f.name}   {m.vertexCount}   {AssetDatabase.GetAssetPath(m)}   {m.bounds}");
            foreach(var b in v.Where(p=>p.y>228).GroupBy(p=>RoundToInt((p.z+25)/7f)).OrderBy(g=>g.Key))
                report.Add($"{b.Key}   {b.Count()}   {b.Min(p=>p.x):F3}..{b.Max(p=>p.x):F3}   {b.Min(p=>p.y):F3}..{b.Max(p=>p.y):F3}   {b.Min(p=>p.z):F3}..{b.Max(p=>p.z):F3}");
        }
        File.WriteAllLines(BhOut+"/Ends.txt",report);
        var slice=new List<string>{"x\ty\tz\tobject"};
        for(int z=-215;z<=55;z+=10)for(int x=-300;x<=850;x+=10)for(int y=245;y<=655;y+=10){
            var obstacles=Physics.OverlapBox(P(x,y,z),P(5.02f,5.02f,5.02f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            foreach(var other in obstacles)slice.Add($"{x}\t{y}\t{z}\t{other.name}");
        }
        File.WriteAllLines(BhOut+"/Slice.tsv",slice);
        var line=new List<string>{"z\tside\tx\ty\tcontact"};
        for(int z=-240;z<=55;z+=5)foreach(int side in sides){
            var p=BhLip(side,z,-8);
            var hits=Physics.OverlapSphere(p,3,~0,QueryTriggerInteraction.Ignore);
            line.Add($"{z}\t{side}\t{p.x:F2}\t{p.y:F2}\t"+string.Join("|",hits.Select(o=>o.name)));
        }
        File.WriteAllLines(BhOut+"/Lip.tsv",line);
    }
    [MenuItem("Tools/Nightjar/Survey Bridle")]
    static void BhSite(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=WsScene&&s.path!=BhScene)throw new Exception("Start from saved Trials or Weather");
        if(!File.Exists(BhScene)&&!AssetDatabase.CopyAsset(WsScene,BhScene))throw new Exception("Copy Weather");
        if(s.path!=BhScene)s=EditorSceneManager.OpenScene(BhScene);
        if(GameObject.Find("/"+BhName))throw new Exception("Bridle exists");
        if(!AssetDatabase.IsValidFolder(BhDir))AssetDatabase.CreateFolder(Dir,"Bridle");
        Directory.CreateDirectory(BhOut);Physics.SyncTransforms();
        BhMeasure();BhCompare("Before");
    }
 }
}
