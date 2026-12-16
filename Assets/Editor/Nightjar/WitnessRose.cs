using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Successive firing trials pinned to an old kiln wall form one tidal rosette.
    void TidalRose(){
        var front=Rad(-PI/4);var across=Rad(PI/4);
        var center=Firing-front*1.97f+Y*1.65f;
        var glazes=new[]{midnight,deep,glaze,pearl,cream,ochre};
        Vector3 Disc(float a)=>across*Cos(a)+Y*Sin(a);
        Bar(center-front*.125f,center,1.39f,midnight,48);
        for(int k=0;k<32;k++){
            var a=Disc(k*PI/16);var b=Disc((k+1)*PI/16);
            Beam(center+a*1.42f,center+b*1.42f,.11f,.106f,brass);
            if(k%4==0)Bar(center+a*1.34f-front*.68f,center+a*1.34f+front*.13f,.033f,bronze);
        }
        for(int j=0;j<6;j++){
            int count=8+4*j;
            for(int k=0;k<count;k++){
                var angle=(k+.3f*j)*2*PI/count;
                var fill=glazes[(k%7==0?1:0)+4-j*4/5];
                Vector3 Petal(float t,float u){
                    float r=.113f+.201f*j+.241f*t;
                    float width=Sin((.1f+.84f*t)*PI)*.88f;
                    return center+Disc(angle+(.93f*t+width*u)*PI/count)*r+
                        front*(.021f+.021f*j+.079f*t+.039f*(1-u*u));
                }
                for(int x=0;x<4;x++)for(int y=0;y<6;y++){
                    float a=x*.25f,b=a+.25f,s=y/3f-1,t=s+1/3f;
                    Face(Petal(a,s),Petal(a,t),Petal(b,t),Petal(b,s),x==3&&k%3==2?ochre:fill);
                }
                Bar(Petal(.12f,0),Petal(.92f,0),.008f,brass,5);
                var foot=Petal(.33f,0);
                Bar(foot-front*.24f,foot,.019f,bronze,6);
            }
        }
        Bar(center,center+front*.19f,.139f,bronze,16);
        Bar(center+front*.19f,center+front*.2f,.109f,lamp,16);
        foreach(int side in sides)Beam(center+across*side*.87f-Y*1.65f-front*.08f,center+across*side*.87f-front*.08f,.1f,.14f,bronze);
        FirePart("Witness rose",6);
        // Planters of samphire and ceramic flowers on the sheltered side.
        foreach(var p in new[]{Wt(-10.76f,16.03f),Wt(-11.78f,16.62f),Wt(-4.46f,16.63f),Wt(6,14.99f),Wt(7.58f,14.97f),Wt(3.54f,31.56f),Wt(-5,37.17f),Wt(-3.82f,37.39f),Wt(15.3f,48.46f)}){
            float height=.39f+.18f*Abs(Sin(p.x*8));
            Drum(p,p+Y*height,.236f,.36f,umber,12);
            Bar(p+Y*(height-.069f),p+Y*(height+.04f),.393f,fired,12);
            Bar(p+Y*(height+.04f),p+Y*(height+.048f),.32f,soot,12);
            for(int i=0;i<29;i++){
                float angle=i*2.39996f;
                var d=Rad(angle);var w=Rad(angle+PI/2);
                var stem=p+d*.139f+Y*height;
                var v=stem+d*(.19f+.21f*Sin(i*4))+Y*(.27f+.33f*Abs(Sin(i*12.32f+p.x)));
                var mid=Vector3.Lerp(stem,v,.66f)+Y*.18f;
                Face(stem,mid+w*.081f,v,mid,i%3==0?tide:moss);
                Face(stem,mid,v,mid-w*.081f,reed);
                if(i%4!=1)continue;
                Bar(stem,v+Y*.24f,.012f,reed,4);
                for(int j=0;j<6;j++){
                    var f=v+Y*.24f;var l=Rad(j*PI/3);
                    Bar(f,f+l*.064f+Y*.021f,.026f,i%3==1?ochre:cream,5);
                }
            }
        }
        FirePart("Window pots",7,false);
    }
 }
}
