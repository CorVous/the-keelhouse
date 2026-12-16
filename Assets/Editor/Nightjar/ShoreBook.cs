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
    static Vector3 LedgerSea(float x,float z,float h=0)=>Atoll(2.03f+x,4.43f+.887f*z-.462f*h,well+.87f+.462f*z+.887f*h);
    void VisitorsBook(){
        for(int i=-14;i<14;i++){
            if(i>=-4&&i<4)continue;
            var p=GlassBay(i)-Z*.53f;var q=GlassBay(i+1)-Z*.53f;
            for(int k=0;k<4;k++)Beam(p+Y*.454f+Z*(.162f*k-.25f),q+Y*.454f+Z*(.162f*k-.25f),.156f,.091f,H("9B542D"));
            Beam(p+Y*.68f+Z*.32f,q+Y*.68f+Z*.32f,.12f,.409f,wineSea);
        }
        foreach(int s in sides){
            var p=Atoll(3.63f*s,5.12f);
            Block(p+Y*.225f,.72f,.45f,2.86f,wineSea);
            Block(p+Y*.63f+X*s*.31f,.11f,.55f,2.87f,H("995633"));
            for(int j=-1;j<=1;j++)Block(p+Y*.47f+Z*j*.927f,.72f,.074f,.918f,H("A96936"));
        }
        for(int i=0;i<9;i++){
            Beam(LedgerSea(-.901f,(i-4)*.106f),LedgerSea(.901f,(i-4)*.106f),.108f,.083f,H("944D2D"));
        }
        foreach(int s in sides)foreach(int k in sides){
            var a=Atoll(2.03f+s*.69f,4.43f+.298f*k);
            Beam(a,LedgerSea(.69f*s,.336f*k),.117f,.119f,wineSea);
        }
        Block(Atoll(2.03f,4.42f,well+.49f),1.49f,.39f,.71f,H("753D24"));
        ShorePart("Cherry seats and desk",0,true);
        for(int i=-14;i<=14;i++){
            if(Abs(i)<4)continue;
            var p=GlassBay(i)-Z*.53f;
            Beam(p,p+Y*.45f,.15f,.15f,verdSea);Beam(p+Y*.079f,p+Y*.436f-Z*.25f,.061f,.074f,bronze);
        }
        foreach(int s in sides){
            Beam(LedgerSea(s*.922f,-.466f),LedgerSea(s*.922f,.465f),.063f,.14f,bronze);
            Beam(LedgerSea(-.94f,s*.466f),LedgerSea(.94f,s*.466f),.054f,.14f,bronze);
        }
        void Lantern(Vector3 p,float r){
            Drum(p,p+Y*.05f,r,r*.74f,bronze,14);
            Bar(p+Y*.05f,p+Y*.219f,r*.69f,new Color(1,.67f,.3f,.03f),12);
            for(int j=0;j<6;j++){
                var v=p+Rad(j*PI/3)*r*.79f;
                Bar(v+Y*.041f,v+Y*.24f,.006f,inkSea,6);
            }
            Drum(p+Y*.22f,p+Y*.273f,r*1.07f,r*.52f,bronze);
            Bar(p+Y*.272f,p+Y*.319f,r*.39f,gun);
            for(int j=0;j<9;j++){
                Vector3 L(int k)=>p+Y*(.298f+.114f*Sin(k*PI/9))+X*(.108f*Cos(k*PI/9));
                Bar(L(j),L(j+1),.007f,gilt,6);
            }
        }
        var mount=Atoll(2.74f,4.94f,well+1.121f);Block(mount-Y*.037f,.391f,.083f,.324f,verdSea);
        Lantern(mount,.127f);
        for(int j=-4;j<=4;j++){
            var p=Atoll(12*j,-5.22f,Strand(12*j)+2.02f);
            Beam(p-Z*.59f,p+Z*.18f,.32f,.079f,bronze);
            Lantern(p,.145f);
        }
        for(int j=-12;j<=12;j+=8){
            var p=GlassBay(j,well+2.43f)-Z*.35f;
            Beam(p+Z*.35f,p-Z*.18f,.33f,.074f,bronze);
            Lantern(p,.15f);
        }
        for(int i=0;i<14;i++){
            var v=Atoll(-6+i*.107f,-5.56f,well+1.47f);var w=v+Y*.44f;
            Bar(v,w,.027f,bronze);
        }
        ShorePart("Lanterns and brackets",1);
        for(int i=0;i<3;i++){
            float x=(i-1)*.513f;
            Vector3 Q(float a,float b,float h=.058f)=>LedgerSea(x+a,b,h);
            Face(Q(-.233f,-.382f),Q(-.233f,.06f),Q(.233f,.06f),Q(.233f,-.382f),H("E9CC97"));
            for(int j=0;j<6;j++){
                float y=-.343f+.021f*j;
                Beam(Q(-.188f,y,.061f),Q(-.05f+.11f*Sin(j+i),y,.061f),.004f,.002f,H("75402A"));
            }
            for(int form=0;form<2;form++){
                float scale=form==0?.09f:.066f,offset=form==0?.274f:-.064f;
                Vector3 Tray(float u,float z,float h)=>Q(u*scale,offset-z*scale,h+(form==0?.071f:.062f));
                for(int j=-20;j<20;j++){
                    Vector3 Rim(int k,int side,float h){
                        float u=Abs(k/20f);return Tray(k*.121f,side<0?DiscFront(u):DiscBack(u),h);
                    }
                    Color c=form==0?seaIvory:H("995E3F");
                    float thick=form==0?.021f:.002f;
                    Face(Rim(j,-1,thick),Rim(j+1,-1,thick),Rim(j+1,1,thick),Rim(j,1,thick),c);
                    foreach(int sign in sides)Face(Rim(j,sign,0),Rim(j+1,sign,0),Rim(j+1,sign,thick),Rim(j,sign,thick),goldM);
                }
                Bar(Tray(0,.97f,.003f),Tray(.22f,2.07f,.003f),form==0?.006f:.002f,seaIvory);
                foreach(int sign in sides)Bar(Tray(sign*.45f,-.75f,.007f),Tray(sign*.51f,-1.16f,.007f),scale*.067f,seaIvory);
                for(int j=0;j<spotChart.Length;j++){
                    var d=spotChart[j];
                    if(i==0)d=new Vector2(.84f*Cos(j*1.7f),.06f+.11f*(j%3));
                    if(i==2)d=new Vector2((j-4)*.157f,.3f+.29f*Sin(j*.71f));
                    Bar(Tray(d.x,d.y,form==0?.021f:.002f),Tray(d.x,d.y,form==0?.023f:.003f),scale*(j%3==0?.087f:.052f),inkSea,8);
                }
            }
        }
        var pen=LedgerSea(.134f,-.31f,.079f);
        Bar(pen,pen+.264f*X,.012f,sunSea);Drum(pen-.042f*X,pen,.002f,.012f,inkSea,8);
        ShorePart("Three visitors",9);
        routes.Add(("Identify the ray",new[]{Atoll(1,1),Atoll(2.03f,3.41f)}));
    }
 }
}
