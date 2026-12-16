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
    static Vector3 hubT=>TW(0,88,-16);
    void ForeheadT(){
        float hh=Spring(3010),rh=Height(3010),width=Width(3010);
        // Fit the cladding to the actual 44 chords, including the truncated springing at the lintel.
        for(int i=0;i<44;i++){
            var a=Roof(3010,i*PI/44)+Z*30.57f;var b=Roof(3010,(i+1)*PI/44)+Z*30.57f;
            Face(a,b,P(b.x,hh-23,b.z),P(a.x,hh-23,a.z),Shade(ivoryT,.91f+.085f*Sin(i*21)));
        }
        DialPart("Limestone voussoirs",2);
        for(int i=0;i<44;i++){
            var a=Roof(3010,i*PI/44)+Z*32.64f;var b=Roof(3010,(i+1)*PI/44)+Z*32.64f;
            Beam(a,b,9,7,metalT);Beam(a-Y*7,b-Y*7,3.62f,2,bronze);
            if(i%2==0)Bar(a-Z*3,a+Z*6,3.15f,gilt);
        }
        for(int ix=-8;ix<=8;ix++){
            float x=ix*64;
            float h=hh+rh*Sqrt(1-Pow(x*(1-(1-Cos(1.27f))*.184f)/width,2))-5;
            var foot=P(530+x,233,3044);
            Vector3 Rib(float u)=>foot+P(-x*(1-Cos(u*1.27f))*.184f,(h-233)*u,0);
            for(int j=1;j<=8;j++){
                var a=Rib((j-1)/8f);var b=Rib(j/8f);
                Beam(a,b,6,6.4f,metalT);Beam(a+Z*3,b+Z*3,1.54f,1.49f,pearl);
                Bar(b,b+Z*4.62f,.89f,bronze);
            }
            Block(foot+Y*4,14,10,8,gun);
            Block(foot+Y*9,15,2.1f,9,ochreT);
        }
        // Lintel vents, crane rails and cleanout plates.
        Box(530,204,3077,1170,43,2,coalT);
        for(int j=-26;j<=26;j++){
            float x=530+22*j;
            Box(x,193,3079,21.7f,29.7f,2,j%7==0?metalT:enamelT);
            for(int k=0;k<4;k++)Box(x,211+3.9f*k,3079,20,1.29f,3,bronze);
            Box(x-10.58f,212,3080,1.45f,41,4,metalT);
            foreach(int s in sides)Bar(P(x+8*s,183,3079),P(x+8*s,183,3081),.72f,brass);
        }
        foreach(float y in new[]{176,207,229})Box(530,y,3081,1175,2.61f,4,y==229?ochreT:gun);
        DialPart("Rain ribs and vents",1);
        var p=hubT-44*Z;
        for(int j=0;j<72;j++){
            var a=SweepT(-90+2.5f*j);var b=SweepT(-87.5f+2.5f*j);
            Face(p,p+a*198,p+b*198,p,Shade(enamelT,.87f+.12f*Cos(j*.42f)));
            Beam(p+a*196,p+b*196,15,4,coalT);
        }
        // Behind the dial the stone openings are spanned by cantilevered ribs.
        for(int i=-8;i<=8;i++){
            var a=p+SweepT(i*10.5f)*188;
            Beam(a-Z*12,a,4.6f,5.4f,gun);
        }
        SectorT(p+Z*3,199,14,6,gilt);
        SectorT(p+Z*6,200,2,4,bronze);SectorT(p+Z*5,185,2,4,ochreT);
        SectorT(p+Z*2,107,5.4f,4,gilt);
        SectorT(p+Z*2,150,1.35f,1.99f,metalT);
        for(int j=-44;j<=44;j++){
            var f=SweepT(j*2);
            Bar(p+f*192+5*Z,p+f*192+6.9f*Z,j%4==0?4.84f:3.01f,coalT,12);
        }
        for(int j=-30;j<=30;j++){
            var f=SweepT(j*2.8f);
            float w=j%5==0?2.6f:1.26f;
            Beam(p+f*(j%5==0?150:163)+Z*1.5f,p+f*178+Z*1.5f,w,w,ivoryT);
            if(j%5==0)Bar(p+f*104,p+f*104+Z*5.8f,2.5f,bronze);
        }
        DialPart("Tidal scale",1);
        Bar(p,p+Z*37,17,coalT,48);
        for(int j=0;j<4;j++)Bar(p+Z*(j*10),p+Z*(j*10+2.7f),21-j,gilt,48);
        // Keep the large actual pivot out of the passage behind the drive.
        Bar(TW(0,88,-29),hubT+Z*11,12.7f,metalT,40);
        Bar(hubT+Z*8,hubT+Z*12.4f,10,bronze,48);
        Bar(hubT+Z*11,hubT+Z*14,6,gilt,48);
        for(int j=0;j<20;j++){
            var a=hubT+SweepT(j*18)*11;
            Bar(a+Z*9,a+Z*11,1.06f,gilt,6);
        }
        DialPart("Kingpin",1,true);
        var boom=ChildAt(root,"Tide signal",hubT);
        Vector3 Stem(float y,int side,int face)=>P(side*Lerp(9.22f,1.21f,y/204),y,face*Lerp(4.2f,1.7f,y/204));
        foreach(int s in sides){
            foreach(int t in sides){
                Beam(Stem(0,s,t),Stem(204,s,t),2.15f,2.33f,t==1?redT:ox);
                for(int k=0;k<14;k++){
                    int u=k%2==0?1:-1;
                    if(s==1)Beam(Stem(14*k,u,t),Stem(14*(k+1),-u,t),1.14f,1.14f,ochreT);
                    if(t==1)Beam(Stem(14*k,s,u),Stem(14*(k+1),s,-u),.98f,.98f,bronze);
                }
            }
            Beam(P(s*7,-5,0),P(s*10,-48,0),3.45f,3.45f,gilt);
            Beam(P(s*7,-6,0),P(-s*9,-47,0),1.87f,1.87f,gun);
        }
        Drum(Y*171,Y*216,6.88f,.33f,ivoryT,8);
        Drum(-Y*39,-Y*73,10,13.4f,bronze,32);
        for(int j=0;j<4;j++){
            var a=-Y*(42+j*8);
            Bar(a,a-Y*5.9f,14.5f+j*.4f,j==1?redT:ochreT,36);
        }
        Drum(-Y*72,-Y*81,13.62f,3.8f,bronze,32);
        DialPart("Balanced hand",1,false,boom);
        boom.localRotation=Quaternion.AngleAxis(ReadingT(0),Z);
    }
    static float ReadingT(float t)=>-57*(.74f*Cos((30+t*15)*Deg2Rad)+.26f*Cos((60+t*7.5f)*Deg2Rad));
    void TideFeet(){
        // Cover the blunt piers with salt stone and timber rubbing strips. Open sluice slots remain open.
        for(int j=-6;j<=6;j++){
            float x=85*j;
            Vector3 A(float side,float h,float d)=>TW(x+side,h-150,d-3112);
            Block(A(0,106,3054),29.4f,132,2.66f,Shade(ivoryT,.96f+.05f*Sin(7*j)));
            foreach(int s in sides){
                Block(A(13.6f*s,106,3055),2.46f,133,3.8f,bone);
                Block(A(14.7f*s,112,2990),1.1f,126,125.8f,Shade(ivoryT,.71f));
                Block(A(11.2f*s,98,3056),.69f,111,1.65f,bronze);
            }
            for(int k=0;k<3;k++){
                var a=A(0,41.5f+k*60,3054);
                Block(a,32.7f,2.67f,9.67f,bronze);
                Block(a+Y*2,31.5f,1.6f,6.7f,gun);
            }
            Block(A(0,167.1f,3053.4f),37,12.3f,12.5f,metalT);
            Block(A(0,160,3056),33.1f,3.14f,9.31f,bronze);
            Block(A(0,157,3053.4f),31,2.8f,8,gun);
            var p=A(0,138,3060);
            Bar(p-11*X,p+11*X,5.04f,coalT,22);
            foreach(int t in sides){
                var a=p+X*(8*t);
                Bar(a-1*X,a+X,6.7f,bronze,24);
                Bar(a+X*t,a+X*t*3.81f,2.61f,gilt,24);
                Beam(a,a-Z*5+Y*19,2.8f,2.91f,gun);
                for(int k=0;k<3;k++){
                    var q=p+X*t*(2.4f+1.6f*k);
                    Bar(q-Z*4,q-Z*4-Y*44,.54f,coalT,6);
                    Bar(q-X*.54f,q+X*.54f,5.6f,ochreT,16);
                }
            }
            Block(A(0,79,3056.8f),17.35f,27,2.44f,enamelT);
            int m=(j+7);
            for(int k=0;k<4;k++){
                var a=A(0,70+6*k,3058.5f);
                Block(a,(m&(1<<k))==0?5:13,2.7f,1,ivoryT);
            }
        }
        DialPart("Screen winding drums",2);
        for(int j=-6;j<=6;j++){
            float x=85*j;
            Vector3 A(float side,float h,float d)=>P(530+x+side,h,d);
            // Tapered cutwater nose with a ladder, high-water band and protection at the waterline.
            Vector3[] Nose(float h,float w,float z)=>new[]{A(-w,h,3138),A(-w*.64f,h,z-4),A(-w*.41f,h,z),A(w*.41f,h,z),A(w*.64f,h,z-4),A(w,h,3138)};
            var low=Nose(-5,28,3151);var mid=Nose(29,27,3150);var top=Nose(41,26.9f,3148);
            Join(low,mid,slate);Join(mid,top,stone);Cap(top,stone,true);
            Join(Nose(28.7f,27.6f,3151),Nose(31.6f,27.6f,3151),metalT);
            Join(Nose(38.7f,27.6f,3149),Nose(40.9f,27.6f,3149),bronze);
            for(int k=-2;k<=2;k++)if(k!=0){
                var a=A(k*4.38f,-4,3151);
                Bar(a,a+32*Y,1.55f,dryOak,10);
                foreach(int t in new[]{6,23,30})Bar(a+t*Y,a+(t+1.3f)*Y,1.78f,bronze);
            }
            foreach(int s in sides){
                var a=A(s*1.09f,-3,3153);
                Bar(a,a+Y*45,.208f,ochreT);
                for(int k=0;k<6;k++)Bar(a+Y*(4+7*k),a+Y*(4+7*k)-Z*5.34f,.165f,gun);
            }
            for(int k=0;k<32;k++)Block(A(0,1.32f*k,3153),2.43f,.169f,.314f,brass);
            foreach(int s in sides){
                Block(A(27.91f*s,17,3088),1.39f,48,103,slate);
                if(j%3!=0)continue;
                for(int i=0;i<13;i++)Block(A(s*28.71f,2+3*i,3124),1.01f,1.04f,i%3==0?10.6f:5.1f,i%3==0?redT:ivoryT);
            }
            Bar(A(0,36.1f,3147),A(0,36.1f,3151),3.93f,gun,20);
            Bar(A(0,36.1f,3151),A(0,36.1f,3152),3.36f,redT,20);
            Bar(A(0,36.1f,3152),A(0,36.1f,3152.5f),1.92f,ivoryT,20);
        }
        DialPart("Cutwaters",7,true);
    }
 }
}
