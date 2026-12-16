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
    static Vector3 HostV(int k,float t,float a,float r)=>k==0?SkinPt(new Vector2(t,a),r):Nacre(k==2,t,a,r);
    static float WeightV(float a,float centre,float span)=>Pow(Clamp01(1-Abs(DeltaAngle(a*Rad2Deg,centre*Rad2Deg))/(span*Rad2Deg)),2);
    // The two margins fold around a common edge. Each keeps the full bore and the landing inside it.
    void MouthV(int k,int sign){
        float scale=k==0?155:k==1?117:75;
        const int n=240;
        int prev=-1;
        void Ring(float t,float wall,float l,float inner){
            int start=verts.Count;
            for(int j=0;j<n;j++){
                float a=j*2*PI/n;
                float b=sign==1?PI-a:a;
                float crest=Cos(b*5+.95f+Sin(3*b)*.49f);
                float curl=Sin(9*b+1.68f*t+.36f*Cos(2*b))+.36f*Sin(19*b-t)+.11f*Cos(57*b);
                float high=Max(0,Sin(a)),rib=Pow(.5f+.5f*crest,2);
                float wide,reach;
                if(k==0){
                    wide=.21f+.276f*rib+.52f*WeightV(b,2.28f,1.86f)+.067f*curl;
                    reach=.34f+.17f*crest+.059f*curl+.298f*WeightV(b,.58f,1.6f);
                }else if(k==1){
                    wide=.161f+.104f*crest+.072f*curl+.41f*WeightV(b,.99f,1.92f);
                    reach=.29f+.109f*curl+.25f*WeightV(b,2.54f,1.26f);
                }else{
                    wide=.18f+.668f*WeightV(b,2.77f,1.46f)+.09f*curl+.079f*crest;
                    reach=.25f+.513f*WeightV(b,2.01f,1.86f)+.069f*curl;
                }
                float q=t*t;
                float ridge=.023f*Sin(8.6f*PI*t+curl*.3f)*t*(1-t)*4;
                float radius=Lerp(.636f,.98f,wall)+q*wide+ridge+.313f*q*(1-wall);
                var p=HostV(k,sign,a,radius);
                p.z+=sign*scale*(t*reach-.004f+.017f*Sin(t*PI)*crest);
                p.y+=scale*q*high*(k==0?.09f:k==1?.036f:.084f);
                p.x+=scale*q*Sin(a)*sign*(k==0?.144f:k==1?-.095f:.07f);
                BlPt(p,t*9+.054f*curl,scale*.088f,l,inner,k==0?.47f:k==1?.21f:.93f);
            }
            if(prev>=0)BlBand(prev,start,n,sign);
            prev=start;
        }
        for(int j=0;j<=28;j++)Ring(j/30f,1,j<2?.68f:.935f,0);
        Ring(.95f,.957f,.74f,0);Ring(.961f,1.006f,.99f,0);Ring(.979f,.94f,1,0);
        Ring(.993f,.751f,1,.36f);Ring(1,.434f,1,.71f);Ring(.99f,.174f,.94f,1);
        for(int j=24;j>=0;j--)Ring(.968f*j/24,0,.77f+.18f*j/24,1);
        BlMesh(new[]{"Shoal","Loft","Spat"}[k]+(sign<0?" sea fan":" inlet"),true);
    }
    // A returning lip grows around a real opening, with its throat left empty.
    void CollarV(int k,float t,float a,float dt,float da,float height){
        const int n=62;
        int prev=-1;
        void Row(float radius,float h,float light,float inner){
            int start=verts.Count;
            for(int j=0;j<n;j++){
                float u=j*2*PI/n;
                float r=radius*(1+.048f*Sin(3*u+t*16)+.03f*Cos(8*u+a)+.011f*Sin(17*u));
                float x=t+dt*r*Cos(u),y=a+da*r*Sin(u);
                float lift=height*h*(1+.31f*Sin(u+a)+.24f*Sin(5*u+3*a)+.067f*Cos(16*u));
                var p=HostV(k,x,y,1+lift);
                BlPt(p,h*2.8f+r,5.8f,light,inner,k==0?.33f:k==1?.05f:.946f);
            }
            if(prev>=0)BlBand(prev,start,n,1);prev=start;
        }
        Row(1.49f,-.59f,.61f,0);Row(1.37f,.14f,.77f,0);Row(1.33f,.37f,.92f,0);
        Row(1.266f,.431f,.66f,0);Row(1.29f,.63f,.91f,0);Row(1.23f,.72f,.93f,0);Row(1.18f,.688f,.69f,0);
        Row(1.211f,.92f,1,0);Row(1.16f,1,.95f,.4f);Row(1.06f,.88f,.94f,1);Row(1.02f,.63f,.88f,1);
        Row(1.001f,.22f,.84f,1);Row(1.02f,-.61f,.68f,1);
    }
    // Thin, cupped scutes with a rounded edge. The mounting end sinks into a rib or a pier.
    void LeafV(Vector3 origin,Vector3 side,Vector3 reach,Vector3 normal,float id){
        const int n=24;
        int prev=-1;
        for(int i=0;i<=10;i++){
            int start=verts.Count;float f=i*.1f;
            for(int j=0;j<n;j++){
                float a=j*2*PI/n,c=Cos(a),s=Sin(a);
                float width=(.54f+.46f*f)*c;
                float u=f*(1-.41f*Pow(Abs(c),3)+.043f*Cos(c*13+id*11));
                float h=.51f*u*u+.27f*c*c*u+.17f*Sin(5*c+id)*u+s*(.29f-.249f*f);
                BlPt(origin+reach*u+side*width+normal*h,u*2.65f,Max(.6f,side.magnitude*.31f),.69f+.29f*f,Max(0,s),id);
            }
            if(prev>=0)BlBand(prev,start,n,1);prev=start;
        }
        for(int i=1;i<n-1;i++){indices.Add(prev);indices.Add(prev+i);indices.Add(prev+i+1);}
    }
    void ShoresV(){
        for(int k=0;k<3;k++){
            foreach(int sign in sides)MouthV(k,sign);
            if(k==0){
                foreach(var p in reefPorts)if(p.a>.29f&&p.a<3.1f)CollarV(0,p.t,p.a,p.dt,p.da,p.dt<.059f?.068f:.095f);
            }else foreach(var p in k==1?largeM:smallM)if(p.a<2.75f&&p.a>.22f)CollarV(k,p.t,p.a,p.dt,p.da,k==2?.114f:.056f);
            BlMesh("Breathing eyes "+k,true);
            float size=k==0?155:k==1?117:75;
            for(int tooth=0;tooth<(k==0?7:5);tooth++){
                float angle=.21f+tooth*(k==0?.431f:.6f);
                for(int j=0;j<7;j++){
                    float t=-.88f+j*.281f, a=angle+.18f*Sin(2*t+angle+.3f*k);
                    if(Abs(Abs(t)-.601f)<.13f)continue;
                    if(k==0?reefPorts.Any(o=>Abs(t-o.t)<o.dt+.11f&&Abs(a-o.a)<o.da+.16f):
                        (k==1?largeM:smallM).Any(o=>Abs(t-o.t)<o.dt+.12f&&Abs(a-o.a)<o.da+.15f))continue;
                    float sc=size*(1+.34f*Cos(6*a+3*t));
                    var outward=P(Cos(a),Sin(a),0);var up=P(-Sin(a),Cos(a),0);
                    float l=k==2?.403f:k==1?.232f:.205f;
                    LeafV(HostV(k,t,a,.931f),up*sc*(k==2?.076f:.133f),sc*(outward*l-Z*.117f),-Z*sc*.144f,k==2?.99f:k==0?.37f:.18f);
                }
            }
            if(verts.Count!=0)BlMesh("Flutes "+k,true);
        }
        int col=0;
        foreach(var site in new[]{(-14,16,4.7f),(19,28,6.2f),(-9,38,5.1f),(10,46,4.6f),(-13,58,5f),(10,68,5f),(-14,82,5f),(8,88,3.5f),(-18,101,8f),(26,109,7f),(-5,116,5f),(16,132,4f)}){
            float r=site.Item3;
            for(int j=0;j<12;j++){
                float a=.41f*j+col*1.6f;
                var v=P(Cos(a),0,Sin(a));
                float extent=(.61f+.17f*Sin(j*3.7f+col))*(site.Item1==-5?.36f:1);
                var p=S(site.Item1,site.Item2,.47f+j*.47f)+v*r*.31f;
                if(Abs(p.x-73)<5.94f&&Sign(v.x)!=Sign(p.x-73))continue;
                LeafV(p,Vector3.Cross(v,Y)*r*.503f,v*(extent+.43f)*r,Y*.683f,.13f+.032f*col);
            }
            col++;
        }
        BlMesh("White Forest shelves",true);
    }
 }
}
