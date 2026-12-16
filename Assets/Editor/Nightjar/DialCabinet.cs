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
    void CabinetT(){
        Vector3 A(float x,float y,float z)=>CabinT(x,y,z);
        // The back is a relief drawing of the building that houses the instrument.
        Block(A(0,1.845f,-.616f),3.2f,1.5f,.052f,enamelT);
        foreach(int s in sides){
            Block(A(1.617f*s,1.842f,-.65f),.048f,1.53f,.061f,gilt);
            Block(A(0,1.842f+.744f*s,-.65f),3.201f,.041f,.061f,gilt);
            Block(A(1.617f*s,1.849f,-.404f),.079f,1.71f,.104f,bronze);
            Block(A(0,1.856f+.827f*s,-.389f),3.29f,.062f,.099f,bronze);
            for(int j=0;j<3;j++){
                var u=A(s*(1.32f+.085f*j),1.66f,-.661f);
                foreach(int t in sides)Beam(u,u+P(-s*.061f,t*.097f,0),.021f,.033f,ivoryT);
            }
        }
        var centre=A(0,1.744f,-.656f);
        for(int i=-20;i<20;i++){
            Vector3 B(int k)=>P(1.24f*Sin(k*PI/40),.614f*Cos(k*PI/40),0);
            Face(centre,centre+B(i),centre+B(i+1),centre,ivoryT);
            if(i%3==0)Beam(centre+B(i)-Z*.018f,centre+B(i)-Y*B(i).y-Z*.018f,.021f,.017f,metalT);
        }
        Block(centre-Z*.028f,2.476f,.075f,.045f,bronze);
        for(int j=-6;j<=6;j++){
            var u=centre+X*j*.188f;
            Block(u-Y*.249f,.071f,.452f,.041f,ivoryT);
            Block(u-Y*.421f,.13f,.144f,.065f,ochreT);
        }
        var face=centre-Z*.055f;
        for(int j=-15;j<15;j++)Face(face,face+SweepT(j*6)*.504f,face+SweepT(j*6+6)*.504f,face,coalT);
        SectorT(face,.514f,.035f,.043f,gilt,-90,90,44);
        for(int k=-9;k<=9;k++){
            var d=SweepT(k*9);
            Beam(face-Z*.019f+d*.44f,face-Z*.019f+d*(k%3==0?.299f:.374f),.017f,.017f,ivoryT);
        }
        Beam(face-Z*.044f-SweepT(-39)*.199f,face-Z*.044f+SweepT(-39)*.517f,.035f,.03f,redT);
        Bar(face,face-Z*.089f,.047f,gilt,18);
        for(int i=0;i<3;i++)Block(A(0,1.17f+.025f*i,-.693f),2.716f-i*.157f,.011f,.01f,metalT);
        // Round bearing plates with day and moon inlays.
        foreach(int s in sides){
            var p=A(s*1.22f,2.22f,-.405f);
            Bar(p,p+Z*.037f,.288f,bronze,36);
            Bar(p,p+Z*.048f,.256f,enamelT,36);
            Bar(p,p+Z*.058f,s<0?.092f:.147f,s<0?ochreT:ivoryT,32);
            if(s>0)Bar(p+X*.063f+Y*.041f,p+X*.063f+Y*.041f+Z*.066f,.129f,enamelT,26);
            else for(int i=0;i<12;i++)Beam(p+Z*.052f+SweepT(i*30)*.125f,p+Z*.052f+SweepT(i*30)*.206f,.016f,.016f,gilt);
            for(int j=0;j<8;j++){
                var u=A(1.617f*s,1.17f+.193f*j,-.34f);
                Bar(u-Z*.044f,u+Z*.025f,.018f,gilt,6);
            }
        }
        foreach(float x in new[]{-.31f,.35f}){
            var p=A(x,1.826f,-.058f);
            Block(p+Y*.038f-Z*.03f,.096f,.223f,.067f,gun);
            Block(p+Y*.13f-Z*.17f,.072f,.041f,.428f,bronze);
            foreach(float y in new[]{-.03f,.105f})Block(p+Y*y,.099f,.032f,.083f,ochreT);
        }
        // Two dipping pens, the ink well and drying pots.
        var pot=A(-2.022f,1.084f,.379f);
        Drum(pot,pot+Y*.109f,.066f,.047f,enamelT,14);Bar(pot+Y*.109f,pot+Y*.127f,.053f,gilt);
        for(int i=0;i<2;i++){
            var end=pot+P(.056f*(i*2-1),.361f-i*.074f,.044f);
            Drum(pot+Y*.082f,end,.011f,.007f,wood);
            Drum(end,end+P(.031f*(2*i-1),.103f,.017f),.024f,.001f,ivoryT);
        }
        var mug=A(3.523f,1.084f,.284f);
        Drum(mug,mug+Y*.154f,.062f,.082f,metalT,24);
        Bar(mug+Y*.143f,mug+Y*.159f,.083f,ivoryT,22);
        Bar(mug+Y*.155f,mug+Y*.161f,.073f,wood,22);
        SectorT(mug+Y*.081f+X*.069f,.059f,.018f,.023f,metalT,-180,0,16);
        DialPart("Elevation and instrument case",0);
        // Tie pendant rods into the roof rather than leaving their ends in space.
        foreach(float x in new[]{2,-2.62f})Beam(A(x,4.328f,-4.58f),A(x,4.328f,4.58f),.115f,.128f,wood);
        DialPart("Hangers",3);
    }
 }
}
