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
    void SoundingTable(){
        var c=PostPt(0,0,-8);
        // A circular hydrographic model. A cutaway in the shoal leads to the same two channels on the rolled charts.
        Drum(c,c+Y*.47f,2.77f,2.52f,darkD,44);
        Drum(c+Y*.47f,c+Y*.82f,2.52f,3.95f,bronze,56);
        Bar(c+Y*.82f,c+Y*.899f,4.03f,patinaD,72);
        RingAt(c+Y*.908f,3.97f,.104f,goldD,72);
        foreach(int s in sides)foreach(int k in sides){
            var v=c+P(2.54f*s,0,2.54f*k);
            Bar(v,v+Y*.82f,.163f,darkD,8);
        }
        PostPart("Contour table",0,true);
        for(int i=0;i<120;i++){
            var d=OutD(3*i);
            Beam(c+Y*.908f+d*(i%5==0?3.62f:3.797f),c+Y*.908f+d*3.92f,i%5==0?.031f:.014f,.018f,cream);
        }
        for(int j=0;j<17;j++){
            float z=(j-8)*.417f,x=Sqrt(3.602f*3.602f-z*z);
            Beam(c+P(x,.903f,z),c+P(-x,.903f,z),.009f,.006f,glaze);
            Beam(c+P(z,.903f,x),c+P(z,.903f,-x),.009f,.006f,glaze);
        }
        // Successive terraces have independent offsets, exposed risers and a narrow chalk contour.
        void Island(Vector3 p,float w,float d,int layers,int seedD){
            for(int level=0;level<layers;level++){
                float u=level/(float)layers;
                float step=.062f+.041f*Sin(u*PI);
                Vector3 Shore(int j){
                    float a=j*PI/24;
                    float k=(1+.15f*Sin(3*a+seedD)+.117f*Cos(5*a-seedD)+.041f*Sin(13*a))*(1-u*.85f);
                    return P(w*k*Cos(a)+.14f*w*u,0,d*k*Sin(a));
                }
                var top=p+Y*step;
                for(int j=0;j<48;j++){
                    var a=Shore(j);var b=Shore(j+1);
                    Face(p+a,p+b,top+b,top+a,u<.36f?H("B59F69"):H("99674E"));
                    Face(top,top+a,top+b,top,u<.36f?cream:u<.6f?H("9CAF65"):H("487453"));
                    if(level==0)Beam(p+a*1.14f+Y*.011f,p+b*1.14f+Y*.011f,.016f,.01f,paperD);
                }
                p=top;
            }
            Bar(p,p+Y*.317f,.012f,goldD,5);
            Face(p+Y*.297f,p+Y*.207f,p+Y*.232f+X*.132f,p+Y*.232f+X*.132f,seedD%2==0?ox:goldD);
        }
        Island(c+P(-1.62f,.904f,-.77f),1.32f,.712f,6,4);
        Island(c+P(-1.28f,.904f,1.38f),1.39f,.63f,4,3);
        Island(c+P(1.49f,.904f,-1.51f),.88f,.49f,3,6);
        Island(c+P(1.31f,.904f,1.07f),.68f,1.49f,7,7);
        Island(c+P(-.337f,.904f,-2.74f),.628f,.254f,2,2);
        for(int j=0;j<9;j++){
            var p=c+P(-.71f+.16f*j,.914f,-1.92f+.096f*Sin(j*.73f));
            Drum(p,p+Y*.072f,.076f,.079f,cream,8);
            Bar(p+Y*.072f,p+Y*.104f,.055f,bronze,8);
        }
        var tug=c+P(.263f,.914f,-2.54f);
        Beam(tug-Z*.175f,tug+Z*.174f,.135f,.074f,ox);
        Block(tug+Y*.072f,.114f,.077f,.101f,cream);
        Bar(tug+Y*.083f+Z*.084f,tug+Y*.188f+Z*.084f,.024f,gun);
        foreach(int s in sides)Bar(tug+Z*.144f,c+P(.25f+.44f*s,.976f,-1.94f),.006f,bronze,4);
        for(int i=0;i<6;i++){
            float a=i*60;
            var p=Dv(a,3.37f,-4.87f);
            Bar(p,p+Y*3.95f,.016f,gun);
            Beam(p+Y*3.91f,PostPt(0,0,-.96f),.071f,.094f,bronze);
            Drum(p,p+Y*.216f,.381f,.128f,patinaD,12);
            Bar(p-Y*.033f,p,.344f,paperD,12);
            Bar(p-Y*.16f,p,.116f,lamp);
        }
        PostPart("Soundings in six layers",4);
        for(int i=0;i<8;i++){
            if(i==3)continue;
            Vector3 V(float x,float z,float h)=>Registry(i,x,z,h);
            var p=V(0,.76f,3.59f);
            Beam(p,V(0,1.99f,3.59f),.12f,.136f,gun);
            Beam(V(0,.82f,3.53f),V(0,1.99f,4.31f),.078f,.081f,bronze);
            Beam(V(-1.36f,.715f,3.59f),V(1.36f,.715f,3.59f),.14f,.74f,i==6?patinaD:inkD);
            Lettering(new[]{"FINCH","MUDLARK","WREN","","CURLEW","ROOK","SANDPIPER","PETREL"}[i],V(0,.634f,3.59f),OutD(45+45*i),.29f,paperD);
            foreach(int s in sides)Bar(V(s*1.14f,.73f,3.24f),V(s*1.14f,.73f,i%2==0?2.1f:1.67f),.019f,bronze);
            for(int k=0;k<4;k++){
                var a=V(-1.229f,.46f,(i%2==0?2.248f:1.808f)+k*.212f);
                var b=V(-.092f,.46f,(i%2==0?2.248f:1.808f)+k*.212f);
                Bar(a,b,.103f,k%2==0?cream:paperD,12);
                Bar(Vector3.Lerp(a,b,.37f),Vector3.Lerp(a,b,.43f),.107f,bronze);
            }
        }
        PostPart("Port labels",3);
        PostWalk("Chart rim",0,360,4.93f,postLow);
        routes.Add(("From ledger to chart",new[]{Dv(-90,8.52f,postLow),Dv(-90,4.93f,postLow)}));
    }
 }
}
