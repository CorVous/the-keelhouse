using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    void WkLamp(Vector3 p,float s,int j){
        Vector3 A(float h)=>p+Y*h*s;
        Color tint=j%3==0?H("FFAE48"):j%3==1?H("FBE4AF"):H("E77D2E");
        WetTag(0);
        Drum(A(-.51f),A(-.2f),s*.11f,s*.315f,tint,10);
        Drum(A(-.2f),A(.23f),s*.315f,s*.293f,Shade(tint,1.15f),10);
        Drum(A(.23f),A(.43f),s*.293f,s*.13f,tint,10);
        WetTag(6);
        Drum(A(.31f),A(.54f),s*.317f,s*.059f,bronze,10);
        Drum(A(-.55f),A(-.44f),s*.105f,s*.15f,iron,10);
        foreach(float v in new[]{-.2f,.23f})RingAt(A(v),.316f*s,.019f*s,brass,10);
        for(int k=0;k<5;k++){
            var d=Horiz(k*1.257f)*s;
            Bar(A(-.49f)+d*.13f,A(-.2f)+d*.324f,s*.015f,bronze,4);
            Bar(A(-.2f)+d*.324f,A(.23f)+d*.304f,s*.015f,bronze,4);
        }
    }
    void WkTrade(int i){
        float w=wkLen[i],d=wkDepth[i];
        Vector3 V(float x,float y,float z)=>WkPoint(i,x,y,z);
        var straw=H("D8AD55");var pith=H("F2DCAC");
        void Stook(Vector3 foot,float h,float r){
            for(int k=0;k<17;k++){
                var u=Horiz(2.4f*k);var b=foot+u*r*R(.39f,1);var m=foot+Y*h*.49f+u*r*.42f;
                var top=foot+u*r*R(.48f,.94f)+Y*h*R(.86f,1.03f);
                var c=Shade(k%3==0?H("918236"):straw,R(.68f,1.19f));
                Bar(b,m,.079f*r+.008f,c,5);Drum(m,top,.079f*r+.008f,.024f,c,5,false);
                var v=Vector3.Cross(Y,u)*.085f;Face(top-v,top+v,top+Y*r*.77f+u*r*.44f,top+Y*r*.8f+u*r*.27f,pith);
            }
            RingAt(foot+Y*h*.49f,r*.49f,.039f,wetRope,13);
            RingAt(foot+Y*h*.51f,r*.51f,.027f,srTeal,13);
        }
        void Spool(Vector3 p,float r,float h,Color col){
            Drum(p,p+Y*h,r*.84f,r*.87f,col,12);
            foreach(float y in new[]{0,h})Bar(p+Y*y,p+Y*(y+.028f),r,wood,12);
            Bar(p+Y*h,p+Y*(h+.094f),r*.26f,srTeal,8);
            for(int j=1;j<=4;j++)RingAt(p+Y*(h*j/5),r*.84f,.011f,Shade(col,.69f),10);
        }
        if(i==0){
            for(int j=0;j<11;j++)Stook(V(1.36f+(j%6)*1.57f,0,j<6?4.56f:3.06f),R(2,4.63f),R(.51f,.74f));
            foreach(float x in new[]{1.16f,9.88f}){
                Bar(V(x,0,2.27f),V(x,6,2.27f),.117f,srDark);
                Beam(V(x,4.46f,2.27f),V(x,5.71f,5.37f),.146f,.16f,wood);
            }
            WetCord(V(1.16f,5.79f,2.27f),V(9.88f,5.79f,2.27f),.77f,.033f,wetRope);
            for(int k=0;k<9;k++){
                float t=(k+.5f)/9;var a=V(1.16f+8.72f*t,5.79f-.77f*4*t*(1-t),2.27f);
                Face(a-X*.24f,a+X*.24f,a-Y*.83f,a-Y*.83f,k%2==0?srCloth:srRed);
            }
        }else if(i==1){
            WorkTable(V(4.57f,0,3.35f),6.51f,1.68f,.91f,wood);
            for(int j=0;j<3;j++){
                var q=V(2.17f+2.18f*j,.91f,3.24f);
                Block(q+Y*.073f,1.37f,.146f,.43f,srTeal);
                for(int k=0;k<14;k++)Drum(q+X*(k*.085f-.553f)+Y*.14f,q+X*(k*.085f-.553f)+Y*.53f,.021f,.006f,brass,5);
                for(int k=0;k<11;k++){
                    var a=q+X*R(-.52f,.51f)+Y*.21f;
                    var b=a-Z*wkTurn[i]*.79f-Y*.18f;
                    Bar(a,b,.012f,pith,4);Bar(b,b-Y*R(.26f,.75f),.012f,pith,4);
                }
                Stook(V(1.91f+2.09f*j,0,5.5f),2.41f,.63f);
            }
            for(int j=0;j<5;j++)Spool(V(8.54f,0,2.87f+.72f*j),.33f,.6f,straw);
        }else if(i==2){
            for(int r=0;r<2;r++)for(int j=0;j<4;j++){
                float x=1.12f+3.45f*j,z=2.71f+r*1.93f,h=2.35f+r*1.66f+Sin(2*j)*.34f;
                foreach(float a in new[]{x,x+3.16f})foreach(float b in new[]{-.37f,.37f})
                    Bar(V(a,0,z+b),V(a,h+.22f,z),.057f,srDark,7);
                Bar(V(x-.12f,h,z),V(x+3.28f,h,z),.081f,srDark);
                for(int k=0;k<16;k++){
                    var p=V(x+.19f+.182f*k,h+.084f,z);var s=X*.074f;
                    var q=p-Z*wkTurn[i]*.127f-Y*.26f;var t=q-Y*R(.76f,h-.66f)+X*.091f;
                    var col=Shade((k+j)%4==0?straw:pith,R(.74f,1.17f));
                    Face(p-s,p+s,q+s,q-s,col);Face(q-s,q+s,t+s*.7f,t-s,col);
                    Face(t-s,t+s*.7f,t+s-Y*.35f,t-Y*.45f,Shade(col,.89f));
                }
            }
        }else if(i==3){
            // Octagonal hank reel, its axle resting on two trestles. Threads run to the bobbins.
            float z=4.47f;
            for(int j=0;j<2;j++){
                float x=4.17f+j*6.19f;var p=V(x,2.09f,z);float radius=1.64f-.43f*j;
                Vector3 Rim(int k,float v)=>p+X*(radius*Cos(k*PI/4))+Y*(radius*Sin(k*PI/4))+Z*v;
                Bar(p-Z*1.59f,p+Z*1.59f,.108f,iron);
                foreach(int t in sides){
                    var q=p+Z*t*1.26f;
                    foreach(int s in sides)Beam(q+X*s*.85f-Y*2.09f,q,.18f,.18f,srDark);
                    Bar(q-Z*.15f,q+Z*.15f,.195f,bronze);
                    for(int k=0;k<8;k++)Beam(p+Z*t*.81f,Rim(k,t*.81f),.077f,.1f,wood);
                }
                for(int k=0;k<8;k++){
                    Bar(Rim(k,-.97f),Rim(k,.97f),.083f,wood);
                    for(int b=0;b<12;b++)Beam(Rim(k,b*.116f-.67f),Rim(k+1,b*.116f-.67f),.084f,.077f,b%4==0?straw:pith);
                }
                for(int k=0;k<4;k++)Spool(V(x-1.26f+.82f*k,0,6.65f),.32f,.87f,pith);
            }
        }else if(i==4){
            foreach(float x in new[]{2.53f,5.88f,9.03f}){
                var p=V(x,0,3.86f);Drum(p,p+Y*.51f,.94f,.85f,iron,16);
                Drum(p+Y*.47f,p+Y*1.27f,.75f,1.03f,bronze,20,false);
                RingAt(p+Y*1.26f,1.019f,.051f,gilt,20);
                Drum(p+Y*.92f,p+Y*1.16f,.94f,.98f,H("C48031"),20);
                foreach(int a in sides)Bar(p+Z*a*1.28f,p+Z*a*1.28f+Y*3.27f,.065f,srDark);
                Beam(p-Z*1.4f+Y*3.24f,p+Z*1.4f+Y*3.24f,.11f,.11f,wood);
                for(int k=0;k<10;k++){
                    var q=p+Y*3.22f+Z*(k*.148f-.67f);float l=x<4?1.52f:x<8?2.09f:1.08f;
                    Bar(q,q-Y*l,.018f,pith,5);Drum(q-Y*.67f,q-Y*l,.051f,.069f,srCloth,8);
                }
            }
        }else{
            for(int j=0;j<3;j++){
                float z=3.18f+2.23f*j;
                float x=j==1?11.8f:6.32f;
                WorkTable(V(x,0,z),9.5f,1.44f,.85f,srDark);
                for(int k=0;k<11;k++){
                    var p=V(x-4.14f+k*.801f,.85f,z);
                    if(j==0&&k%3==0){Stoneware(p,.22f,glaze,true);continue;}
                    float size=R(.41f,.81f);WkLamp(p+Y*(.55f*size),size,j+k);
                    Spool(p+Z*.434f,.107f,.16f,straw);
                }
            }
            // The testing block grips a strip of pith with a counterbalanced jaw.
            for(int j=0;j<3;j++){
                var origin=V(12.23f+j*1.33f,.848f,3.23f);
                if(j==0)WorkTable(V(13.56f,0,3.23f),3.84f,1.24f,.85f,wood);
                Drum(origin,origin+Y*.068f,.17f,.141f,wood,12);
                RingAt(origin+Y*.036f,.16f,.013f,brass,14);
                var joint=origin+Y*.43f;
                Bar(origin+Y*.068f,joint+Y*.103f,.019f,iron,7);
                Bar(joint-X*.076f,joint+X*.076f,.027f,brass,8);
                var tip=joint+X*.048f+Y*.096f;
                Beam(tip,joint-X*.127f-Y*.169f,.023f,.035f,iron);
                Drum(joint-X*.127f-Y*.169f,joint-X*.17f-Y*.24f,.051f,.062f,bronze,10);
                Bar(tip-X*.12f-Y*.101f,tip+X*.184f+Y*.139f,.011f,pith,7);
                for(int k=0;k<5;k++){
                    var a=origin+Z*(.24f+.037f*k);
                    Bar(a-X*.31f,a+X*.32f,.014f,straw,5);
                }
            }
            WorkTable(V(16.91f,0,7.17f),2.21f,.76f,.48f,wood);
            Stoneware(V(16.34f,.49f,7.17f),.129f,glaze,false);
            Lantern(V(17.42f,.682f,7.17f),false);
        }
        SrPart("Wick craft "+i,0,true);
    }

 }
}
