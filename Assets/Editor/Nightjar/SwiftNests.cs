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
    static float NestX(int j)=>-8.17f+j%3*4.2f+(j>2?.179f:0);
    static Vector3 NestOrigin(int j)=>SP(NestX(j),0,j>2?loftS:0);
    // Build each throat through the wall from outside to in. The lip curls out above the opening.
    void SwiftNests(){
        for(int j=0;j<6;j++){
            var o=NestOrigin(j);
            const int n=56;
            float lean=.112f*Sin(5*j+1),a=1.47f+.084f*Sin(j*1.41f);
            var skin=Color.Lerp(H("BA4D2B"),H("F98843"),.53f+.44f*Sin(j*2f));
            Vector3[] Ring(float r,float z,float box,float frill){
                var vv=new Vector3[n];
                for(int k=0;k<n;k++){
                    float t=2*PI*k/n,c=Cos(t),s=Sin(t);
                    float detail=.036f*Cos(5*t+j)+.017f*Sin(t*8+j*3)+.026f*Sin(t*3+z);
                    float width=a*r*(1+detail);
                    float h=1.642f*r*(1+.56f*detail);
                    float x=c*width+s*lean,y=1.573f+s*h;
                    float extent=Pow(Pow(Abs(c),7)+Pow(Abs(s),7),-1/7f);
                    float l=Lerp(x,2.158f*extent*c,box);
                    float m=Lerp(y,1.79f+1.985f*extent*s+detail*1.6f,box);
                    if(box<.18f&&s<-.73f)m=Max(-.008f,m);
                    vv[k]=o+P(l,m,z+frill*(detail*3.68f-.44f*s+.17f*Sin(j)));
                }
                return vv;
            }
            var end=Ring(1,7.64f,.95f,.16f);Cap(end,skin,true);
            void Extend(Vector3[] ring,Color c){Join(ring,end,c);end=ring;}
            Extend(Ring(1,6.4f,1,.23f),skin);
            Extend(Ring(1,3.11f,1,.31f),skin);
            Extend(Ring(1,2.41f,1,.63f),skin);
            Extend(Ring(1.19f,1.99f,.44f,.93f),skin);
            Extend(Ring(1.118f,1.61f,.08f,1),skin);
            Extend(Ring(1.079f,1.49f,.024f,1),H("FBC487"));
            Extend(Ring(1.02f,1.45f,0,1),chalkS);
            Extend(Ring(.98f,1.515f,0,1),H("FDE8BB"));
            Extend(Ring(.97f,1.716f,0,1),H("CB975D"));
            Extend(Ring(.996f,2.13f,0,.68f),H("AE4D26"));
            Extend(Ring(1,2.89f,.08f,0),H("A44623"));
            Extend(Ring(1,4.87f,.09f,0),H("8E4525"));
            Extend(Ring(1,6.29f,.06f,0),H("A05229"));
            Extend(Ring(.91f,6.89f,0,0),H("A05229"));
            Cap(end,H("7D351E"),false);
            Block(o+P(0,-.081f,4.37f),3.61f,.214f,5.72f,H("C9854F"));
        }
        SwiftPart(root,"Six ceramic throats",4,true);
        for(int j=0;j<6;j++){
            var o=NestOrigin(j);
            Block(o+P(0,.245f,5.57f),2.24f,.394f,1.816f,H("704531"));
            Block(o+P(0,1.399f,6.72f),2.5f,.095f,.352f,timberS);
            foreach(int s in sides)Beam(o+P(.893f*s,1.05f,6.77f),o+P(.893f*s,1.38f,6.55f),.085f,.084f,bronze);
        }
        SwiftPart(root,"Resting ledges",0,true);
        for(int j=0;j<6;j++){
            var o=NestOrigin(j);
            Color quilt=new[]{H("E9A13A"),H("F8C455"),H("B56837"),H("F4AD38"),H("D59C48"),H("EDB852")}[j];
            Vector3 Puff(int a,int b){
                float u=a/32f,w=b/24f;
                float x=2.28f*(u-.5f),z=4.62f+1.81f*w;
                float drift=.018f*Sin(x*12+j+w*7)+.009f*Cos(z*24+x*9);
                float h=.713f-.16f*Pow(Abs(2*u-1),7)-.21f*Pow(Abs(2*w-1),7)+drift;
                return o+P(x,h,z);
            }
            for(int a=0;a<32;a++)for(int b=0;b<24;b++){
                var p=Puff(a,b);var q=Puff(a+1,b);var r=Puff(a+1,b+1);var t=Puff(a,b+1);
                Face(p,t,r,q,b==1||b==2?chalkS:quilt);
                void Hem(Vector3 u,Vector3 v)=>Face(u,v,P(v.x,o.y+.406f,v.z),P(u.x,o.y+.406f,u.z),quilt);
                if(a==0)Hem(p,t);if(a==31)Hem(r,q);if(b==0)Hem(p,q);if(b==23)Hem(t,r);
            }
            foreach(int s in sides){
                var q=o+P(s*.577f,.724f,5.96f);
                PlumageW(Z,H("FFEAC2"),16,(q-X*.476f,.16f,.051f),(q-X*.29f,.321f,.153f),(q+X*.304f,.3f,.144f),(q+X*.479f,.176f,.06f));
            }
        }
        SwiftPart(root,"Scallop quilts",7,true);
        foreach(int j in new[]{0,1,3,5}){
            float side=j%2==0?-1:1;var o=NestOrigin(j);
            Vector3 Pleat(int a,int b){
                float u=a/40f,t=b/27f;
                float pin=Exp(-Pow((t-.433f)/.134f,2));
                float x=Lerp(.28f+.59f*(1-t),.876f,u);
                x=Lerp(x,1.15f+.205f*u,pin);
                x+=.27f*Sin(t*PI)-.316f*(1-u)*t;
                return o+P(side*x,.481f+2.37f*t+.037f*Cos(u*32),2.21f+(.078f-.043f*pin)*Sin(u*32+t*.84f)-.067f*Sin(t*7));
            }
            for(int a=0;a<40;a++)for(int b=0;b<27;b++)Face(Pleat(a,b),Pleat(a+1,b),Pleat(a+1,b+1),Pleat(a,b+1),H("365381"));
        }
        SwiftPart(root,"Indigo screens",6);
        for(int j=0;j<6;j++){
            var o=NestOrigin(j);float side=j%2==0?-1:1;
            Drum(o+P(-1.22f,2.84f,2.21f),o+P(1.22f,2.84f,2.21f),.031f,.031f,bronze,8);
            if(j!=2&&j!=4)Drum(o+P(side*.94f,1.51f,2.24f),o+P(side*1.46f,1.51f,2.24f),.115f,.113f,goldS,10);
            for(int k=0;k<=j;k++){
                var t=o+P(-.76f+k*.248f,1.45f,6.54f);
                var shade=(j+k)%2==0?chalkS:kelpW;
                Drum(t,t+Y*.206f,.059f,.084f,shade,13);
                Drum(t+Y*.207f,t+Y*.211f,.071f,.071f,nightS,12);
            }
            SwiftLamp(o+P(-1.11f,2.145f,4.22f),.785f);
            // One hand-sized inlaid badge per crew berth. A unique pattern on each.
            var badge=o+P(1.718f,1.61f,1.916f);
            Drum(badge-Z*.245f,badge+Z*.35f,.169f,.169f,bronze,24);
            for(int k=0;k<=j;k++){
                var dot=badge-Z*.249f;
                if(j>0)dot+=P(Cos(k*PI*2/(j+1))*.094f,Sin(k*PI*2/(j+1))*.094f,0);
                Drum(dot-Z*.019f,dot,.032f,.031f,chalkS,9);
            }
        }
        SwiftPart(root,"Cup census",2);
    }
    void SwiftLamp(Vector3 p,float h){
        Drum(p+Y*.21f,p+Y*h,.014f,.014f,bronze,6);
        Drum(p-Y*.096f,p+Y*.142f,.094f,.097f,glowS,12);
        Drum(p+Y*.136f,p+Y*.25f,.185f,.043f,goldS,12);
        Drum(p-Y*.136f,p-Y*.09f,.072f,.134f,bronze,12);
        foreach(float a in new[]{0,1.57f,3.14f,4.71f}){
            var q=p+Rad(a)*.105f;Drum(q-Y*.111f,q+Y*.158f,.008f,.009f,bronze,5);
        }
    }
 }
}
