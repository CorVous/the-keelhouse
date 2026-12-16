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
    void WetFittings(){
        // The line nearest the water is shackled at both sides of the wet ladder.
        foreach(var g in wetGates)foreach(int s in sides){
            float x=1.36f*s;
            var pile=g.At(x,g.half+.39f,WetSea);
            var pin=g.At(x,g.half+.39f,g.p.y-.29f);
            Drum(pile-Y*1.21f,pin,.212f,.185f,H("67452F"),14);
            Bar(pin,pin+Y*.097f,.22f,wetGreen,14);
            for(int j=0;j<4;j++){
                float height=.414f+.054f*j;
                Drum(pile+Y*height,pile+Y*(height+.048f),.236f,.234f,H("B7996A"),13);
            }
            var h=pile+Y*.525f+g.outward*.21f;
            var a=g.At(s*3.66f,g.half+.33f,WetSea+.448f);
            WetCord(h,a,.261f,.059f,wetRope,12);
            Bar(a-Y*1.38f,a+Y*.3f,.097f,wetGreen);
            Bar(a-Y*.12f,a+Y*.15f,.14f,wetOchre);
            Beam(a-Y*.12f,g.At(s*3.66f,g.half-.32f,g.p.y-.452f),.093f,.077f,wetGreen);
            // Braided side strop lies against the companionway, inside the envelope of its rails.
            var b=g.At(s*1.196f,6.43f,WetDeck+.107f);
            WetCord(h,b,.317f,.062f,H("815530"),18);
            Bar(b-Y*.286f,b+Y*.211f,.109f,wetGreen,11);
            Drum(b,b+Y*.113f,.155f,.159f,wetOchre,11);
            var tip=g.At(s*1.133f,g.half,g.p.y+.53f);
            for(int j=0;j<7;j++){
                var q=tip+Y*(.057f*j);
                Drum(q,q+Y*.052f,.147f,.151f,wetRope,12);
            }
            WetTag(2);
            // Oysters and rockweed grow on the shaded, lower portions of the piles.
            for(int j=0;j<45;j++){
                float t=Flake(-1.7f,1.7f),height=Flake(-.067f,.412f);
                var normal=g.outward*Cos(t)+g.along*Sin(t);
                var anchor=pile+normal*.173f+Y*height;
                float r=Flake(.036f,.096f);var vec=normal*r*.79f+Y*.037f;
                Color lip=Color.Lerp(H("D3A789"),H("F6E5C8"),Flake(0,1));
                Drum(anchor,anchor+vec,r,r*.69f,lip,7,false);
                Drum(anchor+vec,anchor+vec*1.24f,r*.58f,r*.44f,H("694F41"),7);
                if(j%4!=0)continue;
                var p=anchor+vec;
                var w=Vector3.Cross(normal,Y)*Flake(.015f,.051f);
                float length=Flake(.22f,.52f);
                for(int m=0;m<5;m++){
                    var q=p-Y*(length*.2f)+normal*(.018f+.026f*Sin(m*2+t));
                    Face(p-w,p+w,q+w*.89f,q-w*.89f,m==4?H("555736"):j%3==0?H("973E2A"):H("717539"));
                    p=q;w*=.89f;
                }
            }
            WetTag(5);
        }
        WetPart("Fouled piles");
        // A drying bench carries a small stock of clean, folded towels. The used ones hang overhead.
        for(int j=0;j<3;j++){
            float x=-1.67f+3.6f*j;
            for(int k=0;k<=j;k++){
                float z=4.54f+.03f*Sin(j+k);float y=.516f+k*.086f;
                x+=.038f*Cos(j*5+k);
                Vector3 At(float u,float d,float h)=>WL(x+u,z+d,y+h);
                var col=k==2?H("266866"):k==1?wetWhite:j==0?wetRust:H("D8A353");
                for(int h=0;h<12;h++){
                    Vector3 Lip(float u,int a)=>At(u,-.25f-.053f*Sin(a*PI/12),.043f+.043f*Cos(a*PI/12));
                    Face(Lip(-.39f,h),Lip(.39f,h),Lip(.39f,h+1),Lip(-.39f,h+1),col);
                }
                Face(At(-.39f,-.25f,.086f),At(.39f,-.25f,.086f),At(.39f,.29f,.086f),At(-.39f,.29f,.086f),col);
                Face(At(-.39f,.29f,0),At(.39f,.29f,0),At(.39f,.29f,.086f),At(-.39f,.29f,.086f),col);
                foreach(int side in sides){
                    var a=At(.39f*side,-.253f,0);var b=At(.39f*side,.289f,0);
                    Face(a,b,b+Y*.086f,a+Y*.086f,col);
                    Beam(At(.29f*side,-.26f,.085f),At(.29f*side,.285f,.085f),.024f,.009f,wetBlue);
                }
            }
        }
        WetTag(4);
        foreach(float x in new[]{-2.44f,1.82f,6.18f}){
            var p=WL(x,1.44f,2.46f);
            for(int j=0;j<6;j++){
                var a=p+Rad(j*PI/3)*.125f;
                Bar(a+Y*.152f,a-Y*.191f,.009f,wetIron,6);
            }
            Bar(p+Y*.142f,p+Y*.16f,.145f,wetOchre,12);
            Bar(p-Y*.207f,p-Y*.157f,.155f,wetGreen,16);
        }
        foreach(float x in new[]{-3f,1.9f,6.84f}){
            Bar(WL(x,3.56f,3.36f),WL(x,3.56f,3.84f),.057f,wetGreen,9);
            Beam(WL(x,1.44f,2.98f),WL(x,1.44f,3.56f),.12f,.11f,wetGreen);
            Beam(WL(x,5.69f,2.98f),WL(x,5.69f,3.56f),.12f,.11f,wetGreen);
        }
        WetPart("Folded stock",1);
    }
 }
}
