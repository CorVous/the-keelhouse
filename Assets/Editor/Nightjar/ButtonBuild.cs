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
    static void ButtonWalks(){
        var k=new Keelhouse{seaLine=GaleLine()};
        foreach(int s in sides){
            float x=s*3.8f;
            k.routes.Add(("Lane "+s,new[]{BW(x,0),BW(x,2.09f),BP(x,4.49f),BP(x,6.07f)}));
            k.routes.Add(("Press "+s,new[]{BP(x,5.06f),BP(s*2.6f,5.06f),BP(s*2.6f,6.96f),BP(0,6.96f),BP(0,6.6f)}));
        }
        k.routes.Add(("Threshold",new[]{BP(-3.8f,6.9f),BP(3.8f,6.9f)}));
        k.routes.Add(("Dry goods",new[]{BP(3.8f,6.91f),BP(3.8f,9.85f),BP(-1.63f,9.85f),BP(-1.63f,7.12f)}));
        k.routes.Add(("Behind the cupboard",new[]{BP(-3.84f,6.3f),BP(-3.84f,9.58f)}));
        k.routes.Add(("Pearl screen",new[]{BP(4.35f,5.32f),BP(4.35f,10.02f)}));
        k.routes.Add(("Mirror model",new[]{BP(0,7),BP(0,8.37f),BP(-1.93f,8.37f)}));
        k.routes.Add(("West Lock uninterrupted",new[]{BW(35,0),BW(-35,0)}));
        k.routes.Add(("West Lock to orchard",new[]{SunRoad-X*5.14f,pierStart,LCit(82,4),LCit(69,4),LCit(5,4)}));
        k.GaleChecks(ButtonOut);
    }
    static void ButtonPhotos(){
        var dir=ButtonOut+"/After";Directory.CreateDirectory(dir);
        ButtonMatched(dir);
        CaptureDistrict(dir,shot=>{
            void F(string name,float x,float z,float h,float a,float b,float y,float fov=61)=>shot(name,BP(x,z,h),BP(a,b,y),fov);
            F("07 Counter",2.77f,4.85f,1.56f,.121f,5.57f,1.24f,57);
            F("08 Press",1.07f,4.68f,1.55f,.442f,5.62f,1.37f,56);
            F("09 Cut stock",1.52f,4.982f,1.465f,1.23f,5.547f,.952f,53);
            F("10 Needle card",-.54f,4.85f,1.351f,-1.094f,5.513f,1.167f,48);
            F("11 Hook",-2.64f,4.06f,1.51f,-1.81f,5.43f,1.36f,64);
            F("12 Pearl light",-.83f,7.054f,1.63f,4.63f,8.12f,1.12f,51);
            F("13 Window",4.18f,6.53f,1.581f,5.09f,7.32f,1.652f,56);
            F("14 Tea",-4.72f,8.19f,1.29f,-12.4f,11.5f,3.45f,77);
            F("15 Skylight",3.49f,7.62f,1.55f,.5f,11.15f,1.63f,67);
            F("16 Looking back",-1.693f,9.8f,1.62f,1.6f,5.312f,1.39f,71);
            F("17 Hidden seat",-3.702f,6.261f,1.53f,-4.2f,8.21f,1.16f,67);
            F("18 Seam",-3.4f,6.9f,1.58f,3.81f,7.44f,1.32f,60);
            F("19 Upper deck",-1.73f,8.33f,1.598f,-2.563f,8.36f,1.527f,44);
            F("20 Landing",3.83f,2.83f,1.44f,-.42f,7.22f,1.63f,73);
        });
    }
    [MenuItem("Tools/Nightjar/Review Buttons")]
    static void ReviewButtons(){
        var s=SceneManager.GetActiveScene();if(s.path!=ButtonScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();ButtonWalks();ButtonPhotos();
    }
    [MenuItem("Tools/Nightjar/Build Buttons")]
    static void MakeButtons(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=ReachScene&&s.path!=ButtonScene))throw new Exception("Open a clean Reach or Buttons");
        if(!AssetDatabase.IsValidFolder(ButtonDir))AssetDatabase.CreateFolder(Dir,"Buttons");
        if(!File.Exists(ButtonScene)&&!AssetDatabase.CopyAsset(ReachScene,ButtonScene))throw new Exception("Copy Reach");
        if(s.path!=ButtonScene)s=EditorSceneManager.OpenScene(ButtonScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+ButtonRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,ReachDir,ButtonDir);
        var k=new Keelhouse{root=new GameObject(ButtonRoot).transform};
        k.ButtonLandings();k.ButtonRoof();k.ButtonWindow();k.ButtonCounter();k.ButtonCabinet();k.ButtonLight();k.BenchLight();k.ButtonDistance();
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>().Where(v=>v.transform.parent==k.root)){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g||g.vertexCount==0)throw new Exception(r.name);
            int n=ReachCount(g);total+=n;report.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        report.Add($"{report.Count} meshes, {total} triangles");File.WriteAllLines(ButtonOut+"/Materials.txt",report);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Buttons save");
        ReviewButtons();
    }
    [MenuItem("Tools/Nightjar/Save Buttons")]
    static void SaveButtons(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ButtonScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);
        Directory.CreateDirectory("Backups/Buttons");
        File.Copy(ButtonScene,"Backups/Buttons/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Buttons save");
    }
 }
}
