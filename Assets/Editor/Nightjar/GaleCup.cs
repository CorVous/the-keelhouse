using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void BlueCup(){
        var blue=H("274373");var saffron=H("F28B32");
        // Hot drinks and the tide keeper. The queue runs perpendicular to the changing rooms.
        Vector3 B(float x,float h,float z)=>Bath(x,h+poolLevel,z);
        var p=Dry(5.3f,24);
        Drum(p+Y*4.31f,p+Y*4.72f,6.63f,6.48f,blue,40);
        Drum(p+Y*4.72f,p+Y*5.04f,6.48f,5.96f,cream,40);
        Drum(p+Y*5.04f,p+Y*6.56f,4.61f,1.21f,glaze,40);
        Bar(p+Y*6.52f,p+Y*7.11f,1.22f,gun,24);
        RingAt(p+Y*4.41f,6.61f,.1f,ochre,48);
        for(int i=-4;i<=4;i++){
            var u=Horiz(i*.236f);
            var q=p+u*5.74f;
            Bar(q,q+Y*4.51f,.142f,blue);
            Block(q+Y*.37f,.37f,.74f,.37f,brass);
            if(i%2==1)Lantern(p+u*4.11f+Y*4.11f,false);
        }
        foreach(int t in sides){
            var a=p+Z*t*4.51f;
            Block(a+Y*.53f,6.68f,1.06f,.64f,blue);
            Block(a+Y*1.1f,6.91f,.107f,.88f,cream);
            Block(a+Y*3.33f,5.84f,.99f,.27f,blue);
            foreach(int s in sides)Beam(a+X*2.62f*s+Y,a+X*2.62f*s+Y*4.42f,.14f,.16f,bronze);
            Lettering(t==1?"HOT TEA":"THE BLUE CUP",a+Y*3.37f+Z*.16f*t,-X*t,.55f,cream);
            for(int j=0;j<4;j++){
                var q=a+P(-2.36f+1.52f*j,0,t*1.29f);
                Bar(q,q+Y*.61f,.089f,iron);Bar(q,q+Y*.11f,.235f,bronze);
                Drum(q+Y*.61f,q+Y*.737f,.298f,.316f,j==2?ox:glaze);
                Stoneware(q-Z*1.24f*t+Y*1.16f,.136f,j==2?ochre:shell,false);
            }
        }
        Block(p+Y*.46f+X*3.11f,.7f,.93f,8.95f,blue);
        for(int j=0;j<3;j++){
            var q=p+X*2.96f+Z*2.34f*(j-1);
            Bar(q+Y*.97f,q+Y*2.11f,.346f,bronze,16);
            Bar(q+Y*2.11f,q+Y*2.19f,.379f,iron,16);
            Bar(q+Y*1.39f,q+Y*1.39f-X*.55f,.032f,brass,8);
            Bar(q+Y*1.39f-X*.55f,q+Y*1.28f-X*.55f,.039f,brass,8);
        }
        for(int j=0;j<3;j++){
            WorkTable(p+P(-1.6f,0,(j-1)*1.98f),1.29f,1.28f,.88f,wood);
            Stoneware(p+P(-1.66f,.9f,(j-1)*1.98f),.37f,shell);
        }
        LidoPart("Blue Cup tea hatch",0);
        routes.Add(("Tea hatch",new[]{Dry(0,16.2f),Dry(6,16.2f),Dry(6,17.56f)}));
        routes.Add(("Through the tea hatch",new[]{Dry(.2f,23),Dry(2,23),Dry(5.5f,23),Dry(5.5f,26)}));
        // At the outer point a clock hand is fixed at the highest spray measured in this season.
        var c=Dry(109,-10);
        for(int i=0;i<3;i++)Drum(c+Y*i*.28f,c+Y*(i+1)*.28f,3-i*.38f,2.92f-i*.38f,i==1?jade:shell,32);
        Bar(c,c+Y*9.81f,.44f,gun);
        Bar(c+Y*9.8f,c+Y*14.62f,.124f,bronze);
        Eyelet(c+Y*6.32f,3.63f,.32f,.69f,blue);
        Eyelet(c+Y*6.32f,3.29f,.09f,.32f,brass);
        for(int i=0;i<36;i++){
            var u=Z*Cos(2*PI*i/36)+Y*Sin(2*PI*i/36);
            Bar(c+Y*6.32f+u*3.34f,c+Y*6.32f+u*(i%3==0?2.71f:3.02f),.076f,i%3==0?bronze:glaze);
        }
        var needle=c+P(-.57f,6.32f,0);
        Beam(needle-Y*.88f+Z*.69f,needle+Y*2.54f-Z*1.96f,.21f,.162f,saffron);
        Bar(needle-X*.31f,needle+X*1.08f,.33f,ox);
        for(int j=0;j<3;j++){
            var a=c+Y*(13.54f-j*1.01f);
            Face(a,a+Z*2.23f-X*1.8f-Y*.42f,a+Z*1.93f-X*1.69f-Y*.56f,a-Y*.76f,j==1?cream:ox);
        }
        LidoPart("High spray gauge",2);
    }
 }
}
