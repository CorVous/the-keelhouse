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
    [MenuItem("Tools/Nightjar/Build waders")]
    static void WaBuild(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=WaScene||!File.Exists(WaOut+"/Original/Pools.tsv"))throw new Exception("Survey first");
        var k=new Keelhouse();k.WaRead();
        if(k.waStops.Count<12)throw new Exception("Missing plan");
        var old=GameObject.Find("/"+WaName);
        if(old){
            File.Copy(WaScene,"Library/NightjarReview/Waders "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }else k.WaViews("Before");
        k.root=new GameObject(WaName).transform;
        k.srCoat=AssetDatabase.LoadAssetAtPath<Material>(MatDir+"/Indigo.mat");
        k.WaGap();
        foreach(var r in k.waStops)k.WaSlip(r);
        k.WaRest();k.WaPrune();k.WaPaths();
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Waders");
        WaCheck();
    }
    void WaPaths(){
        var rows=new List<string>();
        foreach(string f in new[]{WkOut,HpOut})rows.AddRange(File.ReadAllLines(f+"/Paths.tsv"));
        var data=new List<string>{"Name\tPool\tAction\tMouth\tToe\tApproach"};
        foreach(var route in routes)rows.Add(route.Item1+"\t"+string.Join("\t",route.Item2.Select(p=>p.ToString("F4"))));
        foreach(var r in waStops){
            var p=r.toe+r.front*2.17f;
            data.Add($"{r.Name}\t{r.bay}\t{(r.added?"new":"marked")}\t{r.top:F4}\t{r.toe:F4}\t{p:F4}");
            foreach(int side in new[]{-1,0,1}){
                var w=r.across*(side*.62f);
                var track=new[]{p+w,r.toe+w,r.top+w,r.road+w};
                rows.Add("Wader "+r.Name+" lane "+side+"\t"+string.Join("\t",track.Select(v=>v.ToString("F4"))));
            }
        }
        File.WriteAllLines(WaOut+"/Paths.tsv",rows);
        File.WriteAllLines(WaOut+"/Locations.tsv",data);
    }
    [MenuItem("Tools/Nightjar/Check waders")]
    static void WaCheck(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=WaScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Waders");
        Physics.SyncTransforms();
        var k=new Keelhouse{root=GameObject.Find("/"+WaName).transform};k.WaRead();
        var filters=k.root.GetComponentsInChildren<MeshFilter>();
        foreach(var f in filters)if(!f.sharedMesh||!f.GetComponent<Renderer>().sharedMaterial||ShaderUtil.ShaderHasError(f.GetComponent<Renderer>().sharedMaterial.shader))throw new Exception(f.name);
        CheckReachModels(s);
        File.WriteAllLines(WaOut+"/Meshes.tsv",filters.Select(f=>f.sharedMesh).Distinct().Select(m=>$"{m.name}\t{ReachCount(m)}\t{AssetDatabase.GetAssetPath(m)}"));
        k.WkTest(WaOut);k.WaViews("After");WaSurvey("Built");
        Debug.Log("Waders "+k.waStops.Count+" marked slips");
    }
    void WaViews(string suffix){
        HazePhotos(suffix,WaOut,shot=>{
            for(int i=0;i<12;i++){
                var b=waStops.First(v=>v.bay==i&&v.added);
                var eye=b.toe+b.front*4.82f+Y*1.58f+b.across*2.28f;
                shot((i+1).ToString("00")+(i<6?" Rain ":" Salt ")+(i%6+1),eye,b.At(.49f,0,1.79f),70);
            }
            shot("13 Behind the fans",waHut+P(26,12,9),waHut+Y,67);
            shot("14 High walk",P(425,9.38f,3788.37f),waHut+Y,62);
            shot("15 At the bench",waHut+P(2.75f,1.5f,.57f),waHut+P(-.66f,1.11f,3.42f),74);
            shot("16 Pocket",P(401.64f,2.81f,3796.06f),waHut+Y*.49f,68);
            shot("17 West approach",P(357,2.85f,3796.63f),waHut+Y*.41f,71);
            var c=waStops.First(v=>v.key=="Dune crossing");
            shot("18 Dune",c.road-c.across*6+Y*1.55f,c.At(.25f,0,1.38f),66);
            var a=waStops.First(v=>v.key=="North slip");
            shot("19 North Point",a.At(.99f,0,1.41f),a.At(.73f,1.21f,1.36f),69);
            var w=waStops.First(v=>v.key=="Wade 4 1");
            shot("20 Old wick ramp",w.toe+w.front*4.06f+Y*1.59f,w.At(.5f,0,1.51f),73);
        },20);
    }
 }
}
