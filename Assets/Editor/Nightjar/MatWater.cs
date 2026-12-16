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
    void MatSlip(bool build){
        var a=OnMat(-223.02f,-44);var b=P(-213.90f,-1.31f,-44);
        foreach(int s in new[]{0,1,-1}){
            var d=Z*(.82f*s);
            routes.Add(("Mat slip "+s,new[]{a-3*X+d,a+d,b+d,b+X*1.92f+d}));
        }
        if(!build)return;
        // A sunken threshing bed of close-packed stone. The open channel continues beyond.
        Block(P(-212.35f,-1.863f,-44),4.79f,1.106f,5.36f,srSalt);
        foreach(int s in sides)for(int j=0;j<7;j++){
            var p=P(-214.40f+.681f*j,-1.349f,-44+s*2.49f);
            Block(p,.655f,.248f,.338f,srDark);
        }
        WetTag(2);
        var r=Z*1.467f;
        Face(a-r,a+r,b+r,b-r,srPine);
        foreach(int s in sides){
            var u=a+s*r;var v=b+s*r;
            Beam(u-Y*.187f,v-Y*.187f,.19f,.325f,srDark);
            Bar(u+Y*.92f,v+Y*.92f,.047f,matTie,8);
            for(int j=0;j<=5;j++){
                var p=Vector3.Lerp(u,v,j*.2f);
                Bar(P(p.x,-4,p.z),p+Y*1.052f,.089f,srDark,8);
                Bar(p+Y*.84f,p+Y*.968f,.098f,matBlue,8);
                Drum(p+Y*1.047f,p+Y*1.084f,.09f,.061f,srCloth,8);
            }
            var top=OnMat(-223.056f,-44+s*2.91f,.911f);
            Bar(u+Y*.92f,top,.043f,matTie,8);
        }
        SrPart("Mat slip",0,true);
        for(int j=0;j<39;j++){
            var u=Vector3.Lerp(a,b,j/39f)+Y*.018f;var v=Vector3.Lerp(a,b,(j+.938f)/39)+Y*.018f;
            WetBoard(u+r,u-r,v-r,v+r,j%6==0?srCloth:Shade(srPine,.89f+.135f*Sin(5*j)),.123f);
        }
        SrPart("Mat pale steps");
    }
    void MatScreens(){
        // The outside line arrests the wake. Each short run overlaps the next, leaving flow between.
        for(int i=0;i<3;i++){int stage=i;
            SrPair(()=>MatBank(stage));
        }
    }
    void MatBank(int stage){
        bool south=stage==0;int sign=south?-1:1;
        var dark=H("594B38");var newGrowth=H("9FA846");
        Color straw=stage==0?matStraw:stage==1?H("A3744C"):H("5D5B3E");
        float side=stage==2?8.74f:3.78f;
        Vector3 Stake(float i){
            float u=i/6f;float bow=Sin(u*PI);
            float z=-44+sign*(side-.66f*bow+1.4f*Cos(u*PI));
            return P(-222.33f+u*12.26f+(stage==2?4.16f:0),-.59f,z);
        }
        for(int j=0;j<=6;j++){
            var p=Stake(j);float h=1.46f-.355f*stage+.119f*Sin(j*2.31f);
            var t=p+Y*h;var lean=Z*(.08f*Sin(j*4.71f));
            Drum(p-Y*3.04f,t+lean,.129f,.084f,dark,8);
            Drum(t+lean,t+lean+Y*.013f,.086f,.079f,matStraw,8);
            foreach(float y in new[]{.17f,h-.22f}){
                var q=p+Y*y+lean*.79f;
                Bar(q,q+Y*.083f,.116f,stage==2?matTie:matBlue,8);
                if(!srFar)WetCord(q,q+X*.12f+Z*.055f-Y*.183f,.066f,.015f,matBlue,5);
            }
        }
        WetTag(7);
        for(int i=0;i<6;i++){
            var p=Stake(i);var q=Stake(i+1);
            Vector3 D(float t,float v){
                float y=-.27f+v*(1.377f-.31f*stage+.053f*Sin(i*7+t*4.34f));
                return Vector3.Lerp(p,q,t)+Y*y+Z*(sign*.089f*Sin(t*PI));
            }
            int n=srFar?4:12,rows=srFar?5:15;
            for(int j=0;j<rows;j++)for(int k=0;k<n;k++){
                if(stage==1&&i==3&&j*5<rows*3&&k>n*.4f&&k<n*.69f)continue;
                float a=j/(float)rows,b=(j+.88f)/rows;
                Vector3 W(int l,float v)=>D(l/(float)n,v)+Z*(((j+l)%2==1?.033f:-.033f)*sign);
                var col=Shade(straw,.87f+.122f*Sin(j*1.351f+i));
                Face(W(k,a),W(k+1,a),W(k+1,b),W(k,b),col);
            }
            for(int k=1;k<n;k++){
                float u=k/(float)n;
                Bar(D(u,0),D(u,1.016f),.018f,k==n/2&&stage==0?matBlue:matShade,5);
            }
            if(stage==1&&i==3){
                for(int j=0;j<8;j++){
                    var u=D(.32f+.047f*j,.04f)+Z*.062f;
                    Bar(u,u+Y*.72f,.028f,matStraw,6);
                }
                Bar(D(.26f,.68f)+Z*.08f,D(.764f,.68f)+Z*.08f,.031f,matBlue,7);
            }
            if(stage==0&&i==3)for(int j=0;j<11;j++){
                var l=D((j+.21f)/11,.62f)-Z*sign*.074f;
                var r=D((j+.91f)/11,.75f)-Z*sign*.074f;
                if(j==7){l.y+=.174f;r.y-=.174f;}
                Bar(l,r,.022f,matBlue,6);
            }
        }
        WetTag(7);
        if(stage>0)for(int j=0;j<(srFar?18:56);j++){
            var p=Stake(j*6f/(srFar?18:56))+Z*sign*(.31f+.191f*Cos(j*2.23f));
            float ht=stage==1?.063f:.213f;
            Drum(p-Y*.964f,p+Y*(ht+.058f*Sin(j)),.644f,.299f,H("685743"),7);
            if(stage==1&&j%3!=1)continue;
            for(int k=0;k<(srFar?2:6);k++){
                var tang=Rad(k*2.4f+j*7.77f);
                var u=p+tang*.084f+Y*ht;
                float h=.227f+.65f*(.5f+.5f*Sin(j*4+k*7));
                var tip=u+Y*h+tang*.31f;
                var w=Vector3.Cross(tang,Y)*.041f;
                var m=Vector3.Lerp(u,tip,.51f)+Y*.093f;
                Face(u,m-w,tip,m+w,Shade(newGrowth,.838f+.161f*Cos(k*5)));
            }
        }
        SrPart("Mat silt line "+stage,5);
    }
 }
}
