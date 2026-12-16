using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 WebPoint(float i,float j){
        float x=i/80-1,y=j/26,side=1-x*x;
        return P(1240+x*192,31.85f+89*x*x+7*x*x*x+y*(25+29*side),789+side*(7*Sin(y*PI)+4*y+2*Sin(5*x)));
    }
    partial void FogCatch(){
        var hemp=H("EE7D30");var red=H("CB4925");
        for(int i=0;i<=160;i++)for(int j=0;j<=26;j++){
            var a=WebPoint(i,j);
            if(i<160){
                var b=WebPoint(i+1,j);
                var r=Y*(j%6==0?.139f:.065f);
                Face(a-r,a+r,b+r,b-r,Shade(j%6==0?ochre:hemp,R(.81f,1.18f)));
                if(j==0||j==26)Bar(a,b,j==0?.24f:.34f,ox,5);
                if(j==0){Beam(a-Y*.45f,b-Y*.45f,1.14f,.21f,glaze);
                    foreach(int s in sides)Beam(a-Y*.26f+Z*s*.53f,b-Y*.26f+Z*s*.53f,.11f,.37f,bronze);}
            }
            if(j==26)continue;
            var c=WebPoint(i,j+1);
            var w=X*(i%8==0?.143f:.071f);
            Face(a-w,a+w,c+w,c-w,i%8==0?red:hemp);
            if(i%8==0||i==160)Bar(a,c,.134f,ox,5);
            if(i>=160)continue;
            int patch=(i*7+j*11)%37;
            if((i>22&&i<32&&j>13&&j<20)||(i>58&&i<65&&j>5&&j<12)||
                (i>82&&i<86&&j<6)||(i>119&&i<131&&j>15&&j<21)||(i>100&&i<106&&j>9&&j<15)||patch==0&&i%9==1){
                var col=i<32||i>119?ochre:i<65?red:indigo;
                var b=WebPoint(i+1,j);var d=WebPoint(i+1,j+1);
                var mid=(a+b+c+d)*.25f+Z*R(.08f,.38f);
                Face(a,b,mid,mid,col);Face(b,d,mid,mid,Shade(col,.94f));
                Face(d,c,mid,mid,Shade(col,1.1f));Face(c,a,mid,mid,col);
            }
        }
        RainPart("Cloud seine",8,false);
        foreach(int s in sides){
            var top=WebPoint(s<0?0:160,26);var hem=top-Y*25;
            var foot=P(1240+213*s,16.5f,789+s*37);var axle=foot+Y*(s<0?74:59);
            var crown=axle+Y*32+X*(s*6);
            Drum(foot-Y*23,foot+Y*8,17,12,stone,14);
            Drum(foot+Y*8,axle,11,6.5f,gun,12);
            for(int t=0;t<7;t++){
                var p=Vector3.Lerp(foot+Y*8,axle,t/7f);
                Bar(p,p+Y*1.5f,11.8f-t*.7f,t%3==0?ochre:bronze,14);
            }
            foreach(int t in sides){
                var p=axle+X*t*4;
                Beam(p,top+X*t*1.7f,3,4,stone);
                Beam(p,hem,2.3f,2.7f,copper);
                Beam(p,crown,2,2,ox);
                Line(crown+Z*2*t,top+X*2*t,1.6f,.41f,iron);
                Line(crown,foot+Z*s*36+X*t*14+Y*12,2,.56f,gun);
                var anchor=foot+Z*s*36+X*t*14;
                Block(anchor+Y*5,11,26,12,slate);
            }
            for(int j=0;j<9;j++){
                float t=j/9f;
                Beam(Vector3.Lerp(axle,hem,t),Vector3.Lerp(axle,top,t+.11f),1.3f,1.2f,bronze);
                Beam(Vector3.Lerp(axle,top,t),Vector3.Lerp(axle,top,t+.036f),8-3*t,5,iron);
            }
            foreach(var q in new[]{top,hem,axle,crown}){
                float r=q==axle?9:4;
                Bar(q-X*(r*.87f),q+X*(r*.87f),r*.62f,iron,20);
                foreach(int t in sides){
                    var a=q+X*t*r*.71f;
                    Eyelet(a,r,r*.22f,1.1f,bronze,20);
                    for(int j=0;j<6;j++)Bar(a,a+(Z*Cos(j*PI/3)+Y*Sin(j*PI/3))*r,.47f,bronze);
                }
            }
            Bar(hem,top,.78f,gun);
        }
        RainPart("Standing winches",6);
        var lip=P(1240,31.4f,789);var tank=P(1166,23.7f,761);
        Drum(lip-Y*1.4f,lip,.52f,1.3f,bronze);
        var elbow=lip-Y*1.4f;
        Bar(elbow,tank,.31f,glaze,12);
        for(int i=1;i<=8;i++){
            var a=Vector3.Lerp(elbow,tank,i/9f);
            Bar(a-Y*18,a,.163f,iron);
            Bar(a-.32f*X,a+.32f*X,.45f,bronze);
            foreach(int s in sides)Beam(a-Y*4,a+X*s*2.8f-Y*.37f,.15f,.15f,iron);
        }
        RainPart("Catchpipe",6);
        var deck=P(1240,28.5f,786);
        Span("Menders catwalk",new[]{P(1240,16.5f,772),P(1245,16.5f,770),P(1251,18,770),P(1262,21.4f,770),P(1266,22.3f,773),P(1266,23.6f,781),P(1263,24.2f,786),P(1257,25.5f,786),P(1245,28.5f,786),P(1243,28.5f,786)},2.3f,.33f,0,9,14);
        Block(deck-Y*.26f,7,.52f,4.45f,ochre);
        foreach(int s in sides){
            var p=deck+Z*s*2.15f;
            Rail(p-X*3.4f,p+X*3.4f);
            Beam(p-X*3.5f-Y*.14f,p+X*3.5f-Y*.14f,.29f,.82f,ox);
            foreach(int t in sides){
                var q=p+X*t*3.38f;
                Bar(q,WebPoint(80+t*2,5),.064f,gun);
                Bar(q-Y*.34f,q+Y*1.19f,.12f,ochre);
            }
        }
        Rail(deck-X*3.4f-Z*2.15f,deck-X*3.4f+Z*2.15f);
        WorkTable(deck-X*2.68f,1,2,.83f,wood);
        Lantern(deck-X*2.65f+Y*1.27f+Z*.73f,false);
        for(int j=0;j<6;j++)RingAt(deck+P(-2.7f,.88f+j*.064f,-.35f),.29f,.034f,hemp,14);
        routes.Add(("Mending basket",new[]{deck+X*4,deck-X*1.6f}));
        routes.Add(("Net approach",new[]{Wet(1240,-14),P(1240,16.5f,772)}));
        RainPart("Menders cage",6);
        Loop("Loaded mesh","Cable strain",deck+Y*3,4,36,.26f,.77f);
    }
 }
}
