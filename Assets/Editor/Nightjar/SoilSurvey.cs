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
    const string MudScene="Assets/Scenes/Keelhouse Soil.unity",MudDir=Dir+"/Soil",MudOut=Out+"/Soil",MudName="First Soil";
    static void SoilPair(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void V(string n,float x,float z,float y,float a,float b,float d,float f=64)=>shot(n,MW(x,z,y),MW(a,b,d),f);
            V("01 High approach",17,54,21.64f,-58,14,1);
            V("02 Clay",-8,54,19.43f,-66,6,1);
            V("03 First turn",-28,52,15.92f,-68,-7,0);
            V("04 Over the trees",-30,38,13.1f,-59,-9,2);
            V("05 At the crowns",-32.4f,20,9.7f,-60,-7,2);
            V("06 Ramp",-31,3,5.93f,-56,-20,1.31f);
            V("07 Out of the roots",-29,-13,2.46f,-46,-24,.9f);
            V("08 Low quay",-26.6f,-24,2.26f,-60,-17,1.48f,74);
            V("09 Waterline",-29,-27,1.48f,-67,-31,.52f);
            V("10 South elbow",-29,-34,2.26f,-62,-36,.61f);
            V("11 Across the channel",-3,-39,2.27f,-66,-30,2);
            V("12 Wet gallery",-8,-14,2.26f,-51,-23,1);
            V("13 The blind",-20,21.2f,2.26f,-77,19,1.47f);
            V("14 Berth",0,39,2.26f,0,-8,3);
            V("15 Basin",-73,-108,48,-59,0,0,69);
            V("16 Plan",-69,-6,94,-69,-5.7f,0,61);
            V("17 From the west",-134,8,6,-50,-9,2.2f);
            V("18 Under the bridge",-105,53,11,-66,1,1.24f);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Soil")]
    static void SiteSoil(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DwScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Saved Dew required");
        Directory.CreateDirectory(MudOut);Physics.SyncTransforms();
        var log=new List<string>();
        var q=GameObject.Find("Wood Quays").GetComponent<MeshFilter>();
        foreach(var m in q.GetComponentsInChildren<MeshFilter>())log.Add(m.name+" | "+m.transform.position+" | "+AssetDatabase.GetAssetPath(m.sharedMesh));
        var mask=~0;var clear=QueryTriggerInteraction.Ignore;
        var h=Physics.OverlapBox(MW(-85,1,8.5f),P(47,13.5f,62),Quaternion.identity,mask,clear);
        log.Add("Shelf solids "+h.Length+" | "+string.Join(" ; ",h.Select(c=>c.name).Distinct()));
        int bottom=0;
        for(int i=-130;i<=-39;i+=5)for(int j=-60;j<62;j+=5){
            if(Physics.Raycast(MW(i,j,1),-Y,out var r,35,mask,clear)){log.Add(i+","+j+" | "+r.collider.name+" "+r.point);bottom++;}
        }
        log.Add("Bottom hits down to Y=-34 | "+bottom);
        for(int i=-4;i<=4;i++){
            foreach(var r in Physics.RaycastAll(MW(-37,-24+i*.5f,1.66f),X,9,mask,clear))log.Add("Wall "+i+" "+r.point+" "+r.collider.name);
        }
        foreach(var f in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>()).Where(r=>r.bounds.Intersects(new Bounds(MW(-85,0,1),P(92,6,122)))&&r.sharedMaterials.Any(m=>m&&m.shader.name==SurfaceShader)))
            log.Add("Water "+f.name+" | "+f.bounds.ToString("F2"));
        File.WriteAllLines(MudOut+"/Site.txt",log);
        var k=new Keelhouse{seaLine=GaleLine()};k.GrovesWalk();k.GaleChecks(MudOut);
        SoilPair(MudOut+"/Before");
    }
 }
}
