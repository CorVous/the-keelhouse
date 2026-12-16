using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // A model goes under the loft each time a reef crew comes home intact.
    static Vector3 Cove(float x,float d,float h=0)=>Bilge(-9.58f+x,197,h)-Z*d;
    void BoatLights(){
        var p=Cove(0,0);
        Block(p-Y*.31f,5.24f,.62f,9.6f,plank);
        foreach(int s in sides){
            Rail(Cove(-2.57f,s*4.71f),Cove(2.56f,s*4.71f));
            Rail(Cove(2.56f,s*1.44f),Cove(2.56f,s*4.71f));
            foreach(int t in sides){
                var f=Cove(2.32f*t,4.51f*s);
                Bar(P(f.x,-10,f.z),f-Y*.61f,.369f,gun,10);
                Block(f+Y*1.89f,.166f,3.78f,.168f,wood);
                Beam(f+Y*2.56f,f+Y*3.83f-X*t*.84f,.132f,.129f,wood);
                Beam(f+Y*2.56f,f+Y*3.38f+Z*s*.84f,.139f,.12f,cork);
            }
            Beam(Cove(2.32f*s,-4.67f,3.13f),Cove(2.32f*s,4.67f,3.13f),.194f,.269f,umber);
            Beam(Cove(2.32f*s,-4.68f,-.81f),Cove(2.32f*s,4.68f,-.81f),.34f,.39f,gun);
            WorkTable(Cove(-.16f,3.44f*s),2.97f,.629f,.455f,wood);
        }
        Rail(Cove(-2.57f,-4.71f),Cove(-2.57f,4.71f));
        for(int i=0;i<7;i++){
            float d=(i-3)*1.503f;
            var c=Cove(0,d,4.351f);
            foreach(int s in sides){
                var a=Cove(s*2.648f,d,3.04f);
                Beam(a,c,.129f,.156f,wood);
                if(i!=6)Face(a,c,c-Z*1.503f,a-Z*1.503f,i%2==0?marine:eel);
            }
            Beam(Cove(-2.51f,d,3.296f),Cove(2.51f,d,3.296f),.119f,.106f,cork);
        }
        CapePart("Return loft",0);
        for(int j=-2;j<=2;j++)foreach(int s in sides){
            float x=s==1?1.83f:-1.87f;
            if(j==0&&s>0)continue;
            var q=Cove(x,j*1.503f,1.37f+.278f*Cos(j*2+s));
            float len=.534f+.072f*Sin(2*j+s);
            Vector3 Shell(int k,float fraction,int side){
                float t=k*.1f-1;
                float width=(1-t*t)*.213f*fraction;
                return q+P(side*width,.212f*fraction+.109f*t*t,t*len);
            }
            var hull=j==0?ivy:(j+s)%2==0?ox:indigo;
            for(int k=0;k<20;k++)foreach(int side in sides){
                var a=Shell(k,1,side);var b=Shell(k+1,1,side);
                Face(Shell(k,0,side),Shell(k+1,0,side),Shell(k+1,.82f,side),Shell(k,.82f,side),hull);
                Face(Shell(k,.82f,side),Shell(k+1,.82f,side),b,a,brass);
                if(side>0)Face(a,b,Shell(k+1,1,-1),Shell(k,1,-1),plank);
                if(k%4==0&&k!=0&&side>0)Beam(a+Y*.011f,Shell(k,1,-1)+Y*.011f,.061f,.032f,canvasWhite);
            }
            foreach(int side in sides){
                var hook=q+Z*len*side*.88f+Y*.281f;
                Bar(hook,Cove(x,j*1.503f,3.292f)+Z*.29f*side,.009f,brass,5);
            }
            Lantern(q+Y*.452f,false,j==0);
            var loop=q+Y*.715f;
            Bar(loop,Cove(x,j*1.503f,3.279f),.011f,gun,5);
        }
        CapePart("Homecoming lamps",4,false);
        Loop("Nine returns","Shell chimes",Cove(0,0,2),2,14,.21f,.74f);
        routes.Add(("Inside the loft",new[]{Bilge(-6.31f,197),Cove(2.3f,0),Cove(0,0),Cove(0,2.63f),Cove(0,-2.52f)}));
        routes.Add(("Homecoming light",new[]{Cove(0,-2.51f),Cove(-.92f,-2.51f),Cove(-.99f,0),Cove(-.92f,2.47f)}));
    }
 }
}
