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

    const string FleScene="Assets/Scenes/Keelhouse Fleece.unity",FleOut=Out+"/Fleece",FleDir=Dir+"/Fleece",FleName="Fleece gardens";
    static Vector3 FleRoad(float z,float x=0,float h=0){
        var a=P(285,619,90);var b=P(350,789,605);var c=P(455,932,1010);var d=P(461,993,1480);
        var lo=c+16*Vector3.ProjectOnPlane(b-c,Y).normalized;var hi=c+16*Vector3.ProjectOnPlane(d-c,Y).normalized;
        var p=z<605?a:z<lo.z?b:z<1010?lo:z<hi.z?c:hi;
        var q=z<605?b:z<lo.z?lo:z<1010?c:z<hi.z?hi:d;
        float dz=q.z-p.z,dx=q.x-p.x;
        return Vector3.LerpUnclamped(p,q,(z-p.z)/dz)+X*x+Y*(h+x*dx*(q.y-p.y)/(dz*dz+dx*dx));
    }
    static void FleCompare(string label){
        HazePhotos(label,FleOut,s=>{
            void V(string name,float z,float x,float tz,float tx,float h=1.6f,float angle=71)=>s(name,FleRoad(z,x,1.62f),FleRoad(tz,tx,h),angle);
            s("01 From Pans",P(463.3f,988.71f,1436),P(463.3f,988.71f,1336),70);
            V("02 From Lantern",171,-7,370,-42,15);
            V("03 First span",372,-7,562,-32,13);
            V("04 The corner",585,-8,725,-13,8);
            V("05 Above the eye",746,-8,970,-53,13);
            V("06 Daylight",908,-8,1035,-30,8);
            V("07 Crest",1021,-8,1157,-27,9);
            V("08 Upslope",1186,-9,1355,-69,19);
            V("09 Down from salt",1364,-7,1190,-46,11);
            V("10 The high walk",1228,-9,1004,-49,11);
            V("11 Down to the eye",1011,-8,772,-61,15);
            V("12 Lee side",699,-7,510,-41,10);
            s("13 Over the crown",P(-86,1206,1207),P(379,846,869),76);
            s("14 From the coast",P(845,1120,540),P(360,886,904),74);
            s("15 Along the vault",P(138,913,445),P(393,894,1090),71);
            s("16 From the roof",P(88,997,1410),P(425,917,1060),76);
        },16);
    }
    [MenuItem("Tools/Nightjar/Survey Fleece")]
    static void FleSurvey(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=SvScene&&s.path!=FleScene)throw new Exception("Start at Trials or Selvedge");
        if(!File.Exists(FleScene)&&!AssetDatabase.CopyAsset(SvScene,FleScene))throw new Exception("Cannot create copy");
        if(s.path!=FleScene)s=EditorSceneManager.OpenScene(FleScene);
        if(GameObject.Find("/"+FleName))throw new Exception("Fleece exists");
        if(!AssetDatabase.IsValidFolder(FleDir))AssetDatabase.CreateFolder(Dir,"Fleece");
        Directory.CreateDirectory(FleOut);Physics.SyncTransforms();
        var report=new List<string>{"z\tdx\tx\troad\thits"};
        for(int z=160;z<=1440;z+=5)for(int x=-400;x<=240;x+=5){
            var p=FleRoad(z,x);var hits=Physics.RaycastAll(P(p.x,1280,z),-Y,987,~0,QueryTriggerInteraction.Ignore);
            var cells=hits.OrderBy(t=>t.distance).Select(t=>t.collider.name+"="+t.point.y.ToString("F2")).Distinct();
            report.Add($"{z}\t{x}\t{p.x:F2}\t{p.y:F2}\t"+string.Join("|",cells));
        }
        File.WriteAllLines(FleOut+"/Roof.tsv",report);
        var bounds=new List<string>{"name\tx1\ty1\tz1\tx2\ty2\tz2\tcollider"};
        var box=new Bounds(P(315,913,779),P(830,430,1300));
        foreach(var r in Object.FindObjectsOfType<MeshRenderer>()){
            if(!r.enabled||r.name==FarTag||r.name==GsTag||!r.bounds.Intersects(box))continue;
            var a=r.bounds.min;var b=r.bounds.max;
            bounds.Add($"{r.name}\t{a.x:F1}\t{a.y:F1}\t{a.z:F1}\t{b.x:F1}\t{b.y:F1}\t{b.z:F1}\t{(r.GetComponent<Collider>()?1:0)}");
        }
        File.WriteAllLines(FleOut+"/Bounds.tsv",bounds);
        FleCompare("Before");
    }

 }
}
