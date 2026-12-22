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
    static Vector3 LP(float x,float y=0,float z=0)=>LS(x,y,z);
    void SpliceSpan(){
        // Structural chords and diagonal web. The mid-channel span hangs between the two fixed jibs.
        for(int i=0;i<3;i++){
            int start=110+i*280;
            Block(LP(start+140,-.326f),280,.652f,6,plank);
            LayPart("Boardwalk "+i,1,true);
            foreach(int t in sides){
                var a=LP(start,0,t*2.95f);var b=a+X*280;
                Beam(a-Y*.58f,b-Y*.58f,.35f,.64f,inkLay);
                Beam(a-Y*5.61f,b-Y*5.61f,.392f,.485f,metalT);
                if(t<0&&i==1){Rail(a,LP(526,0,-2.95f));Rail(LP(534,0,-2.95f),b);}
                else if(t<0||i==1)Rail(a,b);
                else{
                    float x=i==0?298:822;
                    Rail(a,LP(x-5.45f,0,2.95f));Rail(LP(x+5.45f,0,2.95f),b);
                }
                for(int k=0;k<35;k++){
                    var p=a+8*k*X;var q=p+8*X;
                    Beam(p-Y*.72f,q-Y*5.58f,.301f,.35f,spruceL);
                    Beam(p-Y*5.58f,q-Y*.72f,.226f,.229f,bronze);
                    Beam(p-Y*.5f,p-Y*5.64f,.286f,.281f,inkLay);
                    Beam(p-Y*5.64f,p-Y*5.64f-Z*2.98f*t,.264f,.25f,gun);
                    if(t>0&&i!=1&&Abs(p.x+4-(i==0?298:822))<11)continue;
                    if(t<0&&i==1&&Abs(p.x+4-530)<11)continue;
                    int div=5;
                    for(int n=0;n<div;n++){
                        var u=p+(n*1.6f)*X;
                        Beam(u+Y*.15f,u+Y*1.01f+X*.8f,.022f,.021f,bronze);
                        Beam(u+Y*1.01f+X*.8f,u+Y*.15f+X*1.6f,.022f,.021f,bronze);
                    }
                }
            }
            LayPart("Web "+i,0);
            // A new set of real side rails as collision along the uninterrupted edge.
            foreach(int t in sides){
                var a=LP(start,0,t*2.955f);var b=a+X*280;
                void Strip(Vector3 u,Vector3 v){
                    Beam(u+Y*1.106f,v+Y*1.106f,.149f,.088f,dryOak);
                    Beam(u+Y*.14f,v+Y*.14f,.078f,.232f,spruceL);
                    Beam(u+Y*.568f,v+Y*.568f,.071f,.076f,bronze);
                }
                if(t<0&&i==1){Strip(a,LP(526,0,-2.955f));Strip(LP(534,0,-2.955f),b);}
                else if(t<0||i==1)Strip(a,b);
                else{float x=i==0?298:822;Strip(a,LP(x-5.45f,0,2.955f));Strip(LP(x+5.45f,0,2.955f),b);}
            }
            if(i!=1)Rail(LP(i==0?110:950,0,-3),LP(i==0?110:950,0,3));
            LayPart("Oak rail "+i,0,true);
            for(int j=0;j<35;j++){
                int x=start+j*8;
                if(x==294||x==302||x==822||x<133||x>925)continue;
                ArchLay(x,j+i*35);
            }
            LayPart("Portal knees "+i,0,true);
            for(int j=0;j<35;j++){
                int x=start+j*8;
                int k=j+i*35;
                if(x<133||x>917||x==294||x==302||x==286||x==822||x==814||x>=510&&x<=550||k%9==5||k%9==6)continue;
                SailLay(x,k);
            }
            LayPart("Rain awnings "+i,3);
            routes.Add(("Long gallery "+i,new[]{LP(start+.8f),LP(start+140),LP(start+279.2f)}));
        }
        routes.Add(("One tower to the other",new[]{LP(298,0,4),LP(298),LP(530),LP(822),LP(822,0,4)}));
        SuspendedLay();
    }
    void ArchLay(int x,int k){
        var p=LP(x);
        foreach(int t in sides){
            var q=p+Z*t*2.882f;
            Block(q+Y*2.035f,.173f,4.17f,.211f,spruceL);
            Block(q+Y*.143f,.287f,.291f,.302f,gun);
            var u=q+Y*3.062f;
            for(int j=1;j<=5;j++){
                float a=j*PI*.1f;
                var v=q+P(0,3.062f+.986f*Sin(a),-t*.94f*(1-Cos(a)));
                Beam(u,v,.19f,.165f,spruceL);u=v;
            }
            Block(q+Y*3.95f-Z*t*.168f,.221f,.42f,.48f,metalT);
            if(k%2==0){
                foreach(float y in new[]{1.29f,3.21f,3.93f})Bar(q+Y*y-X*.113f,q+Y*y+X*.113f,.041f,bronze,6);
                if(t==-1&&k%4==0){
                    Bar(q+Y*2.3f,q+Y*2.85f,.144f,lamp,10);
                    Drum(q+Y*2.86f,q+Y*3.09f,.291f,.11f,bronze,10);
                }
            }
        }
        Beam(p+Y*4.102f-Z*3.12f,p+Y*4.102f+Z*3.12f,.19f,.25f,spruceL);
        Beam(p+Y*4.241f-Z*3.11f,p+Y*4.241f+Z*3.11f,.223f,.051f,bronze);
        Bar(p+Y*4.17f,p+Y*4.715f,.048f,gun);
    }
    void SailLay(int x,int k){
        // Cloth tethered at the corners, scalloped by its own weight.
        Vector3 S(float u,float v)=>LP(x+u*8,4.26f+.438f*(1-v*v)-(.574f+.153f*Sin(k)+v*.18f)*Sin(u*PI),v*(3.04f-.669f*Sin(u*PI)));
        foreach(int t in sides){
            for(int i=0;i<4;i++){
                float u=i*.25f;
                for(int j=0;j<3;j++){
                    float v=t*j/3f;float w=t*(j+1)/3f;
                    if((k%7==2||k%9==3)&&t==1)continue;
                    Face(S(u,v),S(u+.25f,v),S(u+.25f,w),S(u,w),Shade(k%8==0?ivoryT:clothLay,.97f+.065f*Cos(k+j)));
                }
                Beam(S(u,t),S(u+.25f,t),.054f,.037f,dryOak);
                if(i==2){
                    Bar(S(u,t),LP(x+4,1.11f,t*2.93f),.017f,bronze,6);
                    Bar(S(u,t),S(.5f,.88f*t),.044f,hempL,6);
                }
                if(t==1)Beam(S(u,0),S(u+.25f,0),.045f,.059f,bronze);
            }
        }
    }
    void SuspendedLay(){
        // Paired cables with vertical hangers keep the tow opening clear.
        foreach(int t in sides){
            Vector3 U(float u)=>LP(328+404*u,12+68*Pow(2*u-1,2),t*4.91f);
            for(int j=0;j<=32;j++){
                float u=j/32f;var p=U(u);var q=LP(p.x,-1.42f,4.91f*t);
                if(j<32)Bar(p,U((j+1)/32f),.696f,inkLay,10);
                if(j==16&&t<0){
                    var fork=p-Y*4;
                    Bar(p,fork,.136f,bronze);
                    foreach(int side in sides){
                        var elbow=fork+X*5*side-Y*2;
                        Bar(fork,elbow,.174f,bronze);
                        Bar(elbow,q+X*5*side,.118f,bronze);
                        Beam(q+X*5*side,q-Z*t*4.96f+X*5*side,.387f,.516f,spruceL);
                    }
                    Beam(q-X*5.3f,q+X*5.3f,.41f,.45f,inkLay);
                    Beam(fork+X*5-Y*2,fork-X*5-Y*2,.232f,.312f,gun);
                }else Bar(p,q,.118f,bronze);
                // The cable changes pitch at the clamp. Bisect the adjacent
                // runs while leaving the suspender plumb.
                var incoming=(p-U(Max(0,j-1)/32f)).normalized;
                var outgoing=(U(Min(32,j+1)/32f)-p).normalized;
                var axis=(incoming+outgoing).normalized*.69f;
                Bar(p-axis,p+axis,.892f,bronze,10);
                Beam(q+Z*t*.53f,q-Z*t*4.96f,.873f,.828f,metalT);
            }
            foreach(int s in sides){
                var peak=U(s<0?0:1);
                Beam(peak,peak-Y*86,3.14f,3.28f,metalT);
                Beam(peak,peak-Y*86+X*s*18,2,2.34f,gun);
                Bar(peak,LP(530+s*420,77,46),1.127f,bronze,10);
                Beam(peak-Y*87,LP(530+s*202,-26,46),4.31f,5.37f,gun);
                for(int i=0;i<9;i++){
                    var joint=LP(530+s*(204+26*i),-1.47f,3.71f*t);
                    if(Abs(joint.x-LayBase(s).x)<11)continue;
                    Beam(joint-Z*10,joint+Z*45,1.31f,1.99f,spruceL);
                    Beam(joint,LP(joint.x,-29,38),1.82f,1.93f,bronze);
                }
            }
        }
        foreach(int s in sides){
            float x=530+s*202;
            for(int i=0;i<6;i++)Beam(LP(x,79-12*i,-5.6f),LP(x,79-12*i,5.6f),1.41f,1.25f,spruceL);
            Block(LP(x,80,0),5.93f,2.79f,14.42f,bronze);
            Block(LP(x,-8,13),9.21f,6.4f,53,gun);
        }
        LayPart("Backstays",6,true);
    }
 }
}
