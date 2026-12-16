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
    void HideFn(){
        var o=fenHide;
        EavesFn(o,3.22f,2.43f,2.43f,1.092f);
        var willow=H("916336");var bark=H("4C372A");var gold=H("DEA764");
        foreach(int s in sides){
            for(int j=0;j<9;j++){
                var a=o+P(s*2.54f,.164f+j*.302f,1.82f);
                Beam(a-Z*(j<4?3.72f:2.18f),a,.072f,.278f,Shade(wetPine,1+.16f*Cos(j*8)));
            }
            var edge=o+P(s*2.56f,0,-.38f);
            Bar(edge,edge+Y*2.79f,.086f,bark);
            var seat=o+P(s*2.164f,.462f,.32f);
            Beam(seat-Z*.94f,seat+Z*.94f,.47f,.102f,wood);
            foreach(int k in sides)Bar(seat+Z*k*.72f,seat+Z*k*.72f-Y*.443f,.085f,tide);
        }
        var face=o+Z*1.824f;
        for(int j=0;j<9;j++){
            if(j==4||j==5)continue;
            var a=face+Y*(.154f+.312f*j);
            Beam(a-2.49f*X,a+2.49f*X,.106f,.296f,Shade(wood,1+.21f*Sin(j*5)));
        }
        Block(face+Y*1.219f-Z*.113f,5.36f,.08f,.31f,wetPine);
        for(int i=-1;i<=1;i++){
            var a=face+X*(i*1.8f);
            Bar(a,a+Y*2.91f,.062f,bark);
            Beam(a+Y*1.99f,a+Y*1.77f+Z*.63f,.083f,.086f,wetPine);
        }
        MarkFn("Wren screen",true);
        for(int j=0;j<7;j++){
            var a=face+P(0,1.982f-.034f*j,.084f*j);
            Beam(a-X*2.57f,a+X*2.57f,.103f,.032f,willow);
        }
        // A nest is made in courses from the little entrance to the back of its dome.
        void Nest(Vector3 c,float r){
            for(int i=0;i<6;i++){
                var dir=Horiz(i*1.0472f);
                var knot=c+dir*r*.96f;
                var foot=knot+dir*.097f;
                Bar(P(foot.x,WetSea-.61f,foot.z),knot,.013f,willow,6);
                var end=knot+dir*(.146f+.12f*Sin(i))+Y*(.26f+.145f*Cos(i));
                Drum(knot,end,.012f,.003f,gold,6);
                if(i%2==0)Drum(end-.046f*Y,end+Y*.098f,.021f,.009f,copper,6);
                for(int j=0;j<5;j++){
                    var root=knot-Y*(.13f+.27f*j);
                    var side=Horiz(j*4.81f+i);
                    var w=Vector3.Cross(Y,side)*.027f;
                    var tip=root+Y*.49f+side*.34f;
                    Face(root-w,root+w,tip+.004f*X,tip,H("90863D"));
                }
            }
            Vector3 Pt(float u,float t){
                float x=Cos(t)*Sin(u);
                float y=Sin(t)*Sin(u)*1.19f+Cos(u)*.241f;
                return c+P(x,y,-Cos(u))*r*(1+.04f*Sin(5*t+11*u));
            }
            for(int j=0;j<17;j++)for(int k=0;k<20;k++){
                float a=.379f+(PI-.379f)*j/17,b=.379f+(PI-.379f)*(j+1)/17;
                float t=k*PI/10,v=(k+1)*PI/10;
                var p=Pt(a,t);var q=Pt(a,v);
                Face(p,q,Pt(b,v),Pt(b,t),bark);
                Drum(p,q,.0061f,.0068f,Color.Lerp(willow,gold,.46f+.44f*Sin(4*j+k*7)),4,false);
                if(j==0)Face(p,q,c,c,H("21130F"));
                if(k%3==0)Drum(p,Pt(b,v),.0042f,.0031f,willow,4,false);
            }
            for(int i=0;i<21;i++){
                float t=i*2.4f;
                var a=Pt(1.62f,t);
                Drum(a,Pt(1.42f,t+.45f)+X*.052f-Y*.058f,.005f,.001f,willow,4);
            }
        }
        Nest(o+P(-1.09f,1.439f,3.44f),.139f);
        Nest(o+P(1.49f,1.289f,4.11f),.116f);
        WetTag(4);
        // A cocked tail, a buff eyebrow and paired feet wrapped round the leaning stem.
        var bird=o+P(-.779f,1.448f,3.22f);
        var stem=bird-Y*.069f;
        Bar(P(stem.x+.23f,WetSea-.62f,stem.z),stem,.012f,willow);
        Bar(stem,stem-X*.15f+Y*.02f,.009f,willow);
        void Body(Vector3 c,Vector3 size,Color hue){
            Vector3 Pt(float t,float u)=>c+Vector3.Scale(P(Cos(t)*Cos(u),Sin(u),Sin(t)*Cos(u)),size);
            for(int j=-4;j<4;j++)for(int i=0;i<14;i++){
                float t=i*PI/7,u=j*PI/8;
                Face(Pt(t,u),Pt(t+PI/7,u),Pt(t+PI/7,u+PI/8),Pt(t,u+PI/8),hue);
            }
        }
        Body(bird,P(.065f,.043f,.037f),willow);
        Body(bird+P(-.024f,-.012f,0),P(.043f,.034f,.034f),bone);
        var head=bird+P(-.042f,.034f,0);
        Body(head,P(.035f,.031f,.029f),willow);
        Drum(head-X*.024f,head-X*.069f-Y*.007f,.009f,.0008f,bark,8);
        foreach(int s in sides){
            var eye=head+P(-.014f,.002f,.026f*s);
            Body(eye,Vector3.one*.0056f,H("100F09"));
            Bar(eye+P(-.012f,.007f,-s*.006f),eye+P(.033f,.007f,-s*.001f),.0034f,salt,6);
            var wing=bird+Z*s*.024f;
            Body(wing+X*.015f,P(.048f,.028f,.016f),bark);
            for(int i=0;i<4;i++)Drum(wing+P(.004f,.016f-i*.008f,.016f*s),wing+P(.071f,.012f-i*.006f,0),.004f,.001f,willow,5);
            var foot=stem+Z*.011f*s;
            Bar(foot,bird+P(-.011f,-.027f,s*.013f),.0026f,copper,6);
            Bar(foot,foot-X*.024f,.002f,copper,5);
            var a=bird+X*.035f;var b=bird+P(.098f,.092f,.013f*s);
            Beam(a,b,.016f,.004f,bark);
            for(int j=3;j<=6;j++){var q=Vector3.Lerp(a,b,j/7f);Bar(q-Z*.008f,q+Z*.008f,.002f,willow,5);}
        }
        WetTag(6);MarkFn("Two nests and the singer");
    }
 }
}
