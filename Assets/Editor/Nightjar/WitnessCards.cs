using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void JugAt(Vector3 p,float scale,Color c){
        float[] radii={.14f,.18f,.172f,.094f,.098f,.13f,.106f,.086f};
        float[] heights={0,.108f,.28f,.37f,.44f,.48f,.48f,.31f};
        for(int i=1;i<radii.Length;i++)
            Drum(p+Y*heights[i-1]*scale,p+Y*heights[i]*scale,radii[i-1]*scale,radii[i]*scale,i==5||i==6?bone:c,18,false);
        Bar(p+Y*.302f*scale,p+Y*.31f*scale,.089f*scale,slate,12);
        Vector3 Handle(float a)=>p+scale*(Z*(.112f+Cos(a)*.136f)+Y*(.286f+Sin(a)*.116f));
        for(int i=-6;i<6;i++)Bar(Handle(i*.24f),Handle((i+1)*.24f),.022f*scale,c,7);
    }
    void WitnessCones(Vector3 p,Vector3 axis,float scale){
        Beam(p-axis*.61f*scale,p+axis*.61f*scale,.195f*scale,.071f*scale,bone);
        for(int i=0;i<9;i++){
            var a=p+axis*(i-4)*.13f*scale+Y*.032f*scale;
            var tone=Color.Lerp(cream,fired,i/8f);
            Vector3 Tip(float t)=>a+scale*(Y*(t*.241f-t*t*t*(8-i)*.021f)+axis*t*t*(.113f-i*.013f));
            for(int j=0;j<6;j++)Drum(Tip(j/6f),Tip((j+1)/6f),(.049f-.0076f*j)*scale,(.0414f-.0076f*j)*scale,tone,7,false);
        }
    }
    void GlazeCards(){
        var hues=new[]{soot,H("AE3C22"),ochre,H("177367"),H("157B83"),H("77948D")};
        for(int j=0;j<5;j++){
            var knot=Wt(4.31f,16,1.316f+.294f*j);
            Bar(knot-Z*.18f,knot+Z*2.29f,.024f,brass);
            Bar(knot-Z*.18f,knot-Z*.18f+X*.28f,.026f,brass);
            Bar(knot+Z*2.29f,knot+Z*2.29f+X*.28f,.026f,brass);
            for(int i=0;i<11;i++){
                var a=knot+Z*.212f*i;
                var col=Color.Lerp(cream,hues[j+1],.05f+.094f*i);
                Bar(a+Y*.02f,a-Y*.097f,.009f,rope,5);
                Block(a-Y*.177f,.044f,.177f,.172f,col);
                Block(a-Y*.081f,.041f,.039f,.123f,col);
                Bar(a-Y*.09f-X*.04f,a-Y*.09f+X*.04f,.014f,bronze,6);
                Block(a-Y*.242f-X*.023f,.014f,.013f,.169f,Color.Lerp(col,black,.31f));
            }
        }
        for(int row=0;row<=4;row++){
            for(int j=0;j<=4-row;j++){
                var p=Wt(4.15f+.049f*row,18.51f+(j+row*.5f)*.298f,1.04f+.208f*row);
                Vector3 Scallop(int i,float t){
                    float u=(i-6)*.247f;
                    return p+Z*(.161f*t*Sin(u))+Y*t*(.173f+.17f*Cos(u))-X*.041f*t*(1-t);
                }
                for(int i=0;i<12;i++){
                    var col=(row+j)%3==0?jade:poolGreen;
                    Face(p,Scallop(i,.63f),Scallop(i+1,.63f),p,col);
                    Face(Scallop(i,.63f),Scallop(i,1),Scallop(i+1,1),Scallop(i+1,.63f),col);
                    Bar(Scallop(i,1),Scallop(i+1,1),.008f,ochre,5);
                    if(i%2==0)Bar(Scallop(i,.14f),Scallop(i,1),.004f,pearl,5);
                }
            }
        }
        Block(Wt(4.29f,19,1.016f),.21f,.21f,1.82f,wood);
        WitnessCones(Wt(3.47f,17.58f,.947f),Z,1);
        JugAt(Wt(3.81f,16.49f,.91f),1.21f,glaze);
        JugAt(Wt(3.56f,16.06f,.91f),.75f,ochre);
        JugAt(Wt(3.93f,19.49f,.91f),.93f,pearl);
        for(int j=0;j<5;j++){
            var p=Wt(3.44f+.23f*(j%2),18.47f+j*.247f,.91f);
            Stoneware(p,.131f,hues[j],false);
            Bar(p+Y*.047f,p+Y*.079f,.094f,hues[5-j],16);
            Bar(p+Y*.074f,p+X*.17f+Y*.28f,.011f,wood);
            for(int i=0;i<6;i++)Block(Wt(3.51f+.192f*j,18.29f,.016f+i*.041f),.172f,.039f,.186f,hues[i]);
        }
        FirePart("Five glaze scales",6,false);
        for(int j=0;j<3;j++){
            float z=19.07f+.16f*j;
            var a=Wt(3.1f,z,.926f);
            var h=j==1?.61f:.54f;
            Block(a+X*.219f,.46f,.019f,.153f,j==0?midnight:cream);
            Block(a-Y*h*.5f,.027f,h,.153f,j==0?midnight:cream);
            for(int i=0;i<2;i++)Block(a-Y*(h-.061f+i*.027f)-X*.016f,.009f,.013f,.15f,j==0?bone:tide);
        }
        FirePart("Counter linen",5,false);
    }
    void WheelRoom(){
        {
            var p=Wt(10.51f,25.64f);
            Bar(p,p+Y*.092f,.46f,gun,18);
            Bar(p+Y*.24f,p+Y*.74f,.108f,iron);
            foreach(int s in sides)Beam(p+X*.56f*s,p+X*.49f*s+Y*.74f,.082f,.13f,wood);
            Bar(p+Y*.73f,p+Y*.83f,.587f,stone,24);
            Bar(p+Y*.83f,p+Y*.87f,.114f,bronze);
            Bar(p+X*.86f,p+X*.86f+Y*.44f,.073f,wood);
            Bar(p+X*.86f+Y*.44f,p+X*.86f+Y*.53f,.31f,plank,12);
        }
        for(int j=0;j<5;j++){
            JugAt(Wt(4.51f,25.41f+j*.61f,1),.65f+j*.194f,j%2==0?bone:fired);
            var p=Wt(10.72f,16.52f+j*.52f,.82f);
            Bar(p,p+Y*.288f,.15f,clayColor(j),12);
            Bar(p+Y*.291f,p+Y*.32f,.166f,wood,12);
            Bar(p+Y*.32f,p+Y*.37f,.048f,bronze,10);
        }
        FirePart("Turning wheel and clay",4);
        ThrowingWheel(Wt(10.51f,25.64f));
        routes.Add(("Wheelside",new[]{Wt(8,23),Wt(9.32f,25.62f)}));
        for(int i=0;i<3;i++)WitnessCones(Wt(8.21f,27.85f+.386f*i,1.004f),X,.91f);
        JugAt(Wt(10.37f,28.53f,.97f),1.29f,cream);
        for(int j=0;j<3;j++)Stoneware(Wt(9.21f+.44f*j,27.86f,.97f),.17f,glaze,false);
        for(int i=0;i<7;i++){
            var p=Wt(9.67f,28.46f,.97f);
            var u=Rad(i*.95f);
            Bar(p+u*.061f+Y*.03f,p+u*.148f+Y*.44f,.01f,wood);
            Drum(p+u*.148f+Y*.44f,p+u*.17f+Y*.518f,.017f,.004f,soot,6);
        }
        Bar(Wt(9.67f,28.46f,.97f),Wt(9.67f,28.46f,1.19f),.117f,pearl);
        FirePart("Three test firings",6,false);
    }
    static Color clayColor(int i)=>i==2?cream:i%2==0?fired:umber;
 }
}
