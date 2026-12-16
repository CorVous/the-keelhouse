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
    [MenuItem("Tools/Nightjar/Film Mat")]
    static void MatFilm(){
        if(SceneManager.GetActiveScene().path!=MatScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        const string path="Library/NightjarReview/Weavers";
        Directory.CreateDirectory(path);
        CaptureDistrict(path,shot=>{
            void Take(int n,Vector3 a,Vector3 b,Vector3 p,Vector3 q,float f){
                for(int i=0;i<96;i++){
                    float u=i/95f;
                    u=Lerp(u,SmoothStep(0,1,u),.4f);
                    shot((n*96+i).ToString("D4"),Vector3.Lerp(a,b,u),Vector3.Lerp(p,q,u),f);
                }
            }
            Take(0,P(-231.45f,8.63f,-71),P(-231.42f,7.41f,-65),P(-226,2.46f,-44),P(-226,2.16f,-44),48);
            Take(1,P(-225.97f,3.18f,-36),P(-226,3.16f,-41.42f),P(-227.62f,2.41f,-45),P(-229.3f,2.49f,-44.66f),71);
            Take(2,P(-227.43f,2.86f,-43.02f),P(-227.93f,2.59f,-43.82f),P(-229.17f,2.51f,-43.66f),P(-229.3f,2.35f,-43.47f),56);
            Take(3,P(-228.21f,2.9f,-45.17f),P(-228.62f,2.77f,-45.53f),P(-229.08f,2.54f,-45.36f),P(-229.04f,2.588f,-45.42f),48);
            Take(4,P(-217.22f,1.42f,-44),P(-214.04f,.38f,-44),P(-215.55f,-.009f,-47.21f),P(-216.17f,-.052f,-47.17f),58);
            Take(5,P(-212.17f,.36f,-44),P(-217.68f,1.54f,-44),P(-225.88f,2.67f,-44),P(-227.85f,2.31f,-43.84f),66);
            Take(6,P(-226,3.16f,-45.41f),P(-226,3.16f,-41.07f),P(-225,2.93f,-38),P(-222.03f,3.18f,-30.16f),73);
        });
    }
 }
}
