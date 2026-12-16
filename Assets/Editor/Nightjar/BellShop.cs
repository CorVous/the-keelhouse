using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void CastShop(){
        // A rail-mounted tong and a split mould show two different stages of the pour.
        foreach(int x in new[]{37,60}){
            foreach(float z in new[]{-26f,-6f,8f,26f,42f}){
                var p=Found(x,z);
                Block(p+Y*6.91f,.501f,13.82f,.51f,marine);
                Block(p+Y*.86f,.924f,1.72f,.923f,slate);
                Beam(p+Y*9.44f,p+X*(x==37?3:-3)+Y*13.66f,.339f,.44f,bronze);
                Bar(p+Y*2.43f,p+Y*3.66f,.326f,brass,10);
            }
            Beam(Found(x,-27,13.68f),Found(x,43,13.68f),.899f,1,gun);
        }
        foreach(int z in new[]{-26,-6,8,26,42}){
            Beam(Found(37,z,13.77f),Found(60,z,13.77f),.331f,.412f,bronze);
            foreach(int s in sides){
                var a=Found(48.5f+s*12.7f,z,13.68f);var b=Found(48.5f+s*2.42f,z,17.9f);
                Beam(a,b,.406f,.391f,marine);
                Beam(b,b-Y*4.12f,.161f,.184f,gun);
                if(z>=8&&z<42){
                    float len=z==8?18:16;
                    Face(a,b,b+Z*len,a+Z*len,wetTeal);
                    for(int k=0;k<11;k++)Beam(a+Z*len*k/11,b+Z*len*k/11,.079f,.118f,bronze);
                }
            }
        }
        foreach(int s in sides){
            float x=48.5f+s*2.42f;
            Beam(Found(x,-27,17.92f),Found(x,43,17.92f),.24f,.38f,gun);
            Beam(Found(x,-26,12.94f),Found(x,43,12.94f),.516f,.705f,copper);
        }
        var load=Found(48.5f,36,4.87f);
        Screw(load,4.38f,dullGold);
        Bar(load-Z*.81f,load+Z*.81f,.439f,gun,14);
        foreach(int s in sides){
            var a=load+X*s*2.46f+Y*7.23f;
            Block(a,.956f,1.14f,1.78f,ox);
            Bar(a,a-X*s*1.37f-Y*3.54f,.067f,gun);
            Bar(load,a-X*s*1.37f-Y*3.54f,.072f,gun);
            Beam(a,a-X*s*2.46f,.554f,.444f,brass);
        }
        var chair=Found(48.5f,36,.43f);
        Block(chair,9.88f,.86f,3.68f,marine);
        foreach(int s in sides){
            Beam(chair+X*s*3.26f,load-Y*.961f,.47f,.68f,cork);
            Beam(chair+X*s*3.26f,load-Y*.961f+Z*1.09f,.47f,.68f,cork);
        }
        Lettering("TERN",chair-Z*1.86f,X,.501f,polish);
        BellPart("Screw crane",1);
        foreach(int j in new[]{0,1}){
            float x=42.37f+11.77f*j;
            var p=Found(x,18);
            Bar(p,p+Y*.74f,4.08f,gun,36);
            Bar(p+Y*.74f,p+Y*.937f,3.74f,bronze,36);
            for(int k=1;k<wallR.Length;k++){
                Vector3 Point(int i,int t,float thick){
                    var q=Rad(t*PI/20);
                    return p+Y*(.94f+wallY[i]*3.22f)+q*Max(.136f,(wallR[i]+thick)*3.22f);
                }
                for(int t=0;t<40;t++){
                    var u=j==0?-.09f:0;
                    var v=j==0?-.34f:.183f;
                    if(j==1&&t>=22&&t<34)continue;
                    Face(Point(k-1,t,u),Point(k,t,u),Point(k,t+1,u),Point(k-1,t+1,u),j==0?ochre:umber);
                    Face(Point(k-1,t,v),Point(k,t,v),Point(k,t+1,v),Point(k-1,t+1,v),j==0?wood:kilnRed);
                    if(j==1&&(t==34||t==21)){
                        int edge=t==21?22:t;
                        Face(Point(k-1,edge,v),Point(k-1,edge,u),Point(k,edge,u),Point(k,edge,v),bone);
                    }
                }
            }
            if(j==0){
                var a=p+Y*6.21f;
                Bar(a,a+Y*1.324f,.119f,bronze);
                Beam(a+Y*.59f,a+Y*.59f+X*3.91f,.154f,.276f,cork);
                for(int k=1;k<wallR.Length;k++){
                    Vector3 Pin(int l)=>p+X*(3.22f*wallR[l]+.17f)+Y*(.94f+3.22f*wallY[l]);
                    Beam(Pin(k-1),Pin(k),.113f,.33f,wood);
                }
                Beam(a+X*.47f,a+X*.47f+Y*.661f,.152f,.193f,wood);
            }else{
                for(int k=0;k<=7;k++){
                    var d=Rad(-.96f+k*.913f);
                    Beam(p+Y*.9f+d*3.81f,p+Y*6.66f+d*1.26f,.183f,.192f,gun);
                }
            }
            var badge=p-Z*4.13f+Y*.395f;
            Lettering(j==0?"CORE":"COPE",badge,X,.329f,polish);
        }
        BellPart("Loam moulds",7);
        var hearth=Found(43,-15);
        for(int j=0;j<20;j++){
            float t=PI*j/10;var a=hearth+Rad(t)*4.61f;
            if(j==0||j==1||j==19)continue;
            Beam(a+Y*2.637f-Rad(t+PI/2)*.749f,a+Y*2.637f+Rad(t+PI/2)*.749f,.987f,5.274f,kilnRed);
            if(j%3==0)Bar(a+Rad(t)*.526f,a+Rad(t)*.526f+Y*5.74f,.13f,gun,8);
        }
        Drum(hearth+Y*5.22f,hearth+Y*10.46f,5.21f,2.187f,ox,24,false);
        Bar(hearth+Y*10.41f,hearth+Y*24.49f,2.2f,marine,24);
        foreach(float h in new[]{5.35f,10.45f,11.23f,16,22,24.34f})RingAt(hearth+Y*h,h<8?5.1f:2.22f,.21f,bronze,24);
        Drum(hearth,hearth+Y*2.37f,1.71f,2.17f,gun,24,false);
        Beam(hearth+X*1.15f+Y*1.57f,hearth+X*8.78f+Y*.948f,.926f,.489f,marine);
        var bucket=Found(52.67f,-15);
        Drum(bucket,bucket+Y*1.06f,1.08f,1.367f,gun,22,false);
        foreach(int s in sides)Bar(bucket+Z*1.11f*s+Y*.72f,bucket+Z*1.68f*s+Y*.72f,.11f,bronze);
        foreach(int z in new[]{-18,-12})Rail(Found(46,z),Found(54,z));
        Rail(Found(54,-18),Found(54,-12));
        BellPart("Reverberatory",2);
        Bar(hearth+Y*2.22f,hearth+Y*2.28f,2.111f,ox,24);
        Bar(bucket+Y*.775f,bucket+Y*.799f,1.27f,ox,24);
        Beam(hearth+X*1.19f+Y*1.838f,hearth+X*8.87f+Y*1.207f,.479f,.094f,copper);
        Bar(bucket+Y*.76f-X*.815f,bucket+Y*1.239f-X*.815f,.112f,ox,8);
        BellPart("Melt",6,false);
        routes.Add(("Cradle yard",new[]{Found(48,0),Found(48,11),Found(48,26),Found(48,31),Found(57,31),Found(57,40),Found(39,40),Found(39,28),Found(47,28)}));
        routes.Add(("Core then cope",new[]{Found(48,10),Found(42,11),Found(42,12.91f),Found(48,12.91f),Found(54,12.91f),Found(54,11),Found(58.9f,11),Found(58.9f,25),Found(48,25)}));
        routes.Add(("Crucible",new[]{Found(56,0),Found(56,-14),Found(56,-21),Found(43,-21),Found(43,-25),Found(55,-25),Found(56,-20)}));
        Loop("Pour","Lower air",hearth+Y*1.96f,4,28,.53f,.61f);
        Loop("Sling","Cable strain",load+Y*.41f,2,19,.12f,1.48f);
    }
 }
}
