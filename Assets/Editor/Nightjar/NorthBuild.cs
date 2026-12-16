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
    const string NorthScene="Assets/Scenes/Keelhouse North.unity",NorthDir=Dir+"/North",NorthOut=Out+"/North";
    const float brine=-.608f;
    static readonly float northX=SeaAxis(2846);
    static Vector3 Wr(float x,float z,float y=-5)=>P(northX+x,y,2846+z);
    [MenuItem("Tools/Nightjar/Prepare wrack")]
    static void PrepareWrack(){
        const string path=NorthDir+"/KeelRake";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelRake))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Intake drive missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save North snapshot")]
    static void SaveNorth(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=NorthScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/Wrack Floor"))return;
        Directory.CreateDirectory("Backups/North");File.Copy(NorthScene,"Backups/North/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("North save failed");
    }
    [MenuItem("Tools/Nightjar/Build North")]
    static void MakeNorth(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=BellScene&&s.path!=NorthScene))
            throw new Exception("Open saved Bell or North");
        Directory.CreateDirectory(NorthOut);
        if(!File.Exists(NorthScene)&&!AssetDatabase.CopyAsset(BellScene,NorthScene))throw new Exception("Could not copy Bell");
        if(s.path!=NorthScene)s=EditorSceneManager.OpenScene(NorthScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/Wrack Floor");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("Wrack Floor").transform,seaLine=GaleLine()};
        k.WrackApproach();k.WrackPool();k.WrackForest();k.WrackRack();k.WrackRoof();k.WrackYard();k.WrackDetails();k.NorthSun();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("North material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} North meshes, {tris} triangles");
        File.WriteAllLines(NorthOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("North save failed");
        k.GaleChecks(NorthOut);k.NorthSurvey();
    }
    [MenuItem("Tools/Nightjar/Photograph North")]
    static void NorthPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==NorthScene)
            CaptureDistrict(NorthOut,new Keelhouse().NorthShots);
    }
 }
}
