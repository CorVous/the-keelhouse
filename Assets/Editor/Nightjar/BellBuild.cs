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
    const string BellScene="Assets/Scenes/Keelhouse Bell.unity",BellDir=Dir+"/Bell",BellOut=Out+"/Bell";
    static Vector3 Found(float x,float z,float h=0)=>Shore(1748)+P(x,h,z);
    static readonly float[] pitchZ={-35,37,94,142}, flare={22,17,13.8f,10.1f}, rims={9.2f,12,14,16};
    static readonly string[] guild={"Tern","Skate","Gull","Ray"};
    static Vector3 Casting(int n)=>Found(93,pitchZ[n],rims[n]);
    static Vector3 TrialBell(int n)=>Found(53.4f+(n-1.5f)*1.37f,-64.71f,16.99f);
    static Vector3 ChimeHandle(int n)=>Found(90.13f,StrikeZ(n),1.18f);
    [MenuItem("Tools/Nightjar/Prepare foundry")]
    static void PrepareFoundry(){
        PrepareFoundryProgram(typeof(KeelChime));
        PrepareFoundryProgram(typeof(KeelEarshot));
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    static void PrepareFoundryProgram(Type type){
        string path=BellDir+"/"+type.Name;
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(type)&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Bell script missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
    }
    static void Earshot(Scene s){
        var go=GameObject.Find("/Earshot");
        var ear=go?go.GetComponent<KeelEarshot>():UdonSharpUndo.AddComponent<KeelEarshot>(new GameObject("Earshot"));
        if(!ear)throw new Exception("Unknown Earshot object");
        var loops=new List<AudioSource>();
        if(ear.sources!=null)foreach(var source in ear.sources)if(source)loops.Add(source);
        foreach(var obj in s.GetRootGameObjects())foreach(var sound in obj.GetComponentsInChildren<AudioSource>(true)){
            if(!sound.playOnAwake||!sound.loop||!sound.clip||sound.spatialBlend<.99f)continue;
            if(!loops.Contains(sound))loops.Add(sound);
            sound.playOnAwake=false;EditorUtility.SetDirty(sound);
        }
        ear.sources=loops.ToArray();ear.enterSquared=new float[loops.Count];ear.leaveSquared=new float[loops.Count];
        for(int i=0;i<loops.Count;i++){
            float distance=loops[i].maxDistance+48;
            ear.enterSquared[i]=distance*distance;
            ear.leaveSquared[i]=(distance+32)*(distance+32);
        }
        UdonSharpEditorUtility.CopyProxyToUdon(ear);EditorUtility.SetDirty(ear);
        Debug.Log("Earshot spatial loops "+loops.Count);
    }
    [MenuItem("Tools/Nightjar/Save Bell snapshot")]
    static void SaveBell(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=BellScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/Bell Foundry"))return;
        Directory.CreateDirectory("Backups/Bell");File.Copy(BellScene,"Backups/Bell/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Bell save failed");
    }
    [MenuItem("Tools/Nightjar/Build Bell")]
    static void MakeBell(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=CapeScene&&s.path!=BellScene))
            throw new Exception("Open saved Cape or Bell");
        Directory.CreateDirectory(BellOut);
        if(!File.Exists(BellScene)&&!AssetDatabase.CopyAsset(CapeScene,BellScene))throw new Exception("Could not copy Cape");
        if(s.path!=BellScene)s=EditorSceneManager.OpenScene(BellScene,OpenSceneMode.Single);
        if(Array.Exists(s.GetRootGameObjects(),g=>g.name=="Bell"))
            throw new Exception("Unexpected legacy Bell root. Restore the saved Cape snapshot before rebuilding.");
        var previous=GameObject.Find("/Bell Foundry");
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject("Bell Foundry").transform,seaLine=GaleLine()};
        k.FoundryRoad();k.Gantry();k.CastShop();k.ToneRoom();k.RingingWalks();k.Chimes();k.BellSun();Earshot(s);
        var log=new List<string>();int tris=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh)throw new Exception("Bell material or mesh "+r.name);
            int n=mesh.triangles.Length/3;tris+=n;log.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        log.Add($"{log.Count} Bell meshes, {tris} triangles");
        File.WriteAllLines(BellOut+"/Materials.txt",log);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Bell save failed");
        k.GaleChecks(BellOut);k.BellSurvey();
    }
    [MenuItem("Tools/Nightjar/Photograph Bell")]
    static void BellPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==BellScene)
            CaptureDistrict(BellOut,new Keelhouse().BellShots);
    }
 }
}
