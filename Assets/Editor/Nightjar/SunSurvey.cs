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
    const string CitrusScene="Assets/Scenes/Keelhouse Sun.unity",CitrusDir=Dir+"/Sun",CitrusOut=Out+"/Sun",CitrusRoot="The Borrowed Sun";
    static Vector3 LCit(float x,float z,float h=0)=>P(-292+x,68.588f+h,-1110+z);
    static Vector3 SunRoad=>Vector3.Lerp(P(165,25,-887),P(165,51,-1300),(-1106+887)/-413f);
    static void CitrusMatched(string dir){
        CaptureDistrict(dir,shot=>{
            void F(string n,float x,float z,float h,float a,float b,float y,float fov=65)=>shot(n,LCit(x,z,h),LCit(a,b,y),fov);
            F("01 Barges",145,-119,39,19,11,19,52);
            F("02 Terrace",-.73f,-20.02f,1.57f,4.4f,-9.1f,2,72);
            F("03 Crosswalk",.17f,-.42f,1.58f,46,22,12,61);
            F("04 Low walk",24,-21, -6.92f,7,-1,1.3f,63);
            F("05 From Crown",-30.2f,-29.2f,1.58f,55,40,16,65);
            F("06 Service",-30.8f,-7,79.64f,41,28,19,62);
            F("07 Bight",45,-68,9,1,-10,2,58);
            shot("08 Main road",SunRoad+Y*1.6f-X*2,LCit(20,16,15),56);
        });
    }
    [MenuItem("Tools/Nightjar/Sun survey")]
    static void SunSurvey(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=GillScene)return;
        Directory.CreateDirectory(CitrusOut+"/Before");
        var log=new List<string>();
        void Test(Vector3 p, Vector3 r){
            var q=Physics.OverlapBox(p,r,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            log.Add($"{p:F1} extent {r:F1} "+string.Join(", ",q.Select(c=>c.name).Distinct()));
        }
        foreach(int level in new[]{0,1}){
            foreach(var z in new[]{-1134,-1110,-1086}){
                var g=GillWalk(z,level);
                Test(g+Y*1.1f+X*2.5f,P(4,.96f,3));
            }
        }
        Test(LCit(0,0,9),P(15,26,40));
        Test(LCit(69,38,30),P(52,38,51));
        Test(LCit(62,54,65),P(81,18,78));
        for(int x=0;x<482;x+=12)Test(LCit(x,4,-30*x/458f+1.77f),P(6,2.41f,3));
        Test(SunRoad+Y*1.7f-X*5,P(7,1.56f,3));
        File.WriteAllLines(CitrusOut+"/Survey.txt",log);
        CitrusMatched(CitrusOut+"/Before");
    }
    [MenuItem("Tools/Nightjar/Save Sun")]
    static void SaveSun(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=CitrusScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/"+CitrusRoot))return;
        Directory.CreateDirectory("Backups/Sun");File.Copy(CitrusScene,"Backups/Sun/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
    }
 }
}
