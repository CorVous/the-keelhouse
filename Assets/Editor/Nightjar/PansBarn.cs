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
    void SaltBarn(){
        // A north-facing salorge with a vented ridge. The short end posts stop at the tie.
        const float l=-6.3f,r=5.7f;
        foreach(float z in new[]{-5.5f,-2.34f,.83f,4}){
            foreach(float x in new[]{l,r}){
                Block(SB(x,z,2.08f),.284f,4.16f,.326f,tarSalt);
                Block(SB(x,z,.22f),.34f,.44f,.38f,slipBlue);
                Beam(SB(x,z,2.71f),SB(Lerp(x,-.3f,.24f),z,4),.218f,.196f,wood);
                Beam(SB(x,z,4.04f),SB(-.3f,z,6.7f),.262f,.28f,wood);
                Beam(SB(Lerp(x,-.3f,.56f),z,4.04f),SB(Lerp(x,-.3f,.23f),z,4.69f),.148f,.16f,dryOak);
            }
            Beam(SB(l-.1f,z,4),SB(r+.1f,z,4),.237f,.312f,wood);
            Block(SB(-.3f,z,5.33f),.22f,2.95f,.23f,tarSalt);
        }
        foreach(float x in new[]{-3.47f,4.36f,-2.28f,.28f}){
            float z=x==-3.47f||x==4.36f?4:-5.5f;
            Block(SB(x,z,2),.249f,4,.293f,wood);
            Beam(SB(x,z,2.69f),SB(x+Sign(x)*1.41f,z,4),.195f,.236f,dryOak);
        }
        foreach(int s in sides){
            float x=-.3f+s*6;
            for(int j=0;j<40;j++){
                float z=-5.5f+(j+.5f)*.2375f;
                bool door=s>0&&j>1&&j<12;
                bool slot=door||(j>2&&j<12)||(s<0&&j>16&&j<25);
                float h=slot?1.17f:4.06f;
                if(!door)Block(SB(x,z,h*.5f),.138f,h,.235f,Color.Lerp(wood,tarSalt,Flake(.14f,.93f)));
                if(slot)Block(SB(x,z,3.45f),.14f,1.21f,.234f,tarSalt);
                if(!door&&(!slot||j%3==0))Block(SB(x+s*.087f,z-.11f,2.01f),.062f,4,.044f,wood);
            }
            for(int j=0;j<50;j++){
                float u=l+(j+.5f)*.24f;
                float bottom=s<0?(u>-2.27f&&u<.3f?2.85f:0):(u>-3.48f&&u<4.36f?3.86f:0);
                float top=6.72f-Abs(u+.3f)*.442f;
                if(top>5.91f)top=5.91f;
                Block(SB(u,s<0?-5.5f:4,(top+bottom)*.5f),.234f,top-bottom,.138f,Color.Lerp(wood,tarSalt,Flake(.22f,.99f)));
            }
            Beam(SB(x,s==1?-2.6f:-5.75f,1.12f),SB(x,4.28f,1.12f),.255f,.127f,dryOak);
            for(int j=0;j<5;j++){
                float q=.14f+j*1.47f;
                Beam(SB(-.3f+s*q,-6,6.72f-q*.443f),SB(-.3f+s*q,4.6f,6.72f-q*.443f),.168f,.216f,wood);
            }
        }
        Block(SB(-1,-5.5f,2.84f),2.84f,.215f,.253f,dryOak);
        foreach(float z in new[]{-5.05f,-2.62f}){
            Block(SB(r,z,1.422f),.331f,2.85f,.126f,ox);
            Block(SB(r,z,.21f),.35f,.42f,.167f,bronze);
        }
        Block(SB(r,-3.84f,2.846f),.35f,.187f,2.59f,ox);
        // Sliding shutter on a continuous iron runway.
        foreach(float x in new[]{-4.78f,5.01f}){
            float w=x<0?2.67f:1.29f;
            Block(SB(x,4.21f,1.87f),w,3.65f,.157f,ox);
            for(int i=0;i<7;i++)Block(SB(x+w*((i+.5f)/7-.5f),4.302f,1.87f),.028f,3.64f,.039f,wood);
            foreach(float y in new[]{.33f,3.37f})Block(SB(x,4.34f,y),w,.133f,.099f,tarSalt);
            Beam(SB(x-w*.46f,4.34f,.33f),SB(x+w*.46f,4.34f,3.37f),.11f,.122f,wood);
        }
        PanPart("Coopered frame",0,true);
        foreach(int s in sides){
            Vector3 Roof(float d,float z,float h=0)=>SB(-.3f+d*s,z,6.916f-.443f*d+h);
            // Open strips between two purlins with standing curbs and glazed lights.
            void Skin(float lo,float hi,float from,float to){
                Beam(Roof(lo,(from+to)*.5f),Roof(hi,(from+to)*.5f),to-from,.14f,deep);
            }
            float start=s>0?-2.13f:-5.19f,end=s>0?3.81f:.72f;
            Skin(.01f,6.94f,-6.42f,start);Skin(.01f,6.94f,end,4.91f);
            Skin(.01f,.49f,start,end);Skin(3.04f,6.94f,start,end);
            foreach(float k in new[]{.49f,3.04f})
                Beam(Roof(k,start,.08f),Roof(k,end,.08f),.113f,.214f,bronze);
            foreach(float z in new[]{start,end})Beam(Roof(.49f,z,.08f),Roof(3.04f,z,.08f),.127f,.213f,bronze);
            for(int j=0;j<=23;j++){
                float z=-6.4f+j*.49f;
                Beam(Roof(.01f,z,.08f),Roof(6.94f,z,.08f),.035f,.087f,slipBlue);
            }
            Beam(Roof(6.93f,-6.44f),Roof(6.93f,4.91f),.229f,.26f,copper);
            for(int i=0;i<4;i++)Block(SB(-.3f,s<0?-5.5f:4,5.912f+i*.16f),3.68f-.77f*i,.076f,.24f,bronze);
        }
        Bar(SB(-.3f,-6.59f,6.98f),SB(-.3f,5.05f,6.98f),.174f,bronze,10);
        Block(SB(-.3f,4.265f,3.854f),12.56f,.117f,.166f,gun);
        foreach(float x in new[]{-5.7f,-3.78f,4.58f,5.42f}){
            Block(SB(x,4.385f,3.689f),.145f,.669f,.066f,gun);
            Bar(SB(x,4.26f,4),SB(x,4.44f,4),.11f,bronze,12);
        }
        PanPart("Seamed copper",1,true);
        foreach(int s in sides){
            Vector3 Glass(float a,float z)=>SB(-.3f+s*a,z,7.001f-.443f*a);
            float lo=s>0?-2.13f:-5.19f,hi=s>0?3.81f:.72f;
            Face(Glass(.49f,lo),Glass(.49f,hi),Glass(3.04f,hi),Glass(3.04f,lo),milk);
        }
        PanPart("Rooflights",5,true);
        // Tank inside the planked opening. A glass south wall overlooks the inspection walk.
        foreach(int s in sides){
            Block(SB(3.1f+s*1.16f,1.75f,-.72f),.12f,1.66f,2.5f,glaze);
            Block(SB(3.1f+s*1.22f,1.75f,.057f),.217f,.166f,2.71f,bone);
            Block(SB(3.1f,1.75f+s*1.25f,.057f),2.33f,.166f,.217f,bone);
            foreach(int t in sides){
                var p=SB(3.1f+s*1.234f,1.75f+t*1.25f,.099f);
                Bar(p,p+Y*.742f,.034f,bronze);
                Bar(p+Y*.714f,p+Y*.777f,.059f,gilt);
                if(t==1)Bar(p+Y*.74f,p+Y*.74f-Z*2.5f,.031f,bronze);
                if(s==1)Bar(p+Y*.74f,p+Y*.74f-X*2.468f,.031f,bronze);
            }
        }
        Block(SB(3.1f,2.94f,-.73f),2.26f,1.69f,.12f,slipBlue);
        Block(SB(3.1f,1.75f,-1.558f),2.44f,.132f,2.5f,ox);
        Block(SB(3.1f,.486f,-.091f),2.46f,.431f,.114f,glaze);
        PanPart("Enamel bath",4,true);
        var a=SB(2,.507f,-.16f);var b=a+X*2.2f;
        Face(a,a+Z*2.38f,b+Z*2.38f,b,shellRose);
        Face(a,b,b-Y*1.34f,a-Y*1.34f,shellRose);
        PanPart("Mother liquor",5,true);
        routes.Add(("Open doors",new[]{SB(0,6),SB(0,2),SB(0,-1),SB(-1,-4),SB(-1,-6)}));
        routes.Add(("Crank",new[]{SB(0,2),SB(.11f,.11f),SB(1.23f,.11f),SB(1.23f,.88f)}));
        routes.Add(("Sluice door",new[]{SB(1,-1.47f),SB(4.21f,-1.47f),SB(4.21f,-3.95f),SB(7.5f,-4),SB(9,-4)}));
        routes.Add(("East eave",new[]{SB(0,5.94f),SB(7.31f,5.94f),SB(7.31f,-4)}));
        routes.Add(("West eave",new[]{SB(0,5.94f),SB(-7.68f,5.94f),SB(-7.68f,-6.67f),SB(-1,-6.67f)}));
    }
 }
}
