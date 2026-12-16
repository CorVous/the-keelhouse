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
    [MenuItem("Tools/Nightjar/Build Market")]
    static void GillBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=PlanScene&&s.path!=GillScene))throw new Exception("Open a saved Crown or Market");
        Directory.CreateDirectory(GillOut);
        if(!File.Exists(GillScene)&&!AssetDatabase.CopyAsset(PlanScene,GillScene))throw new Exception("Could not copy Crown");
        if(s.path!=GillScene)s=EditorSceneManager.OpenScene(GillScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+GillRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,PlanDir,GillDir);
        var k=new Keelhouse{root=new GameObject(GillRoot).transform,seaLine=GaleLine()};
        k.GillWays();k.GillGrove();k.GillKitchen();k.GillSigns();k.GillPress();
        var tex=k.FloorContact(GM(-48,0),.806f,GillDir,"Market feet","Feet");
        k.GillRoads();
        foreach(var m in k.gillMats.Values){m.SetTexture("_Feet",tex);EditorUtility.SetDirty(m);}
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g)throw new Exception(r.name);
            int n=g.triangles.Length/3;total+=n;report.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        report.Add($"{report.Count} meshes, {total} triangles");File.WriteAllLines(GillOut+"/Materials.txt",report);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Market");
        k.GaleChecks(GillOut);GillShots();
    }
    [MenuItem("Tools/Nightjar/See Market")]
    static void GillShots(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=GillScene)return;
        GillBeforeViews(GillOut);
        CaptureDistrict(GillOut,shot=>{
            void F(string n,float x,float z,float h,float a,float b,float y,float fov=65)=>shot(n,GM(x,z,h),GM(a,b,y),fov);
            F("11 Supper",-44.62f,-9.9f,1.59f,-48.52f,-1.84f,1.61f,66);
            F("12 Steamers",-47.15f,-7.24f,1.62f,-48.67f,-5.37f,1.31f,56);
            F("13 Cook",-49.93f,-7.19f,1.74f,-48.79f,-4.56f,1.34f,69);
            F("14 Dinner",-44.03f,-5.64f,1.63f,-45.02f,-4.4f,.88f,51);
            F("15 Indigo",-46.29f,2.11f,1.65f,-49.11f,4.76f,1.61f,64);
            F("16 Press",-47.74f,3.77f,1.74f,-48.93f,4.55f,1.02f,60);
            F("17 Up",-44,-6.47f,1.57f,-49.34f,1.14f,4.84f,80);
            F("18 Day catch",-46.48f,8.5f,1.65f,-49.11f,11,1.19f,65);
            F("19 Back lane",-46,0,1.63f,-85,0,1.8f,64);
            F("20 Gallery",-81,0,1.62f,-116,0,1.76f,64);
            F("21 Cups",-107.66f,-4.72f,1.66f,-111,1.4f,2.55f,75);
            F("22 Samples",-108.2f,-1.66f,1.57f,-110,0,1.33f,43);
            F("23 Chamber",-110.21f,3.18f,1.5f,-113,0,12,86);
            F("24 Return",-44.32f,15.03f,1.62f,-50.2f,-5.54f,2.61f,60);
            F("25 View",-40.47f,3.78f,1.63f,46,81,10,64);
            F("26 Crossing",-120,148,12.72f,-302,142,18,66);
            F("27 Coast",-34,-21.71f,7.8f,-58,-.76f,5.2f,51);
            shot("28 Left",GillWalk(-318,0)+Y*1.64f,GillWalk(-243,0),68);
            shot("29 Above",GillWalk(-1024,1)+Y*1.64f,GillWalk(-916,1),71);
            shot("30 Curve",GillWalk(260,1)+P(78,29,-62),GillWalk(280,0)+Y*29,63);
            shot("31 Cutwater",GillWalk(-1786,0)+P(44,15,-97),GillWalk(-1775,0),57);
            shot("32 Road",MarketRoad(-698)+P(-2,1.61f,1.16f),GM(-39,-13),63);
        });
    }
 }
}
