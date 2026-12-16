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
    void WatchLay(int s,Vector3 p){
        Vector3 A(float x,float h,float z)=>p+P(x,h,z);
        // Sight the centre of the shell with the two brass rings on the yardarm.
        var pivot=A(0,1.23f,-18.205f);
        var target=P(530,71,-2856);
        var axis=(target-pivot).normalized;var right=Vector3.Cross(axis,Y).normalized;var up=Vector3.Cross(right,axis).normalized;
        Block(A(0,.389f,-17.735f),.471f,.782f,.515f,inkLay);
        Beam(A(0,.685f,-17.71f),A(0,.685f,-18.205f),.239f,.164f,gun);
        Bar(A(0,.685f,-18.205f),pivot-up*.215f,.094f,bronze,14);
        var aft=pivot-axis*.237f;var fore=pivot+axis*1.67f;
        Beam(aft-up*.196f,fore-up*.267f,.104f,.114f,bronze);
        for(int i=0;i<2;i++){
            var c=i==0?aft:fore;float r=i==0?.124f:.417f;
            Vector3 Q(int j)=>c+r*(Cos(j*PI/16)*up+Sin(j*PI/16)*right);
            for(int j=0;j<32;j++)Bar(Q(j),Q(j+1),.019f,i==1?ochreT:metalT);
            foreach(int k in sides){
                Bar(c+right*k*(r-.026f),c+right*k*r,.008f,bronze);
                Bar(c+up*k*(r-.059f),c+up*k*r,.008f,bronze);
            }
        }
        Bar(pivot-up*.167f,pivot-up*.276f,.041f,gun);
        foreach(int t in sides){
            var q=A(4.71f*t,.447f,-12);
            Block(q,.811f,.169f,4.91f,wood);
            Block(q+Y*.112f,.758f,.105f,4.716f,s<0?madderL:blueL);
            foreach(int i in sides)Block(q+Z*i*1.934f-Y*.237f,.545f,.446f,.26f,bronze);
        }
        for(int k=-5;k<=5;k++){
            var u=A(k*.81f,0,-17.85f);
            int length=(int)(6+4*Sin(k*.52f));
            if(Abs(k)<=1)continue;
            if(s<0){
                Block(u+Y*1.593f,.081f,3.19f,.093f,spruceL);
                Bar(u+Y*2.751f,u+Y*3.18f,.116f,bronze);
                Bar(u+Y*2.750f,u+Y*(2.75f+.361f*length),.038f,inkLay);
                foreach(int t in sides)Beam(u+Y*(2.75f+.361f*length),u+Y*(2.75f+.361f*length)+X*t*.318f,.066f,.084f,ivoryT);
            }else{
                for(int j=0;j<length;j++){
                    var a=u+Y*(1.23f+.092f*j);
                    Block(a,.664f,.063f,.104f,j%3==0?ochreT:metalT);
                }
                Bar(u,u+Y*(1.3f+.092f*length),.043f,gun);
            }
        }
        LayPart("Alignment sight "+s,0,true);
        routes.Add(("Watch "+s,new[]{A(0,0,-5.9f),A(0,0,-11),A(0,0,-14.52f),A(2,0,-14),A(2,0,-16.9f)}));
    }
    void CraneHeads(){
        foreach(int s in sides){
            // Keep the original mast and boom dimensions. Fit separate cheek plates and truss panels.
            Vector3 D(float x,float y,float z)=>P(530+s*(420+x),y,-2480+z);
            foreach(int t in sides){
                var a=D(239,116,398*t);var b=D(0,512,0);
                var e=Vector3.Cross(Y,b-a).normalized;
                for(int j=0;j<12;j++){
                    var p=Vector3.Lerp(a,b,j/12f);var q=Vector3.Lerp(a,b,(j+1)/12f);
                    Beam(p,q,83,65.7f,j<3?inkLay:Shade(redT,.89f+.04f*Sin(j)));
                    Beam(p,p+(q-p)*.094f,85,69.2f,j%4==0?honeyL:bronze);
                    foreach(int k in sides){
                        Beam(p+e*k*41,q+e*k*41,3.43f,48.5f,spruceL);
                        Beam(p+e*k*41,q+e*k*41,4.53f,5.73f,gun);
                    }
                }
                Bar(a-Y*125,a+Y*9,54,inkLay,24);
                Bar(a-Y*6,a+Y*4,55,honeyL,24);
                Block(D(0,510,81*t),132.5f,62,2.84f,spruceL);
                foreach(float y in new[]{483,535})Block(D(0,y,82*t),144,5,6,gun);
                var u=D(0,511,82*t);
                Bar(u,u+Z*t*4,28,inkLay,32);
                Bar(u,u+Z*t*5,21,bronze,32);
                Bar(u,u+Z*t*6,15,metalT,28);
                for(int i=0;i<16;i++)Bar(u+SweepT(22.5f*i)*24,u+SweepT(22.5f*i)*24+Z*t*6,1.49f,gilt);
                for(int j=0;j<13;j++){
                    var v=D(-245+34*j,530,t*28.42f);
                    Block(v+X*s*16.94f+Y*14.87f,33.63f,33.73f,3.11f,j%4==0?metalT:spruceL);
                    Beam(v,v+X*s*34+Y*30,3.5f,4.81f,bronze);
                    Block(v+Y*14,2.64f,36,5.2f,gun);
                }
                Block(D(-24,560,28*t),449,4.71f,5.71f,ochreT);
                Block(D(-24,528,28*t),449,5.08f,5.7f,inkLay);
            }
            Block(D(0,612,0),49,88,43.3f,spruceL);
            Block(D(0,654,0),57,9,54,bronze);
            Block(D(0,660,0),47,3,48,redT);
            for(int j=0;j<7;j++)Block(D(179,460+j*14,0),77,5.42f,61.41f,gun);
            for(int j=-1;j<=1;j++){
                float dx=-214-13*j;
                Bar(D(dx,220,0),D(dx,536,0),2.43f,inkLay,12);
                var u=D(dx,212,0);
                Bar(u-Z*14,u+Z*14,7.44f,gun,16);
                Bar(u-Z*16,u+Z*16,5.13f,bronze,16);
            }
            Block(D(-214,197,0),70,3,31,inkLay);
            for(int j=-3;j<=3;j++)Block(D(-214+9*j,205,-13),4.3f,12.4f,1.4f,j%2==0?gun:ochreT);
            LayPart("Derrick "+s,6);
            CrownWheel(s);
        }
    }
    void CrownWheel(int s){
        float x=s<0?142:918;
        var p=LP(x,11,10.65f);
        Vector3 Q(float u)=>Y*Cos(u)+Z*Sin(u);
        foreach(int t in sides){
            var a=p+X*t*2.04f;
            foreach(int j in sides){
                var b=a-Y*14+Z*j*6.76f;
                Beam(a,b,.941f,1.21f,spruceL);
                Beam(b,b+Z*34-Y*23,1.35f,2.77f,gun);
            }
            Beam(a-Y*13.93f-Z*10.65f,a-Y*13.93f+Z*10,1.02f,1.44f,gun);
            Block(a,1.68f,2.29f,2.62f,bronze);
            for(int k=0;k<48;k++){
                var u=Q(k*PI/24);var v=Q((k+1)*PI/24);
                Beam(p+X*t*.591f+u*8.93f,p+X*t*.591f+v*8.93f,.63f,.564f,madderL);
                if(k%4==0)Beam(p+X*t*.591f,p+X*t*.591f+u*8.88f,.414f,.385f,redT);
                if(k%3==0)Bar(p+u*8.93f-X*.997f,p+u*8.93f+X*.997f,.119f,gilt);
            }
        }
        Bar(p-X*3.23f,p+X*3.23f,.852f,bronze,24);
        Bar(p-X*1.08f,p+X*1.08f,1.82f,madderL,24);
        for(int j=0;j<48;j++)Bar(p+Q(j*PI/24)*8.83f,p+Q((j+1)*PI/24)*8.83f,.309f,inkLay,10);
        Bar(p-Z*8.83f,p-Z*8.83f-Y*14,.306f,inkLay);
        Bar(p+Z*8.83f,p+Z*8.83f-Y*39,.306f,inkLay);
        LayPart("Red sheave "+s,0);
    }
 }
}
