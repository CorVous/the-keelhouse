using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void LcBackwater(Vector3[] homes){
        for(int n=0;n<9;n++){
            int s=n%2==0?-1:1;
            float z=new[]{211f,223,241,250,271,284,306,312,279}[n];
            var o=n==8?P(127.52f,-.608f,z):P(9+5.81f*s,-.608f,z);
            float length=3.11f+.48f*Sin(n*7.26f);
            Color shade=LcFabric(n);
            Vector3 Side(float t,float h,float sign){
                float x=(.41f+.51f*h+.108f*Sin(PI*h))*(1-.986f*t*t)*sign;
                return o+P(x,h*1.01f-.47f+.396f*t*t,length*t+h*.27f*t);
            }
            for(int j=0;j<18;j++){
                float a=j/9f-1,b=a+1/9f;
                foreach(int sign in sides){
                    for(int k=0;k<4;k++){
                        float h=k*.25f;
                        Face(Side(a,h,sign),Side(b,h,sign),Side(b,h+.25f,sign),Side(a,h+.25f,sign),k==3?srCloth:k==0?gun:shade);
                    }
                    Beam(Side(a,1,sign),Side(b,1,sign),.076f,.119f,srDark);
                }
                Face(Side(a,.56f,-1),Side(b,.56f,-1),Side(b,.56f,1),Side(a,.56f,1),wood);
                if(j%5==4&&j<15)Beam(Side(a,.86f,-1),Side(a,.86f,1),.24f,.102f,plank);
            }
            foreach(int sign in sides){
                var cleat=Side(sign,1,0);
                Bar(cleat-Y*.84f,cleat+Y*.17f,.065f,srDark,7);
                var peg=n==8?P(125.66f,1.62f,z+sign*(length+.89f)):P(9+s*7.92f,2.31f,z+sign*(length+.89f));
                Bar(peg-Y*6,peg,.113f,srTeal,8);
                WetCord(cleat+Y*.094f,peg-Y*.116f,.172f,.026f,wetRope,6);
                for(int m=0;m<3;m++)RingAt(peg-Y*(.188f-.052f*m),.134f,.031f,wetRope,11);
            }
            var pole=o+X*.61f+Y*.55f;
            Bar(pole-Z*2.1f,pole+Z*2.41f,.032f,plank,7);
            for(int i=0;i<4;i++){
                var p=o+P(-.24f,.13f,1.16f);
                if(n%3==0){
                    Drum(p+Y*.143f*i,p+Y*(.143f*i+.127f),.27f,.28f,Shade(srCloth,.88f-.07f*i),11);
                }else if(n%3==1)Block(p+Y*i*.121f,.52f,.12f,.78f,LcFabric(i+n));
                else RingAt(p+Y*i*.057f,.287f,.046f,wetRope,14);
            }
        }
        SrPart("Lace tied launches",0,true);
        for(int i=0;i<18;i++){
            if(i%4==2)continue;
            var a=homes[2*i]+P(7.88f,3.08f,-2.37f);
            var b=homes[2*i+1]+P(-7.88f,3.08f,-2.37f);
            Vector3 Hook(float t)=>Vector3.Lerp(a,b,t)+Y*(2.41f-.37f*4*t*(1-t));
            Bar(a,Hook(0),.054f,srTeal,7);Bar(b,Hook(1),.054f,srTeal,7);
            WetCord(Hook(0),Hook(1),.37f,.031f,wetRope);
            WetTag(1);
            for(int j=0;j<9;j++){
                float t=.06f+j*.097f;
                if((i+j)%5==0)continue;
                float h=1.26f+.69f*Sin(2.24f*j+i);Color tint=(i+j)%3==0?srCloth:LcFabric(i+j);
                Vector3 Q(float u,float v)=>Hook(t+u*.074f)-Y*h*v+Z*(Sin(u*12.5f+j+v)*.064f+v*.31f*Cos(i*1.7f+v));
                for(int k=0;k<6;k++)for(int l=0;l<3;l++){
                    float u=k/6f,v=l/3f;
                    Face(Q(u,v),Q(u+1/6f,v),Q(u+1/6f,v+1/3f),Q(u,v+1/3f),Shade(tint,.9f+.11f*Sin(k*2.2f)));
                }
                WetTag(4);
                foreach(float u in new[]{.11f,.9f})Block(Q(u,0),.042f,.164f,.078f,srPine);
                WetTag(0);
            }
        }
        SrPart("Lace laundry",0,false);
    }
 }
}
