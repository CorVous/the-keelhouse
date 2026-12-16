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
    const string PansScene="Assets/Scenes/Keelhouse Pans.unity",PansDir=Dir+"/Pans",PansOut=Out+"/Pans";
    [MenuItem("Tools/Nightjar/Prepare salt gear")]
    static void PrepareSaltGear(){
        const string path=PansDir+"/KeelDip";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelDip))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Chair hoist missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Pans snapshot")]
    static void SavePans(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=PansScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/The Spare Room"))return;
        Directory.CreateDirectory("Backups/Pans");File.Copy(PansScene,"Backups/Pans/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Pans save failed");
    }
    [MenuItem("Tools/Nightjar/Build Pans")]
    static void MakePans(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=HorizonScene&&s.path!=PansScene))
            throw new Exception("Open saved Horizon or Pans");
        Directory.CreateDirectory(PansOut);
        if(!File.Exists(PansScene)&&!AssetDatabase.CopyAsset(HorizonScene,PansScene))throw new Exception("Could not copy Horizon");
        if(s.path!=PansScene)s=EditorSceneManager.OpenScene(PansScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/The Spare Room");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("The Spare Room").transform,seaLine=GaleLine()};
        k.SaltConnection();k.SaltFoundation();k.SaltBarn();k.SaltItems();k.SaltTools();k.DippingChair();k.SaltLight();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Pans material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Pans meshes, {tris} triangles");
        File.WriteAllLines(PansOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Pans save failed");
        k.GaleChecks(PansOut);k.PansSurvey();
    }
    [MenuItem("Tools/Nightjar/Photograph Pans")]
    static void PansPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==PansScene)
            CaptureDistrict(PansOut,new Keelhouse().PansShots);
    }
 }
}
