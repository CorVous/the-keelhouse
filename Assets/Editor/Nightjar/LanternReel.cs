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
    [MenuItem("Tools/Nightjar/Film Lantern")]
    static void ShortReel(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||s.path!=LanternScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open saved Lantern");
        var home=GameObject.Find("/The Long Fish").transform;
        var g=home.Find("Shadow engine");
        var wheel=home.Find("Hurdy wheel");
        var beater=home.Find("Beater");
        var targets=g.Cast<Transform>().Concat(new[]{wheel,beater}).ToArray();
        var rest=targets.Select(t=>(t.localPosition,t.localRotation,t.localScale)).ToArray();
        string folder="Library/NightjarReview/LanternReel";
        Directory.CreateDirectory(folder);
        try{
            CaptureDistrict(folder,shot=>{
                for(int j=0;j<432;j++){
                    float seconds=j/30f;
                    float a=seconds*PI/7.2f;
                    float active=SmoothStep(0,1,Min(seconds,14.4f-seconds)/1.36f);
                    float tow=.37f*Sin(a)*active;
                    float offset=seconds%1.8f-.36f;
                    beater.localRotation=Quaternion.AngleAxis(-32*SmoothStep(0,1,Abs(offset)/(offset<0?.262f:.463f)),Z);
                    wheel.localRotation=Quaternion.AngleAxis(-tow*Rad2Deg/.118f,Z);
                    var p=P(1.396f+tow,1.68f+.106f*active*Sin(a*3),-.72f);
                    g.Find("Lark in tow").localPosition=p;
                    for(int i=0;i<7;i++){
                        var t=g.Find("Reef link "+i);var rod=g.Find("Slide "+i);
                        t.localPosition=p;t.localRotation=Quaternion.AngleAxis(active*(11+i*1.37f)*Sin(a*3-i*.9f),Z);
                        rod.localPosition=P(p.x,.164f,-.658f);rod.localScale=P(1,p.y-.164f,1);
                        p-=t.localRotation*X*.49f;
                    }
                    void View(Vector3 from,Vector3 to,float fov)=>shot(j.ToString("D4"),from,to,fov);
                    if(j<54){
                        float u=SmoothStep(0,1,j/54f);
                        View(LC(-5.32f,3.49f,1.47f),LC(-4.83f+u*1.43f,2.28f-u*1.14f,.96f+u*.65f),57);
                    }else if(j<162){
                        float u=SmoothStep(0,1,(j-54)/108f);
                        View(LC(-.85f+.86f*u,6.003f-.41f*u,1.61f),LC(0,0,1.74f),49);
                    }else if(j<270){
                        float u=SmoothStep(0,1,(j-162)/108f);
                        View(LC(-1.46f+2.23f*u,-2.891f,1.643f),LC(-.37f+.51f*u,-.71f,1.76f),54);
                    }else if(j<366){
                        float u=SmoothStep(0,1,(j-270)/96f);
                        View(LC(.68f-1.06f*u,2.95f,1.63f),LC(.86f-1.78f*u,0,1.77f),42);
                    }else{
                        float u=SmoothStep(0,1,(j-366)/66f);
                        View(LC(-1.05f-u*.68f,8.88f+.47f*u,1.95f),LC(.36f,0,1.79f),58);
                    }
                }
            });
        }finally{for(int i=0;i<targets.Length;i++){targets[i].localPosition=rest[i].Item1;targets[i].localRotation=rest[i].Item2;targets[i].localScale=rest[i].Item3;}}
        File.WriteAllText(folder+"/Ready.txt","432 frames of the Lantern mesh assembly at 30 fps.");
    }
 }
}
