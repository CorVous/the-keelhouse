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
    // Open-front mobile kitchen. The canopy is a hinged shutter with two stays.
    void GillKitchen(){
        var o=GM(-49.8f,-5.09f);
        Vector3 T(float x,float y,float z)=>o+P(x,y,z);
        var green=jGreen;
        Block(T(-.09f,.087f,0),2.93f,.174f,5.724f,wood);
        Block(T(-1.504f,1.4f,0),.088f,2.56f,5.72f,green);
        Block(T(0,2.74f,0),3.132f,.161f,5.94f,green);
        Block(T(1.071f,.526f,0),.601f,.91f,5.58f,green);
        Block(T(1.061f,1,0),.784f,.093f,5.72f,bronze);
        Block(T(-1.109f,.581f,0),.759f,.83f,5.57f,gun);
        Block(T(-1.1f,1.02f,0),.808f,.088f,5.71f,wood);
        foreach(int s in sides){
            Block(T(-1.14f,1.49f,s*2.78f),.771f,2.56f,.095f,jDark);
            Beam(T(1.401f,.025f,s*2.83f),T(1.401f,2.711f,s*2.83f),.103f,.111f,jDark);
        }
        GillPart("Supper kiosk",0,true);
        for(int j=-4;j<=4;j++){
            float z=j*.604f;
            Block(T(1.395f,.547f,z),.046f,.718f,.583f,j%3==2?jLight:green);
            Block(T(1.422f,.537f,z),.02f,.563f,.47f,H("2A7367"));
            Block(T(1.453f,.778f,z),.058f,.034f,.125f,jGold);
            for(int k=-2;k<=2;k++)Block(T(-1.437f,1.77f,z+k*.113f),.037f,1.34f,.104f,j%3==0?plank:wood);
        }
        var hinge=T(1.523f,2.642f,0);
        Bar(hinge-Z*2.823f,hinge+Z*2.823f,.069f,bronze,12);
        var nose=hinge+X*1.446f-Y*.236f;
        Beam(hinge,nose,5.65f,.086f,green);
        foreach(int s in sides){
            var a=hinge+Z*s*2.72f;var b=nose+Z*s*2.72f;
            Beam(a,b,.067f,.104f,bronze);
            Beam(a-Y*1.01f,b,.059f,.057f,jDark);
            foreach(var p in new[]{a,a-Y*1.01f,b})Bar(p-Z*.09f,p+Z*.09f,.062f,jGold);
            Beam(a-Y*.12f,a-Y*.66f-X*.46f,.051f,.042f,jDark);
        }
        Beam(nose-Z*2.846f,nose+Z*2.846f,.125f,.14f,jLight);
        for(int j=-1;j<=1;j++){
            var p=T(-1.19f,1.368f+j*.39f,0);
            Block(p,.52f,.066f,5.49f,wood);
            Beam(p+X*.262f-Z*2.7f,p+X*.262f+Z*2.7f,.036f,.049f,jGold);
        }
        for(int j=-3;j<=3;j++)Block(T(1.51f,.117f,j*.817f),.127f,.187f,.766f,jDark);
        GillPart("Hatches",0);
        // Glazed tableware, nested steamers, sauce bottles, pot handles and the cook's rail.
        void Bowl(Vector3 p,float r,Color c){
            Drum(p,p+Y*r*.18f,r*.49f,r*.48f,c,12);
            Drum(p+Y*r*.18f,p+Y*r*.63f,r*.48f,r*.91f,c,14,false);
            Drum(p+Y*r*.63f,p+Y*r*.73f,r*.91f,r*.96f,jInk,14,false);
            Drum(p+Y*r*.73f,p+Y*r*.9f,r*.96f,r,c,14,false);
            Drum(p+Y*r*.9f,p+Y*r*.87f,r,r*.922f,jInk,14,false);
            Drum(p+Y*r*.87f,p+Y*r*.38f,r*.922f,r*.47f,c,14,false);
            Drum(p+Y*r*.31f,p+Y*r*.39f,r*.52f,r*.48f,c,14);
        }
        void Jar(Vector3 p,float r,float h,Color color){
            Drum(p,p+Y*h*.72f,r*.87f,r,color,10);
            Drum(p+Y*h*.72f,p+Y*h*.89f,r,r*.47f,color,10);
            Drum(p+Y*h*.89f,p+Y*h,r*.49f,r*.49f,bronze,10);
            Drum(p+Y*h,p+Y*h*1.12f,r*.55f,r*.52f,jGold,10);
            Drum(p+Y*h*.23f,p+Y*h*.53f,r*.975f,r*.995f,bone,10,false);
        }
        void Pot(Vector3 p,float r,float h){
            Drum(p,p+Y*.067f,r*.76f,r,jBrass,20);
            Drum(p+Y*.067f,p+Y*h,r,r*.92f,jBrass,20,false);
            Drum(p+Y*h,p+Y*(h+.023f),r,r*.974f,jGold,20);
            Drum(p+Y*(h+.023f),p+Y*(h+.074f),r*.947f,r*.2f,jBrass,20);
            Bar(p+Y*(h+.076f),p+Y*(h+.115f),.035f,gun);
            foreach(int s in sides){
                var a=p+Z*s*r+Y*h*.81f;
                Bar(a-Z*s*.028f,a+Z*s*.11f,.021f,jDark);
                Bar(a+Z*s*.11f-X*.059f,a+Z*s*.11f+X*.059f,.024f,wood);
            }
        }
        for(int k=0;k<5;k++){
            float z=-2.32f+k*.36f;
            for(int j=0;j<3+(k%3);j++)Bowl(T(-1.174f,1.402f+j*.042f,z),.144f,jWhite);
            for(int j=0;j<3;j++)Jar(T(-1.18f,1.791f,z+j*.108f),.053f,.19f+.05f*Sin(k+j),j%2==1?jGreen:jRed);
        }
        for(int j=0;j<5;j++)Jar(T(1.274f,1.05f,-2.53f+.138f*j),.061f,.184f+.048f*Cos(j*3),j%2==0?jRed:jGreen);

        for(int j=0;j<4;j++){
            var b=T(1.089f,1.05f+j*.12f,-1.489f);
            Drum(b,b+Y*.112f,.283f,.283f,H("CA8747"),22);
            Drum(b+Y*.088f,b+Y*.119f,.294f,.294f,hempL,22);
            for(int n=0;n<8;n++)Block(b+X*(n-3.5f)*.05f+Y*.117f,.037f,.011f,.36f,plank);
        }
        Pot(T(.98f,1.05f,-.421f),.283f,.367f);Pot(T(1.06f,1.05f,.398f),.195f,.241f);
        Pot(T(-1.166f,1.066f,1.98f),.206f,.232f);
        Bar(T(.689f,2.36f,-2.63f),T(.689f,2.36f,2.63f),.019f,jBrass);
        foreach(int s in sides)Beam(T(.689f,2.36f,2.61f*s),T(.689f,2.76f,2.61f*s),.023f,.025f,jDark);
        for(int j=0;j<6;j++){
            var q=T(.689f,2.36f,-2.29f+j*.378f);
            var b=q-Y*(.432f+.144f*Sin(j*2.1f));
            Beam(q,b,.039f,.033f,jDark);
            var axis=(X+Z*Sin(j*2.71f)*.67f).normalized;
            Drum(b-axis*.048f,b+axis*.042f,.181f,.149f,jBrass,16);
            Drum(b-axis*.051f,b-axis*.025f,.194f,.184f,jGold,16);
        }
        for(int j=0;j<3;j++)Bowl(T(1.06f,1.053f+j*.053f,1.26f),.151f,jWhite);
        for(int j=0;j<3;j++)Bowl(T(1.066f,1.055f+j*.057f,1.62f),.157f,jWhite);
        GillPart("White bowls and steamers",2);
        void Stool(Vector3 p,Color c){
            Block(p+Y*.433f,.334f,.063f,.334f,c);
            foreach(int v in sides)foreach(int t in sides){
                Beam(p+(X*v+Z*t)*.193f,p+(X*v+Z*t)*.136f+Y*.415f,.051f,.046f,c);
                Beam(p+X*v*.163f+Z*t*.16f+Y*.161f,p+X*v*.165f+Y*.161f,.024f,.035f,c);
            }
        }
        foreach(var pos in new[]{GM(-45.02f,-4.4f),GM(-45.1f,.66f),GM(-45.17f,9.68f)}){
            Block(pos+Y*.757f,.976f,.084f,1.203f,H("32756A"));
            foreach(int t in sides){
                var q=pos+Z*t*.491f;
                foreach(int v in sides)Beam(q+X*v*.418f,q-X*v*.371f+Y*.726f,.046f,.043f,jDark);
                Bar(q-Z*.047f+Y*.384f,q+Z*.047f+Y*.384f,.041f,gilt);
                Stool(pos+Z*.914f*t,jRed);
            }
            var top=pos+Y*.803f;
            Bowl(top+Z*.318f+X*.047f,.142f,jWhite);
            Bowl(top-Z*.309f,.132f,jWhite);
            Drum(top+Z*.318f+X*.047f+Y*.089f,top+Z*.318f+X*.047f+Y*.105f,.102f,.12f,bronze,12);
            foreach(int t in sides)Bar(top-X*.307f-Z*.439f+Y*.016f,top-X*(.29f+t*.027f)-Z*.103f+Y*.018f,.009f,wood,6);
            var cup=top+X*.273f;
            Drum(cup,cup+Y*.157f,.051f,.061f,jBrass,10);
            for(int j=-3;j<=3;j++)Bar(cup+X*.012f*j,cup+X*.025f*j+Y*(.349f+.023f*Sin(j))+Z*.021f*Cos(j*2),.008f,plank,5);
            Jar(top+X*.296f+Z*.201f,.066f,.155f,jRed);
            var lampPos=pos+Y*1.025f-X*.295f;
            Drum(lampPos-Y*.227f,lampPos-Y*.115f,.099f,.056f,jDark,10);
            GillLamp(lampPos,.092f);
            GillBlock("Table",pos+Y*.38f,.966f,.77f,1.18f);
        }
        GillPart("Late dinner",0);
        routes.Add(("Behind the hatch",new[]{GM(-43,-10),GM(-49.8f,-10),T(0,.175f,-2.86f),T(0,.175f,2.864f),GM(-49.8f,-1.3f)}));
        routes.Add(("By the tables",new[]{GM(-43,-9),GM(-46.66f,-8),GM(-46.66f,-3),GM(-45.08f,-2),GM(-43,-2)}));
    }
 }
}
