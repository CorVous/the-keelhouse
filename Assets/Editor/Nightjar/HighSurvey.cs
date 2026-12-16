using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string LiftScene="Assets/Scenes/Keelhouse High Water.unity",LiftRoot="Whistling road",LiftOut=Out+"/High Water";
    static float Lip(int j)=>pipesH[j]+1.4f;
    static Vector3 HalfWay(int j)=>Well(j)+Y*((Lip(j)-stages[j])*.5f);
    static Vector3 LipCenter(int j)=>Well(j)+Y*(Lip(j)-stages[j]);
    static float RadialGap(int j,Vector3 u){
        var dist=180f;
        if(j>0)dist=Min(dist,Vector3.Angle(u,Vector3.ProjectOnPlane(Well(j-1)-Well(j),Y)));
        if(j<10)dist=Min(dist,Vector3.Angle(u,Vector3.ProjectOnPlane(Well(j+1)-Well(j),Y)));
        return dist;
    }
    [MenuItem("Tools/Nightjar/Sound shafts")]
    static void SoundShafts(){
        if(SceneManager.GetActiveScene().path!=ChoirScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Physics.SyncTransforms();Directory.CreateDirectory(LiftOut);
        var log=new List<string>();
        for(int j=0;j<11;j++){
            var c=Well(j);var entries=new List<string>();int count=0;
            foreach(int r in new[]{46,43,49,39,35,31,27,23,19}){
                float best=-999;string msg="";int found=0;
                if(j==0&&r<43)continue;
                for(int a=0;a<360;a+=2){
                    var u=Rad(a*Deg2Rad);var w=Vector3.Cross(Y,u);
                    float gap=RadialGap(j,u);
                    if(gap<25)continue;
                    bool Clear(Vector3 center,Vector3 extents)=>!Physics.CheckBox(center,extents,Quaternion.LookRotation(-w),~0,QueryTriggerInteraction.Ignore);
                    float start=j==0?36.95f:10.1f;
                    float stop=r-2.69f;
                    if(!Clear(c+u*((start+stop)/2)+Y*1.72f,P((stop-start)*.5f,1.95f,1.68f)))continue;
                    if(!Clear(c+u*(r-4.5f)+Y*1.57f,P(2.58f,1.81f,4.74f)))continue;
                    var shaft=c+u*r;float h=Lip(j)-c.y;
                    if(!Clear(shaft+Y*(h*.5f+3.15f),P(2.07f,h*.5f+3.48f,4.44f)))continue;
                    if(!Clear(c+u*(j==0?33:6)+Y*1.41f,P(j==0?2:1.9f,1.18f,1.4f)))continue;
                    found++;count++;
                    float margin=0;
                    for(float extra=.5f;extra<=3;extra+=.5f){
                        if(!Clear(shaft+Y*(h*.5f+3.15f),P(2.07f+extra,h*.5f+3.48f,4.44f+extra)))break;
                        margin=extra;
                    }
                    float merit=Min(70,gap)*.062f+margin;
                    if(merit<=best)continue;
                    best=merit;msg=$"r{r} a{a} gap{gap:F0} spare{margin}";
                }
                if(found>0)entries.Add(msg);
            }
            log.Add(j+" "+calls[j]+" "+count+" valid. "+string.Join(" | ",entries));
        }
        File.WriteAllLines(LiftOut+"/Survey.txt",log);
    }
 }
}
