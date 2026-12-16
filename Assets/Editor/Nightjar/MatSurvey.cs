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
    const string MatDir=Dir+"/Mat",MatOut=Out+"/Mat",MatScene="Assets/Scenes/Keelhouse Mat.unity",MatName="The Last Mat";
    [MenuItem("Tools/Nightjar/Survey Mat")]
    static void MatSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||s.path!=EggScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Saved Sieve required");
        Directory.CreateDirectory(MatOut);Physics.SyncTransforms();
        var bearing=new List<string>();
        for(int x=-232;x<=-210;x++)for(int z=-49;z<=-39;z++){
            foreach(var hit in Physics.RaycastAll(P(x,16,z),-Y,24,~0,QueryTriggerInteraction.Ignore))
                bearing.Add(hit.collider.name+" "+hit.point.ToString("F2"));
        }
        File.WriteAllLines(MatOut+"/Depths.txt",bearing);
        MatViews(MatOut+"/Before");
    }
    static void MatViews(string where){
        Directory.CreateDirectory(where);
        CaptureDistrict(where,shot=>{
            void V(string name,float x,float y,float z,float a,float h,float b,float fov=68)=>shot(name,P(x,y,z),P(a,h,b),fov);
            V("01 The lower fork",-222,3.61f,-7,-215,2.4f,-17,78);
            V("02 From the cut",-215,3.29f,-22,-224,3,-41,63);
            V("03 Straw roof",-223.96f,3.2f,-36,-227.5f,2.59f,-45,73);
            V("04 The work floor",-226,3.16f,-41.7f,-228.53f,2.52f,-44.68f,74);
            V("05 Heddles",-227.59f,2.92f,-43.66f,-229.31f,2.38f,-43.54f,59);
            V("06 One stitch",-228.2f,2.88f,-45.35f,-228.99f,2.57f,-45.42f,48);
            V("07 A place to sit",-226.87f,2.97f,-44,-229.73f,2.38f,-42.12f,55);
            V("08 The low slip",-224.53f,3.16f,-44,-213,-.73f,-44,73);
            V("09 Coming out",-213.26f,.36f,-44,-226,2.96f,-44,73);
            V("10 Wet mat",-216.27f,1.12f,-44.09f,-215,-.13f,-47.76f,58);
            V("11 The channel",-206.82f,.36f,-44,-227,1,-44,49);
            V("12 Between roots",-231,5.55f,-57,-230,7,-77,77);
            V("13 Back to the loom",-231,8.46f,-71,-226,1.76f,-43,48);
            V("14 The high fork",-220.13f,11.28f,-87.24f,-231,8,-71,71);
            V("15 Over the crossing",-216,17,-54,-225,1,-44,78);
            V("16 Above the fen",-230,84,-54,-228,1,-44,76);
            V("17 The bank",-223.63f,3.12f,-45.82f,-216,-.32f,-48.2f,59);
            V("18 Second spring",-223.74f,3.12f,-42.3f,-215,-.32f,-39,58);
            V("19 Halfway",-228.8f,4.33f,-52,-227,2.56f,-44,70);
            V("20 The weavers view",-228.37f,2.76f,-42.13f,-219,.59f,-45,70);
        });
    }
 }
}
