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
    [MenuItem("Tools/Nightjar/Prepare Lantern")]
    static void PreparePageant(){
        const string path=LanternDir+"/KeelPageant";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelPageant))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Pageant missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Lantern snapshot")]
    static void SaveLantern(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LanternScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/The Long Fish"))return;
        Directory.CreateDirectory("Backups/Lantern");File.Copy(LanternScene,"Backups/Lantern/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Lantern save failed");
    }
    [MenuItem("Tools/Nightjar/Build Lantern")]
    static void MakeLantern(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=PansScene&&s.path!=LanternScene))
            throw new Exception("Open saved Pans or Lantern");
        Directory.CreateDirectory(LanternOut);
        if(!File.Exists(LanternScene)&&!AssetDatabase.CopyAsset(PansScene,LanternScene))throw new Exception("Could not copy Pans");
        if(s.path!=LanternScene)s=EditorSceneManager.OpenScene(LanternScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/The Long Fish");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("The Long Fish").transform,seaLine=GaleLine()};
        k.PlayhouseWays();k.PlayhouseSeats();k.PlayhouseScreen();k.PlayhouseWings();k.PlayhouseShow();k.PlayhouseLight();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Lantern material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Lantern meshes, {tris} triangles");
        File.WriteAllLines(LanternOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Lantern save failed");
        k.GaleChecks(LanternOut);k.StageAudit();
    }
    [MenuItem("Tools/Nightjar/Photograph Lantern")]
    static void LanternPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==LanternScene)
            CaptureDistrict(LanternOut,new Keelhouse().LanternShots);
    }
 }
}
