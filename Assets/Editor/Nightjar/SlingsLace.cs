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
    static Vector3 PinM(float i,float s,float r=.565f)=>Nacre(false,.03586f+s*.044f,3.282f-i*.079f,r);
    void LaceGallery(){
        // A pair crosses at each pin, trades a strand and comes back two pins higher.
        for(int i=0;i<=13;i++)foreach(int s in sides){
            var tip=PinM(i,s,.551f);var baseP=PinM(i,s,.658f);
            Vector3 At(float t)=>Vector3.Lerp(tip,baseP,t);
            Drum(baseP,tip,.63f,.326f,gun,10);
            Drum(At(.634f),At(.472f),1.36f,.92f,bronze,12);
            Bar(At(.33f),At(.407f),.82f,umberM,12);
            Bar(At(0),At(.055f),.91f,goldM,12);
            Bar(At(-.039f),tip,.464f,gun,8);
        }
        MendPart("Darning pins",1,true);
        for(int i=0;i<13;i++)foreach(int s in sides)for(int b=0;b<3;b++){
            Vector3 Thread(int j){
                float t=j/18f;float turn=b*PI*2/3+t*PI*5;
                float over=(i%2==0?s:-s)*Sin(t*PI);
                return PinM(i+t+.17f*Sin(t*PI)+.031f*Cos(turn),s*Cos(PI*t),.564f+.002f*Sin(turn)+.007f*over);
            }
            for(int j=1;j<=18;j++)Bar(Thread(j-1),Thread(j),.179f,b==0?H("FECD61"):b==1?goldM:H("D18234"),6);
        }
        foreach(int s in sides)for(int j=0;j<13;j++)Bar(PinM(j,s,.577f),PinM(j+1,s,.577f),.19f,bronze);
        MendPart("Over and under",2);
        for(int i=0;i<3;i++){
            var p=RackM(-3.5f,(i-1)*12,9.54f);
            foreach(int s in sides){
                var top=p+Y*4.78f+Z*s*3.77f;
                var fan=i==1?Z*s*.166f:Vector3.zero;
                BraceToStone(top,-X+fan,.424f);
                BraceToStone(top,-X+Y*.57f+fan,.338f);
                BraceToStone(top,-X-Y*.47f+fan,.351f);
                Beam(top,top+X*4.41f,.381f,.462f,gun);
                Beam(top-Y*.34f,top+X*4.41f-Y*.34f,.227f,.24f,bronze);
                var q=p+Z*s*2.08f;
                Bar(q+Y*4.78f,q+Y*4.21f,.18f,bronze);
                if(i>0){
                    Bar(q+Y*4.21f,q,.093f,goldM);
                    Bar(q+Y*4.3f,q+Y*4.11f,.36f,gun);
                    Bar(q,q-Y*.721f,.126f,gun);
                    WeightM(q-Y*.73f,1,i);
                    Bar(q-Y*2.47f-X*.51f,q+Y*3.67f-X*1.21f,.074f,goldM);
                    Bar(q+Y*3.67f-X*1.21f,PinM(1+i,s),.074f,goldM);
                    Bar(q+Y*4.78f,q+Y*3.67f-X*1.21f,.155f,gun);
                }
            }
            var cross=p+Y*4.78f;
            Beam(cross-Z*4,cross+Z*4,.53f,.67f,gun);
            if(i==0)Beam(cross+X*3.86f-Z*3.93f,cross+X*3.86f+Z*3.93f,.46f,.51f,gun);
        }
        MendPart("Standing weights",0,true);
        Loop("Harp","Cable strain",RackM(-7,0,13),5,35,.16f,.58f);
    }
    void WeightM(Vector3 top,float k,int row){
        Vector3 A(float y)=>top-Y*(y*k);
        var ys=new[]{0,.18f,.29f,.37f,.52f,.684f,1.97f,2.13f,2.29f,2.61f,3.64f,5.02f,5.63f,5.79f,5.92f,6.52f,6.77f,6.91f};
        var rs=new[]{.29f,.55f,.62f,.62f,.51f,.62f,.64f,.772f,.823f,.83f,1.08f,1.34f,1.386f,1.478f,1.476f,1.42f,1.32f,.98f};
        for(int i=1;i<ys.Length;i++)Drum(A(ys[i-1]),A(ys[i]),rs[i-1]*k,rs[i]*k,i==2||i==14?goldM:i<=4||i>=13?copper:i<=6?goldM:row==1?H("71351F"):umberM,k<1?8:20,i==1||i==17);
        if(k<1)return;
        for(int i=0;i<20;i++){
            var p=A(.716f+i*.063f);
            Drum(p,p-Y*.048f,.65f+.031f*Sin(i*1.8f),.65f+.031f*Sin(i*1.8f),i%3==1?H("FFD671"):goldM,16,false);
        }
        for(int j=0;j<16;j++){
            float t=2*PI*j/16;
            var d=Z*Cos(t)+X*Sin(t);
            Bar(A(6.24f)+d*1.421f,A(6.24f)+d*1.5f,.061f,goldM,6);
            for(int i=9;i<=12;i++)Bar(A(ys[i-1])+d*rs[i-1],A(ys[i])+d*rs[i],.021f,wood,4);
        }
        RingAt(A(5.7f),1.43f,.051f,goldM);
        for(int j=0;j<=row;j++)RingAt(A(2.53f+j*.14f),.831f+j*.03f,.033f,cream);
    }
 }
}
