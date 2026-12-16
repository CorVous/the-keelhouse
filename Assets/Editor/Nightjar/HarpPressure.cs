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
    void HpPressure(){
        foreach(int i in new[]{4,10,15,27,33,42}){
            var p=HpWay(i,true);
            float rise=i==15||i==27?4.85f:3.86f;
            int face=i<20?-1:1;
            var forward=Z*face;
            Vector3 Q(float x,float y,float z=0)=>p+P(x,y,z*face);
            // A high link between the feeds lets the tide crew isolate one side at a time.
            foreach(int side in sides){
                var a=Q(2.73f*side,-.04f);var b=a+Y*rise;
                Bar(a,b,.185f,srTeal,12);
                var last=b;
                for(int j=1;j<=7;j++){
                    float t=PI*j/14;
                    var q=b+Y*.71f*Sin(t)+X*side*.71f*(Cos(t)-1);
                    Bar(last,q,.192f,hpCopper,10);last=q;
                }
                foreach(float y in new[]{.26f,1.07f,1.91f,rise-.15f})Bar(a+Y*(y-.1f),a+Y*(y+.1f),.274f,srGold,10);
                var valve=a+Y*1.09f;
                Drum(valve,valve-X*side*.753f,.24f,.141f,srTeal,11);
                var wheel=valve-X*side*.76f;
                Vector3 Rim(int k)=>wheel+.348f*(Y*Cos(k*PI/9)+Z*Sin(k*PI/9));
                for(int k=0;k<18;k++){
                    Bar(Rim(k),Rim(k+1),.039f,srRed,6);
                    if(k%3==0)Bar(wheel,Rim(k),.024f,hpCopper,5);
                }
                // Wide feet, pipe clamps and a hanging work light.
                var post=Q(2.29f*side,-.87f,-.34f);
                Beam(post,post+Y*(rise+1.29f),.23f,.25f,srDark);
                Beam(post+Y*(rise-.25f),Q(1.11f*side,rise+.37f,-.34f),.133f,.18f,srPine);
                Beam(post+Y*(rise+.54f),Q(1.38f*side,rise-.33f,-.34f),.148f,.15f,srPine);
                var hook=Q(1.57f*side,rise+.32f,-.34f);
                Bar(hook,hook-Y*.7f,.023f,srBlack,6);
                WetTag(1);Lantern(hook-Y*.87f);WetTag(6);
            }
            Bar(Q(-2.03f,rise+.67f),Q(2.03f,rise+.67f),.195f,srTeal,12);
            Beam(Q(-2.56f,rise+.32f,-.34f),Q(2.56f,rise+.32f,-.34f),.28f,.21f,srDark);
            foreach(int s in sides){
                var q=Q(s*.92f,rise+.67f);Bar(q-X*.085f,q+X*.085f,.298f,hpCopper,10);
            }
            // Make the telltales legible when approaching from either direction.
            var bearing=Q(0,rise+.52f);
            Bar(bearing-Z*.39f,bearing+Z*.39f,.589f,srTeal,20);
            WetTag(1);
            foreach(int s in sides){
                var n=Z*s;var dial=bearing+n*.406f;
                Bar(dial-n*.063f,dial,.55f,srGold,20);Bar(dial,dial+n*.025f,.483f,hpSalt,20);
                var c=dial+n*.04f;
                for(int j=-6;j<=6;j++){
                    var d=Y*Cos(j*.34f)+X*Sin(j*.34f);
                    Beam(c+d*.316f,c+d*.452f,.029f,.024f,j>4?srRed:srDark);
                }
                Beam(c-Y*.086f,c+Y*.29f+X*s*Sin(5*i)*.204f,.037f,.05f,srRed);
                Bar(c,c+n*.061f,.068f,srBlack,8);
            }
            WetTag(12);
            if(i==15||i==33||i==4){
                for(int j=-7;j<7;j++){
                    Vector3 RoofLip(int k,int s)=>Q(k*.424f,rise+1.92f-.018f*k*k,1.69f*s);
                    var a=RoofLip(j,-1);var b=RoofLip(j,1);var c=RoofLip(j+1,1);var d=RoofLip(j+1,-1);
                    Face(a,b,c,d,j%2==0?srRed:srRust);
                    Beam(a,b,.11f,.126f,hpCopper);Beam(a,d,.163f,.147f,srDark);Beam(b,c,.163f,.147f,srDark);
                }
                foreach(int side in sides){
                    var foot=Q(2.29f*side,rise+.19f,-.34f);
                    foreach(int s in sides)Beam(foot,Q(2.29f*side,rise+1.42f,s*1.69f),.16f,.18f,srPine);
                }
                WetTag(5);
            }
            SrPart("Harp stopcock "+i,1);
        }
    }
 }
}
