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
    void MatFinishing(){
        // The lashing rack runs across two posts. Half the hanks have been used up.
        var a=OnMat(-229.716f,-45.35f,1.69f);
        Bar(a-Z*1.01f,a+Z*.84f,.033f,matWood,7);
        foreach(int i in new[]{-3,-2,-1,2,3}){
            var q=a+Z*(i*.232f);
            Bar(q-X*.111f,q+X*.161f,.017f,srGold,7);
            if(srFar)continue;
            int twists=i==2?8:4;
            for(int j=0;j<twists;j++){
                float r=.137f+.067f*Cos(i*4.1f)+.008f*j;
                Vector3 Thread(float u)=>q+X*(.084f+.006f*j)+Y*(.025f-r+r*Cos(u))+Z*((.062f+.003f*j)*Sin(u));
                for(int k=0;k<18;k++)Bar(Thread(k*PI/9),Thread((k+1)*PI/9),.0059f,
                    i==-1||i==3?matStraw:Shade(matBlue,.89f+.151f*Sin(j)),4);
            }
            Bar(q+X*.073f-Y*.093f-Z*.08f,q+X*.094f-Y*.093f+Z*.08f,.009f,srCloth,6);
        }
        WetTag(12);
        // Frayed indigo edge and sewn border on the working mat.
        foreach(int s in sides){
            for(int i=0;i<52;i++){
                var q=OnMat(-229.7f+i*.035f,-43.61f+1.005f*s,.017f);
                if(!srFar){
                    Bar(q,q+P(.008f*Sin(i),-.007f,s*(.068f+.026f*Cos(i*3.81f))),.006f,i%9==0?matBlue:matStraw,4);
                }
            }
            var edge=OnMat(-229.71f,-43.61f+.97f*s,.0175f);
            Beam(edge,edge+1.81f*X,.028f,.005f,matBlue);
        }
        // Cloth laid across the north bench with the lower hem falling over the edge.
        for(int i=0;i<14;i++)for(int j=0;j<16;j++){
            Vector3 L(int u,int v){
                float x=u*.027f;
                float z=Max(-.651f,-.043f*v-.202f);
                float y=.506f+.020f*Sin(26*x+v*.057f)+.009f*Cos(66*x)-Max(0,.043f*v-.449f);
                return OnMat(-229.426f+x,-41.303f+z,y);
            }
            Face(L(i,j),L(i+1,j),L(i+1,j+1),L(i,j+1),j==13||i==0||i==13?matBlue:srCloth);
        }
        WetTag(4);
        // Two unfinished hooks beside a set of short lengths.
        for(int j=0;j<8;j++){
            var p=OnMat(-229.29f+.041f*j,-46.14f,.904f);
            Bar(p,p+Z*(.252f+.035f*Sin(j*4))+X*.068f,.0087f,matStraw,6);
        }
        for(int i=0;i<2;i++){
            var p=OnMat(-229.41f,-45.67f+i*.18f,.903f);
            var c=p+Y*(.162f+i*.039f);
            Bar(p,c,.033f,matWood,7);Bar(p+Y*.019f,c-Y*.028f,.051f,matBlue,9);
            foreach(var q in new[]{p,c-Y*.023f})Bar(q,q+Y*.022f,.068f,matWood,9);
        }
        WetTag(7);
        // Separate wind-polished eaves with exposed ends and overlapping courses.
        for(int j=0;j<(srFar?20:72);j++){
            float t=j/(srFar?20f:72f);
            var p=MatTop(1,t);
            if(!srFar){
                var u=p+P(.091f,-.057f+.031f*Sin(j*6),.056f);
                Bar(p-Y*.08f,u,.028f,Shade(matStraw,.95f+.148f*Sin(j)),5);
                Bar(p+P(.016f,-.072f,0),p+P(.081f,-.152f,.011f),.014f,matBlue,5);
            }
        }
        // Five narrow wooden ribs wrap over the roof, each tied under the side rails.
        for(int j=1;j<=5;j++){
            float t=j/6f;
            for(int i=0;i<18;i++){
                var f=MatTop(i/18f,t);var g=MatTop((i+1f)/18,t);
                Bar(f+Y*.02f,g+Y*.02f,.025f,matTie,6);
            }
            var a0=MatTop(1,t);
            Bar(a0+Y*.021f,a0-Y*.143f,.026f,matBlue,6);
        }
        SrPart("Mat rack and border",7);
    }
 }
}
