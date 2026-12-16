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
    const string SrOut=Out+"/Wash",SrDir=Dir+"/Wash",SrScene="Assets/Scenes/Keelhouse Wash.unity";
    static Vector3 SrGate(float z)=>Vector3.Lerp(P(902,54,-1620),P(879,20,-960),(z+1620)/660);
    [MenuItem("Tools/Nightjar/Survey Wash")]
    static void SrSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LitScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Saved Littoral required");
        Directory.CreateDirectory(SrOut);Physics.SyncTransforms();
        var log=new List<string>();
        foreach(int z in new[]{-1480,-1190}){
            var p=SrGate(z);log.Add("Gate "+p);
            for(int j=-4;j<=4;j++)for(int i=4;i<11;i++){
                var q=p+P(i,3,j);
                foreach(var hit in Physics.RaycastAll(q,-Y,6,~0,QueryTriggerInteraction.Ignore))
                    log.Add(j+" | "+i+" | "+hit.collider.name+" at "+hit.point.ToString("F2"));
            }
        }
        for(int x=910;x<1180;x+=5){
            var hits=Physics.RaycastAll(P(x,110,-1338),-Y,135,~0,QueryTriggerInteraction.Ignore);
            foreach(var hit in hits)log.Add("Upper "+x+" | "+hit.collider.name+" "+hit.point.ToString("F2"));
        }
        foreach(var f in Object.FindObjectsOfType<MeshRenderer>())if(f.sharedMaterials.Any(m=>m&&m.shader.name==SurfaceShader)&&
            f.bounds.Intersects(new Bounds(P(1040,0,-1340),P(335,30,427))))log.Add("Water "+f.name+" "+f.bounds);
        File.WriteAllLines(SrOut+"/Survey.txt",log);
        SrShots(SrOut+"/Before");
    }
    static void SrShots(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void V(string name,float x,float y,float z,float a,float h,float b,float fov=68)=>shot(name,P(x,y,z),P(a,h,b),fov);
            shot("01 East Lock",SrGate(-1480)+Y*1.64f,P(1004,19,-1480),69);
            shot("02 Northern stair",SrGate(-1190)+Y*1.64f,P(1018,10,-1214),69);
            V("03 Above the forest",938,208,-1587,1040,12,-1348,75);
            V("04 Under DRAFT",1011,3,-1293,1062,11,-1360);
            V("05 First trees",1012,17,-1490,1061,9,-1519);
            V("06 By the water",1092,2.3f,-1453,1065,9,-1494);
            V("07 The causeway",1085,8,-1382,1060,4,-1311);
            V("08 The return",1032,5,-1246,993,12,-1240);
            V("09 From the north",1090,106,-1073,1018,7,-1327);
            V("10 West window",846,71,-1346,1060,22,-1368);
            V("11 The station bridge",1052,66,-1338,1074,2,-1430);
            V("12 East bank",1163,25,-1468,1060,9,-1468);
        });
    }
 }
}
