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
    static Material MaterialFn(){
        var shader=Shader.Find("Nightjar/Red Fen");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Fen shader");
        string path=FnDir+"/Sedge and alder.mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;m.mainTexture=SurfaceMap(0);
        void Layer(string key,string rel){
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+rel+".jpg");
            if(!tex)throw new Exception(rel);
            m.SetTexture(key,tex);
        }
        Layer("_Linen","Spindle/rough_linen_diff_2k");
        Layer("_Bronze","Swifts/Bronze");Layer("_Salt","Swifts/Salt");
        EditorUtility.SetDirty(m);return m;
    }
    [MenuItem("Tools/Nightjar/Build Fen")]
    static void BuildFn(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=HhScene&&s.path!=FnScene))
            throw new Exception("Saved Hearth or Fen required");
        if(!File.Exists(FnOut+"/Before/04 Tying floor.jpg"))throw new Exception("Capture the survey first");
        if(!AssetDatabase.IsValidFolder(FnDir))AssetDatabase.CreateFolder(Dir,"Fen");
        var surface=MaterialFn();
        if(!File.Exists(FnScene)&&!AssetDatabase.CopyAsset(HhScene,FnScene))throw new Exception("Copy Hearth");
        if(s.path!=FnScene)s=EditorSceneManager.OpenScene(FnScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+FnRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,HhDir,FnDir,32);
        var k=new Keelhouse{root=new GameObject(FnRoot).transform,fenSurface=surface,shellSteps=surface,wetSurface=surface};
        k.ReadFn();k.OpenFn();k.JettiesFn(true);
        k.ForeshoreFn();k.GrowFn();k.BundlesFn();k.HideFn();k.RainFn();k.ListenFn();
        var sun=k.SunField(FnDir+"/Daylight.asset",2048,1536,280,82,244,164,-3,12);
        surface.SetTexture("_Field",sun);EditorUtility.SetDirty(surface);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Fen save");
        ReviewFn();
    }
    [MenuItem("Tools/Nightjar/Save Fen")]
    static void SaveFn(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=FnScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Fen");
        File.Copy(FnScene,"Backups/Fen/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Fen save");
    }
    [MenuItem("Tools/Nightjar/Review Fen")]
    static void ReviewFn(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=FnScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};k.WetLayout();k.WetRows();
        foreach(var line in File.ReadAllLines(BlOut+"/Bearings.tsv")){
            var pair=line.Split('\t');
            var pts=pair[1].Split(' ').Select(t=>{
                var a=t.Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                return P(a[0],a[1],a[2]);
            }).ToArray();k.routes.Add((pair[0],pts));
        }
        k.routes.Add(("Menders",new[]{P(486,130,-1332),P(491,128,-1327),P(491,128,-1316)}));
        k.routes.Add(("Nursery",new[]{P(621,115,-1061),P(621,115,-1054)}));
        k.GalleryHh(false);
        for(int i=0;i<10;i++){
            Vector3 At(float x,float z)=>HhBase(i)+P(x,.035f,HhSign(i)*z);
            k.routes.Add(("Window "+i,new[]{At(0,4),At(0,8),At(0,11.07f)}));
            k.routes.Add(("Work "+i,new[]{At(0,7.99f),At(1.04f,8.2f)}));
            k.routes.Add(("Rest "+i,new[]{At(0,7.92f),At(-1.23f,8.14f)}));
        }
        for(int i=0;i<8;i++){
            Vector3 At(float x,float z)=>HhCounter(i)+P(x,.035f,(i<4?1:-1)*z);
            k.routes.Add(("Shop "+i,new[]{At(0,3),At(.99f,5.83f),At(.99f,9.31f),At(-1,9.31f),At(-1,5.83f),At(0,3)}));
        }
        k.JettiesFn(false);k.WetTrials(FnOut);
        var models=GameObject.Find("/"+FnRoot).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(FnOut+"/Inventory.txt",models.Select(f=>f.sharedMesh.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        PhotosFn(FnOut+"/After");
    }
 }
}
