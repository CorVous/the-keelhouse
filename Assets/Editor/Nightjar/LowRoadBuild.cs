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
    [MenuItem("Tools/Nightjar/Build Low Road")]
    static void MakeWet(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=TowScene&&s.path!=WetScene))
            throw new Exception("Open saved Tow or Low Road");
        Directory.CreateDirectory(WetOut);
        var k=new Keelhouse{seaLine=GaleLine()};k.WetLayout();k.WetRows();
        if(s.path==TowScene)k.WetLook(WetOut+"/Before");
        if(!File.Exists(WetScene)&&!AssetDatabase.CopyAsset(TowScene,WetScene))throw new Exception("Copy Tow");
        if(s.path!=WetScene)s=EditorSceneManager.OpenScene(WetScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+WetRoot);if(old)Object.DestroyImmediate(old);
        if(!AssetDatabase.IsValidFolder(WetDir))AssetDatabase.CreateFolder(Dir,"Low Road");
        ForkSurfaceMaps(s,TowDir,WetDir);
        k.root=new GameObject(WetRoot).transform;
        k.WetFinish();k.WetBreaks();k.WetBed();
        foreach(var gate in k.wetGates)k.WetLadder(gate);
        k.WetLocker();k.WetFittings();
        var light=k.SunField(WetDir+"/Late sun.asset",2048,2048,-315,2960,90,128,-3,10);
        k.wetSurface.SetTexture("_Field",light);EditorUtility.SetDirty(k.wetSurface);
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception(r.name);
            var uv=new List<Vector4>();mesh.GetUVs(3,uv);if(uv.Count!=mesh.vertexCount)throw new Exception("UV "+r.name);
            int n=ReachCount(mesh);total+=n;report.Add(r.name+" | "+n+" | "+(r.GetComponent<MeshCollider>()?"solid":"detail")+" | "+uv.Count(a=>a.w==41));
        }
        report.Add(report.Count+" meshes, "+total+" triangles");File.WriteAllLines(WetOut+"/Materials.txt",report);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Low Road save");
        ViewWet();
    }
    [MenuItem("Tools/Nightjar/Save Low Road")]
    static void SaveWetSnapshot(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=WetScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Low Road");
        File.Copy(WetScene,"Backups/Low Road/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Low Road save");
    }
    [MenuItem("Tools/Nightjar/Review Low Road")]
    static void ViewWet(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=WetScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};k.WetLayout();k.WetRows();k.WetTrials();k.WetLook(WetOut+"/After");
    }
    void WetLook(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            var g=wetGates[0];
            Vector3 V(float x,float z,float h)=>g.At(x,z,h);
            shot("01 Three rings",V(4.71f,5.7f,.255f),V(.4f,1.61f,1.04f),61);
            shot("02 Red ten",V(5.8f,7.72f,1.27f),FP(-3,0,4),66);
            shot("03 Ashore",V(.24f,7.98f,1.296f),V(0,1.62f,1.76f),67);
            shot("04 Blue cord",V(2.646f,3.13f,.78f),V(2.36f,1.802f,.58f),58);
            shot("05 Down",V(-.23f,.11f,g.p.y+1.62f),V(.04f,6.3f,-.29f),70);
            shot("06 From the fire",P(395,4.32f,-2852.74f),P(361,0,-2854),63);
            shot("07 Hull",WetSpan(9,.856f)+Y*1.62f,WetSpan(22,.86f)+Y*4,76);
            shot("08 Net",WetSpan(30,.266f)+Y*1.62f,WetSpan(42,.75f)+Y*1.92f,68);
            shot("09 Copper",WetSpan(35,.827f)+Y*1.62f,WL(2,2.1f,1.44f),69);
            shot("10 The landing",WL(-.1f,-7.68f,3.049f),WL(1.42f,2.87f,1.29f),64);
            shot("11 Line dry",WL(-2.58f,2.37f,1.62f),WL(4.6f,4.01f,1.31f),78);
            shot("12 Seaboots",WL(-1.24f,2.81f,.96f),WL(-1.85f,3.63f,.225f),55);
            shot("13 Sit",WL(2.9f,4.27f,1.31f),WL(4.83f,-3.7f,1.12f),74);
            shot("14 On the curve",WetSpan(56,.845f)+Y*1.62f,WetSpan(42,.86f)+Y*1.83f,72);
            shot("15 Long Pool",P(332,2.73f,-2944),P(428,23,-2942),76);
            var last=wetGates[2];
            shot("16 Twenty",last.At(-5,7.2f,1.29f),last.At(1,.9f,1.5f),67);
            shot("17 At water level",last.At(3.8f,4.51f,.32f),last.At(0,1.5f,1.1f),69);
            shot("18 Along the sill",P(315,65,-2896),P(364,0,-2896),75);
            shot("19 Return",P(370,2.73f,-2849),FP(-3,0,9),64);
            shot("20 The hollow",P(307,12,-2860),P(371,5,-2871),63);
        });
    }
 }
}
