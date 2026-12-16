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
    const string ButtonDir=Dir+"/Buttons",ButtonRoot="The Button House",ButtonScene="Assets/Scenes/Keelhouse Buttons.unity",ButtonOut=Out+"/Buttons";
    // Independent of the initialization order of the partial class.
    static readonly Vector3 pierStart=SunRoad-Vector3.right*14.14f;
    static readonly Vector3 cutWay=(LCit(82,4)-pierStart).normalized;
    static readonly Vector3 pearlPier=pierStart+315*cutWay;
    static float BGrade(float x)=>x*cutWay.y/cutWay.x;
    static Vector3 BP(float x,float z,float h=0)=>pearlPier+P(x,h,z);
    static Vector3 BW(float x,float z)=>BP(x,z,BGrade(x));
    static void ButtonMatched(string folder){
        CaptureDistrict(folder,shot=>{
            void Pair(string n,float x,float z,float h,float a,float b,float y,float f)=>shot(n,BP(x,z,h),BP(a,b,y),f);
            Pair("01 From the lock",16,.23f,1.62f+BGrade(16),0,4.6f,1.32f,62);
            Pair("02 Threshold",6,.61f,1.62f+BGrade(6),.32f,5.94f,1.63f,69);
            Pair("03 From the orchard",-14,.39f,1.57f+BGrade(-14),.36f,4.2f,1.53f,57);
            Pair("04 The pier",13,24,-5.71f,0,5,-3.29f,53);
            Pair("05 Bearings",32,45,23,-13,5,-1.32f,46);
            Pair("06 From across",-.66f,-1.41f,1.62f,0,6,1.83f,83);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Buttons")]
    static void ButtonSite(){
        if(ReadyReach().path!=ReachScene)return;
        var log=new List<string>{pearlPier.ToString("F4")};
        void Test(Vector3 p,Vector3 r){
            var q=Physics.OverlapBox(p,r,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            log.Add($"{p:F1} extent {r:F1} "+string.Join(", ",q.Select(c=>c.name).Distinct()));
        }
        Test(BP(0,8,2.4f),P(6,2.7f,4.4f)); Test(BP(0,7,-6),P(6,6,4.7f)); Test(BP(0,0,-8),P(1.15f,.4f,1.15f));
        if(!Physics.Raycast(BP(0,2,-8),-Z,out var pier,2f)||pier.collider.name!="From West Lock frames")throw new Exception("No pier under the workshop");
        log.Add($"Centre support at {pier.point:F3}");
        var frame=GameObject.Find("/"+CitrusRoot+"/From West Lock frames");
        foreach(var f in frame.GetComponentsInChildren<MeshFilter>())log.Add(f.name+" "+AssetDatabase.GetAssetPath(f.sharedMesh)+" "+f.transform.position);
        Directory.CreateDirectory(ButtonOut+"/Before");
        File.WriteAllLines(ButtonOut+"/Survey.txt",log);ButtonMatched(ButtonOut+"/Before");
    }
 }
}
