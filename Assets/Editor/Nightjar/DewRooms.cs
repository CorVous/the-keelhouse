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
    void ChainsDw(){
        // Bolt the rain chains to a perforated basket, then sling a second basket beneath it.
        foreach(int t in new[]{151,174,197,310}){
            int side=t==310?-1:1;
            var eye=Dew(t,side*6.29f,3.47f);
            var previous=eye;
            for(int row=0;row<3;row++){
                float r=row==2?1.19f:.863f;
                var basePt=eye-Y*(4.4f+row*4.97f);
                var hook=basePt+Y*3.08f;
                float len=previous.y-hook.y;
                int links=CeilToInt(len/.191f);
                Bar(previous,hook,.042f,pearl);WetTag(8);
                if(!farDw){
                    for(int j=0;j<links;j++){
                        var p=Vector3.Lerp(previous,hook,(j+.5f)/links);
                        WetLoop(p,j%2==0?X:Z,len/links*.622f,.021f,bronze,9);
                    }
                }
                for(int j=0;j<4;j++){
                    var d=Horiz(j*1.5708f);
                    Bar(hook,basePt+Y*(r*1.276f)+d*r,.038f,rimDw,6);
                    Bar(basePt+d*r*.62f,basePt+Y*(r*1.276f)+d*r,.045f,bronze,6);
                }
                WetTag(1);
                PotDw(basePt,r,true);
                if(!farDw){
                    for(int j=0;j<4;j++){
                        var d=Horiz(.66f+j*1.57f);
                        SeedDw(basePt+d*r*.82f+Y*r*1.21f,d+Y*.34f,1.18f);
                    }
                }
                previous=basePt;
            }
        }
        PartDw("Gravity baskets");
    }
    void MouthDw(){
        // Branch the two lines beneath the main deck. Each elbow terminates under a screen.
        foreach(int sign in sides){
            var start=Dew(125,sign*3.73f,-1.46f);
            var end=Dew(sign==1?197:310,sign*3.73f,-1.46f);
            Bar(start,end,.354f,enamelDw,18);
            for(float t=127;t<=(sign==1?197:310);t+=7){
                var a=Dew(t,sign*3.73f,-1.46f);
                Bar(a-X*.117f,a+X*.117f,.428f,bronze,18);
                Beam(a,Dew(t,sign*1.76f,-.43f),.135f,.16f,gun);
            }
        }
        foreach(int t in new[]{151,174,197,310}){
            int s=t==310?-1:1;
            var c=Dew(t,s*3.73f,-1.46f);
            var head=c+Y*3.66f;
            Bar(c-.18f*Y,head,.337f,enamelDw);
            Drum(head,head+Z*s*.879f,.337f,.831f,bronze,24,false);
            var lip=head+Z*s*.883f;
            Bar(lip-Z*s*.01f,lip+Z*s*.01f,.801f,black,24);
            WetLoop(lip,X,.822f,.079f,rimDw,36);
            for(int i=-3;i<=3;i++){
                float w=Sqrt(.64f-i*i*.038f);
                var o=lip+Y*i*.193f+Z*s*.085f;
                Beam(o-X*w,o+X*w,.194f,.04f,gun);
            }
        }
        WetTag(1);PartDw("Four mouths",true);
    }
    void BenchDw(Vector3 c,float w){
        foreach(int i in sides){
            var leg=c+X*i*(w-.18f);
            Block(leg+Y*.239f,.156f,.44f,.527f,enamelDw);
            Block(leg+Y*.067f,.232f,.109f,.666f,bronze);
        }
        WetTag(1);
        for(int j=-1;j<=1;j++){
            var a=c+.524f*Y+j*.185f*Z;
            WetBoard(a-w*X-.089f*Z,a+w*X-.089f*Z,a+w*X+.089f*Z,a-w*X+.089f*Z,plank);
        }
    }
    void TablesDw(){
        var a=poolDw;var b=nookDw;var c=nurseryDw;var d=loftDw;
        BenchDw(b-Z*2.347f,2.72f);BenchDw(d+Z*3.39f,2.14f);
        foreach(int s in sides){
            // A flow trough and two shallow scour pans at the bottom of the descent.
            var trough=a+X*s*4.232f-Z*2.85f;
            Block(trough+Y*.316f,3.49f,.574f,1.213f,slate);
            Block(trough+Y*.624f,3.68f,.137f,1.34f,bronze);
            foreach(int j in sides){
                var centre=trough+X*j*.899f;
                Drum(centre+Y*.682f,centre+Y*.95f,.348f,.569f,rimDw,18,false);
                Bar(centre+Y*.887f,centre+Y*.914f,.517f,deep);
                Drum(centre+Y*.939f,centre+Y*.964f,.568f,.587f,bronze,24,false);
                Bar(centre+Y*.953f-Z*.75f,centre+Y*.953f-Z*.49f,.04f,gun);
                var feed=centre-Z*.738f;
                Bar(feed-Y*.29f,feed+Y*1.331f,.058f,bronze);
                Bar(feed+Y*1.326f,centre+Y*1.326f,.062f,bronze);
                Bar(centre+Y*1.326f,centre+Y*1.19f,.062f,gun);
                WetLoop(feed+Y*1.15f+Z*.13f,X,.151f,.029f,copper);
                Bar(feed+Y*1.15f,feed+Y*1.15f+Z*.13f,.033f,gun);
                foreach(int v in sides)Bar(feed+P(0,1.15f,.13f),feed+P(.141f*v,1.15f,.13f),.016f,copper);
            }
            SeedDw(trough+Y*.923f-X*s*.899f,P(-s*.43f,1,.31f),.388f);
            WetTag(1);
            var plankTop=c+Z*s*3.179f+Y*.953f;
            foreach(int j in new[]{-3,-1,1,3}){
                var v=plankTop+X*j*2.21f;
                foreach(int h in sides)Bar(v+Z*h*.528f-Y*.934f,v+Z*h*.528f,.089f,gun);
                Beam(v+Z*.719f-Y*.117f,v-Z*.719f-Y*.117f,.18f,.216f,wood);
            }
            for(int j=-2;j<=2;j++){
                var q=plankTop+Z*.268f*j;
                foreach(int h in sides)WetBoard(q-Z*.131f,q+X*h*7.17f-Z*.131f,q+X*h*7.17f+Z*.131f,q+Z*.131f,plank);
            }
            var ridge=c+Z*s*4.38f;
            foreach(int j in new[]{-7,0,7}){
                var p=ridge+X*j;
                Bar(p,p+Y*4.612f,.124f,enamelDw);
                Bar(p+Y*4.26f,p+Y*4.54f,.154f,rimDw);
                Beam(p+Y*3.371f,p+Y*4.623f-Z*s*1.294f,.108f,.119f,bronze);
                Beam(p+Y*4.41f,p+Y*5.66f-Z*s*4.38f,.18f,.189f,gun);
            }
            Bar(ridge-X*7.44f+Y*4.427f,ridge+X*7.44f+Y*4.427f,.102f,bronze);
            WetTag(1);
            for(int j=0;j<19;j++){
                var q=ridge+P(-7.38f+j*.785f,4.548f,0);
                var len=(3.32f+.29f*Sin(j*7.11f));
                var u=Y*len*.291f-Z*s*len;
                var color=j%4==0?H("BC552B"):j%4==1?H("E08A44"):H("E3C693");
                for(int k=0;k<5;k++){
                    Vector3 Pt(float t)=>q+u*t-Y*(.29f*Sin(PI*t));
                    var h=Pt(k*.2f);var g=Pt((k+1)*.2f);
                    Face(h,h+X*.783f,g+X*.783f,g,color);
                }
                Face(q,q+X*.783f,q+X*.783f-Y*.32f,q-Y*.424f,color);
                Bar(q+u,q+u+X*.801f,.031f,bronze,6);
            }
            WetTag(7);
            // Drill the drying hoops on different centres so the plant tags stay apart.
            for(int j=0;j<3;j++){
                var o=d+P(s*(2.71f+1.22f*j),0,2.91f);
                float r=.452f+.067f*j;
                Bar(o,o+Y*(2.31f+.37f*j),.086f,enamelDw);
                var wheel=o+P(0,2.31f+.37f*j,-.104f);
                WetLoop(wheel,X,r,.052f,bronze,36);
                for(int k=0;k<8;k++){
                    var f=wheel+X*(r*.96f*Cos(k*PI/4))+Y*(r*.96f*Sin(k*PI/4));
                    Bar(wheel,f,.018f,bronze,6);
                    if(k>=4){
                        var g=f-Y*(.318f+.104f*Cos(k+j));
                        Bar(f,g,.011f,wood,5);
                        Block(g,.141f,.234f,.036f,k%2==0?ochre:cream);
                        Bar(g-Z*.031f,g+Z*.031f,.028f,tide,6);
                    }
                }
                SeedDw(o+Y*.54f,-Z+.21f*Y,.55f);
            }
            WetTag(1);
        }
        Bar(c+Y*5.656f-X*7.51f,c+Y*5.656f+X*7.51f,.099f,enamelDw,14);
        WetTag(1);PartDw("Work surfaces",true);
        DressingDw();
        foreach(int s in sides){
            // Each shelf holds a different stage, from inverted empties to mature pups.
            for(int j=-8;j<=8;j++){
                if(j==0||j==1||j==-1)continue;
                var p=c+P(j*.792f,.954f,s*3.192f+.194f*Cos(j*.72f));
                float r=.239f+.081f*Sin(7*j+3*s);
                PotDw(p,r,j*s>0||j%3==2);
                if(s*j<0&&j%2==0){
                    Bar(p-Y*.003f,p+Y*.837f,.016f,wood);
                    Block(p+P(0,.733f,-.021f*s),.157f,.123f,.031f,bone);
                }
            }
            for(int j=0;j<6;j++){
                var p=c+P(-1.07f+.432f*j,.956f,s*3.177f);
                Block(p+Y*.105f,.381f,.201f,.62f,wood);
                Block(p+Y*.21f,.322f,.031f,.569f,H("41281D"));
                for(int i=-1;i<2;i++)SeedDw(p+P(0,.242f,.163f*i),P(.17f,.6f,-.18f*s),.106f+.025f*j);
            }
            for(int j=-2;j<=2;j++){
                var p=c+P(2.67f*j+.56f,2.69f,s*3.69f);
                var top=p+Y*1.802f+Z*s*.69f;
                PotDw(p,.437f,true);
                foreach(int k in sides)Bar(p+X*.435f*k+Y*.5f,top,.019f,bronze,6);
                WetLoop(top,X,.099f,.022f,bronze,12);
            }
            var vine=b+X*(s*3.63f);
            Bar(vine,vine+Y*2.58f,.128f,gun);
            Beam(vine+Y*2.61f,vine+Y*2.61f-X*.51f*s,.095f,.136f,bronze);
            Bar(vine+Y*2.61f-X*.46f*s,vine+Y*2.27f-X*.46f*s,.026f,gun);
            Lantern(vine+Y*2.136f-X*.46f*s,false);WetTag(6);
            for(int k=0;k<6;k++)SeedDw(vine+Y*(2.36f-.362f*k),X*s+Z*.4f,.71f);
        }
        PartDw("Nursery stock");
    }
 }
}
