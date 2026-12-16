using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Rough biological accretion around the last course, thicker where the returning tide reaches.
    void Outcrop(Vector3 bottom,Vector3 top,float size,int seed){
        const int n=23;
        Vector3[] Profile(int j){
            var pts=new Vector3[n];
            for(int i=0;i<n;i++){
                float u=j/14f,a=2*PI*i/n;
                float r=size*(1+.119f*Cos(5*a+u*9)+.083f*Sin(8*a-u*6+seed))*(1-.45f*Sin(u*PI)+.136f*Cos(4*PI*u));
                pts[i]=Vector3.Lerp(bottom,top,u)+Rad(a)*r+X*1.43f*Sin(u*PI*2+seed)+Z*.76f*Cos(7*u+seed);
            }
            return pts;
        }
        var prev=Profile(0);Cap(prev,slate,true);
        for(int j=1;j<=14;j++){
            var next=Profile(j);Join(next,prev,chalkWr);prev=next;
        }
        // Broken tops taper into clumps of calcified fans.
        for(int j=1;j<=4;j++){
            var next=new Vector3[n];
            float k=j*.25f;
            for(int i=0;i<n;i++){
                float a=PI*2*i/n;
                next[i]=Vector3.Lerp(prev[i],top,(j==4?.84f:.24f))+Y*(.33f+k*(j==4?.76f:.24f))*size*(1+.34f*Cos(3*a+seed)+.26f*Sin(7*a))+
                    Rad(seed*1.49f)*k*size*.29f;
            }
            Join(next,prev,chalkWr);prev=next;
        }
        Cap(prev,cream,false);
    }
    void ShellCluster(Vector3 basePt,int count,float r){
        for(int i=0;i<count;i++){
            float t=i*2.399f;
            var a=basePt+Rad(t)*r*Sqrt((i+1f)/count)+Y*Flake(-r*.23f,.42f*r);
            var b=a+Y*Flake(.14f,.68f)*r+Rad(t+.3f)*.25f*r;
            var c=i%3==0?H("736357"):i%3==1?H("384241"):H("2D3038");
            float w=Flake(.102f,.26f)*r;
            Drum(a,b,w,w*.53f,c,6);
            Bar(b,b+(b-a)*.043f,w*.55f,shell,6);
        }
    }
    // A fixed sight trained on the Long Pool sounding mark.
    // Align the three bronze rings to check the line before opening the ballast tanks.
    static Vector3 PoolMark=>P(395,6.01f,-2939);
    static Vector3 SightCentre=>P(274.44f,9.3f,-2936.19f);
    static Vector3 SightingEye=>SightCentre+(SightCentre-PoolMark).normalized*.91f;
    void TransitSight(Vector3 p){
        var deck=p+P(3.44f,0,1.81f);
        var c=deck+Y*1.49f;
        var aim=(PoolMark-c).normalized;
        var side=Vector3.Cross(aim,Y).normalized;
        var up=Vector3.Cross(side,aim).normalized;
        for(int i=0;i<3;i++){
            var foot=deck+Rad(i*2*PI/3)*.512f;
            Beam(foot,deck+Y*1.12f,.079f,.086f,wood);
            Bar(foot,foot+Y*.096f,.074f,gun,9);
        }
        Bar(deck+Y*1.038f,deck+Y*1.138f,.247f,iron,27);
        Bar(deck+Y*1.128f,deck+Y*1.164f,.274f,bronze,36);
        for(int j=0;j<60;j++){
            var d=Rad(j*PI/30);
            var a=deck+Y*1.166f;
            Beam(a+d*(j%5==0?.17f:.208f),a+d*.264f,.009f,.009f,j%5==0?cream:gun);
        }
        Bar(deck+Y*1.147f,c-Y*.172f,.069f,gun,12);
        Beam(c-aim*.57f-up*.188f,c+aim*.67f-up*.188f,.113f,.059f,copper);
        foreach(float d in new[]{-.51f,0,.61f}){
            var a=c+aim*d;
            float r=d<0?.078f:d==0?.113f:.155f;
            Bar(a-up*.185f,a-up*r,.031f,bronze);
            Vector3 Pt(int j)=>a+r*(side*Cos(j*PI/14)+up*Sin(j*PI/14));
            for(int j=0;j<28;j++)Bar(Pt(j),Pt(j+1),.012f,brass,6);
            if(d>.5f){
                Bar(a-up*r,a+up*r,.0022f,gun,6);
                Bar(a-side*r,a+side*r,.0022f,gun,6);
            }
        }
        // A plumb line gives the crew a vertical reference.
        var hook=c-aim*.36f-up*.184f;
        Bar(hook,hook-Y*.642f,.006f,bronze,6);
        Drum(hook-Y*.56f,hook-Y*.684f,.047f,.004f,brass,10);
        ReefPart("Tow sight",1,true);
        routes.Add(("Read the line",new[]{p,p+X*2,p+X*2+Z*1.87f,p+X*2.53f+Z*1.87f}));
        DeckStrips(p,12.05f,11.39f,36);
        DeckStrips(P(332,1.11f,-2944),16,16,49);
        ReefPart("Landing planks",0);
    }
    void TowTarget(float x,float z,int number,float reach){
        // A two-sided survey board with red enamel numbers. Its support is driven through the reef bed.
        var foot=P(x,-7,z+reach);
        var c=P(x,6.01f,z+reach);
        Bar(foot,c-Y*1.75f,.32f,wood,10);
        for(int i=0;i<4;i++){
            var b=P(x,1.66f+i*.61f,z+reach);
            Bar(b,b+Y*.26f,.343f,i%2==0?cream:ox,10);
        }
        Bar(c-X*.144f,c+X*.144f,1.898f,cream,40);
        foreach(int s in sides){
            var a=c+X*.159f*s;
            var u=Z*s;
            for(int j=0;j<48;j++){
                Vector3 At(int i)=>a+1.679f*(Y*Cos(i*PI/24)+u*Sin(i*PI/24));
                Bar(At(j),At(j+1),.071f,ox,6);
            }
            for(int k=0;k<2;k++){
                var centre=a+u*(k==0?-.555f:.555f);
                var corners=new[]{centre-u*.386f+Y*.816f,centre+u*.386f+Y*.816f,centre+u*.386f,centre+u*.386f-Y*.816f,centre-u*.386f-Y*.816f,centre-u*.386f};
                string segments=k==1?"012345":number==1?"12":number==2?"01346":"01236";
                foreach(char ch in segments){
                    int j=ch-'0';
                    Bar(corners[j==6?5:j],corners[j==6?2:(j+1)%6],.118f,ox,7);
                }
            }
        }
    }
    void TideSteps(){
        var crossing=P(332,1.11f,-2944);
        Pontoon("Signal stair",3.38f,crossing-X*7.96f,P(319,1.11f,-2944),P(305,3.06f,-2942),P(289,6.51f,-2938),
            P(281,7.81f,-2938),P(276.93f,7.81f,-2938));
        var p=P(271,7.81f,-2938);
        Block(p-Y*.44f,12.1f,.88f,11.4f,wood);
        foreach(int s in sides){
            Rail(p+X*5.99f+Z*s*5.68f,p-X*5.99f+Z*s*5.68f);
            Rail(p+X*5.99f+Z*s*1.8f,p+X*5.99f+Z*s*5.68f);
            Beam(p-X*6.16f+Z*4*s-Y*1.03f,p+X*6.16f+Z*4*s-Y*1.03f,.58f,.51f,wood);
            foreach(int k in sides){
                var a=p+P(4.5f*s,0,4*k);
                Bar(a-Y*17,a+Y*3.41f,.266f,wood,9);
                Bar(a-Y*8.67f,a-Y*6.41f,.334f,bronze,10);
                Beam(a-Y*6,p+Z*k*4-Y,.31f,.34f,gun);
            }
            WorkTable(p+Z*s*3,4.21f,.61f,.483f,plank);
        }
        Rail(p-X*5.99f+Z*5.68f,p-X*5.99f-Z*5.68f);
        ReefPart("Tide room",0,true);
        for(int j=0;j<14;j++){
            var a=p+P(4.71f-.74f*j,3.57f,-4.51f);
            Beam(a,a+Z*9.02f,.36f,.137f,wood);
        }
        foreach(int s in sides)Beam(p+P(4.63f*s,3.41f,-4.54f),p+P(4.63f*s,3.41f,4.54f),.42f,.392f,wood);
        foreach(int k in sides){
            var eye=p+Z*k*4.91f+Y*2.62f;
            Bar(eye-X*.51f,eye+X*.51f,.198f,copper,14);
            foreach(int s in sides)Line(eye,eye+X*s*4.51f+Y*.51f,.38f,.043f,rope);
        }
        ReefPart("Shadow slats",0);
        TransitSight(p);
        TowTarget(408,-2852,1,10);
        TowTarget(PoolMark.x,-2944,2,PoolMark.z+2944);
        TowTarget(420,-3030,3,-7);
        ReefPart("Sounding marks",1,true);
        routes.Add(("Signal shelter",new[]{p+X*9,p+X*5,p,p-X*5,p-X*5+Z*3}));
        routes.Add(("Three way landing",new[]{crossing+X*10,crossing-X*11}));
        // Hard substrate fragments pinned to the caisson on either side of each wet opening.
        int seed=0;
        foreach(float z in new[]{-2852,-2944,-3030}){
            foreach(int s in sides){
                float x=z==-3030?421:z==-2944?422:409;
                float reach=z==-3030?12:17.2f;
                var a=P(x,-12,z+s*reach);
                var b=P(x+s*8,z==-3030?31:47,z+s*(reach+8));
                Outcrop(a,b,z==-3030?5.34f:8.19f,seed++);
                for(int j=0;j<11;j++){
                    float u=j/10f;
                    var m=Vector3.Lerp(a+Y*10,b-Y*12,u);
                    var d=Rad(j*1.3f)*4;
                    Drum(m-d*.55f,m+d,.92f,2.13f,chalkWr,8);
                }
            }
        }
        Outcrop(P(441,-9,-2867),P(446,32,-2871),7.2f,7);
        Outcrop(P(386,-9,-2837),P(395,34,-2833),5.4f,8);
        Outcrop(P(431,-9,-2840),P(433,34,-2832),5.31f,9);
        var rock=ReefPart("Grow stones",5,true);SmoothStone(rock.GetComponent<MeshFilter>().sharedMesh);
        foreach(int j in new[]{0,1,2}){
            float z=j==0?-2852:j==1?-2944:-3030;
            foreach(int s in sides){
                float x=j==0?409:j==1?422:421;
                float reach=j==2?12:17;
                for(int i=0;i<9;i++){
                    var centre=P(x+s*1.72f,.19f,z+s*(reach+1.68f))+Rad(PI*i/5)*(j==2?4.21f:6.48f);
                    ShellCluster(centre,13,Flake(.98f,1.98f));
                }
            }
        }
        for(int i=0;i<14;i++)ShellCluster(FP(-9.74f+1.47f*i,7.04f,-2.81f),14,1.31f);
        ReefPart("Mussel fringe",2);
        Loop("Inside the tide hole","Runoff",FP(-12,-1,-2.76f),6,38,.31f,.7f);
        Loop("Caisson swell","Lower air",P(414,3,-2946),15,81,.32f,.6f);
        Loop("Tow mark","High wind",P(272,9,-2938),7,37,.21f,.76f);
    }
 }
}
