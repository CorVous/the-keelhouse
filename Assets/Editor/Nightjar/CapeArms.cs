using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Arms(){
        // Split plate girders carry the lifting blocks for each of the ways.
        foreach(int s in sides){
            var foot=CP(s*19.7f,21.68f);
            Block(foot+Y*2.36f,2.34f,4.72f,2.66f,marine);
            Bar(foot-X*1.31f+Y*3.89f,foot+X*1.31f+Y*3.89f,.844f,bronze,24);
            Vector3 Arch(float i,float z,float h){
                float a=i*PI/48;
                return CP(s*(.92f+(18.79f+h)*Cos(a)),21.77f+z,4.27f+(11.73f+h)*Sin(a));
            }
            for(int i=0;i<24;i++){
                Vector3[] Profile(int k)=>new[]{Arch(k,-.69f,-1.3f),Arch(k,.69f,-1.3f),Arch(k,.69f,1.35f),Arch(k,-.69f,1.35f)};
                Join(Profile(i),Profile(i+1),peel);
                if(i==23)Cap(Profile(24),ox,true);
                foreach(int side in sides){
                    foreach(int lip in sides)Beam(Arch(i,side*.712f,lip*1.286f),Arch(i+1,side*.712f,lip*1.286f),.183f,.203f,peel);
                    if(i%2==0){
                        Beam(Arch(i,.77f*side,-1.36f),Arch(i,.77f*side,1.36f),.247f,.152f,peel);
                        for(int j=-2;j<=2;j++)Bar(Arch(i,.73f*side,j*.494f),Arch(i,side*.944f,j*.494f),.054f,bronze,6);
                    }
                }
            }
            foreach(int k in new[]{11,23}){
                var a=Arch(k,0,-1.21f);
                Block(a-Y*.51f,.661f,1.27f,.89f,gun);
                Bar(a-X*.61f-Y*.89f,a+X*.61f-Y*.89f,.44f,brass,16);
                foreach(int z in sides)Bar(a-Y*.89f+Z*z*.45f,a-Y*3.29f+Z*z*.45f,.041f,gun,6);
                Eyelet(a-Y*3.29f,.53f,.181f,.216f,bronze,20);
            }
            foreach(int k in new[]{2,16,24}){
                var p=Arch(k,0,1.29f);
                Bar(p,p+Y*.71f,.091f,gun,8);Lantern(p+Y*.868f,false,s==1);
            }
            Beam(foot+Y*3,CP(20.57f*s,11,.11f),.38f,.44f,bronze);
        }
        CapePart("Davit horns",1);
        var axis=CP(0,17.91f,1.27f);
        Block(CP(0,17.91f,.197f),4.356f,.391f,2.04f,marine);
        foreach(int s in sides){
            var a=axis+X*1.48f*s;
            Block(a-Y*.541f,.31f,1.136f,1.071f,ivy);
            foreach(int z in sides)Beam(a,a-Y*.96f+Z*z*.852f,.26f,.171f,bronze);
            Bar(a-X*.26f,a+X*.26f,.307f,gun,20);
            Bar(axis+X*1.27f*s,axis+X*1.12f*s,1.02f,brass,32);
            for(int j=0;j<12;j++)Bar(axis+X*1.28f*s+DialDir(j*PI/6)*.89f,axis+X*1.36f*s+DialDir(j*PI/6)*.89f,.048f,gun,6);
        }
        Bar(axis-X*2.24f,axis+X*2.24f,.157f,bronze,16);
        Bar(axis-X*1.13f,axis+X*1.13f,.638f,gun,24);
        GearX(axis-X*1.932f,.82f,32,.129f,0,brass);
        foreach(int s in sides){
            var w=axis+X*2.19f*s;
            Eyelet(w,.683f,.079f,.116f,bronze);
            for(int j=0;j<7;j++)Beam(w,w+DialDir(j*PI*2/7)*.669f,.048f,.049f,copper);
            Bar(w+Y*.562f,w+Y*.562f+X*s*.215f,.056f,wood);
        }
        CapePart("Recovery engine",4);
        for(int j=0;j<29;j++){
            var a=axis+X*(j-14)*.076f;
            Drum(a-X*.036f,a,.667f,.716f,gun,24,false);
            Drum(a,a+X*.036f,.716f,.667f,j%2==0?slate:bronze,24,false);
        }
        var hawse=Slip(0,30,1.46f);
        Bar(axis+Y*.704f,CP(0,22,1.296f),.066f,gun,8);
        Bar(CP(0,22,1.296f),hawse,.061f,gun,8);
        Bar(CP(-.415f,22,1.173f),CP(.415f,22,1.173f),.097f,bronze,12);
        Eyelet(hawse+Z*.117f,.197f,.058f,.067f,brass);
        CapePart("Haul line",4,false);
        for(int i=0;i<3;i++){
            var a=CP(-14.37f+i*1.83f,16.17f);
            Bar(a,a+Y*1.12f,.277f,marine,12);
            Bar(a+Y*1.07f,a+Y*1.2f,.379f,brass,16);
            for(int j=0;j<7-i;j++)RingAt(a+Y*(j*.099f+.061f),.663f+j*.007f,.088f,rope,16);
        }
        var sign=CP(-3.66f,9.91f);
        Block(sign+Y*1.58f,2.12f,.64f,.157f,marine);
        Lettering("CAPE",sign+Y*1.58f+Z*.089f,-X,.421f,cream);
        Block(sign+Y*.685f,.148f,1.371f,.15f,gun);
        CapePart("Tow rope",0);
        routes.Add(("Capstan both sides",new[]{CP(-5.55f,18),CP(-3.55f,18),CP(-3.55f,15),CP(3.55f,15),CP(3.55f,18),CP(5.55f,18)}));
        routes.Add(("Mooring line",new[]{CP(-5.5f,12),CP(-9.16f,12),CP(-16.86f,12.43f),CP(-16.88f,18.33f),CP(-9.51f,18.46f)}));
        Loop("Wind in the horns","Lower air",axis+Y*8,7,46,.53f,1.11f);
    }
 }
}
