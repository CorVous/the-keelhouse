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

    const string UtScene="Assets/Scenes/Keelhouse Undertone.unity",UtDir=Dir+"/Undertone",UtOut=Out+"/Undertone",UtName="Undertone";
    static Transform UtFind(string name)=>GameObject.Find("/"+BlRoot+"/Bloom "+name).transform;
    [MenuItem("Tools/Nightjar/Survey Undertone")]
    static void UtSite(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=GsScene&&s.path!=QuScene&&s.path!=UtScene)throw new Exception("Open clean Gossamer or Trials");
        if(!File.Exists(UtScene)&&!AssetDatabase.CopyAsset(GsScene,UtScene))throw new Exception("Gossamer copy");
        if(s.path!=UtScene)s=EditorSceneManager.OpenScene(UtScene);
        if(GameObject.Find("/"+UtName))throw new Exception("Already present");
        if(!AssetDatabase.IsValidFolder(UtDir))AssetDatabase.CreateFolder(Dir,"Undertone");
        Directory.CreateDirectory(UtOut);
        var report=new List<string>();
        foreach(var r in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Renderer>())){
            if(r.bounds.SqrDistance(wetVault)>65*65)continue;
            var t=r.transform;
            report.Add($"{t.root.name}\t{t.name}\t{r.bounds.center-wetVault:F2}\t{r.bounds.size:F2}\t{(t.GetComponent<Collider>()?"solid":"")}\t{(t.GetComponent<LODGroup>()?"lod":"")}\t{string.Join(",",r.sharedMaterials.Select(m=>m?m.name:"-"))}");
        }
        File.WriteAllLines(UtOut+"/Sources.tsv",report);
        UtPhotos("Before");
    }
    static void UtPhotos(string tag){
        HazePhotos(tag,UtOut,s=>{
            Vector3 A(float x,float y,float z)=>wetVault+P(x,y,z);
            s("01 Last bend",A(0,2.47f,62),A(0,5,0),61);
            s("02 At the causeway",A(0,2.38f,34),A(0,6,-9),57);
            s("03 Chimes",A(0,2.26f,29),A(0,5.63f,1),57);
            s("04 Listening",A(0,1.82f,21.73f),A(-1,8,-11),62);
            s("05 By the lamp",A(3,1.19f,19),A(10,7,4),45);
            s("06 West gallery",A(-3.7f,2.2f,20),A(-34,7,1),58);
            s("07 From a swim",A(-18,-.16f,16),A(-9,5,-3),58);
            s("08 Looking back",A(0,.09f,10),A(1,1.47f,21),53);
            s("09 At the foot",A(-29,.18f,-14),A(-45,6,-22),71);
            s("10 Hoists",A(-1,1.93f,18.5f),A(0,32,1),80);
            s("11 Light keeper",A(1.88f,1.63f,19.19f),A(2.87f,1.22f,20.9f),51);
            s("12 Cutwater",A(0,2,16.7f),A(-6,7.8f,3),38);
        },12);
    }
 }
}
