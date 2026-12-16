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
    const string GaleScene="Assets/Scenes/Keelhouse Windward.unity",GaleRoot="Windward",GaleOut=Out+"/Windward";
    const string GaleDir=Dir+"/Windward";
    const float walkH=68.5f;
    partial void GaleBaths();
    partial void GaleLandmarks();
    partial void GalePhotos(Action<string,Vector3,Vector3,float> shot);
    Track seaLine;
    [MenuItem("Tools/Nightjar/Save Windward snapshot")]
    static void GaleSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=GaleScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(GaleRoot))return;
        Directory.CreateDirectory("Backups/Gale");
        File.Copy(GaleScene,"Backups/Gale/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Build Windward")]
    static void BuildWindward(){
        Directory.CreateDirectory(GaleOut);
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=GaleScene&&s.path!=MillScene))
            throw new Exception("Open a saved Moth House or Windward scene");
        if(!File.Exists(GaleScene)&&!AssetDatabase.CopyAsset(MillScene,GaleScene))throw new Exception("Copy failed");
        if(s.path!=GaleScene)s=EditorSceneManager.OpenScene(GaleScene,OpenSceneMode.Single);
        var previous=GameObject.Find(GaleRoot);if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject(GaleRoot).transform};
        k.seaLine=GaleLine();k.OpenEast();k.SeaWalk();k.FeederRoads();k.GaleBaths();k.GaleLandmarks();k.HangGale();
        var train=GameObject.Find(Tracks+"/Gale").transform;
        var data=new List<string>();var fs=k.root.GetComponentsInChildren<MeshFilter>().Concat(train.GetComponentsInChildren<MeshFilter>()).ToArray();
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>().Concat(train.GetComponentsInChildren<MeshRenderer>())){
            var mat=r.sharedMaterial;if(!mat)throw new Exception(r.name);
            data.Add(r.name+" | "+mat.name+" | "+AssetDatabase.GetAssetPath(mat.mainTexture));
        }
        data.Add($"{fs.Length} windward meshes. {fs.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles.");
        File.WriteAllLines(GaleOut+"/Materials.txt",data);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.GaleChecks();
    }
    void GaleChecks(string journal=GaleOut){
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
        File.WriteAllLines(journal+"/Tests.txt",checks);checks.Clear();
        foreach(var line in Lines())Clearance(line,checks);
        Clearance(seaLine,checks);
        File.WriteAllLines(journal+"/Rail.txt",checks);
    }
    [MenuItem("Tools/Nightjar/Photograph Windward")]
    static void GaleShots(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=GaleScene)return;
        CaptureDistrict(GaleOut,new Keelhouse().GalePhotos);
    }
    static void CaptureDistrict(string journal,Action<Action<string,Vector3,Vector3,float>> compose){
        var cam=new GameObject("Gale witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=70){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.055f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(journal+"/"+name+".jpg",image.EncodeToJPG(94));
        }
        try{
            compose(Shot);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
