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
    [MenuItem("Tools/Nightjar/Prepare Slings")]
    static void PrepareLace(){
        const string path=SlingsDir+"/KeelLace";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelLace))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Lace missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Slings snapshot")]
    static void SaveSlings(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=SlingsScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/The Menders Loft"))return;
        Directory.CreateDirectory("Backups/Slings");File.Copy(SlingsScene,"Backups/Slings/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Slings save failed");
    }
    [MenuItem("Tools/Nightjar/Build Slings")]
    static void MakeSlings(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=LanternScene&&s.path!=SlingsScene))
            throw new Exception("Open saved Lantern or Slings");
        Directory.CreateDirectory(SlingsOut);
        if(!File.Exists(SlingsScene)&&!AssetDatabase.CopyAsset(LanternScene,SlingsScene))throw new Exception("Could not copy Lantern");
        if(s.path!=SlingsScene)s=EditorSceneManager.OpenScene(SlingsScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/The Menders Loft");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("The Menders Loft").transform,seaLine=GaleLine()};
        k.Cradles();k.MendWays();k.LaceGallery();k.ShellEnds();k.PatternRoom();k.DrawTackle();k.LoftLight();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Slings material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Slings meshes, {tris} triangles");
        File.WriteAllLines(SlingsOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Slings save failed");
        k.GaleChecks(SlingsOut);k.LoftAudit();
    }
    [MenuItem("Tools/Nightjar/Photograph Slings")]
    static void SlingsPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==SlingsScene)
            CaptureDistrict(SlingsOut,new Keelhouse().SlingsShots);
    }
 }
}
