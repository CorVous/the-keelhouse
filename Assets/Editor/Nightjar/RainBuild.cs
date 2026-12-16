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
    const string RainScene="Assets/Scenes/Keelhouse Rain Comb.unity",RainRoot="Rain Comb",RainOut=Out+"/Rain Comb";
    const string RainDir=Dir+"/Rain Comb";
    const float bankY=16.5f;
    static float RunZ(float x)=>789+(10*Sin((x-986)*.033f)+6*Sin((x-974)*.068f))*Ease(27,63,Abs(x-1160))*Ease(28,58,Abs(x-1240));
    static Vector3 Wet(float x,float offset=0,float y=bankY)=>P(x,y,RunZ(x)+offset);
    partial void Valley();
    partial void FogCatch();
    partial void Fernery();
    partial void Cistern();
    partial void EastSpur();
    partial void RainLight();
    partial void RainPhotos(Action<string,Vector3,Vector3,float> shot);
    [MenuItem("Tools/Nightjar/Save catchment snapshot")]
    static void RainSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=RainScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(RainRoot))return;
        Directory.CreateDirectory("Backups/Rain");
        File.Copy(RainScene,"Backups/Rain/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Build catchment")]
    static void CombBuild(){
        Directory.CreateDirectory(RainOut);
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=RainScene&&s.path!=HeelScene))
            throw new Exception("Open a saved West Heel or Rain Comb scene");
        if(!File.Exists(RainScene)&&!AssetDatabase.CopyAsset(HeelScene,RainScene))throw new Exception("Copy failed");
        if(s.path!=RainScene)s=EditorSceneManager.OpenScene(RainScene,OpenSceneMode.Single);
        var previous=GameObject.Find(RainRoot);if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject(RainRoot).transform};
        k.Valley();k.EastSpur();k.FogCatch();k.Cistern();k.Fernery();k.RainLight();
        var data=new List<string>();var fs=k.root.GetComponentsInChildren<MeshFilter>();
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var mat=r.sharedMaterial;
            data.Add(r.name+" | "+mat.name+" | "+AssetDatabase.GetAssetPath(mat.mainTexture));
        }
        data.Add($"{fs.Length} rain meshes. {fs.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles.");
        File.WriteAllLines(RainOut+"/Materials.txt",data);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.RainChecks();
    }
    void RainChecks(){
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
        File.WriteAllLines(RainOut+"/Tests.txt",checks);checks.Clear();
        foreach(var line in Lines())Clearance(line,checks);
        File.WriteAllLines(RainOut+"/Rail.txt",checks);
    }
    [MenuItem("Tools/Nightjar/Photograph catchment")]
    static void RainShots(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=RainScene)return;
        var cam=new GameObject("Rain witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=70){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.055f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(RainOut+"/"+name+".jpg",image.EncodeToJPG(94));
        }
        try{
            new Keelhouse().RainPhotos(Shot);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
