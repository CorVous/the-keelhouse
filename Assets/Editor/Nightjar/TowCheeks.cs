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
    // The five teeth on each original pier are at offsets 419, 450, 481, 512, 543.
    // The cape road turns at z -3417. Leave its entire span clear.
    static Vector3 JawPoint(int s,float offset,float y,float depth=0)=>P(C+s*offset,y,-3380-depth);
    void Fairleads(int s){
        Vector3 A(float x,float y,float z)=>JawPoint(s,x,y,z);
        Color dark=H("17282B"),rust=H("A4431C"),brass=H("CD7C2B");
        foreach(int x in new[]{419,450,481,512,543}){
            // Pair of wear runners and the curved jamb enclosing the top stop.
            foreach(int k in sides){
                Beam(A(x+8*k,-6,-1),A(x+8*k,142,0),3,5,deep);
                Beam(A(x+7*k,-6,2),A(x+7*k,141,2),1.3f,1.41f,brass);
            }
            for(int i=0;i<12;i++){
                Vector3 Arch(int j)=>A(x+8*Cos(j*PI/12),141+13*Sin(j*PI/12),.6f);
                Beam(Arch(i),Arch(i+1),5,3.25f,i==5||i==6?rust:deep);
            }
            Box(C+s*x,77,-3381.1f,12.3f,146,.83f,dark);
        }
        for(int i=0;i<4;i++){
            float x=434.5f+31*i;
            Beam(A(x,-4,-7),A(x,141,-7),8,13,bone);
            Beam(A(x,141,-7),A(x,162,-14),8,13,shell);
            foreach(float y in new[]{21,59,102,138})Box(C+s*x,y,-3373.83f,8.9f,1.1f,14.08f,stone);
        }
        TowMesh("Wells "+s,0);
        foreach(float x in new[]{434.5f,527.5f}){
            float y=x<480?86:92;
            Vector3 R(float dx,float dy=0,float dz=0)=>A(x+dx,y+dy,17+dz);
            foreach(int k in sides){
                var p=R(k*15.5f);
                Box(p.x,y,p.z+11,9,33,16,dark);
                // Pin holes through paired bronze cheeks.
                Drum(p-X*5,p+X*5,10,10,rust,20);
                Drum(p,p+X*s*k*6,6,6,brass,16);
                Drum(p,p+X*s*k*7,3,3,dark,12);
                Beam(p+Y*7,p+Y*16+Z*15,6,6,deep);
                Beam(p-Y*7,p-Y*16+Z*15,6,6,deep);
                Drum(R(k*10),R(k*11.45f),14.91f,14.91f,ochre,32);
                Drum(R(k*6.8f),R(k*10),9.77f,14.45f,brass,32);
            }
            Drum(R(-20),R(20),4.7f,4.7f,dark,20);
            Drum(R(-7),R(7),9,9,brass,28);
            for(int j=-3;j<=3;j++)Drum(R(2*j-.57f),R(2*j+.57f),9.76f,9.76f,ochre,24);
        }
        TowMesh("Rising rollers "+s,1);
    }
    void WaveTeeth(int s){
        // Four curved breakwaters turn waves back to sea. Their outer lip curls upwards.
        for(int i=0;i<4;i++){
            Vector3 Petal(float t,float u){
                float span=113+i*14;
                float a=Sin(t*PI*.64f),b=1-Cos(t*PI*.5f);
                float x=564+span*t+5*u+3*i;
                float y=55-21*i+(29+9*i)*a-39*b+u*(24-5*t)+1.8f*Sin(4*t+i);
                float d=-2+3.05f*i+u*u*15-3*b+2.5f*Cos(t*PI*3);
                return JawPoint(s,x,y,d);
            }
            for(int j=0;j<34;j++){
                float t=j/34f,r=(j+1)/34f;
                for(int k=0;k<7;k++){
                    float u=k/7f,v=(k+1)/7f;
                    var c=Color.Lerp(H("625444"),H("F8DEBF"),.24f+.76f*u);
                    Face(Petal(t,u),Petal(t,v),Petal(r,v),Petal(r,u),c);
                    Face(Petal(t,u)+Z*3,Petal(r,u)+Z*3,Petal(r,v)+Z*3,Petal(t,v)+Z*3,stone);
                }
                var p=Petal(t,1);var q=Petal(r,1);
                Beam(p+Z*1.55f,q+Z*1.55f,4.8f,2.4f,cream);
                Beam(Petal(t,.01f),Petal(r,.01f),5,5,umber);
                if(j%3==0)Beam(p,Petal(t,0)+Z*4,1.35f,2.04f,bone);
                if(j%6==0){
                    var a=Petal(t,.1f)+Z*4;
                    Beam(a,a+Z*39-Y*17,5,6,stone);
                    if(i==3)Beam(a,P(a.x,-13,a.z+3),7,8,slate);
                }
            }
            foreach(float t in new[]{0f,1f}){
                for(int j=0;j<7;j++){
                    var a=Petal(t,j/7f);var b=Petal(t,(j+1)/7f);
                    Face(a,b,b+Z*3,a+Z*3,cream);
                }
            }
        }
        // Layering at the spring tide line is confined to the shoulder outside the roller tracks.
        for(int g=0;g<17;g++){
            float x=569+g*12.3f+4*Sin(g*7+s),h=6+7*Sin(g*1.61f)+.061f*(x-560);
            Color blush=Color.Lerp(H("BA725B"),H("F4B99F"),.55f+.43f*Sin(17*g));
            for(int tier=0;tier<3;tier++){
                float radius=12+7*Sin(g*5+tier*3)+2*tier;
                Vector3 Shelf(float a,int k){
                    float r=radius*(1+.08f*Sin(8*a+g)+.064f*Sin(15*a+tier));
                    float rise=Cos(5*a)*1.05f+Sin(13*a+tier)*.44f;
                    float f=k==0||k==3?.13f:k==1?.86f:1;
                    return JawPoint(s,x+Cos(a)*f*r,h+tier*3.62f+f*rise+(k==0?-3:k==1?1:k==2?2.35f:1.54f),-6+Sin(a)*(r*.64f+11)*f);
                }
                for(int j=0;j<30;j++){
                    float a=PI*j/30,b=PI*(j+1)/30;
                    for(int k=0;k<3;k++)Face(Shelf(a,k),Shelf(b,k),Shelf(b,k+1),Shelf(a,k+1),k==0?umber:k==1?blush:cream);
                    if((j+g+tier)%7==0&&j>=5&&j<25){
                        var p=Shelf(a,1);
                        var mid=p-Y*2+P(.83f,0,-1.13f);
                        var tip=mid+P(.82f*Cos(g),-5-3.4f*Sin(j+g),.52f);
                        Beam(p,mid,1.27f,1.41f,H("808942"));
                        Beam(mid,tip,.81f,1.32f,H("485B32"));
                    }
                }
            }
        }
        TowMesh("Surf comb "+s,0);
    }
 }
}
