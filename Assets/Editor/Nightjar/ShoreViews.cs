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
    static void ShoreShots(Action<string,Vector3,Vector3,float> shot){
        void View(string name,float x,float z,float y,float a,float b,float h,float fov=72)=>shot(name,Atoll(x,z,y),Atoll(a,b,h),fov);
        shot("01 Intake",P(280,151.62f,2883),P(317,148,2904),72);
        shot("02 Gate",P(317.5f,151.62f,2896),P(317.5f,128,3010),70);
        shot("03 Slot",P(317.5f,130,3010),P(317,103,3111),76);
        shot("04 North face",P(379,213,3657),P(529,120,3069),61);
        shot("05 Neap",P(199,81,3162),P(517,8,3212),63);
        View("06 Reef from above",0,-32,99,0,17,-1,74);
        View("07 On the crest",0,46,3.62f,0,-11,25,74);
        View("08 West portal",-63,0,3.62f,0,0,-10);
        View("09 Waterline",-47,0,.14f,-23,2,-4);
        View("10 Into blue",-21,0,-5.91f,0,4,-6.73f);
        View("11 Bench",-9,1,-7.08f,0,8,-6.5f);
        View("12 Visitors book",1.34f,3.12f,-7.08f,.3f,10.2f,-5.84f,74);
        View("13 Cleaning station",-.52f,4,-7.31f,.26f,10.62f,-5.93f,50);
        View("14 At glass",0,6.94f,-7.08f,.26f,10.62f,-5.99f,61);
        View("15 Profile",-3.14f,6.45f,-7,.25f,10.62f,-5.98f,49);
        View("16 Corals",-3,6.46f,-7.45f,-3.2f,11.6f,-7.05f,53);
        View("17 Ascending",10.1f,2.8f,-7.08f,2,11,-6.4f);
        View("18 Desk",2.03f,3.51f,-7.2f,2.03f,4.43f,-7.78f,58);
        View("19 Fingerprint",2.09f,4.11f,-7.39f,2.03f,4.64f,-7.61f,42);
        View("20 Looking back",0,6.77f,-7.1f,2,1,-7.52f,88);
        View("21 Ledge",24,0,-5.24f,51,1,1);
        View("22 Passage",63,0,3.62f,110,13,15);
        View("23 Return road",198,37,42,260,-8,59);
        View("24 Tidal arch",0,9,-2.1f,-1,17,-6.9f,78);
        View("25 Along panes",-13,3,-7.13f,14,5,-6.86f);
        View("26 Sunken arcade",4,14,-4.5f,-12,45,-6,65);
        View("27 Two routes",0,374,323,0,-90,34,77);
        View("29 Scope",-1.61f,45.76f,3.64f,-1.96f,44.42f,3.28f,69);
        View("30 Wind house",292,-22,69,265,2,57,73);
        View("31 Low approach",-145,0,25.36f,-64,0,3.01f,75);
        View("32 Signature",-.31f,6.89f,-7.74f,.26f,10.09f,-6.21f,39);
        View("33 At rest",2.71f,5.76f,-7.52f,-.32f,10.3f,-5.96f,60);
        View("34 Seated west",-3.56f,4.86f,-7.47f,.26f,10.09f,-5.87f,67);
        View("35 Seated east",3.56f,5.8f,-7.47f,.26f,10.09f,-5.87f,67);
        View("28 Under wing",.72f,7,-7.63f,.4f,10.62f,-5.99f,53);
    }
    [MenuItem("Tools/Nightjar/Film Shore")]
    static void FilmShore(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||(SceneManager.GetActiveScene().path!=ShoreScene&&SceneManager.GetActiveScene().path!=WatersScene))throw new Exception("Open Shore in edit mode");
        var dir="Library/NightjarReview/Shore";Directory.CreateDirectory(dir);
        var mats=GameObject.Find("/The Visitors Book").GetComponentsInChildren<MeshRenderer>().Select(r=>r.sharedMaterial).Where(m=>m&&m.HasProperty("_SampleTime")).Distinct().ToArray();
        try{
            CaptureDistrict(dir,shot=>{
                for(int i=0;i<216;i++){
                    float u=i/215f;
                    foreach(var m in mats)m.SetFloat("_SampleTime",i/24f);
                    shot(i.ToString("D4"),Atoll(Lerp(1.21f,-1.58f,u),3.01f+3.1f*SmoothStep(0,1,u),-7.08f-.23f*Sin(PI*u)),Atoll(.26f,11.05f,-6.58f+.58f*u),Lerp(69,53,u));
                }
            });
        }finally{foreach(var m in mats)m.SetFloat("_SampleTime",-1);}
    }
 }
}
