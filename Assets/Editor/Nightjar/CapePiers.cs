using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 Jetty(int sign,float x,float d,float h=0){
        // Tide-reading side drops just over two metres lower than the look-out.
        return Slip(5.5f*sign+x,241,h)-Z*d-Y*(sign==1?.215f*Clamp(d,0,9):0);
    }
    void Landing(int s,Vector3 end){
        Vector3 At(float x,float d,float h=0)=>Jetty(s,x,d,h);
        foreach(int j in new[]{0,9}){
            int k=j==0?9:14;
            Vector3[] Profile(float d)=>new[]{At(-1.63f,d),At(1.63f,d),At(1.63f,d,-.49f),At(-1.63f,d,-.49f)};
            Join(Profile(j),Profile(k),wood,new[]{plank,umber,wood,umber});
            if(k==14)Cap(Profile(k),umber,true);
            foreach(int edge in sides)Rail(At(1.63f*edge,j),At(1.63f*edge,k));
        }
        Rail(At(-1.63f,14),At(1.63f,14));
        for(int j=0;j<3;j++){
            var a=At(0,1+j*6,-.72f);
            Bar(P(a.x,-17,a.z),a,.68f,gun,9);
            Beam(a-X*1.82f,a+X*1.82f,.54f,.46f,gun);
        }
        for(int j=0;j<28;j++){
            float d=.5f*j;
            Face(At(-1.61f,d,.01f),At(1.61f,d,.01f),At(1.61f,d+.019f,.01f),At(-1.61f,d+.019f,.01f),umber);
        }
        var post=At(1.54f*s,13.89f);
        Bar(post-Y*.56f,post+Y*3.54f,.103f,bronze,10);
        Lantern(post+Y*3.7f,false,s<0);
        var p=At(-1.56f*s,11.78f);
        var c=p+Y*1.02f;
        if(s<0){
            // The grab line is held clear of the ring by four leather keepers.
            Block(p+Y*1.06f,.088f,1.64f,1.7f,marine);
            c-=X*.166f;
            for(int i=0;i<48;i++){
                var a=DialDir(i*PI/24);var b=DialDir((i+1)*PI/24);
                Color band=(i+2)%12<4?cream:peel;
                Bar(c+a*.523f,c+b*.523f,.116f,band,9);
                Bar(c+a*.707f,c+b*.707f,.014f,rope,5);
                if(i%12==0)Bar(c+a*.62f,c+a*.733f,.033f,umber,6);
            }
            Lettering("CAPE",c+X*.103f,-Z,.137f,cream);
            WorkTable(At(.898f,9.61f),.74f,1.88f,.483f,wood);
        }else{
            var staff=At(2.16f,10.8f)-Y*.684f;
            Block(staff,.22f,5.83f,.37f,marine);
            foreach(int edge in sides)Beam(staff,staff-X*.63f+Z*edge*.39f,.096f,.094f,bronze);
            for(int i=-10;i<=24;i++){
                var a=staff+Y*.1f*i;
                Block(a-X*.117f,.029f,.089f,.318f,i%10>=5?cream:peel);
                Block(a-X*.138f+Z*.043f,.021f,.023f,i%5==0?.221f:.119f,gun);
            }
            var bracket=At(1.65f,10.81f,1.59f);
            Block(bracket,.112f,.395f,1.21f,gun);
            Lettering("LOW WATER",bracket-X*.064f,-Z,.141f,cream);
            Loop("Lap at the gauge","Runoff",staff,3.1f,21,.43f,.74f);
        }
        CapePart(s==1?"Gauge landing":"Ring landing",0);
        routes.Add((s==1?"Tide reader":"Rescue ring",new[]{Slip(5.5f*s,240),end,At(0,9),At(0,12.9f)}));
        for(int j=0;j<219;j++){
            float d=j+22;
            var p0=Slip(5.5f*s,d,.01f);
            var p1=Slip(5.5f*s,d+.023f,.01f);
            Face(p0-X*1.62f,p0+X*1.62f,p1+X*1.62f,p1-X*1.62f,H("6D4735"));
            if(j%5!=0)continue;
            foreach(int k in sides){
                var a=p0+X*k*1.367f;
                var b=p1+X*k*1.367f;
                Face(a,a+X*.114f,b+X*.114f-Y*.011f-Z*.079f,b-Y*.011f-Z*.079f,brass);
            }
        }
        for(int j=0;j<7;j++){
            var a=Slip((5.5f+1.71f)*s,31+j*32,1);
            Bar(a-Y*1.77f,a+Y*.759f,.056f,marine,8);
            Lantern(a+Y*.91f,false,s<0);
            if(j==1||j==4){
                var bin=a-X*.197f*s-Y*.212f;
                Block(bin,.351f,.599f,.811f,peel);
                Block(bin+Y*.319f,.394f,.066f,.859f,gun);
                Lettering("LINE",bin-X*.183f*s,-Z*s,.126f,cream);
            }
        }
        CapePart(s>0?"Port beacons":"Starboard beacons",4,false);
    }
 }
}
