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
    const string LayScene="Assets/Scenes/Keelhouse Splice.unity",LayOut=Out+"/Splice",LayDir=Dir+"/Splice",LayRoot="The Long Splice";
    const float layZ=-2526,layY=575;
    static Vector3 LS(float x,float h,float z)=>P(x,layY+h,layZ+z);
    static Vector3 LayBase(int s)=>P(s<0?298:822,s<0?111-76*221/460f:74.9f,layZ+10);
    static Vector3 LayRoad(int s)=>P(s<0?196+6*221/460f:895-16*81/460f,LayBase(s).y,layZ-5);
    [MenuItem("Tools/Nightjar/Survey Splice")]
    static void SurveyLay(){
        if(SceneManager.GetActiveScene().path!=DialScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory(LayOut+"/Before");Physics.SyncTransforms();
        var log=new List<string>();
        void Check(string n,Vector3 p,Vector3 size){
            var a=Physics.OverlapBox(p,size*.5f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            log.Add(n+" "+p+" "+string.Join(" / ",a.Select(c=>c.name).Distinct()));
        }
        foreach(var s in sides){
            var b=LayBase(s);var r=LayRoad(s);
            foreach(float z in new[]{-2516,-2518,-2520}){
                var p=P(b.x,b.y,z);
                Check("Well",p+250*Y,P(10,500,12));
            }
            for(int i=-14;i<=14;i++){
                float z=layZ+i;
                var road=s<0?Vector3.Lerp(P(196,111,-2310),P(202,35,-2770),(-2310-z)/460):Vector3.Lerp(P(895,83,-2450),P(879,37,-2910),(-2450-z)/460);
                float span=Abs(road.x-b.x);
                Check("Entry "+i,(road+P(b.x,road.y,z))*.5f+Y*2,P(span-1,3.4f,4.8f));
            }
            for(int i=0;i<14;i++){
                var p=r-X*(s*i);
                var a=Physics.RaycastAll(p+Y*4,-Y,9,~0,QueryTriggerInteraction.Ignore);
                log.Add(p+" "+string.Join(", ",a.Select(hit=>hit.collider.name+" "+hit.point.y.ToString("F3"))));
            }
            var m=b+Y*(layY-b.y)*.5f;
            Check("Mid",m+P(0,4,-6),P(20,10,10));Check("Road",r+P(-24*s,2,0),P(46,3.6f,4));
            Check("Clasp",m+P(-74*s,4,21),P(165,7,13));
        }
        foreach(float z in new[]{-2526,-2540,-2550}){
            Check("Sky",P(530,578,z),P(924,11,16));
            Check("Tail",P(530,578,z),P(1210,11,16));
        }
        foreach(var a in Object.FindObjectsOfType<KeelCounterlift>().Take(1)){
            log.Add("Template "+a.name+" "+a.height+" "+a.transform.childCount);
            foreach(Transform t in a.transform)log.Add(t.name+" "+t.localPosition);
        }
        File.WriteAllLines(LayOut+"/Survey.txt",log);
        CaptureDistrict(LayOut+"/Before",shot=>{
            shot("01 Twin cranes",P(530,305,-3570),P(530,344,-2450),46);
            shot("02 High from west",P(-345,688,-2882),P(495,448,-2480),59);
            shot("03 High from east",P(1150,614,-2860),P(846,554,-2484),64);
            shot("04 Across",LS(829,1.61f,.53f),LS(128,1.61f,0),72);
            shot("05 West road",LayRoad(-1)+P(0,.13f,-9),LayBase(-1),72);
            shot("06 East road",LayRoad(1)+P(0,.72f,-9),LayBase(1),72);
            shot("07 West above",LayRoad(-1)+Y*1.62f,LayBase(-1)+Y*100,78);
            shot("08 Reeving",P(221,326,-2526),P(379,319,-2474),82);
            shot("09 Above the reef",LS(515,2,-3),P(500,17,-3000),75);
            shot("10 Above the bridge",P(545,332,-2075),P(188,405,-2525),78);
        });
    }
 }
}
