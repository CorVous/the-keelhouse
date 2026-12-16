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
    // Hinged radial ribs flare from a narrow umbo. The raised lip and
    // concave face catch different colours as the viewer passes the line.
    void SrValve(Vector3 basePt,Vector3 across,Vector3 down,float size,int id){
        Vector3 front=Vector3.Cross(across,down).normalized;
        int n=srFar?9:size<.12f?12:size>.25f?13:32,m=srFar?2:size<.12f||size>.25f?3:6;
        Vector3 V(int j,int k){
            float a=(j/(float)n-.5f)*1.85f,t=.055f+.945f*k/m;
            float rib=Cos(j*PI*(n<18?1:.5f)+.31f*id);
            float r=size*t*(.936f+.068f*rib+.043f*Sin(a*9+id));
            return basePt+(across*Sin(a)*.83f+down*Cos(a))*r+front*(size*(.236f*Sin(t*PI)+.051f*rib*t));
        }
        for(int j=0;j<n;j++)for(int k=0;k<m;k++){
            var a=V(j,k);var b=V(j+1,k);var c=V(j+1,k+1);var d=V(j,k+1);
            var tint=Color.Lerp(id%2==0?H("BC7648"):H("C58867"),srCloth,(k+.21f)/m);
            Face(a,b,c,d,Shade(tint,.92f+.102f*Cos(j*1.57f)));
            if(k==m-1)Face(d,c,c-front*.006f,d-front*.006f,salt);
        }
        Bar(basePt-across*size*.11f,basePt+across*size*.11f,size*.057f,srGold,6);
    }
    void SrBasket(Vector3 p,float r,float h){
        int n=srFar?12:24;
        Vector3 Rib(int i,float t,float inset=0)=>p+Y*(h*t)+Rad(i*2*PI/n)*(r*(.74f+.25f*t+.11f*Sin(t*PI))-inset);
        for(int j=0;j<n;j++){
            int den=srFar?1:5;
            for(int i=0;i<den;i++){
                float t=i/(float)den,u=(i+1f)/den;
                Face(Rib(j,t,.009f),Rib(j+1,t,.009f),Rib(j+1,u,.009f),Rib(j,u,.009f),srDark);
                if(!srFar)Bar(Rib(j,t),Rib(j,u),.009f,srGold,5);
            }
            Bar(Rib(j,1),Rib(j+1,1),.021f,srPine,7);
            if(srFar)continue;
            for(int k=0;k<12;k++){
                float t=(k+.5f)/12;
                float s=(j+k)%2==0?.008f:-.008f;
                var a=Rib(j,t,s);var b=Rib(j+1,t,-s);var e=Y*(h*.038f);
                Face(a-e,b-e,b+e,a+e,k%3==0?srPine:srGold);
            }
        }
        Drum(p,p+Y*.022f,r*.75f,r*.75f,srDark,n);
        foreach(int i in sides){
            var q=p+X*(i*r)+Y*h;
            for(int j=0;j<8;j++){
                Vector3 U(int k)=>q+(Y*Sin(k*PI/8)+Z*Cos(k*PI/8))*r*.44f;
                Bar(U(j),U(j+1),.014f,srPine,6);
            }
        }
    }
    void SrBowl(Vector3 p,float radius,Color c){
        int n=srFar?12:32;
        Vector3[] Ring(float r,float h)=>Enumerable.Range(0,n).Select(j=>p+(Rad(j*2*PI/n)*r+Y*h)*radius).ToArray();
        var a=Ring(.58f,.013f);var b=Ring(.92f,.39f);var d=Ring(1,.634f);var e=Ring(.917f,.631f);var f=Ring(.69f,.12f);
        Join(a,b,c);Join(b,d,c);Join(d,e,srGold);Join(e,f,c);Cap(f,c,true);
        Cap(Ring(.849f,.48f),H("609393"),true);
    }
    void SrBundle(Vector3 p,int count){
        for(int i=0;i<count;i++){
            var a=p+Y*(i*.034f)+Z*(.018f*Sin(i*1.7f));
            float w=.39f+.034f*Cos(i*3.8f);
            for(int j=0;j<6;j++){
                float r=j/6f,s=(j+1f)/6;
                Vector3 Pos(float k,float l)=>a+P((2*k-1)*w,.008f*Sin(6*k+i)+.031f*Sin(k*PI),l*.173f+.015f*Cos(k*8+i));
                var c=i%3==0?bone:srCloth;
                Face(Pos(r,-1),Pos(s,-1),Pos(s,1),Pos(r,1),c);
                foreach(int side in sides){
                    var u=Pos(r,side);var v=Pos(s,side);
                    Face(u,v,v-Y*.032f,u-Y*.032f,c);
                }
            }
            foreach(int side in sides)Bar(a+X*(side*w)-Z*.168f-Y*.012f,a+X*(side*w)+Z*.17f-Y*.012f,.02f,salt,7);
        }
        for(int i=0;i<3;i++){
            var a=p+X*(.016f*i-.016f);
            float h=.034f*count+.026f;
            foreach(int s in sides)Bar(a+Z*(s*.202f)-Y*.029f,a+Z*(s*.202f)+Y*h,.009f,srRed,6);
            Bar(a+Y*h-Z*.202f,a+Y*h+Z*.202f,.009f,srRed,6);
        }
    }
    void SrWheel(Vector3 c,float r){
        WetLoop(c,X,r,.044f,bronze,srFar?14:32);
        Drum(c-Z*.118f,c+Z*.37f,.105f,.117f,srTeal,12);
        for(int j=0;j<8;j++){
            var u=c+(X*Cos(j*.7854f)+Y*Sin(j*.7854f))*r;
            Bar(c,u,.026f,srPine,8);
            if(j==3)Bar(u,u-Z*.18f,.039f,srDark,8);
        }
        Drum(c+Z*.31f,c+Z*.8f,.213f,.213f,srBlack,14);
        if(!srFar)for(int j=0;j<15;j++)Bar(c+Z*(.32f+j*.03f),c+Z*(.345f+j*.03f),.226f,bone,14);
    }
    void SrBench(int id,Vector3 p){
        float x=p.x,z=p.z;var a=p+Y*.889f;
        foreach(int s in sides)foreach(int j in sides){
            var q=p+P(.46f*s,0,1.61f*j);
            Bar(q,q+Y*.84f,.081f,srDark,8);
            Beam(q+Y*.084f,q+Y*.825f-Z*j*.72f,.059f,.082f,srPine);
        }
        for(int j=-2;j<=2;j++){
            var u=a+X*(j*.246f);var m=X*.119f;var t=Z*1.88f;
            WetBoard(u-t-m,u+t-m,u+t+m,u-t+m,srPine,.095f);
        }
        SrPart("Work surface "+id,0,true);
        SrPair(()=>{
            if(id==0){
                var c=a+P(.17f,.51f,-1.62f);
                SrWheel(c,.467f);
                foreach(int side in sides){
                    var u=a+P(.17f,0,side>0?.95f:-1.36f);
                    Bar(u,u+Y*1.969f,.073f,srTeal,10);
                    Bar(u+Y*1.82f,u+Y*1.91f,.093f,srGold,10);
                }
                var end=a+P(.17f,1.871f,-1.49f);
                Bar(end,end+Z*2.59f,.052f,bronze,11);
                Bar(c+Z*.586f+X*.212f,end+Z*.457f+X*.212f,.017f,srDark,6);
                Bar(end+Z*.457f+X*.212f,end+Z*.457f,.017f,srDark,6);
                WetTag(1);
                for(int j=0;j<5;j++){
                    var q=end+Z*(.46f+.38f*j);
                    int num=2+j%3;float length=.316f*num+.263f;
                    Bar(q,q-Y*length,.012f,srDark,6);WetTag(0);
                    Drum(q-Y*length,q-Y*(length+.118f),.039f,.063f,bronze,8);
                    WetTag(1);
                    for(int i=0;i<num;i++)SrValve(q-Y*(.16f+i*.316f),Rad(1.35f+.49f*Sin(i*3+j)),-Y,.238f,j+i);
                    WetTag(10);
                }
                SrBowl(a+Z*1.368f,.311f,srTeal);WetTag(7);
                SrBasket(p-X*.09f+Z*2.37f,.391f,.521f);WetTag(0);
            }else{
                foreach(int j in sides)SrBowl(a+Z*(1.23f*j),.386f,id==2?srRed:srTeal);
                WetTag(7);SrBundle(a+Y*.037f+Z*.32f,6+id);SrBundle(a+Y*.037f-Z*.349f,4);WetTag(4);
                SrBasket(p+Z*2.42f,.377f,.4f);WetTag(0);
                if(!srFar)for(int i=0;i<6;i++)SrValve(p+Z*2.42f+Rad(i)*.082f+Y*.349f,Rad(i+1.571f),Rad(i)*.87f+Y*.55f,.237f,i);
                WetTag(10);
            }
            SrPart("Handling "+id,0);
        });
    }
 }
}
