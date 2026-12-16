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
    const string MangroveScene="Assets/Scenes/Keelhouse Wood.unity",MangroveRoot="The Walking Wood",MangroveDir=Dir+"/Wood",MangroveOut=Out+"/Wood";
    static Vector3 GroveOrigin=>P(774,0,-550);
    static Vector3 MW(float x,float z,float y=0)=>GroveOrigin+P(x,y,z);
    static float RoadW(float z)=>879-39*(410+z)/590f-774;
    static void WoodPairs(string dir){
        CaptureDistrict(dir,shot=>{
            void At(string title,float x,float z,float h,float a,float b,float d,float f)=>shot(title,MW(x,z,h),MW(a,b,d),f);
            At("01 From Pools",RoadW(-64),-64,21.64f,25,-38,8,55);
            At("02 From Clay",RoadW(56),56,21.62f,6,22,15,64);
            At("03 High crossing",18,35,21.61f,0,-7,6,69);
            At("04 The cut",-7.91f,10,2.29f,.3f,0,4,72);
            At("05 Water level",8,-14,2.24f,-.49f,1,3.69f,65);
            At("06 Over the wood",-55,-69,39,1,3,8,66);
            At("07 Low quay",-27,-24,2.27f,3,-3,6,68);
            At("08 The empty berth",.1f,39,2.27f,0,8,5.7f,66);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Wood")]
    static void SurveyWood(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ButtonScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var log=new List<string>();
        void Test(string label,Vector3 p,Vector3 r){
            var q=Physics.OverlapBox(p,r,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            log.Add($"{label} {p:F1} half size {r:F1} "+string.Join(", ",q.Select(c=>c.name).Distinct()));
        }
        Test("Berth",MW(0,0,12),P(37,20,62));
        Test("Rail",MW(44,-56,10),P(17,16,12));
        Test("High",MW(43,54,20),P(17,4,5));
        foreach(float z in new[]{-59,54}){
            var p=MW(RoadW(z),z,20);
            for(int i=0;i<=9;i++){
                if(Physics.Raycast(p-X*i+Y*2,-Y,out var h,3))log.Add($"Road {z} {i} {h.collider.name} {h.point:F3}");
                else log.Add($"Road {z} {i} open");
            }
        }
        foreach(var f in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>())){
            if(!f.bounds.Intersects(new Bounds(MW(0,0,12),P(74,42,124))))continue;
            log.Add("Bounds "+f.name+" "+f.bounds.ToString("F2"));
        }
        Directory.CreateDirectory(MangroveOut+"/Before");
        File.WriteAllLines(MangroveOut+"/Survey.txt",log);WoodPairs(MangroveOut+"/Before");
    }
 }
}
