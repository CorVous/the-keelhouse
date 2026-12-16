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
    const string MillScene="Assets/Scenes/Keelhouse Moth House.unity",MillRoot="Moth House",MillOut=Out+"/Moth House";
    const string MillDir=Dir+"/Moth House";
    static Vector3 Mill(float x,float y,float z)=>P(1548+x,146.62f+y,871+z);
    partial void MillRoads();
    partial void MillFrame();
    partial void MillGarden();
    partial void MillPulp();
    partial void MillDrive();
    partial void MillLight();
    partial void MillPhotos(Action<string,Vector3,Vector3,float> shot);
    [MenuItem("Tools/Nightjar/Save Moth House snapshot")]
    static void MillSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MillScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(MillRoot))return;
        Directory.CreateDirectory("Backups/Mill");
        File.Copy(MillScene,"Backups/Mill/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Build Moth House")]
    static void BuildMoth(){
        Directory.CreateDirectory(MillOut);
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=MillScene&&s.path!=RainScene))
            throw new Exception("Open a saved Rain Comb or Moth House scene");
        if(!File.Exists(MillScene)&&!AssetDatabase.CopyAsset(RainScene,MillScene))throw new Exception("Copy failed");
        if(s.path!=MillScene)s=EditorSceneManager.OpenScene(MillScene,OpenSceneMode.Single);
        var previous=GameObject.Find(MillRoot);if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject(MillRoot).transform};
        k.MillRoads();k.MillFrame();k.MillGarden();k.MillPulp();k.MillDrive();k.MillDetails();k.MillLight();
        var data=new List<string>();var fs=k.root.GetComponentsInChildren<MeshFilter>();
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var mat=r.sharedMaterial;if(!mat)throw new Exception(r.name);
            data.Add(r.name+" | "+mat.name+" | "+AssetDatabase.GetAssetPath(mat.mainTexture));
        }
        data.Add($"{fs.Length} mill meshes. {fs.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles.");
        File.WriteAllLines(MillOut+"/Materials.txt",data);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.MillChecks();
    }
    void MillChecks(){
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
        File.WriteAllLines(MillOut+"/Tests.txt",checks);checks.Clear();
        foreach(var line in Lines())Clearance(line,checks);
        File.WriteAllLines(MillOut+"/Rail.txt",checks);
    }
    [MenuItem("Tools/Nightjar/Photograph Moth House")]
    static void MillShots(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=MillScene)return;
        var cam=new GameObject("Mill witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=70){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.055f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(MillOut+"/"+name+".jpg",image.EncodeToJPG(94));
        }
        try{
            new Keelhouse().MillPhotos(Shot);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
