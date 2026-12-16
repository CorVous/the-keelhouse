using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void LanternRoom(){
        var hub=Bath(-48,59.08f,0);var d=Horiz(4*PI/3);
        Span("Lantern crossing",new[]{Coil(12,-1.99f),hub+d*9.43f},3.1f,.43f,0);
        Bar(hub-Y*1.17f,hub,9.84f,glaze,48);
        var tour=new List<Vector3>{Coil(12),Coil(12,-2),hub+d*9.43f};
        for(int j=0;j<48;j++){
            var a=Horiz((j+32)*PI/24);var b=Horiz((j+33)*PI/24);
            tour.Add(hub+a*6.67f);
            if(j!=0&&j!=47)Rail(hub+a*9.71f,hub+b*9.71f);
            if(j%3==0)Beam(hub+a*5.41f-Y*6,hub+a*9.1f-Y,.34f,.4f,bronze);
        }
        tour.Add(hub+d*6.67f);routes.Add(("Round the light",tour.ToArray()));
        for(int j=0;j<=10;j++)RingAt(hub+Y*(.19f+.45f*j),3.91f,.058f,brass,48);
        LidoPart("Optics and balcony",2);
        var baseplate=hub+X*8.31f;
        Bar(baseplate,baseplate+Y*.16f,.39f,gun,16);
        Drum(baseplate,baseplate+Y*1.22f,.16f,.07f,bronze);
        var p=baseplate+Y*1.36f;
        Bar(p-Z*.24f,p+Z*.24f,.17f,gun,16);
        var lens=X-Y*.18f-Z*.07f;
        Drum(p-lens*.44f,p+lens*.79f,.094f,.168f,brass);
        Bar(p-lens*.58f,p-lens*.44f,.059f,black,12);
        Bar(p+lens*.78f,p+lens*.92f,.19f,gun,20);
        Bar(p+lens*.92f,p+lens*.93f,.156f,blueLamp,20);
        var table=baseplate-Z*1.91f-X*.34f;
        WorkTable(table,1.05f,1.31f,.99f,wood);
        Stoneware(table+Y+Z*.34f,.13f,glaze,true);
        p=table+Y*1.032f-Z*.11f;
        Block(p,.35f,.068f,.55f,ox);
        foreach(int s in sides){
            Block(p+Z*s*.129f+Y*.046f,.32f,.023f,.247f,cream);
            for(int j=0;j<(s<0?3:11);j++){
                var pos=p+Z*s*.124f+Y*.059f+X*(.128f-.025f*j);
                Block(pos,.004f,.003f,.13f+.04f*Sin(j),indigo);
            }
        }
        Bar(p-Z*.36f-X*.12f,p-Z*.31f+X*.08f,.01f,ochre);
        LidoPart("The watch log",5);
    }
    void Bathers(){
        foreach(int s in sides){
            var line=Bath(12,.395f,6.33f*s);
            Bar(line,line+76*X,.026f,rope,6);
            for(int i=0;i<76;i++){
                var p=line+X*(.5f+i);
                Bar(p-X*.24f,p+X*.24f,.101f,i%8<4?ox:cream,8);
            }
            foreach(int x in new[]{19,43,76}){
                var p=Dry(x,s*(ReachPool(x)+1.48f));
                Bar(p,p+Y*1.6f,.051f,gun);
                var center=p+X*.1f+Y;
                for(int j=0;j<24;j++){
                    Vector3 Knot(int k)=>center+.43f*(X*Cos(k*PI/12)+Y*Sin(k*PI/12))-Z*s*.16f;
                    Bar(Knot(j),Knot(j+1),.084f,j%6<4?H("E15229"):cream);
                }
                Beam(p+Y*1.48f+Z*s*.04f,p+Y*1.48f-Z*s*.23f,.11f,.11f,brass);
            }
        }
        LidoPart("Buoys and rings",0,false);
        foreach(int s in sides)foreach(int x in s>0?new[]{23,29,36,51,67}:new[]{34,56,62}){
            var pole=Dry(x,s*(ReachPool(x)+8.1f));
            var tint=x%3==0?ochre:x%3==1?ox:glaze;
            Bar(pole,pole+Y*.15f,.44f,gun,14);
            Bar(pole,pole+Y*2.92f,.048f,brass,10);
            var top=pole+Y*2.88f;
            for(int j=0;j<16;j++){
                var a=Horiz(j*PI/8);var b=Horiz((j+1)*PI/8);
                var c=top+a*2.17f-Y*.63f;var e=top+b*2.17f-Y*.63f;
                var fabric=j%2==0?tint:cream;
                Face(top+a*.043f,c,e,top+b*.043f,fabric);
                Face(c,c-Y*.18f,e-Y*.18f,e,fabric);
                Bar(top-Y*.82f,c-a*.55f+Y*.13f,.021f,wood,5);
                Bar(top-Y*.03f,c-Y*.035f,.018f,wood,5);
            }
            foreach(int k in sides){
                var seat=pole+X*k*1.19f-Z*s*(.51f+.4f*k);
                WorkTable(seat,.79f,1.74f,.33f,wood);
                Block(seat+Y*.39f,.74f,.11f,1.63f,cream);
                Bar(seat+Y*.54f+Z*s*.55f-X*.31f,seat+Y*.54f+Z*s*.55f+X*.31f,.102f,k==1?tint:tide,12);
                if(k<0)Block(seat+Y*.45f-Z*s*.18f,.76f,.024f,.63f,tint);
            }
        }
        LidoPart("Striped parasols",5);
    }
 }
}
