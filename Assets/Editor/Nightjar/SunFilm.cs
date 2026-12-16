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
    [MenuItem("Tools/Nightjar/Film Sun")]
    static void FilmCitrus(){
        if(SceneManager.GetActiveScene().path!=CitrusScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        const string path="Library/NightjarReview/Daylight";
        Directory.CreateDirectory(path);
        CaptureDistrict(path,shot=>{
            for(int i=0;i<528;i++){
                int section=i/96;
                float t=i/24f;
                void Camera(Vector3 eye,Vector3 target,float fov)=>shot(i.ToString("D4"),eye,target,fov);
                if(section==0){
                    float z=-21.59f+1.37f*t;
                    Camera(LCit(-.11f,z,1.575f),LCit(3.61f,z+9,2.24f),72);
                }else if(section==1){
                    float z=-18.75f+.73f*(t-4);
                    Camera(LCit(.21f,z,1.694f),LCit(-2.17f,z+1.82f,1.82f),60);
                }else if(section==2){
                    float z=-11.11f+1.24f*(t-8);
                    Camera(LCit(.19f,z,1.599f),LCit(2.26f,z+4.01f,2.27f),67);
                }else if(t<18){
                    float x=.28f+2.57f*(t-12);
                    Camera(LCit(x,4,1.609f),LCit(69,38,20),64);
                }else{
                    float z=28.65f+.923f*(t-18);
                    Camera(LCit(61.08f,z,1.64f),LCit(69,38,6.41f+(t-18)*3.3f),83);
                }
            }
        });
        CaptureDistrict(path,shot=>{
            shot("South gallery",GillWalk(-1684,0)+Y*1.62f,GillWalk(-1738,0)+Y*3.7f,65);
        });
    }
 }
}
