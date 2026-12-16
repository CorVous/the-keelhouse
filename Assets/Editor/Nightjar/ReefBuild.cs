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
    const string ReefScene="Assets/Scenes/Keelhouse Reef.unity",ReefDir=Dir+"/Reef",ReefOut=Out+"/Reef";
    [MenuItem("Tools/Nightjar/Prepare hearth")]
    static void PrepareHearth(){
        const string path=ReefDir+"/KeelKettle";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelKettle))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Kettle tackle missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Reef snapshot")]
    static void SaveReef(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ReefScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/Last Fire"))return;
        Directory.CreateDirectory("Backups/Reef");File.Copy(ReefScene,"Backups/Reef/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Reef save failed");
    }
    [MenuItem("Tools/Nightjar/Build Reef")]
    static void MakeReef(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=NorthScene&&s.path!=ReefScene))
            throw new Exception("Open saved North or Reef");
        Directory.CreateDirectory(ReefOut);
        if(!File.Exists(ReefScene)&&!AssetDatabase.CopyAsset(NorthScene,ReefScene))throw new Exception("Could not copy North");
        if(s.path!=ReefScene)s=EditorSceneManager.OpenScene(ReefScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/Last Fire");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("Last Fire").transform,seaLine=GaleLine()};
        k.ReefShell();k.ReefFrames();k.HearthWays();k.TideSteps();k.Divers();k.BlackKettle();k.ReefSun();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Reef material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Reef meshes, {tris} triangles");
        File.WriteAllLines(ReefOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Reef save failed");
        k.GaleChecks(ReefOut);k.ReefSurvey();
    }
    [MenuItem("Tools/Nightjar/Photograph Reef")]
    static void ReefPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==ReefScene)
            CaptureDistrict(ReefOut,new Keelhouse().ReefShots);
    }
 }
}
