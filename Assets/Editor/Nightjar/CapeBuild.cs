using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UdonSharpEditor;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string CapeScene="Assets/Scenes/Keelhouse Cape.unity",CapeDir=Dir+"/Cape",CapeOut=Out+"/Cape";
    // Looking seaward, positive x is to port. s increases down the ramp.
    static Vector3 CP(float x,float s,float h=0)=>P(1160+x,50.8f+h,-3417-s);
    static Vector3 Slip(float x,float s,float h=0)=>CP(x,s,h-.22f*(s-22));
    static Vector3 Horn(float x)=>CP(x,0,57-50.8f+(x-40)*.1f);
    [MenuItem("Tools/Nightjar/Prepare muster")]
    static void PrepareMuster(){
        const string path=CapeDir+"/CapeCall";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(CapeCall))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Cape script missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Cape snapshot")]
    static void SaveCape(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=CapeScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("Cape"))return;
        Directory.CreateDirectory("Backups/Cape");File.Copy(CapeScene,"Backups/Cape/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Cape save failed");
    }
    [MenuItem("Tools/Nightjar/Build Cape")]
    static void MakeCape(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=DraftScene&&s.path!=CapeScene))
            throw new Exception("Open saved Draft or Cape");
        Directory.CreateDirectory(CapeOut);
        if(!File.Exists(CapeScene)&&!AssetDatabase.CopyAsset(DraftScene,CapeScene))throw new Exception("Could not copy Draft");
        if(s.path!=CapeScene)s=EditorSceneManager.OpenScene(CapeScene,OpenSceneMode.Single);
        var previous=GameObject.Find("Cape");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("Cape").transform,seaLine=GaleLine()};
        k.CapeHead();k.Ways();k.Recovery();k.GreenBoat();k.PortRoom();k.Arms();k.Halyard();k.CapeSun();
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Cape material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Cape meshes, {tris} triangles");
        File.WriteAllLines(CapeOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Cape save failed");
        k.GaleChecks(CapeOut);k.CapeSurvey();
    }
    [MenuItem("Tools/Nightjar/Photograph Cape")]
    static void CapePhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==CapeScene)
            CaptureDistrict(CapeOut,new Keelhouse().CapeShots);
    }
 }
}
