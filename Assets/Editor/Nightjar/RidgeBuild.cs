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
    [MenuItem("Tools/Nightjar/Prepare Ridge")]
    static void PreparePotence(){
        const string path=RidgeDir+"/KeelPotence";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelPotence))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Potence missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Ridge snapshot")]
    static void SaveRidge(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=RidgeScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/The Return Post"))return;
        Directory.CreateDirectory("Backups/Ridge");File.Copy(RidgeScene,"Backups/Ridge/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Ridge save failed");
    }
    [MenuItem("Tools/Nightjar/Build Ridge")]
    static void MakeRidge(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=SlingsScene&&s.path!=RidgeScene))
            throw new Exception("Open saved Slings or Ridge");
        Directory.CreateDirectory(RidgeOut);
        if(!File.Exists(RidgeScene)&&!AssetDatabase.CopyAsset(SlingsScene,RidgeScene))throw new Exception("Could not copy Slings");
        if(s.path!=RidgeScene)s=EditorSceneManager.OpenScene(RidgeScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/The Return Post");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("The Return Post").transform,seaLine=GaleLine()};
        k.PostWays();k.PostShell();k.PostFurniture();k.SoundingTable();k.WeatherDeck();k.PostBirds();k.PostEngine();k.PostLight();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Ridge material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Ridge meshes, {tris} triangles");
        File.WriteAllLines(RidgeOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Ridge save failed");
        k.GaleChecks(RidgeOut);k.PostAudit();
    }
    [MenuItem("Tools/Nightjar/Photograph Ridge")]
    static void RidgePhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==RidgeScene)
            CaptureDistrict(RidgeOut,new Keelhouse().RidgeShots);
    }
 }
}
