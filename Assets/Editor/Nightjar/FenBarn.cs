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
    // Swept thatch with a high ridge vent, layered courses and a pegged drip edge.
    void EavesFn(Vector3 o,float w,float d,float low,float rise){
        bool barn=w>4;
        var reed=H("B47742");var top=H("E7AC55");var bark=H("5B3325");
        float Lift(float u)=>rise*(1-1.29f*u+.29f*u*u);
        Vector3 RoofPt(float t,float u)=>o+P(w*u,low+Lift(Abs(u))+rise*.135f*Pow(Abs(t),4),d*t);
        int layers=barn?7:4;
        foreach(int s in sides){
            foreach(int end in sides){
                var a=o+P((w-.78f)*s,0,(d-.65f)*end);
                float y=RoofPt((d-.65f)/d,(w-.78f)/w).y-o.y;
                Bar(a,a+Y*y,.132f,bark);
                Bar(a+Y*.09f,a+Y*.29f,.163f,tide);
                Beam(a+Y*(y-.81f),a+Y*(y-.26f)-s*X*.91f,.129f,.119f,wood);
                Beam(a+Y*(y-.86f),a+Y*(y-.36f)-end*Z*.92f,.127f,.122f,wood);
                Beam(a+Y*(y-.32f),a+Y*(y-.32f)-s*X*(w-.78f),.158f,.213f,wetPine);
            }
            for(int j=-4;j<=4;j++){
                float t=j*.219f;
                for(int k=0;k<4;k++)Bar(RoofPt(t,s*k*.25f),RoofPt(t,s*(k+1)*.25f),.082f,wood,7);
                if(j==0||Abs(j)==4)Bar(RoofPt(t,0),RoofPt(t,0)-Y*(rise-.14f),.094f,wood);
            }
            Bar(RoofPt(-.935f,.86f*s),RoofPt(.935f,.86f*s),.106f,bark);
            WetTag(0);
            for(int k=0;k<layers;k++){
                float a=(k-.06f)/layers,b=(k+1.09f)/layers;
                for(int j=-16;j<16;j++){
                    float u=j/16f,v=(j+1)/16f;
                    var start=RoofPt(u,a*s);var next=RoofPt(v,a*s);
                    var end=RoofPt(u,b*s);var last=RoofPt(v,b*s);
                    var h=Y*.189f;
                    Face(start+h,next+h,last+h,end+h,Shade(reed,.91f+.09f*Cos(17*j+8*k)));
                    Face(end,end+h,last+h,last,bark);
                    Face(start,next,last,end,H("A27043"));
                    if(j==-16)Face(start,start+h,end+h,end,reed);
                    if(j==15)Face(next,next+h,last+h,last,reed);
                }
            }
            WetTag(4);
        }
        MarkFn(barn?"Ridge barn":"Bird roof",true);
        var dice=new System.Random(barn?66:87);
        float R()=>(float)dice.NextDouble();
        foreach(int s in sides){
            for(int k=0;k<layers;k++){
                float a=(k+.12f)/layers,b=(k+1.09f)/layers;
                int count=CeilToInt(d*28);
                for(int j=-count;j<count;j++){
                    float u=(j+.66f*R())/count;
                    var start=RoofPt(u,a*s)+Y*.192f;
                    var end=RoofPt(u,(b+.03f*R())*s)+Y*(.159f-.139f*R());
                    var half=Z*(.019f+.029f*R());
                    Face(start-half,start+half,end+half*.74f,end-half*.74f,Color.Lerp(reed,top,R()));
                }
                for(int j=-8;j<8;j++)Bar(RoofPt(j/8f,a*s)+Y*.23f,RoofPt((j+1)/8f,a*s)+Y*.23f,.036f,bark,6);
            }
            var e=RoofPt(s,0);
            Bar(e,e+Y*(barn?1.27f:.71f),.078f,tide);
            WetLoop(e+Y*(barn?.81f:.55f),X,barn?.52f:.27f,.041f,ochre);
            for(int j=0;j<3;j++){
                var a=e+X*(j-1)*.15f;
                Bar(a+Y*.04f,a-Y*(.26f+.128f*j),.024f,bronze);
                Drum(a-Y*(.26f+.128f*j),a-Y*(.47f+.128f*j),.055f,.094f,tide,8);
            }
        }
        for(int j=-8;j<8;j++)Bar(RoofPt(j/8f,0)+Y*.21f,RoofPt((j+1)/8f,0)+Y*.21f,.16f,tide);
        WetTag(4);
        MarkFn(barn?"Bundled eaves":"Hide eaves");
    }
    void BundlesFn(){
        var o=reedYard;
        EavesFn(o,5.32f,4.19f,3.11f,2.87f);
        var straw=H("E4AE64");var rope=H("844027");var dark=H("512F22");
        foreach(int s in sides){
            var c=o+X*s*3.23f;
            foreach(int i in sides)foreach(int j in sides){
                var a=c+P(i*.751f,0,j*1.416f);
                Bar(a,a+.885f*Y,.094f,wood);
                Bar(a+.184f*Y,a+.228f*Y,.103f,tide);
            }
            for(int i=-3;i<=3;i++){
                var a=c+Y*.938f+X*(i*.27f);
                WetBoard(a-1.69f*Z-.134f*X,a+1.69f*Z-.134f*X,a+1.69f*Z+.134f*X,a-1.69f*Z+.134f*X,plank);
            }
            Beam(c-Z*1.51f+Y*.3f,c+Z*1.51f+Y*.3f,.143f,.122f,wood);
            var post=o+P(s*4.44f,0,0);
            for(int j=0;j<5;j++)Beam(post+P(0,.151f+j*.286f,-3.71f),post+P(0,.151f+j*.286f,3.71f),.094f,.24f,Shade(wetPine,.81f+j*.123f));
            for(int j=-3;j<=3;j++)Bar(post+Z*j,post+Z*j+Y*1.66f,.064f,dark);
        }
        // Raised tapping board facing the cut. Rotate a sheaf against the foot stop to square it.
        var bay=o+P(-3.24f,.94f,.38f);
        foreach(int s in sides){
            Beam(bay+P(.522f*s,.08f,-1.1f),bay+P(.522f*s,.356f,1.18f),.103f,.119f,tide);
            Bar(bay+P(.51f*s,0,1.1f),bay+P(.51f*s,.31f,1.1f),.066f,bronze);
        }
        for(int i=0;i<12;i++){
            var a=bay+P(0,.114f+.024f*i,-1.064f+.192f*i);
            Beam(a-X*.467f,a+X*.467f,.173f,.064f,Shade(wood,1+.15f*Sin(3*i)));
        }
        Block(bay+P(0,.229f,-1.181f),1.29f,.4f,.089f,tide);
        MarkFn("Sorting trestles",true);
        var gen=new System.Random(91);
        float R()=>(float)gen.NextDouble();
        void Sheaf(Vector3 a,Vector3 axis,float r){
            var n=axis.normalized;
            var side=Vector3.Cross(X,n);
            const int num=24;
            var b=a+axis;
            Drum(a,b,r,r*.73f,straw,13);
            for(int j=0;j<num;j++){
                var dir=X*Cos(j*2*PI/num)+side*Sin(j*2*PI/num);
                var c=a+dir*r;
                var f=b+dir*r*(.91f+.56f*R())+n*R()*.33f;
                var mid=Vector3.Lerp(a,b,.55f)+dir*r*.79f;
                var tint=Color.Lerp(rope,straw,.31f+.69f*R());
                Drum(c,mid,r*.143f,r*.109f,tint,5);
                Drum(mid,f,r*.109f,r*.051f,tint,5);
                if(j%2==0)Drum(f-n*.16f,f+n*.12f,r*.118f,.003f,copper,5);
            }
            foreach(float t in new[]{.26f,.61f}){
                var v=a+axis*t;float w=r*(1.14f-.24f*t);
                Bar(v-.047f*n,v+.047f*n,w,tide,18);
                Bar(v-.017f*n,v+.004f*n,w+.005f,ochre,18);
            }
        }
        for(int i=0;i<7;i++){
            var p=o+P((i-3)*.606f,.041f,3.91f-.29f*Cos(3*i));
            Sheaf(p,Y*(2+.49f*R())+X*(i-3)*.107f,.264f);
        }
        Sheaf(bay+P(0,.373f,-1.106f),P(0,.246f,1.856f),.205f);
        for(int i=-1;i<=1;i++)Sheaf(o+P(3.18f+i*.53f,1.215f,-1.39f),Z*(1.91f+.51f*R()),.244f);
        Sheaf(o+P(3.42f,1.632f,-1.25f),Z*2.22f,.247f);
        WetTag(4);
        var reel=o+P(2.59f,.937f,1.188f);
        Bar(reel,reel+Y*.52f,.041f,bronze);
        for(int j=0;j<15;j++)Bar(reel+Y*j*.024f,reel+Y*(j+.91f)*.024f,.185f+.011f*Sin(j),tide,18);
        foreach(float h in new[]{0,.367f})Bar(reel+Y*h,reel+Y*(h+.031f),.211f,wood);
        WetCord(reel-X*.18f+Y*.11f,o+P(2.13f,.962f,.04f),.026f,.013f,tide);
        for(int i=0;i<21;i++)Bar(bay+P(-.676f,.04f,i*.033f),bay+P(-.75f,.049f,i*.033f-.97f*R()),.012f,straw,5);
        MarkFn("The last cut");
    }
 }
}
