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
    static Vector3 PlayLight=>LC(0,-4.65f,1.73f);
    static Vector3 BeatCentre=>LC(-4.876f,2.351f,.882f);
    void PlayhouseScreen(){
        // Load is carried out to the four cast shoes by paired bent-laminated arches.
        Vector3 Arch(float a,float z,float d=0)=>LC(5.16f*Cos(a)*(1+d/5.16f),z,(5.035f+d)*Sin(a));
        foreach(float z in new[]{.3f,-1.72f}){
            for(int i=0;i<40;i++){
                float a=PI*i/40,b=PI*(i+1)/40;
                for(int k=-2;k<=2;k++){
                    float d=k*.067f;
                    Beam(Arch(a,z,d),Arch(b,z,d),.27f,.074f,k%2==0?dryOak:wood);
                }
                if(i%4==0)Beam(Arch(a,z),Arch(a+.068f,z),.326f,.379f,bronze);
            }
            foreach(int s in sides){
                var p=LC(s*5.16f,z);
                Block(p+Y*.19f,.592f,.38f,.64f,gun);
                Block(p+Y*.44f,.447f,.146f,.471f,brass);
            }
        }
        foreach(int s in sides)foreach(float y in new[]{.143f,3.562f}){
            var p=LC(3.598f*s,0,y);
            Bar(p,LC(3.598f*s,0,y>.4f?.115f:3.64f),.037f,bronze,10);
            Bar(p,LC(-3.598f*s,0,y),.048f,wood,12);
        }
        for(int i=0;i<=12;i++){
            float u=PI*i/12;
            Beam(Arch(u,-1.73f),Arch(u,.3f),.139f,.163f,wood);
            if(i>0&&i<12)Bar(Arch(u,.419f),Arch(u,.513f),.067f,gilt,10);
        }
        Block(LC(0,-1.05f,.095f),7.3f,.18f,1.84f,tarSalt);
        Block(LC(0,-1.86f,.31f),7.38f,.37f,.141f,wood);
        StagePart("Laminated bow",0,true);
        // Keep the receiver planar so the cast edges coincide with the real cutouts.
        Face(LC(-3.6f,0,.134f),LC(3.6f,0,.134f),LC(3.6f,0,3.56f),LC(-3.6f,0,3.56f),clothL);
        Face(LC(-3.6f,0,.134f),LC(-3.6f,0,3.56f),LC(3.6f,0,3.56f),LC(3.6f,0,.134f),clothL);
        StagePart("Kite silk",4,true);
        foreach(int s in sides){
            var bot=LC(3.6f*s,0,.144f);var top=LC(3.6f*s,0,3.562f);
            Bar(bot,LC(5.14f*s,.3f,.42f),.029f,rope);
            Bar(top,Arch(s>0?.876f:PI-.876f,.3f),.026f,rope);
            for(int j=0;j<17;j++){
                var p=Vector3.Lerp(bot,top,(j+.5f)/17);
                Line(p-X*.063f*s+Z*.006f,p+X*s*.058f+Z*.008f,.032f,.009f,rope);
            }
        }
        for(int i=0;i<=26;i++){
            float x=(i-13)*.267f;
            var p=LC(x,.036f,3.512f);
            Bar(p,p+P(.034f,.099f,0),.01f,rope,5);
            if(i%3==1)Line(p,Arch(Acos(x/5.16f),.29f),.042f,.014f,rope);
        }
        StagePart("Sail bindings",2);
        // Horn lantern at the focus, outside the operators' passage.
        var focus=PlayLight;
        Bar(focus-Y*1.71f,focus-Y*.29f,.093f,gun,10);
        Drum(focus-Y*1.732f,focus-Y*1.576f,.47f,.283f,bronze,12);
        Bar(focus-Y*.31f,focus+Y*.311f,.217f,lamp,12);
        Drum(focus-Y*.37f,focus-Y*.299f,.226f,.354f,bronze);
        Drum(focus+Y*.306f,focus+Y*.532f,.398f,.094f,bronze);
        Bar(focus+Y*.51f,focus+Y*.69f,.077f,gun);
        foreach(int s in sides)foreach(int j in sides){
            var p=focus+P(s*.192f,0,j*.192f);Bar(p-Y*.33f,p+Y*.352f,.018f,brass);
        }
        for(int j=0;j<10;j++){
            var angle=-PI*.5f+PI*j/10;
            Vector3 Pt(float u,float h)=>focus+P(.49f*Sin(u),h,-.393f*Cos(u));
            Face(Pt(angle,-.459f),Pt(angle+.316f,-.459f),Pt(angle+.316f,.438f),Pt(angle,.438f),giltL);
        }
        // Drive below the beam, out of the optical path.
        foreach(float z in new[]{-.72f,-1.13f})Bar(LC(-3.95f,z,.21f),LC(3.95f,z,.21f),.049f,gun,10);
        foreach(int s in sides){
            Block(LC(s*3.85f,-.92f,.23f),.174f,.45f,.653f,bronze);
            Bar(LC(s*3.85f,-.92f,.23f),LC(s*3.85f,-1.361f,.23f),.039f,gun);
        }
        StagePart("Bullseye",1,true);
        routes.Add(("Front of house",new[]{LC(-8.92f,4.23f),LC(-7.62f,1.42f),LC(-5.9f,1.42f),LC(0,1.42f),LC(8.7f,1.42f)}));
        routes.Add(("Players lane",new[]{LC(-9.96f,-7),LC(-7.39f,-7),LC(-7.39f,-4.07f),LC(-5.57f,-3.62f),LC(0,-3.14f),LC(5.56f,-3.14f),LC(7.4f,-2.96f),LC(7.4f,2.12f)}));
        routes.Add(("Around the lamp",new[]{LC(-1.28f,-3.14f),LC(-1.28f,-5.64f),LC(2,-5.74f),LC(2,-3.14f)}));
        routes.Add(("Prompt side",new[]{LC(-7.62f,1.42f),LC(-7.62f,-2.94f),LC(-7.39f,-7)}));
        routes.Add(("Balcony side",new[]{LC(8.7f,1.42f),LC(8.79f,8.69f),LC(9.97f,9)}));
    }
 }
}
