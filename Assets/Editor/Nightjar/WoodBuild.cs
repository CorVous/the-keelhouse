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
    static void WoodTests(){
        var k=new Keelhouse{seaLine=GaleLine()};
        k.GrovesWalk();k.GaleChecks(MangroveOut);
    }
    static void WoodPhotos(){
        var dir=MangroveOut+"/After";Directory.CreateDirectory(dir);
        WoodPairs(dir);
        CaptureDistrict(dir,shot=>{
            void F(string n,float x,float z,float y,float a,float b,float d,float f=65)=>shot(n,MW(x,z,y),MW(a,b,d),f);
            F("09 Sunken garden",-8,-16,2.22f,-11,-5.6f,3.45f);
            F("10 First roots",8.66f,12.58f,2.24f,12,2,3.21f,66);
            F("11 Mooring knots",2.03f,.43f,2.23f,2.06f,1.23f,1.77f,48);
            F("12 The carrier",8.88f,-14.18f,2.21f,-.47f,-1.2f,4.3f,68);
            F("13 The strap",6.74f,-2.55f,2.16f,3.86f,-2.094f,1.39f,51);
            F("14 The bark",-9.88f,-1.76f,1.61f,-12.16f,-3.18f,1.92f,55);
            F("15 Belly",7.48f,-.11f,2.18f,1.47f,.3f,2.66f);
            F("16 Trolley",18,-6.5f,21.57f,5.71f,-5.1f,18.2f,57);
            F("17 West gate",RoadW(54)-4,54,21.62f,12,54,20.11f);
            F("18 Low gallery",-7.99f,14.74f,2.24f,-8,2,3.19f);
            F("19 Hide",-20.9f,19.64f,2.19f,-19.58f,25.39f,1.76f,64);
            F("20 Upper walk",18,49,21.63f,16,2,19.33f,67);
            F("21 Return",18,-33.34f,21.62f,-.8f,-1.6f,4.12f,55);
            F("22 Promenade",7.962f,-16.28f,2.19f,8,4,4.6f);
            F("23 Shell bench",-8.49f,-28,2.26f,.42f,-26,1.36f);
            F("24 Crossing",-1,-39,2.22f,4,-21,5.73f,72);
            F("25 At the sill",1,.2f,2.92f,-2.32f,-.15f,4.33f,71);
            F("26 South head",RoadW(-59)-5,-59,21.6f,25,-55,15.8f);
            F("27 Low tide",-.1f,21,1.27f,1.98f,.6f,5.31f);
            F("29 The tide reader",-19.68f,22.72f,2.22f,-19.66f,25.33f,1.84f,33);
            var mussels=JsonUtility.FromJson<Vector3>(File.ReadAllText(MangroveOut+"/Colony.json"));
            shot("30 Blue mussels",GroveOrigin+mussels+P(1.08f,.282f,-.234f),GroveOrigin+mussels,46);
            F("31 The last turn",-20,15.16f,2.21f,-20,21,1.74f,69);
            F("28 Trial",-.49f,47,27,1,-7,4.11f,52);
        });
    }
    [MenuItem("Tools/Nightjar/Review Wood")]
    static void ReviewWood(){
        var s=SceneManager.GetActiveScene();if(s.path!=MangroveScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();WoodTests();WoodPhotos();
    }
    [MenuItem("Tools/Nightjar/Build Wood")]
    static void MakeWood(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=ButtonScene&&s.path!=MangroveScene))throw new Exception("Open a clean Buttons or Wood");
        if(!AssetDatabase.IsValidFolder(MangroveDir))AssetDatabase.CreateFolder(Dir,"Wood");
        if(!File.Exists(MangroveScene)&&!AssetDatabase.CopyAsset(ButtonScene,MangroveScene))throw new Exception("Copy Buttons");
        if(s.path!=MangroveScene)s=EditorSceneManager.OpenScene(MangroveScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+MangroveRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,ButtonDir,MangroveDir);
        var k=new Keelhouse{root=new GameObject(MangroveRoot).transform};
        k.Quays();k.WalkingHull();k.ShoreBanks();k.ClaspW();k.WalkingGrove();k.EgretBlind();k.MusselBeds();k.MangroveSky();k.WoodDistance();
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>().Where(v=>v.transform.parent==k.root)){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g||g.vertexCount==0)throw new Exception(r.name);
            int n=ReachCount(g);total+=n;report.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        report.Add($"{report.Count} meshes, {total} triangles");File.WriteAllLines(MangroveOut+"/Materials.txt",report);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Wood save");
        ReviewWood();
    }
    [MenuItem("Tools/Nightjar/Save Wood")]
    static void SaveWood(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MangroveScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);
        Directory.CreateDirectory("Backups/Wood");
        File.Copy(MangroveScene,"Backups/Wood/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Wood save");
    }
 }
}
