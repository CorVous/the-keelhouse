using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string HeelScene="Assets/Scenes/Keelhouse West Heel.unity",HeelRoot="West Heel",HeelOut=Out+"/West Heel";
    static Vector3 Pivot(float height)=>P(125,height,-3250);
    static Vector3 AtGate(float deg,float r,float y=25)=>Pivot(y)+Rad(deg*Deg2Rad)*r;
    [MenuItem("Tools/Nightjar/Save hinge snapshot")]
    static void HeelSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HeelScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(HeelRoot))return;
        Directory.CreateDirectory("Backups/Heel");
        File.Copy(HeelScene,"Backups/Heel/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Build hinge")]
    static void HingeBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=HeelScene&&s.path!=LiftScene))
            throw new Exception("Open a saved High Water or West Heel scene");
        if(!File.Exists(HeelScene)&&!AssetDatabase.CopyAsset(LiftScene,HeelScene))throw new Exception("Copy failed");
        if(s.path!=HeelScene)s=EditorSceneManager.OpenScene(HeelScene,OpenSceneMode.Single);
        var previous=GameObject.Find(HeelRoot);if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject(HeelRoot).transform};
        k.HollowHeel();k.JournalBearing();k.ThreeGalleries();k.ShiftCanteen();k.OilShelf();
        AssetDatabase.SaveAssets();Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.HeelChecks();
    }
    void HeelChecks(){
        var checks=new List<string>();var roads=new Keelhouse();roads.Paths(true);
        foreach(var r in routes.Concat(roads.routes)){
            var p=r.Item2;var f=Walk(p);var b=Walk(p.Reverse().ToArray());
            float span=0;for(int i=1;i<p.Length;i++)span+=Vector3.Distance(p[i-1],p[i]);
            checks.Add($"{r.Item1} {span:F1} m outward {f} return {b}");
            if(f=="pass"&&b=="pass")continue;
            var seen=new HashSet<string>();
            for(int j=1;j<p.Length;j++){
                int n=CeilToInt(Vector3.Distance(p[j-1],p[j])/.17f);
                for(int a=0;a<=n;a++){
                    var point=Vector3.Lerp(p[j-1],p[j],a/(float)n);
                    foreach(var hit in Physics.OverlapCapsule(point+Y*.48f,point+Y*1.53f,.332f,~0,QueryTriggerInteraction.Ignore))
                        if(seen.Add(hit.name))checks.Add("   "+hit.name+" at "+point);
                }
            }
        }
        File.WriteAllLines(HeelOut+"/Tests.txt",checks);checks.Clear();
        foreach(var line in Lines())Clearance(line,checks);
        File.WriteAllLines(HeelOut+"/Rail.txt",checks);
    }
    [MenuItem("Tools/Nightjar/Photograph hinge")]
    static void HeelShots(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=HeelScene)return;
        var cam=new GameObject("Heel witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=70){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.055f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(HeelOut+"/"+name+".jpg",image.EncodeToJPG(94));
        }
        try{
            Shot("01 Towpath",P(201,26.65f,-3254),AtGate(0,52,27));
            Shot("02 Entrance",AtGate(0,44,26.63f),Pivot(27),82);
            Shot("03 Canteen",AtGate(17.64f,34.92f,26.6f),AtGate(54,29,26.65f),88);
            Shot("04 Mug rack",AtGate(26,34.65f,26.5f),AtGate(29,37.24f,26.36f),74);
            Shot("05 From service",AtGate(30,39,26.55f),AtGate(204,13,25.7f),74);
            Shot("06 Above",AtGate(96,31.62f,46.6f),Pivot(22),76);
            Shot("07 Under",AtGate(343,33,6.58f),Pivot(27),77);
            Shot("08 Light slot",AtGate(208,33,26.6f),AtGate(291,40,25),70);
            Shot("09 Trunnion",AtGate(116,27,34),AtGate(312,34,27),83);
            Shot("10 Meal tokens",AtGate(21.66f,35.88f,26.57f),AtGate(21.86f,36.88f,26.55f),77);
            Shot("11 Counter",AtGate(29,31.83f,26.52f),AtGate(30,37,27),69);
            Shot("12 Cup",AtGate(202,32,26.64f),AtGate(65,17,28),82);
            Shot("13 Gauge",AtGate(145,20.78f,24.46f),AtGate(142,19.19f,24.37f),73);
            Shot("14 Far side",AtGate(182,24,25.08f),AtGate(215,19,25),83);
            Shot("15 Sightline",AtGate(297,33.4f,26.64f),AtGate(290,50,23.3f),86);
            Shot("16 End of watch",AtGate(42,34.27f,26.58f),AtGate(5,25,26.65f),84);
            Shot("17 Exhale",P(139.22f,26.62f,-3294),P(138,26,-3314),81);
            Shot("18 Breakwater",P(139.58f,26.64f,-3301),P(171,19,-3332),84);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
