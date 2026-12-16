using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static void HsYard(Scene scene){
        var k=new Keelhouse();var programs=QuPrograms(scene);
        var trains=programs.OfType<KeelRailway>().ToArray();
        var labels=new[]{"YARD","MIDDLE","PIER"};
        if(trains.Length!=3||trains.Any(t=>t.cars.Length!=6||t.stopCount!=3))throw new Exception("Trials track lengths");
        var train=trains[0];
        var strip=new Track{name="Practice",stops=labels.Select((name,i)=>new Stop(name,train.route[train.starts[i]],1,Vector3.zero)).ToArray()};
        foreach(var t in trains)for(int i=0;i<3;i++)
            if(t.route[t.starts[i]].z!=strip.stops[i].platform.z)throw new Exception("Practice layout");
        var mat=HsPaint(strip);var m=k.HsMaker(strip);
        void Add(Transform car,Mesh mesh){
            var that=car.Find(mesh.name);
            if(!that)Mount(car,mesh,mat,Vector3.zero);
            else{
                that.GetComponent<MeshFilter>().sharedMesh=mesh;
                that.GetComponent<MeshRenderer>().sharedMaterial=mat;
            }
        }
        foreach(var t in trains)foreach(var car in t.cars)Add(car,m);
        var freight=programs.OfType<KeelhouseHoist>().Single();
        Add(freight.transform,AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Handspan Freight.asset"));
        var bed=freight.GetComponent<BoxCollider>();
        bed.center=P(-.0175f,-.16f,-.0175f);bed.size=P(3.965f,.32f,3.965f);EditorUtility.SetDirty(bed);
        foreach(var bell in programs.OfType<KeelChime>().Where(x=>!x.sample)){
            var trigger=bell.GetComponent<BoxCollider>();
            trigger.center=Y*.269f;trigger.size=P(.828f,.695f,.831f);
            EditorUtility.SetDirty(trigger);
        }
    }
    [MenuItem("Tools/Nightjar/Handspan trials")]
    static void HsTrials(){
        var scene=QuSafe();
        if(scene.path!=QuScene)throw new Exception("Open the saved Trials scene");
        Directory.CreateDirectory("Library/NightjarReview");
        File.Copy(QuScene,"Library/NightjarReview/Trials Handspan "+DateTime.UtcNow.Ticks+".unity");
        HsYard(scene);
        EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("Save trials");
        QuCheck();
        var train=QuPrograms(scene).OfType<KeelRailway>().First();
        var car=train.cars[1];var deck=QuPrograms(scene).OfType<KeelhouseHoist>().Single().transform;
        CaptureDistrict(QuOut+"/After",shot=>{
            shot("09 Running strip",car.TransformPoint(P(.97f,1.75f,0)),car.TransformPoint(P(-1.49f,2.53f,0)),69);
            shot("10 Freight",deck.TransformPoint(P(-3.42f,1.56f,0)),deck.TransformPoint(P(-.91f,0,0)),72);
        });
    }
 }
}
