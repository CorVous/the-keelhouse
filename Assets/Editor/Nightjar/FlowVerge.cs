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
    // Frilled brine fans. The outer ribs bend under load, the middle folds 
    // push into the current. Root and lip stay continuous across every pleat.
    void FlFan(Vector3 p,Vector3 d,Vector3 n,float h,Color c,bool far){
        int folds=far?9:20,layers=far?3:6;
        float phase=Sin(p.z*.14f+p.x*.18f);
        Vector3 Tip(int j,float t){
            float f=2f*j/folds-1;
            float angle=f*1.3f+.21f*phase;
            float r=t*h*(.91f+.094f*Cos(12*f+phase)+.041f*Sin(26*f));
            float x=Sin(angle)*(.11f+.55f*t);
            float y=.26f+.61f*Cos(angle)+.22f*Sin(PI*t);
            float z=.18f*f*f+.24f*t*t+.064f*Cos(16*f+phase+t*4)+(j%2==0?.031f:0);
            return p+Y*r*y+d*r*x+n*r*z+d*f*.24f;
        }
        for(int j=0;j<folds;j++)for(int k=0;k<layers;k++){
            float t=k/(float)layers,u=(k+1f)/layers;
            var a=Tip(j,t);var b=Tip(j+1,t);var l=Tip(j+1,u);var m=Tip(j,u);
            var tint=Color.Lerp(H("344D40"),c,.19f+.81f*u);
            Face(a,b,l,m,Shade(tint,j%2==0?.74f:1.08f));
            if(far)continue;
            if(k==layers-1)Face(m,l,l-Y*.16f,m-Y*.16f,H("EBD399"));
            if(j%4==0)Face(a-n*.028f,a+n*.058f,m+n*.08f,m-n*.028f,H("F6C886"));
        }
    }
    void FlVerge(int i,string tag){
        // Long colonies root on the upstream edge. Short trailing shoots and detached leaves
        // collect against the same face, with open slots for the rushing water.
        var patches=new List<(Vector3 p,float h,Color c,Vector3 dir)>();
        for(int j=0;j<flN;j++){
            var a=FlP(i,j/(float)flN,1);var b=FlP(i,(j+1f)/flN,1);
            if(flFalls.Any(f=>(f.b-a).sqrMagnitude<.1f))continue;
            float mass=.63f+.25f*Cos(j*.55f+i)+.21f*Sin(j*1.3f);
            for(int k=0;k<(flNorth?5:3);k++){
                var p=Vector3.Lerp(a,b,R(.03f,.97f))-Z*R(.44f,flNorth?4.8f:3.06f);
                if(FlNear(p,2.89f))continue;
                var hue=flNorth?(k%3==0?H("C45D33"):H("368474")):(k==1?H("E69427"):H("93AE30"));
                patches.Add((p,mass*R(.92f,flNorth?5.4f:3.35f),Shade(hue,R(.62f,1.31f)),Horiz(R(0,PI))));
            }
        }
        // In the saline beds the first filtering fans stand well above a person.
        if(flNorth){
            for(int k=0;k<14;k++){
                var p=FlP(i,R(.04f,.96f),R(.24f,.8f));
                if(FlNear(p,11))continue;
                RockBud(p-Y*.22f,4.2f,1.57f,slate);
                for(int j=0;j<4;j++){
                    var d=Horiz(R(0,PI*2));
                    patches.Add((p+d*1.8f,R(7.54f,16.15f),j%2==0?H("E67640"):H("6CC1A4"),d));
                }
            }
            if(verts.Count>0)FlPart(tag+" fan roots","mossy_rock");
        }
        void Fronds(bool far){
            foreach(var patch in patches){
                var p=patch.p-Y*.38f;float h=patch.h+.36f;
                var d=patch.dir;var n=Vector3.Cross(Y,d);
                var c=patch.c;
                if(flNorth&&h>7.1f){FlFan(p,d,n,h,c,far);continue;}
                int steps=far?1:3;
                for(int j=-steps;j<=steps;j++){
                    float angle=j/(float)steps;
                    var dir=d*angle+n*Sin(8*angle)*.43f;
                    var mid=p+(Y*(.78f-.21f*Abs(angle))+dir*.31f)*h;
                    var tip=mid+(Y*(.55f-.54f*Abs(angle))+dir*.26f)*h;
                    var r=(n+d*.41f*Sin(10*angle))*h*(far?.17f:flNorth?.064f:.038f);
                    if(far){Face(p,mid-r,tip,mid+r,c);continue;}
                    var tone=Shade(c,1.15f-.38f*Abs(angle));
                    var crest=mid+.038f*d*h;
                    var shoulder=Vector3.Lerp(mid,tip,.63f)+Y*.075f*h;
                    Face(p,mid-r,shoulder-r*.53f,crest,tone);Face(p,crest,shoulder+r*.53f,mid+r,Shade(tone,.68f));
                    Face(shoulder-r*.53f,tip,shoulder+r*.53f,crest,Shade(tone,1.26f));
                    if(!flNorth&&j%2==0){
                        var q=tip+Y*h*.161f+X*.072f;
                        Face(tip,q-r*.61f,q+Y*.34f+X*.08f,q+r*.61f,H("FFD590"));
                    }
                }
                if(far||h>6)continue;
                for(int j=0;j<9;j++){
                    var q=patch.p+d*R(-1.39f,1.4f)-Z*R(.16f,3.26f)+Y*R(.021f,.049f);
                    var u=n*R(.081f,.59f);var v=Vector3.Cross(Y,u)*.82f;
                    Face(q-u,q-v,q+u,q+v,Shade(c,R(.91f,1.6f)));
                }
            }
        }
        Fronds(false);FlPart(tag+" seed heads","fern",false);
        Fronds(true);
        var f=root.Find("Stairs "+tag+" seed heads").GetComponent<MeshFilter>();
        var group=AddDistant(f,WorksMesh("Rain far "+tag));
        var lod=group.GetLODs();lod[0].screenRelativeTransitionHeight=.55f;group.SetLODs(lod);
    }
 }
}
