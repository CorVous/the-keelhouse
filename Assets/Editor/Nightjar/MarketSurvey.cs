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
    const string GillDir=Dir+"/Market",GillOut=Out+"/Market",GillRoot="The Undermarket",GillScene="Assets/Scenes/Keelhouse Market.unity";
    static Vector3 GM(float x,float z,float h=0)=>P(x,46+h,-685+z);
    static Vector3 ShelfWest(float z,int upper=0,float d=107)=>P(C-Width(z)+d,68.5f+upper*78,z);
    static Vector3 MarketRoad(float z)=>Vector3.Lerp(P(197,25,-424),P(165,25,-887),InverseLerp(-424,-887,z));
    static void GillBeforeViews(string dir){
        CaptureDistrict(dir,shot=>{
            shot("01 Approach",P(115,42,-747),GM(-62,4),52);
            shot("02 Five feet",P(8,125,-490),GM(-167,0),68);
            shot("03 Food street",GM(-43,-11,1.61f),GM(-49,7,1.81f),65);
            shot("04 Outer edge",GM(-24,17,4),GM(-47,-1,2.2f),49);
            shot("05 Throat",GM(-78,34,3.55f),GM(-110,4,2.6f),77);
            shot("06 West lock",MarketRoad(-698)+P(-2,1.61f,13),GM(-29,-13),66);
            shot("07 Back",GM(-302,218,46),GM(-108,28),55);
            shot("08 Port",ShelfWest(-560,0)+P(28,4,-9),ShelfWest(-254,0),69);
            shot("09 High",GM(-91,58,42),GM(-56,9,0),64);
            shot("10 Gallery",P(-140,161,-988),P(-365,113,-760),71);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Market")]
    static void MarketSurvey(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=PlanScene)return;
        Directory.CreateDirectory(GillOut+"/Before");Physics.SyncTransforms();
        var rows=new List<string>();
        foreach(int level in new[]{0,1})foreach(float d in new[]{107,117,127,135,154,182,230}){
            string old="";int start=-2100;int unsupported=0;
            for(int z=-2100;z<=570;z++){
                var v=ShelfWest(z,level,d);
                var list=Physics.OverlapBox(v+Y*2,P(2,1.86f,.6f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                string label=string.Join(",",list.Select(c=>c.name).Distinct().OrderBy(q=>q));
                if(!Physics.Raycast(v+Y*.1f,-Y,.25f))unsupported++;
                if(z==570||label!=old){
                    if(old!="")rows.Add($"L{level} {d} {start}..{z-1} {old}");
                    old=label;start=z;
                }
            }
            rows.Add($"L{level} {d} unsupported {unsupported}");
        }
        void BoxSurvey(Vector3 point,Vector3 size){
            var list=Physics.OverlapBox(point,size*.5f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            rows.Add(point+" "+string.Join(" ",list.Select(c=>c.name).Distinct()));
        }
        BoxSurvey(GM(-45,0,3),P(14,6,38));
        BoxSurvey(GM(-100,70,7),P(74,12,126));
        BoxSurvey(GM(-242,159,12),P(288,16,28));
        foreach(float a in new[]{-698,-712,-719,-732,-744,-584,-520,-499,-463,-453}){
            var b=MarketRoad(a);
            BoxSurvey(b-X*13+Y*2,P(12,3.7f,4));
        }
        for(int z=-2100;z<=500;z+=20){
            var p=ShelfWest(z,1);
            var q=Physics.RaycastAll(p+Y*36,-Y,196);
            rows.Add($"Z {z} "+string.Join(" ",q.Select(h=>h.collider.name+"@"+h.point.y)));
        }
        File.WriteAllLines(GillOut+"/Survey.txt",rows);GillBeforeViews(GillOut+"/Before");
    }
 }
}
