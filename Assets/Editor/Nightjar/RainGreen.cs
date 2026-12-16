using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void RainFern(Vector3 p,float length,bool fine){
        float r=R(0,6.28f);int count=fine?9:7;
        for(int j=0;j<count;j++){
            float a=r+2.4f*j;
            var dir=Horiz(a);var right=Horiz(a+PI*.5f);float h=length*R(.56f,1.05f);
            float v=R(.1f,.71f);
            var col=Shade(j%3==1?H("678A36"):H("497643"),R(.68f,1.27f));
            Vector3 F(float t)=>p+h*(dir*t+Y*((1.93f+v)*t-1.89f*t*t));
            int n=fine?10:4;
            for(int k=0;k<n;k++){
                float t=k/(float)n,u=(k+1)/(float)n;
                var b=F(t);var c=F(u);
                float w=h*(fine?.009f:.103f);
                var edge=right*w*(.22f+Sin(PI*t));var tail=right*w*(.12f+Sin(PI*u));
                Face(b-edge,b+edge,c+tail,c-tail,Shade(col,fine?1.44f:.82f+t*.48f));
                if(fine&&k>=1)foreach(int s in sides){
                    var tip=b+h*(right*s-Y*.39f)*.143f*Sin(PI*t)+dir*h*.097f+(c-b)*.65f;
                    Face(b,c,tip,tip,Shade(col,.7f+.57f*t));
                }
            }
        }
    }
    void RockBud(Vector3 p,float r,float h,Color col){
        var a=new Vector3[7];var b=new Vector3[7];
        var offset=Horiz(R(0,6.28f))*r*.24f;
        for(int i=0;i<7;i++){
            var d=Horiz(-i*2*PI/7)*r*R(.63f,1.21f);
            a[i]=p+d-Y*h*.78f;b[i]=p+d*R(.32f,.81f)+offset+Y*h*R(.57f,1.08f);
        }
        Join(a,b,col);Cap(b,Shade(col,1.18f),true);
    }
    partial void Fernery(){
        bool Clear(float x,float q)=>(x>1134&&x<1180&&q<0)||(x>1233&&x<1271&&q<0)||(x>1360&&x<1397&&q>0);
        for(int j=0;j<1350;j++){
            float x=R(1003,1461),q=(j%2==1?1:-1)*(j%3==0?R(6.3f,10.8f):R(19,108));
            if(Clear(x,q)&&Abs(q)<43)continue;
            float r=Abs(q)<19?R(.1f,.68f):Min((Abs(q)-17)*.32f,R(.6f,8.5f));
            RockBud(BedAt(x,q),r,r*R(.42f,1.12f),Shade(H("54604E"),R(.61f,1.19f)));
        }
        for(int i=0;i<670;i++){
            float x=R(1003,1461),q=(i%2==0?1:-1)*(i%3==0?R(15.5f,18.1f):R(10,12.4f));
            if(Clear(x,q))continue;
            float r=R(.13f,.59f);
            var p=BedAt(x,q);
            float z=Abs(p.z-RunZ(x));
            bool landing=Abs(x-1012)<2.7f||Abs(x-1368)<2.7f||Abs(x-1452)<2.7f;
            if(Abs(z-14)<1.55f||(landing&&z<16))continue;
            RockBud(p,r,r*R(.34f,.84f),Shade(H("5C6754"),R(.57f,1.2f)));
        }
        RainPart("Moraine",1);
        for(int j=0;j<1060;j++){
            float x=R(1004,1460),q=(j%2==1?1:-1)*(j%3==0?R(8.4f,11.38f):R(17,79));
            if(Clear(x,q)&&Abs(q)<43)continue;
            float h=Abs(q)<18?R(.45f,1.66f):R(1.4f,5.6f);
            var p=BedAt(x,q);
            RainFern(p-Y*.075f,h,j%6==0);
            if(j%2==0)for(int k=0;k<9;k++){
                var d=Horiz(R(0,6.28f));var a=p+d*R(.01f,.6f);
                var b=a+(Y+d*.34f)*h*R(.27f,.91f);
                var t=Vector3.Cross(d,Y)*.063f;
                Face(a-t,a+t,b,b,Shade(moss,R(.71f,1.36f)));
            }
        }
        for(int i=0;i<38;i++){
            var p=P(R(1151.7f,1164),23.6f,R(761,767.4f));RainFern(p,R(.87f,1.98f),false);
        }
        for(int i=0;i<510;i++){
            float x=R(1002,1462),q=(i%2==0?1:-1)*(i%3==0?R(15.7f,20.1f):R(9.4f,11.84f));
            if(Clear(x,q))continue;
            RainFern(BedAt(x,q)-Y*.043f,R(.36f,1.51f),i%4==1);
        }
        for(int j=0;j<80;j++){
            float x=R(1007,1458),q=(j%2==0?1:-1)*R(22,55);
            if(Clear(x,q))continue;
            var p=BedAt(x,q);var crown=p+Horiz(R(0,6.28f))*R(.46f,2.3f)+Y*R(3,10);
            Drum(p-Y*2,crown,.52f,.21f,wood,7);
            RainFern(crown,R(2.32f,5.5f),true);
        }
        for(int j=0;j<30;j++)RainFern(P(R(1151.8f,1162.74f),23.63f,R(766.86f,767.7f)),R(.57f,1.84f),j%2==1);
        RainPart("Fern banks",7,false);
        for(int j=0;j<93;j++){
            float x=R(1003,1461),q=(j%2==1?1:-1)*R(3.7f,7.1f);
            for(int k=0;k<38;k++){
                float a=R(-3.63f,3.63f);
                var p=Wet(x+a,q+R(-1.85f,1.85f),R(15.534f,15.591f));float r=R(.064f,.46f);
                var u=Horiz(R(0,6.28f))*r;var v=Vector3.Cross(Y,u)*R(.64f,.96f);
                Face(p-u,p-v,p+u,p+v,Shade(j%3!=0?H("CC6424"):H("95AC36"),R(.64f,1.37f)));
            }
        }
        RainPart("Azolla",7,false);
        // A dry ledge behind a spill lip, open at either end.
        Vector3 Q(float x,float h,float z)=>P(1381+x,16.5f+h,814+z);
        Block(Q(0,-.34f,4),17,.84f,6.7f,slate);
        Block(Q(0,1.65f,7),17,4.4f,1.04f,stone);
        Block(Q(0,4.38f,2.86f),19,1.27f,10,slate);
        foreach(int s in sides){
            Block(Q(8*s,2,1.3f),.66f,4,.88f,stone);
            RockBud(Q(9*s,0,6),2.56f,6.7f,moss);
            for(int i=0;i<6;i++)RockBud(Q(R(-8,8),5,R(0,7)),R(1,2.34f),R(.51f,2.66f),moss);
        }
        for(int j=0;j<8;j++)Beam(Q(-.5f,5.63f+j*.76f,-1.48f+j*3.5f),Q(-.5f,6.39f+j*.76f,2.02f+j*3.5f),7,1.51f,slate);
        RainPart("Bywash",3);
        var pos=Q(0,.08f,5.4f);
        WorkTable(pos,5,.71f,.46f,plank);
        var mug=pos+Y*.472f+X*1.97f;
        Stoneware(mug,.146f,glaze,false);Lantern(mug-X*.39f+Y*.19f,false);
        RainPart("The dry seat",5);
        for(int j=0;j<29;j++){
            float x=R(-3.59f,2.64f);
            if(x>-.65f&&x<.73f)continue;
            var p=Q(x,5.61f,-1.61f);
            var b=p-Z*R(.94f,1.66f)-Y*1.34f;
            var c=b-Z*.52f-Y*4.4f;
            var w=X*R(.016f,.21f);
            var col=new Color(.38f,.67f,.78f,.5f);
            Face(p-w,p+w,b+w,b-w,col);Face(b-w,b+w,c+w*.55f,c-w*.55f,col);
        }
        RainPart("Overflow",9,false);
        Loop("Bywash","Runoff",Q(0,1,-3),3,33,.53f,.79f);
        routes.Add(("Under the bywash",new[]{Wet(1376,14),Q(-5,0,0),Q(-5,.08f,3.2f),Q(5,.08f,3.2f),Q(5,0,0),Wet(1386,14)}));
    }
    partial void RainPhotos(Action<string,Vector3,Vector3,float> shot){
        shot("01 Basin",P(1006,32,785),P(1210,56,792),64);
        shot("02 Rain loom",P(1155,26.61f,763),P(1236,52,789),68);
        shot("03 Washhouse",P(1171,18.1f,777),P(1160,19,766),58);
        shot("04 Keeper",P(1168,18,771.3f),P(1165,17.6f,768.6f),65);
        shot("05 Basket",P(1250,29.1f,786),P(1238,30,787),71);
        shot("06 Night shift",P(1153.5f,21.56f,765),P(1158,21.1f,761),71);
        shot("07 Bywash",P(1381,17.96f,818),P(1350,21,782),66);
        shot("08 Green bank",Wet(1290,14,18.1f),P(1220,27,789),74);
        shot("09 Low water",Wet(1081,11,17.52f),P(1155,27,787),64);
        shot("10 Sky",P(1196,103,616),P(1240,76,789),78);
        shot("11 Supper",P(1160,18.15f,766),P(1156,17.8f,763),69);
        shot("13 Shift change",P(1150,18.2f,774),P(1161,18.8f,767),68);
        shot("14 Nap",P(1156,21.3f,762),P(1161,21.7f,769),67);
        shot("15 Fog line",P(1103,62,733),P(1240,61,789),73);
        shot("12 Gallery",P(1543,70,625),P(1300,44,780),62);
    }
 }
}
