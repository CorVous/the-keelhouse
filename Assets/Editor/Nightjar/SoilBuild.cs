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
    static Material MaterialMud(){
        var shader=Shader.Find("Nightjar/First Soil");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Soil shader");
        string path=MudDir+"/Silt and fired copper.mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;m.mainTexture=SurfaceMap(0);
        void Layer(string key,string rel){
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+rel+".jpg");
            if(!tex)throw new Exception(rel);
            m.SetTexture(key,tex);
        }
        Layer("_Linen","Rain Comb/leafy_grass_diff_2k");Layer("_Stone","Rain Comb/concrete_moss_diff_2k");
        Layer("_Bronze","Swifts/Bronze");Layer("_Salt","Swifts/Salt");
        EditorUtility.SetDirty(m);return m;
    }
    [MenuItem("Tools/Nightjar/Build Soil")]
    static void BuildMud(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=DwScene&&s.path!=MudScene))
            throw new Exception("Saved Dew or Soil required");
        if(!File.Exists(MudOut+"/Before/08 Low quay.jpg"))throw new Exception("Capture the survey first");
        if(!AssetDatabase.IsValidFolder(MudDir))AssetDatabase.CreateFolder(Dir,"Soil");
        var surface=MaterialMud();
        if(!File.Exists(MudScene)&&!AssetDatabase.CopyAsset(DwScene,MudScene))throw new Exception("Copy Dew");
        if(s.path!=MudScene)s=EditorSceneManager.OpenScene(MudScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+MudName);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,DwDir,MudDir,32);
        var k=new Keelhouse{root=new GameObject(MudName).transform,mudSkin=surface};
        k.Quays(true);k.SoilWalk(true);
        k.MudWorks();
        var sun=k.SunField(MudDir+"/Daylight.asset",2048,2048,-638,618,144,144,-3,22);
        surface.SetTexture("_Field",sun);EditorUtility.SetDirty(surface);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Soil save");
        ReviewMud();
    }
    [MenuItem("Tools/Nightjar/Save Soil")]
    static void SaveMud(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MudScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Soil");
        File.Copy(MudScene,"Backups/Soil/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Soil save");
    }
    [MenuItem("Tools/Nightjar/Review Soil")]
    static void ReviewMud(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MudScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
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
        k.JettiesFn(false);k.PathsDw(false);k.SoilWalk(false);k.MudVisit();k.WetTrials(MudOut);
        var models=GameObject.Find("/"+MudName).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(MudOut+"/Inventory.txt",models.Select(f=>f.sharedMesh.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        RescueMud();SoilPair(MudOut+"/After");MudViews();ForestPairMud();
    }
    partial void MudWorks();
    partial void MudVisit();
    static partial void MudViews();
 }
}
