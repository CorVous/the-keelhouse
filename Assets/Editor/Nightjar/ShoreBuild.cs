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
    const float PierZ=3212,well=-8.7f;
    static Vector3 Atoll(float x,float z,float y=well)=>P(530+x,y,PierZ+z);
    static readonly Color wineSea=H("813D30"),verdSea=H("286065"),sunSea=H("F9A654"),inkSea=H("193438"),seaIvory=H("EFE3C8");
    [MenuItem("Tools/Nightjar/Save Shore snapshot")]
    static void SaveShore(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ShoreScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/The Visitors Book"))return;
        Directory.CreateDirectory("Backups/Shore");File.Copy(ShoreScene,"Backups/Shore/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Shore save failed");
    }
    readonly Dictionary<int,Material> littoral=new Dictionary<int,Material>();
    Material ShoreMat(int i){
        if(littoral.TryGetValue(i,out var m))return m;
        var shader=Shader.Find(i==6||i==7?"Nightjar/Wet pane":"Nightjar/Forewater");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check sea face shader "+i);
        string file=ShoreDir+"/"+new[]{"Plank","Bronze","Stone","Coral","Mobula","Cleaner","Sea","Pane","Slate","Marks","Shoal"}[i]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,file);}
        m.shader=shader;
        if(i==6||i==7){m.SetFloat("_SeaDepth",i==6?1:0);m.renderQueue=i==6?2900:3020;}
        var t=i==0?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+(i==1?"blue_metal_plate":i==8?"seaworn_sandstone_brick":"white_plaster_02")+"_diff_2k.jpg");
        if(!t)throw new Exception(file);
        m.mainTexture=t;m.SetFloat("_Kind",i);
        m.SetVector("_Scale",i==0?new Vector4(2.4f,2.72f,.65f,.059f):i==1?new Vector4(3.17f,10.61f,.59f,.38f):i==8?new Vector4(6.28f,4.42f,.8f,.042f):new Vector4(i==3?.39f:3.87f,1.84f,.52f,.065f));
        EditorUtility.SetDirty(m);littoral.Add(i,m);return m;
    }
    GameObject ShorePart(string label,int i,bool solid=false){
        if(verts.Count==0)throw new Exception(label+" empty");
        return Mount(root,WorksMesh("Forewater "+label),ShoreMat(i),Vector3.zero,solid);
    }
    [MenuItem("Tools/Nightjar/Build Shore")]
    static void BuildShore(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=RidgeScene&&s.path!=ShoreScene))
            throw new Exception("Open saved Ridge or Shore");
        Directory.CreateDirectory(ShoreOut);
        if(!File.Exists(ShoreScene)&&!AssetDatabase.CopyAsset(RidgeScene,ShoreScene))throw new Exception("Could not copy Ridge");
        if(s.path!=ShoreScene)s=EditorSceneManager.OpenScene(ShoreScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/The Visitors Book");
        if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("The Visitors Book").transform,seaLine=GaleLine()};
        k.Forewater();k.Shelters();k.CaissonFloor();k.VisitorsBook();k.ReefGarden();k.Mobula();k.WindowSeats();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Shore material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Shore meshes, {tris} triangles");File.WriteAllLines(ShoreOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Shore save failed");
        k.GaleChecks(ShoreOut);ShorePhotos();
    }
    [MenuItem("Tools/Nightjar/Photograph Shore")]
    static void ShorePhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==ShoreScene)
            CaptureDistrict(ShoreOut,ShoreShots);
    }
 }
}
