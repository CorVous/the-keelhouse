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
    // The paired stern knees carry a shell of overlapping copper scales.
    static Vector3 CanopyMud(float u,float v){
        float x=(u-.5f)*16.45f;
        float w=(v-.5f)*2;
        float dome=Max(0,1-.85f*w*w);
        float crown=Pow(Max(0,Sin(PI*(.08f+.85f*u))),.91f);
        float y=1.93f+3.84f*crown-.68f*w*w+.68f*(1-u)-.77f*(u-.5f)+.47f*Cos(PI*2*u)*(1-v);
        float z=w*(5.69f+.81f*crown)-.64f*Sin(u*PI);
        return mudHouse+P(x*(.936f+.064f*dome)-.37f*v,y,z);
    }
    void RoofMud(){
        int rows=mudFar?5:11,cols=mudFar?12:22;
        var patina=H("476858");
        for(int row=0;row<rows;row++){
            float a=row/(float)rows,b=(row+1f)/rows;
            var edge=0f;
            for(int i=0;i<=cols;i++){
                float next=Min(1,(i+1f-(row%2)*.5f)/cols);if(next<=edge)continue;
                float w=next-edge;
                var color=Color.Lerp(H("954324"),H("EE843E"),.48f+.38f*Cos(i*12.04f+row*3.574f));
                if((i+row*5)%19==3)color=Color.Lerp(color,patina,.55f);
                Vector3 Point(float t,float v){
                    float sc=Sin(PI*t);
                    float wave=(v-.5f)*.012f*Sin(PI*edge*2);
                    float drop=.037f*sc;
                    return CanopyMud(edge+w*t+wave*Sin(PI*(edge+w*t)),Lerp(a,b,v))+
                        Y*(.023f*sc+.084f*(1-v))-Z*(drop+.068f)*(1-v);
                }
                int count=mudFar?1:3;
                for(int t=0;t<count;t++){
                    float u=t/(float)count,v=(t+1f)/count;
                    var p=Point(u,0);var q=Point(v,0);var l=Point(u,1);var r=Point(v,1);
                    WetTag(1);int start=verts.Count;Face(p,l,r,q,color);
                    if(verts.Count>start){
                        wetUv.Add(new Vector4(u,0,0,3));wetUv.Add(new Vector4(u,1,0,3));
                        wetUv.Add(new Vector4(v,1,0,3));wetUv.Add(new Vector4(v,0,0,3));
                    }
                    if(!mudFar){
                        Face(q,q-Y*.103f,p-Y*.103f,p,sootM);
                        if(t==0){
                            Bar(p,l,.022f,rushM,5);
                            Bar(p,p+Y*.047f,.037f,bronze,6);
                        }
                    }
                }
                edge=next;
            }
        }
        WetTag(1);
        for(int j=0;j<16;j++)for(int i=0;i<26;i++){
            Vector3 U(float t,float v)=>CanopyMud(t/26f,v/16f)-Y*.074f;
            var a=U(i,j);var b=U(i,j+1);var c=U(i+1,j+1);var d=U(i+1,j);
            Face(a,d,c,b,Shade(H("B98048"),.937f+.132f*Cos(j*3.15f)));
            if(i==0||i==25||!mudFar&&i%4==1){
                var p=i==25?d:a;var q=i==25?c:b;
                Beam(p-Y*.054f,q-Y*.054f,.107f,.139f,sootM);
            }
            if(j==0||j==15||(!mudFar&&j%4==0)){
                var p=j==15?b:a;var q=j==15?c:d;
                Beam(p-Y*.15f,q-Y*.15f,.118f,j==0||j==15?.22f:.17f,rushM);
                if(j==0||j==15)Bar(p+Y*.034f,q+Y*.034f,.089f,oldM,7);
            }
        }
        WetTag(0);MudPiece("Copper carapace",0);
    }
    void StanchionMud(){
        foreach(int s in sides)foreach(int t in sides){
            var p=mudHouse+P(4.37f*s,0,t*2.834f);
            Bar(p,p+Y*.39f,.279f,oldM,10);
            Bar(p+Y*.26f,p+Y*.41f,.31f,bronze,12);
            Drum(p+Y*.31f,p+Y*1.82f,.207f,.118f,rushM,12);
            Bar(p+Y*1.49f,p+Y*1.681f,.218f,ironW,12);
            for(int j=-2;j<=2;j++){
                var end=CanopyMud(.5f+s*(.255f+.105f*j),t<0?.125f:.875f)-Y*.169f;
                var mid=p+Y*1.61f;var old=mid;
                for(int i=1;i<=6;i++){
                    float u=i/6f;var a=CurveW(mid,mid+Y*.89f,Vector3.Lerp(mid,end,.61f)+Y*.53f,end,u);
                    Drum(old,a,.123f-u*.064f,.108f-u*.052f,wood,7,false);old=a;
                }
            }
            var hook=CanopyMud(.5f+s*.178f,t<0?.125f:.875f);
            Bar(hook,hook-Y*.94f,.018f,ironW,7);
            WetTag(0);Lantern(hook-Y*1.07f,false);WetTag(6);
        }
        MudPiece("Forked knees",0,true);
    }
    void ChestMud(Vector3 o,float w,float h,float d){
        Block(o+Y*h*.54f,w-.066f,h*.91f,d-.062f,oldM);
        Block(o+Y*h,w,.094f,d,wood);
        foreach(int s in sides)foreach(int t in sides)Block(o+P((w*.5f-.07f)*s,h*.5f,t*(d*.5f-.072f)),.104f,h,.104f,rushM);
    }
    void StationMud(){
        foreach(int s in sides)ChestMud(mudHouse+X*(4.19f*s),1.36f,.936f,4.83f);
        MudPiece("Work tables",0,true);
        foreach(int s in sides){
            var p=mudHouse+X*(4.19f*s);
            for(int j=0;j<4;j++)for(int i=0;i<3;i++){
                var face=p+P(-.676f*s,.23f+i*.242f,-1.722f+1.15f*j);
                Block(face,.062f,.223f,1.117f,Shade(H("835437"),.82f+Cos(j+i*32)*.193f));
                Block(face-X*s*.041f,.042f,.065f,.24f,ochre);
            }
            for(int i=-1;i<=1;i++){
                var post=p+P(s*.36f,0,i*2.23f);
                Bar(post+Y*.9f,post+Y*2.51f,.042f,ironW);
                Bar(post+Y*2.39f,post+Y*2.54f,.062f,bronze);
            }
            for(int j=0;j<3;j++)Block(p+P(.29f*s,1.048f+j*.534f,0),.43f,.052f,4.52f,oldM);
            for(int j=0;j<21;j++){
                if(j==10||j%8==2&&s<0)continue;
                var v=p+P(s*.235f,1.074f,(j-10)*.212f);
                int n=6+(j*13+41*s+60)%6;
                for(int i=0;i<n;i++){
                    float t=i/(float)n;var a=v+Y*(i*.104f);
                    var col=Color.Lerp(H("4C3940"),H("E2BA71"),t);
                    if((i+2*j)%5==1)col=Color.Lerp(col,H("793F28"),.75f);
                    Bar(a,a+Y*.104f,.065f,col,10);
                }
                var top=v+Y*(n*.104f);
                Bar(v,v+Y*.074f,.077f,bronze,10);
                Bar(top-Y*.019f,top+Y*.053f,.077f,oldM,10);
                Block(top-X*s*.078f-Y*.154f,.018f,.128f,.1f,cream);
                for(int r=0;r<=j%4;r++)Block(top-X*s*.089f-Y*(.113f+.026f*r),.012f,.014f,.064f,rushM);
            }
            for(int i=0;i<3;i++){
                var tube=p+P(-s*(.167f+.145f*i),1.053f,-.761f+.23f*i);
                Bar(tube-Z*.957f,tube+Z*.612f,.052f,bronze,9);
                Bar(tube-Z*1.038f,tube-Z*.858f,.064f,ironW,9);
                Bar(tube+Z*.6f,tube+Z*.732f,.037f,rushM);
            }
            var test=p+P(-s*.28f,1.009f,1.38f);
            Block(test,.47f,.04f,.764f,cream);
            for(int j=0;j<6;j++)Block(test+P(s*.077f,.022f,(j-2.6f)*.109f),.233f,.008f,.088f,Color.Lerp(sootM,ochre,j/6f));
            Bar(test-X*.141f+Y*.034f-Z*.26f,test-X*.138f+Y*.034f+Z*.236f,.019f,ironW,7);
        }
        MudPiece("The half year",8);
    }
    partial void ShedWalkMud(){
        foreach(int s in sides){
            var a=mudHouse+s*2.812f*X;
            routes.Add(("Sample bench "+s,new[]{mudHouse-Z*4f,mudHouse,a-Z*1.71f,a+Z*1.74f,mudHouse+Z*3}));
            routes.Add(("Outer rack "+s,new[]{mudHouse-Z*4,mudHouse-Z*3.72f+X*2*s,mudHouse-Z*3.72f+X*5.72f*s,mudHouse+X*5.72f*s+Z*3.72f,mudHouse+Z*3.72f}));
        }
    }
    partial void RaisedMud(){MudPair(RoofMud);StanchionMud();StationMud();SkiffMud();}
    void SkiffMud(){
        var o=mudHouse+P(8.51f,-1.19f,.16f);
        Vector3 Spot(float t,float v,float s){
            float w=.954f*(1-.937f*t*t)*(.592f+.408f*v);
            return o+P(w*s,.704f*v-.312f+.255f*t*t,3.34f*t+v*t*.284f);
        }
        for(int j=0;j<26;j++){
            float u=j/13f-1,v=(j+1)/13f-1;
            foreach(int s in sides){
                for(int k=0;k<5;k++){
                    float a=k*.2f,b=a+.2f;
                    var p=Spot(u,a,s);var q=Spot(v,a,s);var r=Spot(v,b,s);var l=Spot(u,b,s);
                    Face(p,q,r,l,k==3?H("248885"):k==4?oldM:k==2?H("227974"):ironW);
                }
                Bar(Spot(u,1,s),Spot(v,1,s),.048f,wood,6);
                if(j%3==1)Beam(Spot(u,.06f,s)-s*X*.067f,Spot(u,.98f,s)-s*X*.067f,.085f,.078f,wood);
            }
            Face(Spot(u,0,-1),Spot(v,0,-1),Spot(v,0,1),Spot(u,0,1),sootM);
            // False floor borne on the bottom ribs above the water plane.
            float deck=.607f;
            var a0=Spot(u,deck,-1);var a1=Spot(v,deck,-1);
            var a2=Spot(v,deck,1);var a3=Spot(u,deck,1);
            Face(a0-Y*.048f,a1-Y*.048f,a2-Y*.048f,a3-Y*.048f,sootM);
            WetBoard(a0,a3,Vector3.Lerp(a2,a3,.022f),Vector3.Lerp(a1,a0,.022f),Shade(H("905C38"),.78f+.24f*Sin(2.71f*j)),.044f);
            if(j%5==3&&Abs(u)<.8f)Beam(Spot(u,.78f,-1),Spot(u,.78f,1),.274f,.081f,H("AE7844"));
        }
        foreach(int s in sides){
            var p=Spot(s,1,0);
            Beam(p-Y*.78f,p+Y*.182f,.143f,.097f,oldM);
            Face(Spot(s,0,-1),Spot(s,1,-1),Spot(s,1,1),Spot(s,0,1),sootM);
            WetCord(p+Y*.086f,mudHouse+P(6.924f,.79f,2.968f*s),.307f,.024f,rushM,13);
            var a=Spot(s*.71f,1,s)-X*s*.077f;
            var b=a-s*Z*3.22f;
            Bar(a+s*Z*.56f,b,.029f,wood,8);
            var peg=Spot(s*.43f,1,s);
            Bar(peg-Y*.076f,peg+Y*.182f,.041f,bronze,8);Beam(b,b-s*Z*.72f,.157f,.042f,ochre);
        }
        MudPiece("Sounding skiff",0,true);
    }
 }
}
