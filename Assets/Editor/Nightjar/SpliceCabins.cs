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
    void LayCabins(){
        // A walk-on open grille. Each bar is geometry, including the cross ties.
        foreach(int s in sides){
            Beam(LP(530+3.94f*s,-.329f,-2.84f),LP(530+3.94f*s,-.329f,-9),.22f,.648f,gun);
            Beam(LP(530+3.94f*s,-.28f,-8.74f),LP(530+3.94f*s,-5.64f,-2.95f),.313f,.332f,bronze);
            Rail(LP(530+3.924f*s,0,-2.95f),LP(530+3.924f*s,0,-8.98f));
        }
        for(int j=0;j<66;j++){
            float x=526.1f+.12f*j;
            Beam(LP(x,-.056f,-2.94f),LP(x,-.056f,-8.948f),.042f,.112f,j%6==0?bronze:spruceL);
        }
        for(int j=0;j<=12;j++)Beam(LP(526,-.17f,-3-.49f*j),LP(534,-.17f,-3-.49f*j),.1f,.166f,gun);
        Beam(LP(526,-.21f,-9),LP(534,-.21f,-9),.27f,.421f,bronze);
        Rail(LP(526,0,-8.96f),LP(534,0,-8.96f));
        LayPart("Looking grille",0,true);
        routes.Add(("Over the outbound reef",new[]{LP(530),LP(530,0,-4),LP(530,0,-8.35f),LP(532,0,-8.35f),LP(532)}));
        foreach(int s in sides){
            // Red lamp room with a partly open hatch on the landward side. Low crib on the east end.
            float x=s<0?124:936;
            Vector3 A(float a,float h,float z)=>LP(x+a,h,z);
            foreach(int t in sides){
                Block(A(0,.434f,t*2.544f),11,.87f,.218f,spruceL);
                Block(A(0,.907f,t*2.544f),11.23f,.111f,.421f,plank);
                Block(A(0,2.92f,t*2.544f),11.2f,.516f,.228f,wood);
                for(int j=-4;j<=4;j++){
                    float u=j*1.365f;
                    Block(A(u,1.607f,2.544f*t),.154f,3.23f,.167f,wood);
                    Block(A(u,2.632f,2.544f*t),.247f,.123f,.243f,bronze);
                    if(j<4){
                        var q=A(u+.681f,2.33f,2.544f*t);
                        Beam(q-X*.69f,q+X*.69f,.084f,.069f,bronze);
                        Block(q+Y*.159f,.049f,.342f,.071f,gun);
                    }
                    if(j%2==0)Beam(A(u,2.34f,2.544f*t),A(u,3.172f,t*1.689f),.136f,.143f,dryOak);
                }
                Block(A(5.436f*t,3,0),.232f,.321f,5.22f,dryOak);
                foreach(int k in sides){
                    var p=A(5.436f*t,0,1.917f*k);
                    Block(p+Y*1.313f,.203f,2.65f,1.337f,spruceL);
                    Block(p+Y*1.357f-Z*.626f*k,.237f,2.75f,.156f,dryOak);
                }
                Beam(A(5.441f*t,2.851f,-2.53f),A(5.441f*t,2.851f,2.53f),.208f,.212f,gun);
                foreach(int k in sides)Bar(A(5.5f*t,3.183f,.449f*k),A(5.5f*t,3.302f,.449f*k),.032f,gun);
            }
            for(int i=-3;i<=3;i++)Beam(A(i*1.71f,3.17f,-2.68f),A(i*1.71f,3.17f,2.68f),.116f,.119f,plank);
            Block(A(0,3.288f,0),11.87f,.184f,5.884f,s<0?madderL:inkLay);
            foreach(int t in sides){
                var lampP=A(t*3.42f,2.367f,0);
                Bar(lampP,lampP+Y*.86f,.027f,gun);
                Drum(lampP,lampP+Y*.176f,.326f,.108f,bronze);
                Bar(lampP-Y*.17f,lampP,.124f,lamp,12);
                Bar(lampP-Y*.18f,lampP-Y*.149f,.138f,gilt);
            }
            Block(A(-1.97f,.478f,-1.984f),5.28f,.162f,.731f,dryOak);
            Block(A(-1.97f,.617f,-1.984f),5.184f,.114f,.68f,s<0?ox:metalT);
            foreach(int k in sides)Block(A(-1.97f+2.126f*k,.244f,-1.984f),.173f,.48f,.603f,gun);
            Block(A(1.521f,1.087f,1.917f),6.469f,.112f,1.101f,dryOak);
            foreach(int k in sides)foreach(int t in sides)Block(A(1.521f+k*2.87f,.52f,1.917f+t*.389f),.115f,1.04f,.115f,wood);
            LayPart("Cabinet room "+s,1,true);
            var name=s<0?"KNOT ROOM":"YARN STORE";
            foreach(int t in sides)Lettering(name,A(5.605f*t,2.847f,0),Z*t,.23f,ivoryT);
            if(s<0){
                for(int j=0;j<4;j++){
                    var panel=A(-.76f+j*1.457f,1.874f,2.29f);
                    Block(panel,1.318f,1.458f,.071f,inkLay);
                    foreach(int t in sides){
                        Block(panel+Y*t*.687f,1.303f,.037f,.083f,gilt);Block(panel+X*.612f*t,.037f,1.387f,.083f,gilt);
                    }
                    // Torus knots in graduated strand counts. Their crossings separate along the depth axis.
                    int turns=j==2?3:2,loops=new[]{3,5,4,7}[j];
                    Vector3 Sample(float a){
                        float r=.343f+.126f*Cos(loops*a);
                        return panel+P(r*Sin(turns*a),r*Cos(turns*a)+.035f,.108f*Sin(loops*a)-.197f);
                    }
                    for(int k=0;k<144;k++)Bar(Sample(k*PI/72),Sample((k+1)*PI/72),.031f,j==0?hempL:j==1?ochreT:j==2?madderL:ivoryT,6);
                    for(int k=0;k<turns;k++){
                        var q=Sample(k*PI*2/turns);
                        Bar(q+Z*.317f,q-Z*.052f,.028f,gilt);
                    }
                    Block(panel-Y*.561f-Z*.046f,.51f,.099f,.027f,bronze);
                    Lettering(new[]{"THREE","FIVE","FOUR","SEVEN"}[j],panel-Y*.561f-Z*.064f,X,.061f,ivoryT);
                }
                var board=A(2.716f,1.16f,-1.882f);
                Block(board,.86f,.119f,1.23f,wood);
                Block(board-Y*.57f,.29f,1.16f,.288f,spruceL);
                Block(board+Y*.071f,.69f,.036f,.963f,ivoryT);
                for(int k=0;k<64;k++){
                    Vector3 Point(int i)=>board+P(.24f*Sin(i*PI/16),.093f+.003f*Cos(i*PI/32),.34f*Sin(3*i*PI/32));
                    Beam(Point(k),Point(k+1),.009f,.005f,inkLay);
                }
            }else{
                for(int j=0;j<12;j++){
                    var u=A(-1.25f+j*.488f,1.145f,2.043f);
                    float h=.36f+Cos(j*1.14f)*.16f+.26f;
                    Bar(u,u+Y*h,.105f,wood,16);
                    Bar(u+Y*.06f,u+Y*(h-.091f),.181f,new[]{hempL,ivoryT,blueL,madderL}[j%4],18);
                    foreach(float a in new[]{0,h-.104f})Bar(u+Y*a,u+Y*(a+.057f),.217f,bronze,16);
                }
            }
            LayPart("Trade samples "+s,2,true);
            routes.Add((name,new[]{A(-8,0,0),A(0,0,0),A(1,0,.71f),A(4,0,.61f),A(4,0,0),A(8,0,0)}));
        }
    }
 }
}
