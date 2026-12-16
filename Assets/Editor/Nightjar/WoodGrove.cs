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
    readonly List<(Vector3 pos,Vector3 axis,float size,int group)> crownsW=new List<(Vector3,Vector3,float,int)>();
    readonly List<(Vector3 p,float size)> podsW=new List<(Vector3,float)>();
    readonly List<(int start,int count,int width)> stemsW=new List<(int,int,int)>();
    readonly Dictionary<Mesh,List<(int start,int count,int width)>> branchW=new Dictionary<Mesh,List<(int,int,int)>>();
    static readonly Color[] waxW={H("889C35"),H("91AF39"),H("547A23"),H("31663E"),H("538438"),H("487132"),H("394F1C"),H("A5AF29")};
    static Vector3 CurveW(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){
        float u=1-t;
        return a*u*u*u+3*b*u*u*t+3*c*u*t*t+d*t*t*t;
    }
    // Carry a local frame along each arch. Bark runs from the junction to the tip.
    void BowW(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float r,float end,Color tint,int steps,int sidesW){
        var right=X;float length=0;var last=a;
        float ph=Bud(0,6.28f);
        int origin=verts.Count;
        stemsW.Add((origin,steps,sidesW));
        for(int i=0;i<=steps;i++){
            float t=i/(float)steps;var p=CurveW(a,b,c,d,t);
            var f=(CurveW(a,b,c,d,t+.002f)-CurveW(a,b,c,d,t-.002f)).normalized;
            if(i==0)right=Abs(f.x)>.78f?Z:X;
            right=Vector3.ProjectOnPlane(right,f).normalized;
            var up=Vector3.Cross(f,right);length+=Vector3.Distance(last,p);last=p;
            float radius=Lerp(r,end,t)*(1+.063f*Sin(9*t+ph))+.094f*r*Pow(1-t,7);
            for(int j=0;j<=sidesW;j++){
                float angle=2*PI*j/sidesW;
                float lobe=Sin(3*angle+.83f*Sin(t*5)+ph);
                var n=right*Cos(angle)+up*Sin(angle);
                verts.Add(p+n*radius*(1+.14f*lobe));normals.Add(n);
                colors.Add(Color.Lerp(tint,H("422517"),.17f-.12f*lobe));
                sunCoord.Add(new Vector2(length+ph,j/(float)sidesW));
                if(i==0||j==0)continue;
                int k=verts.Count-1,h=k-(sidesW+1);
                indices.Add(h-1);indices.Add(h);indices.Add(k);indices.Add(h-1);indices.Add(k);indices.Add(k-1);
            }
        }
    }
    void BarkW(string name,bool collider){
        MangrovePart(name,1,collider);
        branchW.Add(woodShade.Last(),stemsW.ToList());stemsW.Clear();
    }
    readonly List<(Vector3 p,Vector3 normal,float size)> spatW=new List<(Vector3,Vector3,float)>();
    void MusselBeds(){
        var close=spatW.Where(t=>t.p.x< -9 && t.p.x> -14 && t.p.z> -18 && t.p.z< 0 && Abs(t.p.y)<.073f).OrderByDescending(t=>t.p.x+t.normal.x).First();
        File.WriteAllText(MangroveOut+"/Colony.json",JsonUtility.ToJson(close.p));
        foreach(var b in spatW){
            var n=b.normal;var right=Vector3.Cross(n,Y).normalized;
            var f=(n*.73f+Y+right*Sin(b.p.z*53+b.p.x*32)*.62f).normalized*b.size;
            var rim=b.size*.274f;var p=b.p-n*rim*.28f;
            PlumageW(right,H("20324B"),6,(p,rim*.42f,rim*.32f),(p+f*.68f,rim,rim*.76f),(p+f,rim*.56f,rim*.38f));
            Drum(p+f*.19f+right*rim*.61f,p+f*.82f+right*rim*.93f,rim*.07f,rim*.052f,H("5DAF9A"),3,false);
        }
        MangrovePart("Blue mussel beds",4);
    }
    void RedTree(Vector3 mud,float height,float reach,int id,bool carried=false){
        float girth=height*Bud(.031f,.047f),lean=Bud(0,6.28f);
        var trunk=mud+Y*height*(carried?.325f:.292f+.091f*Sin(lean*2.37f+id));var dir=Rad(lean);var crown=mud+Y*height*.792f+dir*(height*.117f);
        var bark=Color.Lerp(H("84422A"),H("AD6335"),Bud(.065f,.723f));
        var bough=Color.Lerp(bark,H("515133"),.38f);
        var hinge=trunk-Y*.88f;
        var top=crown+Y*.56f;
        BowW(hinge,trunk+dir*girth*1.48f,crown-dir*girth*3.1f,top,girth*1.04f,girth*.49f,bark,11,10);
        int legs=carried?8:12;
        for(int j=0;j<legs;j++){
            float angle=lean+j*2.39996f;
            var v=Rad(angle);var side=Vector3.Cross(v,Y);
            float startW=Bud(.016f,.74f)*(carried?.294f:.56f);
            if(j==0)startW=0;
            var from=CurveW(hinge,trunk+dir*girth*1.48f,crown-dir*girth*3.1f,top,startW);
            float r=reach*Bud(.34f,1.08f);
            var foot=mud+v*r-Y*(carried?.64f:1.03f);
            var a=from+v*(r*(.51f+.23f*Sin(angle*3.6f)))+side*Bud(-.67f,.67f)+Y*Bud(-.09f,.44f);
            var b=foot+Y*(height*.186f)+side*Bud(-.42f,.42f)-v*r*.24f;
            float g=girth*Bud(.29f,.64f)*(1-startW);
            if(j==0)g=girth*.83f;
            int baseIndex=verts.Count;
            BowW(from,a,b,foot,g,g*.57f,bark,9,8);
            if(!carried&&j%2==0){
                // Anchor the colony on the actual triangles. Follow the crown of one ridge down to low water.
                int col=0;float best=-10;
                for(int k=0;k<8;k++){
                    float score=Vector3.Dot(normals[baseIndex+63+k],v);
                    if(score>best){best=score;col=k;}
                }
                for(int u=0;u<7;u++){
                    float depth=-.416f+.119f*u+.023f*Cos(angle+u);
                    int ix=baseIndex+((col+8+u%3-1)%8);
                    for(int k=0;k<9;k++,ix+=9){
                        if(verts[ix+9].y>depth)continue;
                        float t=InverseLerp(verts[ix].y,verts[ix+9].y,depth);
                        var n=Vector3.Lerp(normals[ix],normals[ix+9],t).normalized;
                        var p=Vector3.Lerp(verts[ix],verts[ix+9],t);
                        spatW.Add((p,n,.168f+.039f*Sin(u*angle)));
                        break;
                    }
                }
            }
            if (j%2==0||!carried){
                var q=CurveW(from,a,b,foot,Bud(.31f,.58f));
                var t=foot+side*Bud(-.86f,.86f)+v*.27f;
                BowW(q,q+v*.19f+side*.32f,t+Y*.91f,t,g*.58f,g*.29f,bark,6,6);
            }
        }
        int limbs=carried?7:10;
        for(int j=0;j<limbs;j++){
            var v=Rad(j*2.39996f+lean);var side=Vector3.Cross(v,Y);
            var start=CurveW(hinge,trunk+dir*girth*1.48f,crown-dir*girth*3.1f,top,.26f+.71f*(j/(float)limbs));
            var tip=mud+dir*(height*.092f)+v*height*Bud(.226f,.406f)+Y*(height*(.548f+.037f*j+Bud(-.061f,.126f)));
            var a=start+v*.63f+Y*height*.114f;
            var b=tip-v*height*.144f-Y*.51f+side*Bud(-.68f,.72f);
            BowW(start,a,b,tip,girth*.47f,.044f,bough,6,6);
            for(int k=0;k<5;k++){
                var p=CurveW(start,a,b,tip,.51f+.121f*k);
                var tw=v*Bud(.17f,.84f)+Y*Bud(.07f,.74f)+side*(k%2==0?-1:1)*Bud(.29f,1.11f);
                var q=p+tw;
                BowW(p,p+tw*.32f+Y*.22f,q-tw*.25f,q,.057f,.020f,bough,3,4);
                crownsW.Add((q,tw.normalized,carried?.86f:1.09f,id));
                if((j+id)%4==1&&k==2)podsW.Add((q,Bud(.42f,.82f)));
            }
        }
    }
    void LeafClump(Vector3 p,Vector3 axis,float size,int group){
        var side=Vector3.Cross(axis,Y).normalized;
        int hue=(group+buds.Next(0,5))%waxW.Length;
        for(int j=0;j<6;j++){
            var twig=(axis*.76f+Rad(j*2.4f)*.71f+Y*Bud(-.34f,.62f)).normalized;
            float len=Bud(.37f,.97f)*size;
            for(int k=0;k<7;k++){
                var q=p+twig*(len*k*.143f);
                var d=twig*.72f+Rad(k*2.4f+group)+Y*Bud(-.31f,.76f);
                var col=Color.Lerp(waxW[hue],waxW[buds.Next(waxW.Length)],Bud(.12f,.69f));
                Lance(q,d,Bud(.42f,.92f)*size,col);
            }
        }
    }
    void BankW(string name,(float x,float z,float h,float r)[] grove,bool carried=false){
        crownsW.Clear();podsW.Clear();int i=0;
        foreach(var t in grove)RedTree(GP(t.x,t.z,carried?.44f:-.51f),t.h,t.r,++i,carried);
        BarkW(name+" roots",true);
        foreach(var q in crownsW)LeafClump(q.pos,q.axis,q.size,q.group);
        MangrovePart(name+" leaves",2);
        foreach(var w in podsW){
            var p=w.p;
            var tip=p-Y*w.size+X*Bud(-.082f,.072f);
            Drum(p,tip,.021f,.034f,H("7F983F"),6);
            Drum(tip+Y*.043f,tip-Y*.079f,.043f,.012f,H("9E4622"),6);
        }
        if(verts.Count>0)MangrovePart(name+" hanging fruit",0);
    }
    void WalkingGrove(){
        BankW("Under the hook",new (float,float,float,float)[]{(-.8f,-6.51f,5.87f,1.3f),(1.19f,-4.61f,7.15f,1.31f),(-1.84f,-3.31f,6.45f,1.24f),(-2.32f,.47f,6.84f,1.12f),(-1.61f,3.44f,7.71f,1.43f),(1.2f,4.7f,6.24f,1.24f),(-.7f,6.67f,5.63f,1.19f)},true);
        BankW("Red grove",new (float,float,float,float)[]{(-14.1f,-29,11.63f,2.6f),(-16.81f,-24.1f,14.2f,3.43f),(-13.64f,-15.37f,11.78f,2.26f),(-15.01f,-8.54f,16.13f,3.34f),(-12.09f,-3.27f,14.6f,2.4f),(-12.79f,4.57f,11.39f,2.32f),(-17.92f,.14f,18,4.19f)});
        BankW("Little channel",new (float,float,float,float)[]{(14.39f,-29.3f,12.51f,2.24f),(16.68f,-23.2f,15.82f,3.44f),(13.57f,-12.87f,11.2f,2.63f),(12.25f,-6.81f,12.85f,2.29f),(15.67f,-4.3f,17.43f,2.57f),(12.24f,2.91f,11.35f,2.09f),(14.87f,9.4f,14.17f,2.82f),(13.42f,13.29f,11.99f,2.2f)});
        BankW("Blind",new (float,float,float,float)[]{(-14.7f,21.5f,13.79f,2.3f),(-12.76f,14.69f,12,2.27f),(-22.81f,7.95f,17.02f,3.73f),(-25,19.22f,13.7f,2.42f),(-19.59f,28.22f,16.83f,4.38f),(-15.26f,32.21f,12.9f,2.19f)});
        BankW("Outside edge",new (float,float,float,float)[]{(14.96f,30.4f,11.88f,3.08f),(20.17f,31,13.22f,3.01f),(20.75f,4.41f,15.83f,3.8f),(-21.16f,-11.48f,18.37f,4.26f),(-22.41f,-33,15.54f,2.89f)});
    }
 }
}
