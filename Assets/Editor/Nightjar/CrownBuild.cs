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
    [MenuItem("Tools/Nightjar/Build Crown")]
    static void CrownInstall(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=LayScene&&s.path!=PlanScene))throw new Exception("Open clean Splice or Crown");
        Directory.CreateDirectory(PlanOut);
        if(!File.Exists(PlanScene)&&!AssetDatabase.CopyAsset(LayScene,PlanScene))throw new Exception("Could not copy Splice");
        if(s.path!=PlanScene)s=EditorSceneManager.OpenScene(PlanScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/"+PlanRoot);
        if(previous)Object.DestroyImmediate(previous);
        ForkSurfaceMaps(s,LayDir,PlanDir);
        var k=new Keelhouse{root=new GameObject(PlanRoot).transform,seaLine=GaleLine()};
        k.ChartStops();k.CrownTable();k.CrownPorch();
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g)throw new Exception(r.name);
            int n=g.triangles.Length/3;total+=n;report.Add(r.name+" | "+n+" | "+m.name);
        }
        report.Add($"{report.Count} meshes, {total} triangles");
        File.WriteAllLines(PlanOut+"/Materials.txt",report);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Could not save Crown");
        k.GaleChecks(PlanOut);CrownPhotos();
    }
    [MenuItem("Tools/Nightjar/Save Crown")]
    static void CrownSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=PlanScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/"+PlanRoot))return;
        Directory.CreateDirectory("Backups/Crown");File.Copy(PlanScene,"Backups/Crown/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
    }
    [MenuItem("Tools/Nightjar/See Crown")]
    static void CrownPhotos(){
        if(SceneManager.GetActiveScene().path!=PlanScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory(PlanOut+"/Stops");
        CaptureDistrict(PlanOut,shot=>{
            var a=TableOrigin;
            Vector3 T(float x,float y,float z)=>a+P(x,y,z);
            shot("01 Crown",T(-3.4f,1.64f,-3.82f),T(0,1.1f,.2f),46);
            shot("02 Intake",T(-1.77f,2.15f,3.34f),T(0,1.06f,1.23f),49);
            shot("03 Gate",T(.25f,1.41f,-3.52f),T(.06f,.88f,-1.53f),52);
            shot("04 Inside",T(-1.59f,1.78f,.24f),T(.03f,.82f,0),43);
            shot("05 Shell",T(3.78f,2.49f,.33f),T(0,1,.05f),49);
            shot("06 Roof",T(.05f,4.82f,-3.04f),T(0,.95f,0),64);
            shot("07 Exchange",T(-12,1.68f,-5.4f),T(2,1.15f,-1.6f),59);
            shot("08 Road",T(6.3f,1.61f,-5.35f),T(-1,1.4f,-.51f),55);
            shot("09 Salt",T(16,1.68f,-5.4f),T(0,1.8f,0),47);
            shot("10 Waiting",T(-3.74f,1.36f,.12f),T(.41f,1.61f,.16f),69);
            shot("11 Overhead",T(-2.3f,1.38f,2.4f),T(0,4.35f,-.68f),86);
            shot("12 Crossing",T(-5.4f,1.63f,-13.65f),T(0,1.95f,.1f),54);
            shot("13 Town",T(-1.19f,1.5f,.07f),Mini(P(19,7,18)),27);
            int i=0;
            foreach(var line in ChartLines())foreach(var stop in line.stops){
                var p=stop.platform;var front=Z*stop.access;
                var name="Stops/"+(++i).ToString("D2")+" "+line.name+" "+stop.name;
                shot(name,p-front*6.02f+Y*1.65f,p-front*8.39f+Y*1.71f,43);
                shot(name+" card",p+front*7.29f+X*stop.access*2.21f+Y*1.57f,p+front*5.83f+X*stop.access*2.21f+Y*1.44f,42);
                if(stop.name=="LOCKWATER"||stop.name=="RIDGE"||stop.name=="BELL"){
                    shot(stop.name+" entrance",p+front*9.05f+Y*1.58f,p+X*.92f+Y*1.52f,64);
                    shot(stop.name+" waiting",p-front*3.81f+X*.36f+Y*1.63f,p-front*8.36f+Y*1.54f,53);
                }
            }
        });
    }
 }
}
