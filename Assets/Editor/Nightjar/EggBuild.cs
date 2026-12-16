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
    [MenuItem("Tools/Nightjar/Build Sieve")]
    static void EggBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=SrScene&&s.path!=EggScene))throw new Exception("Saved Wash or Sieve required");
        if(!File.Exists(EggOut+"/Before/01 From the compass.jpg"))throw new Exception("Survey Sieve first");
        if(!AssetDatabase.IsValidFolder(EggDir))AssetDatabase.CreateFolder(Dir,"LastPond");
        if(!File.Exists(EggScene)&&!AssetDatabase.CopyAsset(SrScene,EggScene))throw new Exception("Copy Wash");
        if(s.path!=EggScene)s=EditorSceneManager.OpenScene(EggScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+EggName);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,SrDir,EggDir,32);
        string path=EggDir+"/Scrape.mat";
        var shader=Shader.Find("Nightjar/Egg Sieve");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Sieve shader");
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(AssetDatabase.LoadAssetAtPath<Material>(SrDir+"/Washed linen.mat"));AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var k=new Keelhouse{root=new GameObject(EggName).transform,srCoat=m};
        EggRetrofit(true);
        k.EggWalk(true);k.EggBeach();k.EggTable();
        var field=k.SunField(EggDir+"/Mist.asset",1024,1024,-1009,-1782,26,21,960,8);
        m.SetTexture("_Field",field);EditorUtility.SetDirty(m);
        PatchBoardGrain(s,EggDir);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Sieve");
        EggReview();
    }
    [MenuItem("Tools/Nightjar/Save Sieve")]
    static void EggSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=EggScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(EggScene,"Library/NightjarReview/Sieve "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Sieve");
    }
    [MenuItem("Tools/Nightjar/Review Sieve")]
    static void EggReview(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=EggScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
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
        k.JettiesFn(false);k.PathsDw(false);k.SoilWalk(false);k.MudVisit();k.SrWays(false);k.SrRoom(false);k.EggWalk(false);k.WetTrials(EggOut);
        var models=GameObject.Find("/"+EggName).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(EggOut+"/Inventory.txt",models.Select(f=>f.sharedMesh.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        EggViews(EggOut+"/After");
    }
 }
}
