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
    [MenuItem("Tools/Nightjar/Film Splice")]
    static void FilmLay(){
        if(SceneManager.GetActiveScene().path!=LayScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        const string place="Library/NightjarReview/LongSplice";
        Directory.CreateDirectory(place);
        var rig=GameObject.Find("/"+LayRoot+"/Sample winder").transform;
        var line=rig.Find("Three yarns/Splice Training rope").GetComponent<Renderer>();
        var prior=line.sharedMaterial;
        var sample=new Material(prior);line.sharedMaterial=sample;
        var parts=new[]{"Flyer","Tailstock","Lead/Deadweight","Lead/Drop","Pull","Lead block"}.Select(x=>rig.Find(x)).ToArray();
        var pos=parts.Select(x=>x.localPosition).ToArray();var rot=parts.Select(x=>x.localRotation).ToArray();var scale=parts.Select(x=>x.localScale).ToArray();
        try{
            CaptureDistrict(place,shot=>{
                for(int i=0;i<576;i++){
                    float t=i/24f;
                    float theta=20*PI*SmoothStep(0,1,(t-6)/12);
                    float span=Sqrt(17.64f-Pow(.042f*theta,2));float rise=4.2f-span;
                    parts[0].localRotation=Quaternion.AngleAxis(theta*Rad2Deg,X);
                    parts[1].localPosition=X*span;parts[2].localPosition=Y*(rise-1.31f);
                    parts[3].localScale=P(1,1.31f-rise,1);parts[4].localScale=P(.84f+rise,1,1);
                    parts[5].localRotation=Quaternion.AngleAxis(rise*Rad2Deg/.116f,Z);
                    sample.SetFloat("_Arc",theta);
                    void F(Vector3 a,Vector3 b,float fov)=>shot(i.ToString("D4"),a,b,fov);
                    if(t<3)F(P(530+t*14,367+t*5,-3530+t*33),P(530,365,-2470),45);
                    else if(t<6)F(LP(771.91f-(t-3)*1.355f,1.61f,.29f),LP(753,1.51f,-3.33f),78);
                    else if(t<10)F(LP(778.2f-(t-6)*.189f,1.85f,-.93f),LP(778.34f,1.32f,1.81f),64);
                    else if(t<14.5f)F(LP(775.368f+(t-10)*.64f,1.748f,1.193f),LP(776.06f+(t-10)*.64f,1.493f,1.853f),52);
                    else if(t<18.5f)F(LP(780.66f+(t-14.5f)*.21f,1.32f,.093f),LP(780.29f,1.028f,1.89f),61);
                    else if(t<21)F(LP(778.09f+(t-18.5f)*.176f,1.85f,-.93f),LP(778.34f,1.32f,1.81f),64);
                    else F(LP(529,1.64f,-7.81f-(t-21)*.301f),P(530,55,-2910),75);
                }
            });
        }finally{
            for(int k=0;k<parts.Length;k++){parts[k].SetLocalPositionAndRotation(pos[k],rot[k]);parts[k].localScale=scale[k];}
            line.sharedMaterial=prior;Object.DestroyImmediate(sample);
        }
    }
 }
}
