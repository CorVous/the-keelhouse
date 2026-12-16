using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    static void HpClean(){
        var s=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||s.isDirty||SceneManager.sceneCount!=1)throw new Exception("Finish the open test or save edits");
    }
    [MenuItem("Tools/Nightjar/Harp to quay")]
    static void HpReturn(){
        if(SceneManager.GetActiveScene().path==HpScene)QuOpen();
    }
    [MenuItem("Tools/Nightjar/Build harp")]
    static void HpBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=WkScene&&s.path!=HpScene)throw new Exception("Open Trials, Wicks or Harp");
        if(!AssetDatabase.IsValidFolder(HpDir))AssetDatabase.CreateFolder(Dir,"Harp");
        Directory.CreateDirectory(HpOut);
        if(!File.Exists(HpScene)&&!AssetDatabase.CopyAsset(WkScene,HpScene))throw new Exception("Wicks copy");
        if(s.path!=HpScene)s=EditorSceneManager.OpenScene(HpScene);
        var k=new Keelhouse();k.HpSurvey();
        var old=GameObject.Find("/"+HpName);
        if(old){
            File.Copy(HpScene,"Library/NightjarReview/Harp "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }else k.HpViews("Before");
        k.root=new GameObject(HpName).transform;k.srCoat=AssetDatabase.LoadAssetAtPath<Material>(MatDir+"/Indigo.mat");
        if(!k.srCoat)throw new Exception("Mat surface");
        var original=k.srCoat;
        string path=HpDir+"/Salt.mat";
        var local=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!local){local=new Material(original){name="Wind-dried oak"};AssetDatabase.CreateAsset(local,path);}
        k.srCoat=local;k.HpWays();k.HpStructure();k.HpHouse();k.HpPressure();
        var field=k.SunField(HpDir+"/Trestle.asset",768,3072,-436,-3392,128,480,-4,80,Vector2.right);
        local.SetVector("_SunBounds",new Vector4(-436,-3392,128,480));local.SetFloat("_SunHeight",80);
        local.SetVector("_SunAxis",new Vector4(1,0,80,0));local.SetTexture("_Field",field);
        EditorUtility.SetDirty(local);k.srCoat=original;
        k.HpBypasses();k.HpBeds();
        var rows=k.hpLines.Concat(k.routes.Select(r=>r.Item1+"\t"+string.Join("\t",r.Item2.Select(v=>v.ToString("F4"))))).ToArray();
        File.WriteAllLines(HpOut+"/Paths.tsv",rows);
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Harp");
        HpCheck();
    }
    [MenuItem("Tools/Nightjar/Check harp")]
    static void HpCheck(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HpScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Harp");
        Physics.SyncTransforms();
        var k=new Keelhouse{root=GameObject.Find("/"+HpName).transform};k.HpSurvey();
        var filters=k.root.GetComponentsInChildren<MeshFilter>();var meshes=filters.Select(f=>f.sharedMesh).Distinct().ToArray();
        var summary=new List<string>();
        foreach(var f in filters)if(!f.sharedMesh||!f.GetComponent<Renderer>().sharedMaterial||ShaderUtil.ShaderHasError(f.GetComponent<Renderer>().sharedMaterial.shader))throw new Exception(f.name);
        foreach(var m in meshes)summary.Add($"{m.name}\t{ReachCount(m)}\t{filters.Count(f=>f.sharedMesh==m)}\t{AssetDatabase.GetAssetPath(m)}");
        File.WriteAllLines(HpOut+"/Meshes.tsv",summary);
        k.WkTest(HpOut);k.HpViews("After");
        Debug.Log("Salt Harp "+filters.Length+" renderers, "+meshes.Length+" unique meshes.");
    }
    const string HpName="The Salt Harp",HpDir=Dir+"/Harp",HpOut=Out+"/Harp",HpScene="Assets/Scenes/Keelhouse Harp.unity";
    readonly List<string> hpLines=new List<string>();
    void HpSurvey(){
        flNorth=true;
        foreach(var row in File.ReadAllLines(FlOut+"/Paths.tsv")){
            var path=row.Split('\t').Skip(1).Select(WkRead).ToArray();
            if(path[0].z<3000)continue;
            hpLines.Add(row);flPaths.AddRange(path);
        }
    }
    [MenuItem("Tools/Nightjar/Harp baseline and trials")]
    static void HpCompare(){
        HpClean();
        var path=SceneManager.GetActiveScene().path;
        if(path!=HpScene&&path!=WkScene)throw new Exception("Open Harp or Wicks");
        if(path!=WkScene)EditorSceneManager.OpenScene(WkScene);
        var k=new Keelhouse();
        k.HpSurvey();k.HpViews("Before");
        HpClean();
        SessionState.SetString(QuOrigin,HpScene);
        EditorSceneManager.OpenScene(QuScene);
    }
    void HpViews(string suffix){
        HazePhotos(suffix,HpOut,shot=>{
            shot("01 Salt Harp",P(565,24.5f,3425),P(491,29,3531),63);
            shot("02 From the sea",P(445,67,3885),P(520,21,3660),59);
            shot("03 Windward",P(311,22,3648),P(501,30,3595),68);
            shot("04 Gauging stairs",P(457,16,3382),P(477,26,3450),68);
            shot("05 Runnels",HpWay(12,true)+Y*1.61f,HpWay(22,true)+Y*4,69);
            shot("06 Through the lifting house",HpWay(20,true)+Y*1.58f,HpWay(22,true)+Y*3,72);
            shot("07 Drive",HpWay(21,true)+Y*1.6f+Z*2,HpWay(21,true)+X*4+Y*1.37f,71);
            shot("08 Prow",HpWay(23,true)+Y*1.61f,HpWay(12,true)+Y*2,80);
            shot("09 Descending",HpWay(25,true)+Y*1.61f,HpWay(34,true)-X*2,69);
            shot("10 Crust",HpWay(10,false)+Y*1.61f,HpWay(11,false)-X*6+Y*4,76);
            shot("11 Dune crossing",P(535,11.45f,3565.56f),P(504,17,3566),71);
            shot("12 Understory",HpWay(22,false)+Y*1.61f-Z*4.52f,HpWay(22,false)-X*11+Y*5-Z*2.5f,74);
            shot("13 From the north",HpWay(41,false)+Y*1.6f,HpWay(38,false)+Y*6-X*3,73);
            shot("14 First pans",P(122,16,3387),P(116,15.4f,3388),70);
            shot("15 East rake",P(939,16,3388),P(944,15.47f,3388),76);
            shot("16 Southern light",P(530,4.06f,3861),P(525,22,3744),64);
            shot("17 Fan bank",P(752,29,3535),P(640,8,3587),62);
            shot("18 Pink pools",P(629,32,3780),P(531,1,3818),73);
        },18);
    }
 }
}
