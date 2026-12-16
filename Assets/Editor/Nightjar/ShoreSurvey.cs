using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string ShoreScene="Assets/Scenes/Keelhouse Shore.unity",ShoreOut=Out+"/Shore",ShoreDir=Dir+"/Shore";
    [MenuItem("Tools/Nightjar/Survey Shore")]
    static void SurveyShore(){
        if(SceneManager.GetActiveScene().path!=RidgeScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Need saved Ridge");
        Physics.SyncTransforms();
        var lines=new List<string>();
        foreach(var x in new[]{280,317.5f,402.5f,657.5f,742.5f,827.5f}){
            for(int z=2892;z<=3150;z+=4){
                var p=P(x,150-Max(0,z-2900)*.2f,z);
                var c=Physics.OverlapBox(p,P(4,4,2)).Select(k=>k.name);
                if(c.Any())lines.Add(p+" "+string.Join(" ",c));
            }
        }
        foreach(var x in new[]{200,530,857}){
            for(int z=3010;z<=3300;z+=20){
                var p=P(x,41,z);
                var hits=Physics.RaycastAll(p+Y*130,-Y,200).OrderBy(h=>h.distance);
                lines.Add(p+" "+string.Join(", ",hits.Select(h=>h.collider.name+" "+h.point.y.ToString("F2"))));
            }
        }
        var sea=GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshFilter>();
        lines.Add(AssetDatabase.GetAssetPath(sea.sharedMesh));
        lines.Add(AssetDatabase.GetAssetPath(sea.GetComponent<Renderer>().sharedMaterial));
        File.WriteAllLines(ShoreOut+"/Site.txt",lines);
        CaptureDistrict(ShoreOut,shot=>{
            shot("Before entrance",P(317.5f,151.62f,2892),P(317.5f,130,3070),84);
            shot("Before facade",P(580,206,3630),P(530,145,3000),72);
            shot("Before northwest",P(273,124,3152),P(822,74,3131),74);
            shot("Before opening",P(827.5f,150,3030),P(827,51,3160),75);
            shot("Before seaward",P(530,3,3203),P(530,2,3300),73);
        });
    }
 }
}
