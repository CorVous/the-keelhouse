using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string FlScene="Assets/Scenes/Keelhouse Flow.unity",FlOut=Out+"/Flow",FlDir=Dir+"/Flow",FlName="The high and low gates";
    [MenuItem("Tools/Nightjar/Survey Flow")]
    static void FlSite(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HvScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Havens first");
        FlViews(FlOut+"/Before");
        var text=new System.Collections.Generic.List<string>();
        foreach(var f in GameObject.Find("/Rain Comb").GetComponentsInChildren<MeshFilter>()){
            var m=f.GetComponent<MeshRenderer>();var b=m.bounds;
            text.Add($"{f.name} | {f.sharedMesh.name} | {m.sharedMaterial.name} | {b.min:F3} {b.max:F3} | {f.GetComponent<MeshCollider>()!=null}");
        }
        File.WriteAllLines(FlOut+"/Site.txt",text);
    }
    static void FlViews(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            float e=RunZ(1464),w=RunZ(1000);
            shot("01 Last bridge",Wet(1452,0,18.14f),P(1467,18,e),68);
            shot("02 Head bay",P(1432,33,e+25),P(1465,19,e),68);
            shot("03 Outside bend",P(1491,32,e-25),P(1462,20,e),78);
            shot("04 Gallery turn",Wet(1461,14,18.14f),P(1466,18,e),77);
            shot("05 Collector",P(1476,64,743),P(1336,40,789),68);
            shot("06 Fork",P(1238,29.94f,786.6f),P(1243,30,789),78);
            shot("07 Bywash",P(1381,17.96f,818),P(1350,21,782),66);
            shot("08 First bridge",Wet(1012,0,18.14f),P(998,15.45f,w),72);
            shot("09 West bank",Wet(1005,14,18.14f),P(997,15.24f,w),75);
            shot("10 Low gate",P(967,23.1f,w-23),P(999,13,w),69);
            shot("11 Sound",P(958,1.18f,w+4),P(999,9,w),61);
            shot("12 Approach",P(974,22,750),P(996,14,w),68);
            shot("13 Down the race",P(1486,98,790),P(1090,20,790),72);
            shot("14 At the winch",P(1412,28,805),P(1441,23,786),72);
        });
    }
 }
}
