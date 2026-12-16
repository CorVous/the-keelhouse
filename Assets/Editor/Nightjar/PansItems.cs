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
    void SaltItems(){
        // Salt store against the west wall, with a low gate for the shovel.
        foreach(float x in new[]{-5.94f,-3.54f})Block(SB(x,2.57f,.69f),.133f,1.38f,2.77f,wood);
        for(int i=0;i<4;i++)Block(SB(-4.74f,1.22f,.087f+i*.182f),2.41f,.169f,.119f,dryOak);
        foreach(float x in new[]{-5.72f,-3.72f})Beam(SB(x,1.15f,1.3f),SB(x,.32f),.167f,.173f,tarSalt);
        WorkTable(SB(5.32f,1.34f),.65f,3.47f,.92f,dryOak);
        Block(SB(5.53f,1.4f,2.37f),.114f,.159f,3.67f,wood);
        Block(SB(-5.32f,-3.17f,.29f),1.33f,.57f,2.32f,wood);
        Block(SB(-5.32f,-3.17f,.632f),1.29f,.14f,2.23f,cream);
        WorkTable(SB(-5.31f,-1.26f),1.16f,.92f,.74f,dryOak);
        WorkTable(SB(-2.85f,-2.73f),.75f,2.33f,.49f,tarSalt);
        for(int i=0;i<3;i++)Block(SB(-4.29f,-5.23f,.93f+i*.64f),3.5f,.073f,.42f,dryOak);
        foreach(float x in new[]{-5.83f,-2.75f})Block(SB(x,-5.38f,1.43f),.082f,2.49f,.178f,wood);
        // Racks of drying frames along the south wall.
        for(int j=0;j<6;j++){
            float x=1.16f+j*.43f;
            foreach(float z in new[]{-5.11f,-4.36f})Block(SB(x,z,1.26f),.067f,2.52f,.073f,wood);
            for(int i=0;i<=6;i++)Block(SB(x,-4.735f,i*.376f+.177f),.077f,.066f,.81f,dryOak);
        }
        for(int i=0;i<=6;i++){
            var p=SB(2.24f,-4.73f,i*.376f+.229f);
            Block(p,2.34f,.042f,.804f,rope);
            Block(p+Z*.42f,2.38f,.115f,.051f,wood);
        }
        PanPart("Bin and drying frames",0,true);
        for(int i=0;i<3;i++){
            var p=SB(-4.76f+Flake(-.27f,.27f),2.03f+i*.497f,.2f);
            Drum(p,p+Y*(1.04f+i*.36f),1.19f,.12f,whiteSalt,11);
        }
        // Two shoes knotted together, waiting to be collected.
        for(int s=-1;s<=1;s+=2){
            var p=SB(5.22f,1.64f+s*.108f,1.84f+s*.046f);
            for(int i=0;i<10;i++){
                float u=i*.031f;float w=.053f+.029f*Sin(PI*i/10);
                var q=p-Y*u-X*u*.31f;
                Bar(q,q-Y*.033f-X*.01f,w,i<4?wood:bone,10);
                Block(q+X*.054f,.037f,.035f,w*2,tarSalt);
                if(i>2)Bar(q+P(-w,.011f,-.047f),q+P(-w,-.011f,.047f),.006f,whiteSalt,6);
                if(i>4)for(int j=0;j<12;j++)Halite(q+Rad(Flake(-PI,PI))*w,Flake(.011f,.037f));
            }
            var peg=SB(5.22f,1.64f,2.41f);
            Bar(p,peg,.006f,rope);
            Bar(peg,peg+X*.326f,.021f,bronze);
        }
        for(int i=0;i<197;i++){
            float u=Flake(-PI,PI),r=Flake(.133f,1.07f);
            Halite(SB(-4.75f,3.03f,2.04f-1.42f*r)+Rad(u)*r,Flake(.05f,.153f));
        }
        for(int i=0;i<194;i++)Halite(SB(3.1f,.47f,.147f)+X*Flake(-1.14f,1.14f)+Z*Flake(-.082f,.071f),Flake(.012f,.044f));
        PanPart("Crust and shoes",3);
        // The keeper has one cloth for the vat and a clean one by the bed.
        foreach(var p in new[]{SB(5.27f,.42f,2.44f),SB(-3.26f,-5.09f,2.28f)}){
            Bar(p-X*.087f,p+X*.288f,.026f,brass);
            Vector3 D(float t,float u)=>p+P(.074f*Cos(t*18+u)-.12f*u,-u+.046f*Sin(t*9),(.16f+.149f*u)*t);
            for(int j=-12;j<12;j++)foreach(float b in new[]{0,.89f,.922f}){
                float a=b==0?.89f:b<.92f?.922f:1;
                Face(D(j/12f,b),D((j+1)/12f,b),D((j+1)/12f,a),D(j/12f,a),b==.89f?cream:indigo);
            }
        }
        Block(SB(-5.27f,-3.93f,.772f),.89f,.154f,.397f,cream);
        for(int j=0;j<26;j++)Block(SB(-5.32f,-3.34f+j*.051f,.728f+Sin(j*1.43f)*.013f),1.35f,.062f,.054f,j%11<2?cream:slipBlue);
        Block(SB(-4.66f,-2.679f,.55f),.053f,.368f,1.346f,slipBlue);
        foreach(int s in sides){
            var p=SB(-4.62f,-1.51f,2.3f+s*.46f);
            Line(p-X*1.59f,p+Z*1.51f+X*.88f,.215f,.013f,rope);
            Bar(p+Z*1.51f+X*.88f,SB(-3.47f,4,3.33f),.011f,rope);
        }
        PanPart("Keeper linen",2);
        // Pots on the work table and rows of numbered family tokens.
        for(int j=0;j<28;j++){
            float h=Flake(.093f,.231f);float r=Flake(.039f,.105f);
            var p=j<17?SB(-5.57f+j%8*.335f,-5.18f,.967f+.64f*(j/8)):SB(5.33f,2.79f-(j-17)*.267f,.921f);
            var color=j%3==0?glaze:j%3==1?whiteSalt:ox;
            Drum(p,p+Y*h,r*.84f,r,color,12,false);
            Bar(p+Y*h*.84f,p+Y*h*.931f,r*1.03f,indigo,12);
            Bar(p+Y*h*.82f,p+Y*h*.85f,r*.98f,tarSalt,12);
        }
        for(int j=0;j<7;j++){
            var p=SB(1.21f+.28f*j,-4.254f,.602f+.376f*(j%4));
            Block(p,.116f,.192f,.022f,glaze);
            for(int k=0;k<=j%4;k++)Block(p+Z*.014f+Y*(.053f-.027f*k),.081f,.011f,.005f,cream);
            Bar(p+Y*.07f,p+Y*.077f+Z*.029f,.012f,bronze);
        }
        var spout=SB(4.11f,2.61f,.448f);
        Bar(spout,spout+Z*.26f,.081f,glaze,14);
        Bar(spout+Z*.26f,SB(4.11f,2.87f,3.57f),.093f,glaze,14);
        Bar(SB(4.11f,2.87f,3.57f),SB(5.44f,2.87f,3.57f),.092f,glaze,14);
        Bar(SB(5.44f,2.87f,3.57f),SB(5.44f,2.87f,-.82f),.096f,glaze,14);
        Bar(SB(5.44f,2.87f,-.82f),SB(2.41f,13,-1.36f),.098f,glaze,14);
        foreach(float y in new[]{.51f,1.41f,2.85f,3.49f})Bar(SB(4.11f,2.87f,y),SB(4.11f,2.87f,y+.083f),.11f,bronze,12);
        Bar(spout,spout-Y*.09f,.074f,slipBlue,12);
        Bar(spout-Y*.09f,spout-Y*.61f,.014f,milk,6);
        PanPart("Brine supply",4);
        routes.Add(("Keeper",new[]{SB(-1,-4.51f),SB(-3.98f,-4.51f),SB(-3.98f,-1.1f),SB(-.41f,-1.1f)}));
        routes.Add(("Bins",new[]{SB(-.41f,-1.1f),SB(-2.2f,1.2f),SB(-2.2f,4.87f)}));
        routes.Add(("Drying trays",new[]{SB(4.21f,-3.44f),SB(2.21f,-3.44f),SB(-1,-3.44f)}));
    }
 }
}
