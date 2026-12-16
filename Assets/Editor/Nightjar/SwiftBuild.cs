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
    static void PrepareSwiftTiles(){
        for(int k=0;k<8;k++){
            var path=SwiftDir+"/"+skinKeys[k]+".jpg";
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            if(!importer)throw new Exception(path);
            if(importer.anisoLevel==8&&importer.mipmapEnabled&&importer.sRGBTexture==(k!=3))continue;
            importer.mipmapEnabled=true;importer.maxTextureSize=2048;importer.anisoLevel=8;
            importer.filterMode=FilterMode.Trilinear;importer.sRGBTexture=k!=3;
            importer.textureCompression=TextureImporterCompression.CompressedHQ;
            importer.wrapMode=TextureWrapMode.Repeat;
            if(k==3||k==4||k==5)importer.wrapModeV=TextureWrapMode.Mirror;
            importer.SaveAndReimport();
        }
    }
    [MenuItem("Tools/Nightjar/Build Swifts")]
    static void MakeSwift(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=MangroveScene&&s.path!=SwiftScene))throw new Exception("Open a saved Wood or Swifts");
        PrepareSwiftTiles();
        if(s.path==MangroveScene)SkinViews(SwiftOut+"/Before");
        if(!File.Exists(SwiftScene)&&!AssetDatabase.CopyAsset(MangroveScene,SwiftScene))throw new Exception("Copy Wood");
        if(s.path!=SwiftScene)s=EditorSceneManager.OpenScene(SwiftScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+SwiftRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,MangroveDir,SwiftDir);SkinInstall(s);
        var k=new Keelhouse{root=new GameObject(SwiftRoot).transform};
        k.SwiftDeck();k.SwiftNests();k.SwiftTea();k.SwiftDepth();k.CastHouse();
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g||g.vertexCount==0)throw new Exception(r.name);
            int n=ReachCount(g);total+=n;report.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        report.Add($"{report.Count} meshes, {total} triangles");File.WriteAllLines(SwiftOut+"/Materials.txt",report);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Swifts save");
        ViewSwift();
    }
    [MenuItem("Tools/Nightjar/Review Swifts")]
    static void ViewSwift(){
        var s=SceneManager.GetActiveScene();if(s.path!=SwiftScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};k.SwiftWalk();k.GrovesWalk();k.MarketRetest();k.GaleChecks(SwiftOut);
        SwiftInventory(SwiftOut+"/Materials after.tsv");CrustViews(CrustOut+"/After");
        string dir=SwiftOut+"/After";SwiftPairs(dir);SkinViews(dir);
        CaptureDistrict(dir,shot=>{
            void A(string name,float x,float z,float y,float tx,float tz,float ty,float f=66)=>shot(name,SW(x,z,y),SW(tx,tz,ty),f);
            A("16 From the tea shop",6.23f,.23f,1.62f,-3,1.02f,1.53f);
            A("17 Mouths",-9.7f,-1.24f,1.67f,-4,2.4f,1.88f);
            A("18 In the nest",-4.02f,1.42f,1.54f,-4,6.03f,1.39f,71);
            A("19 From bed",-7.97f,5.22f,5.06f,-8,-.3f,5.37f);
            A("20 Tea",5.1f,-.73f,1.71f,5.4f,5,1.24f,73);
            A("21 Cups",5.36f,4.29f,1.61f,6.78f,6.07f,1.24f,61);
            A("22 Laundry",-15.52f,10.24f,5.45f,-16.5f,2.1f,5.13f);
            A("23 West",-15.6f,.35f,5.43f,-2,1.3f,5.3f);
            A("24 Stove",6.46f,.36f,1.58f,7.6f,2.28f,1.12f);
            A("25 Under the awning",8.24f,.1f,1.76f,4.6f,5,2.11f);
            A("26 Upper door",-.06f,.47f,5.41f,.37f,6.6f,5.21f);
            A("27 Rest",-3.72f,3.86f,1.28f,-4.21f,5.5f,.74f,51);
            A("28 Landing",15.27f,.05f,1.66f,4.77f,2,2.83f);
        });
    }
    [MenuItem("Tools/Nightjar/Save Swifts")]
    static void SwiftSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=SwiftScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Swifts");
        File.Copy(SwiftScene,"Backups/Swifts/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Swifts save");
    }
 }
}
