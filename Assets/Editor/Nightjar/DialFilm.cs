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
    [MenuItem("Tools/Nightjar/Film Dial")]
    static void FilmAlmanac(){
        if(SceneManager.GetActiveScene().path!=DialScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        const string output="Library/NightjarReview/HalfHour";
        Directory.CreateDirectory(output);
        var parent=GameObject.Find("/"+DialRoot).transform;
        var parts=new[]{"Winding handle","Twice daily","Daily","Next watch","Sounding needle","Tide signal","Follower 0","Follower 1"}.Select(x=>parent.Find(x)).ToArray();
        var pos=parts.Select(x=>x.localPosition).ToArray();var rot=parts.Select(x=>x.localRotation).ToArray();
        try{
            CaptureDistrict(output,shot=>{
                for(int j=0;j<288;j++){
                    float t=SmoothStep(0,1,(j-18)/252f);
                    float[] deg={-360*t,30+15*t,-60-7.5f*t,-7.5f*t,ReadingT(t),ReadingT(t)};
                    for(int k=0;k<6;k++)parts[k].localRotation=Quaternion.AngleAxis(deg[k],Z);
                    for(int k=0;k<2;k++)parts[6+k].localPosition=pos[k+1]+Y*(k==0?.148f:.052f)*Cos(deg[k+1]*Deg2Rad);
                    shot("desk"+j.ToString("D4"),CabinT(-.142f,1.82f,2.58f),CabinT(0,1.851f,.1f),51);
                    shot("signal"+j.ToString("D4"),TW(-26,122,316),TW(48,138,-45),50);
                }
            });
        }finally{
            for(int k=0;k<parts.Length;k++)parts[k].SetLocalPositionAndRotation(pos[k],rot[k]);
        }
    }
 }
}
