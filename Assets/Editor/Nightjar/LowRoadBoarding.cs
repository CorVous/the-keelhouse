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
    // A bronze companionway with a continuous timber backing under its treads.
    void WetLadder(WetGate g){
        float start=g.half-.084f,dist=6.66f-start;
        Vector3 Ramp(float x,float t,float y=0)=>g.At(x,start+dist*t,Lerp(g.p.y,WetDeck,t)+y);
        int count=CeilToInt((g.p.y-WetDeck)/.151f);
        Vector3[] Profile(float t){
            var p=Ramp(-.98f,t);var q=Ramp(.98f,t);
            return new[]{p,q,q-Y*.118f,p-Y*.118f};
        }
        // Up-facing ramp for the collision, with framing below.
        Face(Ramp(-.98f,0),Ramp(-.98f,1),Ramp(.98f,1),Ramp(.98f,0),wetPine);
        var lo=Profile(0);var hi=Profile(1);
        for(int j=1;j<4;j++)Face(lo[j],hi[j],hi[(j+1)%4],lo[(j+1)%4],wetIron);
        Cap(lo,wetPine,false);Cap(hi,wetPine,true);
        foreach(int s in sides){
            Beam(Ramp(1.015f*s,0,-.062f),Ramp(1.015f*s,1,-.062f),.134f,.289f,wetGreen);
            for(int k=0;k<=4;k++){
                var p=Ramp(1.022f*s,k*.25f);
                Bar(p-Y*.12f,p+Y*.972f,.049f,wetOchre,10);
                Bar(p+Y*.12f,p+Y*.29f,.083f,wetGreen,10);
            }
            Beam(Ramp(1.025f*s,0,.49f),Ramp(1.025f*s,1,.49f),.045f,.058f,wetGreen);
            var a=Ramp(1.022f*s,0,.974f);var b=Ramp(1.022f*s,1,.974f);
            Bar(a,b,.067f,wetOchre,14);
            foreach(int e in sides){
                var pin=e<0?a:b;
                Vector3 Bent(float t)=>pin+g.outward*e*.34f*Sin(t)-Y*.34f*(1-Cos(t));
                // Mitred arcs use a shared ring at each bend. End-to-end cylinders left wedges in the rail.
                Vector3 Sweep(int j,int k){
                    float t=j*PI/24f;float r=k*PI/6;
                    return Bent(t)+.068f*(g.along*Cos(r)+(Y*Cos(t)+g.outward*e*Sin(t))*Sin(r));
                }
                for(int j=0;j<12;j++)for(int k=0;k<12;k++)Face(Sweep(j,k),Sweep(j+1,k),Sweep(j+1,k+1),Sweep(j,k+1),wetOchre);
                Bar(pin-Y*.009f,pin+g.outward*e*.078f,.073f,wetOchre,14);
                var tip=Bent(PI*.5f);
                Bar(tip,tip-Y*.655f,.066f,wetOchre,12);
                Drum(tip-Y*.57f,tip-Y*.748f,.108f,.155f,wetGreen,14);
            }
        }
        WetPart(g.name+" backing",1,true);
        for(int j=0;j<count;j++){
            float a=(j+.015f)/count,b=(j+.983f)/count;
            var rise=(g.p.y-WetDeck)*(b-a)+.016f;
            if(j==0){
                float tilt=(g.name=="Twenty"?.055f:g.name=="Ten"?-.058f:0);
                Vector3 Sill(float x,float t,float y)=>Ramp(x,t,y+.026f+x*tilt);
                WetBoard(Sill(-1,-.019f,.016f),Sill(1,-.019f,.016f),Sill(1,b,rise),Sill(-1,b,rise),H("9C7147"),rise+.087f);
                Beam(Sill(-1,b,rise),Sill(1,b,rise),.067f,.039f,wetOchre);
            }else WetBoard(Ramp(-1,a,.016f),Ramp(1,a,.016f),Ramp(1,b,rise),Ramp(-1,b,rise),j%4==1?H("BE8E5B"):H("B58958"),rise+.012f);
            Bar(Ramp(-1,b,rise-.023f),Ramp(1,b,rise-.023f),.029f,j==count-1?wetWhite:wetOchre,9);
            WetTag(1);
        }
        // Two hinged knees bear on the float. The heel of each side is pinned to the old pontoon.
        foreach(int s in sides){
            var p=g.At(s*1.134f,g.half,g.p.y);
            Bar(p-Y*.653f,p+Y*1.08f,.124f,wetPine,12);
            Bar(p+Y*.88f,p+Y*1.13f,.143f,wetOchre,14);
            var pin=Ramp(1.02f*s,.105f,-.068f);
            Drum(pin-g.along*.173f,pin+g.along*.173f,.098f,.098f,wetOchre,16);
            var leg=Ramp(1.016f*s,.83f,-.12f);
            Beam(leg,Ramp(1.016f*s,1,-.49f),.17f,.18f,wetGreen);
            Beam(leg,Ramp(1.016f*s,.49f,-.148f),.136f,.168f,wetIron);
        }
        WetPart(g.name+" planks",1);
        WetMarker(g);
    }
    void WetMarker(WetGate g){
        // The white ceramics are legible from below. A line of three inlaid buttons repeats above.
        float edge=g.p.y-.24f;
        Vector3 Point(float u,float y,float d=0)=>g.At(u,g.half+.205f+d,y);
        Beam(Point(1.26f,edge),Point(3.46f,edge),.252f,.293f,wetGreen);
        Beam(Point(1.21f,edge+.11f),Point(3.51f,edge+.11f),.304f,.043f,wetOchre);
        for(int s=0;s<2;s++){
            var p=Point(1.376f+1.975f*s,edge-.01f);
            Bar(p-g.outward*.44f,p+g.outward*.164f,.055f,wetOchre,10);
            Beam(p,p-g.outward*.44f-Y*.25f,.08f,.083f,wetIron);
        }
        WetTag(1);
        for(int i=0;i<3;i++){
            var o=Point(1.69f+i*.66f,edge-.579f,.078f);
            WetLoop(o,g.along,.205f,.056f,wetWhite,32);
            var button=Point(1.69f+i*.66f,edge+.146f);
            Bar(button,button+Y*.031f,.105f,wetWhite,14);WetTag(3);
            var mid=o+Y*.213f;
            var top=o+Y*.536f;
            Bar(top-g.outward*.079f,mid-g.outward*.079f,.024f,wetBlue);
            Bar(top+g.outward*.079f,mid+g.outward*.079f,.024f,wetBlue);
            Vector3 Tie(float u)=>mid+.079f*(Cos(u)*g.outward-Sin(u)*Y);
            for(int k=0;k<10;k++)Bar(Tie(k*PI/10),Tie((k+1)*PI/10),.023f,wetBlue);
            for(int m=0;m<4;m++)Bar(mid+Y*(.09f+.028f*m),mid+Y*(.115f+.028f*m),.103f,wetBlue,12);
            Bar(top-g.outward*.089f,top+g.outward*.093f,.033f,wetBlue);
            Bar(top-Y*.052f,top+Y*.126f,.071f,wetOchre,9);
            WetTag(2);
        }
        WetPart(g.name+" three rings",3);
    }
 }
}
