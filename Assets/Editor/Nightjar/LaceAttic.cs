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

    void LcAtticSupports(Vector3 o,int k){
        float sign=k%2==0?1:-1;
        Vector3 A(float x,float y,float z)=>LcPos(o,k,x,y,z);
        foreach(int t in sides){
            Beam(A(-5.31f,-.391f,t*2.51f),A(5.31f,-.391f,t*2.51f),.245f,.31f,srDark);
            foreach(int j in sides){
                var foot=A(j*4.5f,-4.28f,t*2.51f);
                Bar(foot,foot+Y*3.94f,.122f,srPine,8);
                Bar(foot+Y*3.47f,foot+Y*3.65f,.154f,bronze,8);
                Beam(foot+Y*3.14f,foot+Y*3.82f-X*j*sign*.76f,.147f,.16f,srDark);
            }
        }
    }
    void LcSkirt(Vector3 o,int k){
        // Cross sections carried along the stair, sweeping down to the pilings.
        float side=k%2==0?1:-1;
        for(int bank=0;bank<2;bank++){
            int steps=bank==0?60:54;
            for(int j=0;j<=steps;j++){
                float t=j/60f,theta=.16f+2.14f*t;
                float u=j/(float)steps;
                float up=4.28f*Min(1,t/.87f);
                float curl=Pow(.5f+.5f*Cos(PI*12*t),5);
                float taper=SmoothStep(0,1,Clamp01(Min(u,1-u)*9));
                float lip=(bank==0?.65f:.48f)+.211f*Sin(theta*7+k)+.089f*Sin(theta*14-k);
                float h=lip*taper;
                float keel=bank==0?Lerp(-.45f,-2.62f-up,curl):-.71f;
                int next=verts.Count;
                void Edge(float x,float y,float light,float inside){
                    float r=bank==0?10.445f+x:8.441f-x;
                    var p=o+P(side*r*Cos(theta),up+y,r*Sin(theta));
                    BlPt(p,1.62f*t+y*.55f,1,light,inside,.575f+.25f*Cos(k));
                }
                Edge(-.089f,-.221f,.74f,.84f);
                Edge(-.081f,h,.99f,.83f);
                Edge(-.058f,h+.089f,1.12f,.44f);
                Edge(.149f,h+.095f,1.14f,.16f);
                Edge(.221f,h,.89f,.19f);
                Edge(.201f,h*.267f,1,.15f);
                Edge(.324f+curl*.095f,-.215f,1.08f,.12f);
                Edge(.272f+curl*.112f,keel*.47f-.192f,.83f,.21f);
                Edge(.39f+curl*.57f,keel-.211f,1.01f,.018f);
                Edge(.29f+curl*.39f,keel-.32f,.91f,.069f);
                Edge(-.168f,keel-.137f,.78f,.37f);
                Edge(-.21f,-.32f,.91f,.61f);
                int sign=side*(bank==0?1:-1)>0?-1:1;
                if(j>0)BlBand(next-12,next,12,sign);
                if(j==0||j==steps){
                    for(int a=1;a<11;a++){
                        indices.Add(next);indices.Add(next+a+(sign*(j==0?1:-1)>0?1:0));indices.Add(next+a+(sign*(j==0?1:-1)>0?0:1));
                    }
                }
            }
        }
        BlMesh("Lace stair mantle "+k,true,true);
    }
 }
}
