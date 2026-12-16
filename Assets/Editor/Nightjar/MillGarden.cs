using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Pollard(Vector3 p,float scale,int hue){
        var bark=H("634033");var leaf=new[]{H("BAD153"),H("DBB944"),H("6D9041"),H("D77830")}[hue];
        float spin=R(0,6.28f);
        Vector3 F(float a)=>Horiz(spin+a);
        var knot=p+scale*(F(0)*.25f+Y*1.58f);
        Drum(p-Y*.19f,knot,.32f*scale,.23f*scale,bark,8);
        for(int j=0;j<5;j++){
            var arm=F(j*2.39f);var b=knot+scale*(arm*.97f+Y*R(.43f,1.04f));
            Drum(knot,b,.186f*scale,.13f*scale,bark,6);
            for(int k=0;k<3;k++){
                var d=F(j*2.39f+(k-1)*.87f);
                var tip=b+scale*(d*R(.32f,1.05f)+Y*R(.58f,1.35f));
                Drum(b,tip,.093f*scale,.043f*scale,wood,5);
                float r=R(.66f,1.18f)*scale;
                var col=Shade(leaf,R(.65f,1.09f));
                var lo=new Vector3[7];var hi=new Vector3[7];
                for(int i=0;i<7;i++){
                    var outer=F(-i*2*PI/7)*r*R(.82f,1.17f);
                    lo[i]=tip+outer+Y*r*R(-.22f,.04f);
                    hi[i]=tip+outer*.71f+Y*r*R(.31f,.66f);
                    var u=Vector3.Cross(outer,Y)*.22f;
                    var a=lo[i]+u;var v=outer*.24f-Y*r*.29f;
                    Face(a-u,a,a+v,a+v-u*.64f,Shade(col,R(.88f,1.26f)));
                }
                Join(lo,hi,col);Cap(lo,Shade(col,.69f),false);Cap(hi,Shade(col,1.14f),true);
            }
        }
    }
    partial void MillGarden(){
        foreach(var plot in new[]{(-25,-16,11),(-25,14,27),(-25,32,5),(24,-19,28),(25,16,31)}){
            float x=plot.Item1,z=plot.Item2,d=plot.Item3;
            Block(Mill(x,.16f,z),6,.36f,d,moss);
            foreach(int s in sides){
                Block(Mill(x+s*3,.28f,z),.21f,.56f,d+.32f,wood);
                Block(Mill(x,.28f,z+s*d*.5f),6,.56f,.23f,wood);
            }
        }
        MillPart("Root beds",4);
        for(int j=0;j<21;j++){
            float x=j<9?-25:j<15?24:25;
            float z=j<3?-20+j*4:j<8?3+(j-3)*5.48f:j==8?32:j<15?-31+(j-9)*4.72f:3+(j-15)*5.29f;
            Pollard(Mill(x+R(-1.22f,1.22f),.34f,z),R(.87f,1.52f),j%5==0?3:j%3);
        }
        MillPart("Paper mulberries",8);
        for(int i=0;i<321;i++){
            float x=i%2==0?-25:24.5f,z=R(1,27.3f);
            if(i%3==0)z=-R(11,21.4f);
            RainFern(Mill(x+R(-2.81f,2.81f),.31f,z),R(.34f,.74f),false);
        }
        MillPart("Sorrel understorey",8,false);
        foreach(int s in sides){
            var p=Mill(s<0?-25:24,.02f,-29.4f);
            if(s>0)p+=Z*27;
            foreach(int t in sides){
                var leg=p+Z*t*2.34f;
                Bar(leg,leg+Y*4.63f,.13f,wood,8);
                Block(leg+Y*4.46f,3.93f,.17f,.19f,wood);
            }
            for(int i=-3;i<=3;i++){
                var a=p+P(i*.58f,4.47f,-2.39f);
                Bar(a,a+Z*4.78f,.046f,rope);
                if(i%2!=0)continue;
                for(int k=0;k<3;k++){
                    var q=a+Z*(.16f+1.48f*k);
                    for(int j=0;j<7;j++)
                        Drum(q+Z*j*.162f,q+P(.15f,-R(1.17f,2.36f),j*.162f+.093f),.049f,.018f,Shade(rope,R(.77f,1.21f)),5);
                }
            }
        }
        MillPart("Hanging bast",5,false);
        VisitMill("Coppice",Mill(30,0,-40),Mill(30,0,37));
        VisitMill("At the drying bark",Mill(-30.5f,0,-34),Mill(-21,0,-34),Mill(-21,0,-24));
        // A back way through the dry loft into a light box, with a puppet show cut from offcuts.
        var room=Mill(10,6.2f,19.3f);
        Block(room+P(1.61f,1.47f,.45f),.12f,2.93f,5.45f,indigo);
        Block(room+P(-.49f,2.96f,.45f),4.31f,.13f,5.49f,wood);
        Block(room+P(.82f,1.52f,-2.19f),1.6f,3,.15f,wood);
        Block(room+P(-.46f,1.51f,3.1f),4.31f,3,.21f,wood);
        WorkTable(room+P(.13f,0,-.39f),.62f,2.26f,.42f,wood);
        Lantern(room+P(.12f,.614f,.41f),false);
        MillPart("Offcut booth",0);
        Block(room+P(1.49f,1.66f,.16f),.061f,1.93f,3.21f,cream);
        MillPart("Little lantern",2,false);
        for(int j=0;j<6;j++){
            var c=room+P(1.43f,1.46f+.42f*Sin(j*1.64f),-1.13f+j*.458f);
            float size=.14f+.055f*Cos(j*.64f);
            Bar(c-Y*.087f,c+Y*.11f,.019f,black);
            Bar(c,c-Y*1.19f+Z*.07f,.007f,wood);
            foreach(int s in sides){
                var tip=c+size*(Z*s+Y*.93f);
                Face(c+Y*.044f,tip,c+size*.82f*Z*s,c,black);
                Face(c,c+size*.71f*Z*s,c+size*(.58f*Z*s-.69f*Y),c-Y*.053f,black);
                Bar(c,c+size*(Y+Z*s*.31f),.007f,black,4);
            }
        }
        MillPart("Pinned moths",0,false);
        VisitMill("Behind the last boards",Mill(8.3f,6.2f,16.2f),Mill(9.18f,6.2f,16.2f),Mill(9.18f,6.2f,21.28f));
    }
 }
}
