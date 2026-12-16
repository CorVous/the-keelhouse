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
    // Shelf attached below the long inspection bridge. Its deck follows the curve of the float.
    Vector3 WL(float x,float d,float y=0)=>wetGates[1].At(x,8.81f+d,WetDeck+y);
    void WetLocker(){
        for(int i=40;i<46;i++){
            var a=WetSpan(i,.945f);var b=WetSpan(i+1,.945f);
            float U(Vector3 p)=>Vector3.Dot(p-wetGates[1].p,wetGates[1].along);
            var aa=WL(U(a),6);var bb=WL(U(b),6);
            Face(a-Y*.01f,aa-Y*.01f,bb-Y*.01f,b-Y*.01f,wetGreen);
            Beam(aa-Y*.157f,bb-Y*.157f,.224f,.309f,wetGreen);
            Beam(a-Y*.29f,aa-Y*.29f,.28f,.46f,wetPine);
            Drum(a-Y*.69f,aa-Y*.69f,.43f,.43f,wetGreen,10);
        }
        WetPart("Drying floor",0,true);
        for(int i=40;i<46;i++){
            for(int j=0;j<8;j++){
                Vector3 End(float t,bool far){
                    var a=WetSpan(i,.986f,t);
                    float x=Vector3.Dot(a-wetGates[1].p,wetGates[1].along);
                    return (far?WL(x,6.07f):a)+Y*.012f;
                }
                float a=(j+.012f)/8,b=(j+.987f)/8;
                WetBoard(End(a,false),End(a,true),End(b,true),End(b,false),j%3==2?wetPine:H("C0935F"));
            }
        }
        WetPart("Long oak");
        foreach(float x in new[]{-3f,1.9f,6.84f})foreach(float d in new[]{1.46f,5.69f}){
            var a=WL(x,d);
            Bar(a-Y*.475f,a+Y*3.07f,.093f,wetGreen,12);
            Drum(a,a+Y*.33f,.196f,.117f,wetOchre,10);
            Bar(a+Y*2.72f,a+Y*2.89f,.12f,wetOchre,10);
            Beam(a+Y*2.14f,WL(x,3.54f,3.43f),.086f,.112f,wetGreen);
        }
        foreach(int i in new[]{40,46}){
            var a=WetSpan(i,.981f);
            float x=Vector3.Dot(a-wetGates[1].p,wetGates[1].along);
            var b=WL(x,6);
            Bar(a+Y, b+Y,.05f,wetOchre);
            Bar(b-Y*.64f,b+Y*1.31f,.107f,wetGreen);
            for(int j=1;j<6;j++){
                var p=Vector3.Lerp(a,b,j/6f);Bar(p,p+Y,.042f,wetGreen);
            }
        }
        for(int j=0;j<=12;j++){
            var p=WL(-4.07f+j*1.018f,6);Bar(p,p+Y,.042f,wetGreen);
        }
        Bar(WL(-4.07f,6,1),WL(8.16f,6,1),.053f,wetOchre);
        // Slatted bench and high towel shelf.
        foreach(float x in new[]{-2.33f,.12f,3.67f,6.04f}){
            foreach(float z in new[]{4.22f,5.17f})Bar(WL(x,z),WL(x,z,.48f),.058f,wetGreen);
            Beam(WL(x,4.2f,.38f),WL(x,5.22f,.38f),.099f,.124f,wetGreen);
        }
        for(int k=0;k<4;k++){
            float z=4.086f+k*.298f;
            WetBoard(WL(-2.72f,z,.51f),WL(6.41f,z,.51f),WL(6.41f,z+.284f,.51f),WL(-2.72f,z+.284f,.51f),H("C38A4E"));
        }
        WetPart("Drying bench",1,true);
        Vector3 Bow(float x,float t,float h=0)=>WL(x,3.56f-2.86f*Cos(t),2.79f+1.06f*Sin(t)+h);
        for(int i=0;i<=10;i++){
            float x=-3.5f+1.076f*i;
            for(int j=0;j<22;j++){
                float u=j*PI/22,v=(j+1)*PI/22;
                Bar(Bow(x,u),Bow(x,v),.042f,wetOchre,7);
                if(i==10)continue;
                var pigment=Color.Lerp(H("842D24"),H("EC753A"),.42f+.36f*Sin(i*9));
                for(int k=0;k<4;k++){
                    Vector3 Skin(int h,float t)=>Bow(x+.269f*h,t,Sin(h*PI*.25f)*.124f);
                    Face(Skin(k,u),Skin(k,v),Skin(k+1,v),Skin(k+1,u),pigment);
                }
            }
        }
        foreach(float t in new[]{0f,PI*.5f,PI})Bar(Bow(-3.55f,t),Bow(7.34f,t),.098f,wetGreen,9);
        WetPart("Copper drying hood",5,true);
        WetLinens();
    }
    void WetLinens(){
        foreach(float z in new[]{5.35f,5.69f})Bar(WL(-3,z,2.48f),WL(6.84f,z,2.48f),.033f,wetOchre,9);
        Bar(WL(-3,1.44f,2.99f),WL(6.87f,1.44f,2.99f),.074f,wetGreen,9);
        Bar(WL(-3,5.69f,2.99f),WL(6.87f,5.69f,2.99f),.074f,wetGreen,9);
        WetTag(1);
        Color[] dye={H("F0D7B0"),H("327777"),H("EAA73C"),H("305182"),H("DE582B")};
        for(int j=0;j<8;j++){
            float x=-2.74f+1.13f*j;
            for(int k=0;k<16;k++)for(int i=0;i<15;i++){
                Vector3 Edge(int m,int n){
                    float u=m/16f,t=n/15f;
                    float dx=.94f*u+.034f*Sin(3*t+j);
                    float z=5.33f+.057f*Cos(u*23+j)*(.64f+t);
                    if(t>.9f)z+=.47f*(t-.9f)*10;
                    return WL(x+dx,z,2.549f-(1.63f+.19f*Sin(3.35f*j))*(1-Min(t/.91f,1))-.085f*Sin(u*PI)-Max(0,t-.93f)*3);
                }
                Face(Edge(k,i),Edge(k+1,i),Edge(k+1,i+1),Edge(k,i+1),i==1||i==3?wetWhite:dye[j%5]);
            }
            foreach(float dx in new[]{.076f,.87f})Beam(WL(x+dx,5.283f,2.45f),WL(x+dx,5.41f,2.62f),.048f,.041f,wetPine);
        }
        WetTag(4);
        foreach(float x in new[]{-2.44f,1.82f,6.18f}){
            var p=WL(x,1.44f,2.46f);
            Bar(p,p+Y*.53f,.016f,wetIron);Drum(p+Y*.141f,p+Y*.32f,.253f,.065f,wetGreen,16);
            Bar(p-Y*.213f,p-Y*.16f,.141f,wetOchre,14);WetTag(1);
            Bar(p-Y*.19f,p+Y*.15f,.114f,H("FEAC43"),16);WetTag(6);
        }
        // Two pairs of short seaboots, with sole, curved toe and open throat.
        foreach(float x in new[]{-1.87f,4.2f})foreach(int side in sides){
            var p=WL(x+side*.15f,3.62f,.022f);
            var f=wetGates[1].outward;var u=wetGates[1].along;
            Color c=x<0?H("BC742A"):wetGreen;
            Drum(p,p+Y*.358f,.103f,.114f,c,14);
            Drum(p+Y*.337f,p+Y*.381f,.127f,.127f,wetOchre,14);
            Drum(p+Y*.381f,p+Y*.384f,.11f,.11f,wetIron,14);
            for(int k=0;k<14;k++){
                Vector3 Toe(int i,float h,float size)=>p+Y*h+u*(size*.104f*Cos(i*PI/7))+f*(size*.209f*Sin(i*PI/7)-.092f);
                Face(Toe(k,0,1),Toe(k+1,0,1),Toe(k+1,.039f,1),Toe(k,.039f,1),wetIron);
                Face(Toe(k,.039f,1),Toe(k+1,.039f,1),Toe(k+1,.123f,.82f),Toe(k,.123f,.82f),c);
                Face(Toe(k,.123f,.82f),Toe(k+1,.123f,.82f),p+Y*.158f,p+Y*.158f,c);
            }
        }
        WetPart("Left to dry",0);
    }
 }
}
