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
    static readonly Vector3 wetVault=P(-194,0,-304);
    float BlNear(Vector3 o){
        float d=10000;
        foreach(var r in tideWalks)foreach(var p in r.Item2){
            float dx=p.x-o.x,dz=p.z-o.z;d=Min(d,dx*dx+dz*dz);
        }
        return Sqrt(d);
    }
    void ForestBl(bool place){
        var shore=P(-43,5,66);var fen=P(-152,1.2f,18);var fork=P(-43,2.4f,-104);var crown=P(-133,14,-135);
        var well=P(-194,2,-217);var knoll=P(-262,8,-109);var pier=P(-90,4,-203);
        foreach(var p in new[]{shore,fen,fork,crown,well,knoll,pier})LandingBl(p,8,8);
        JettyBl("By the steam yard",P(0,5,66),P(-14,5,66),P(-27,5,71),shore);
        JettyBl("Russet channel",shore,P(-67,5,53),P(-95,2.2f,57),P(-121,1.47f,30),fen);
        JettyBl("The low fork",fen,P(-136,.84f,-3),P(-91,1,-16),P(-69,2,-49),P(-63,1.21f,-86),fork);
        JettyBl("Outer carpet",fen,P(-201,1,23),P(-222,2,-7),P(-258,3,-33),knoll);
        JettyBl("Through the boughs",knoll,P(-217,10,-87),P(-186,17,-110),P(-164,17,-132),crown);
        JettyBl("First light shaft",fork,P(-65,4,-129),P(-90,9,-116),P(-115,12,-121),crown);
        JettyBl("Freshwater",crown,P(-141,11,-158),P(-171,5,-184),well);
        JettyBl("Outer roots",knoll,P(-283,6,-155),P(-239,3,-180),P(-226,2,-206),well);
        JettyBl("Wet feet",fork,P(-14,1,-137),P(-39,1.51f,-171),P(-72,2.07f,-175),pier);
        JettyBl("The listening path",pier,P(-106,2,-226),P(-145,2.18f,-209),well);
        JettyBl("West from the counter",S(-19,181,3.6f),P(46,3.6f,-194),P(29,3.6f,-198),P(-4,1,-202),P(-50,3,-214),pier);
        JettyBl("Under the sill",well,P(-193,1,-233),P(-194,.62f,-253),P(-194,.62f,-279));
        if(!place)return;
        var trees=new List<Vector3>();
        int n=0;
        for(int i=0;i<14;i++){
            for(int j=0;j<10;j++){
                var p=P(-314+i*24+R(-7,7),-2,-261+j*22+R(-6,6));
                if((Abs(p.x+194)<64&&p.z< -231)||p.x> -9&&p.z> -154||p.z> -104&&p.x> -80||p.z< -210&&p.x> -39)continue;
                float near=BlNear(p);if(near<7.83f)continue;
                float h=R(32,103)*(.85f+.18f*Sin(i*.82f)+.12f*Cos(j));
                float r=Min(near*.39f,R(3.05f,6.49f));
                trees.Add(p);
                int prev=-1;float turn=R(0,PI*2);
                var lean=P(R(-7,7),0,R(-7,7));
                Vector3 Axis(float t)=>p+Y*h*t+lean*t*t+X*Sin(t*8)*r*.24f;
                for(int m=0;m<=21;m++){
                    int start=verts.Count;
                    float t=Pow(m/21f,1.52f),size=.62f+1.02f*Pow(1-t,8)+.83f*Pow(t,6)+.09f*Sin(14*t);
                    for(int k=0;k<30;k++){
                        float a=2*PI*k/30;
                        float flute=.16f*Sin(6*a+turn-4*t)+.088f*Sin(11*a-t*6)+.064f*Sin(3*a+t*9);
                        float radius=r*size*(1+flute);
                        var q=Axis(t)+Horiz(a)*radius;
                        if(m==21)q.y+=r*(.76f*Sin(4*a+turn)+.51f*Sin(7*a));
                        BlPt(q,t*h*.42f+.24f*Sin(4*a+t*7),4,.82f+.17f*Cos(13*t+flute)+.035f*Sin(a*3),.05f,.28f);
                    }
                    if(prev>=0)BlBand(prev,start,30,-1);prev=start;
                }
                for(int m=0;m<5;m++){
                    int start=verts.Count;float t=m*.25f;
                    for(int k=0;k<30;k++){
                        float a=2*PI*k/30;
                        var q=Axis(1)+Horiz(a)*r*(1.08f-.99f*t);
                        q.y+=r*(.76f*Sin(4*a+turn)+.51f*Sin(7*a))*(1-t)-r*2.1f*t;
                        BlPt(q,h*.42f+t,4,1-.8f*t,.68f,.23f);
                    }
                    BlBand(prev,start,30,-1);prev=start;
                }
                if(n%2==0)for(int u=0;u<4;u++){
                    var axis=Horiz(turn+u*.52f);var edge=Axis(.089f+.016f*u)+axis*r*.71f;
                    LeafV(edge,Vector3.Cross(Y,axis)*r*.72f,axis*r*.99f,Y*.85f,.24f);
                }
                if(n%3!=1)for(int f=0;f<3;f++){
                    var q=Axis(.81f)+Horiz(turn+2.094f*f)*r*.4f;
                    LeafV(q,Horiz(turn+2.094f*f+1.57f)*r*1.017f,Horiz(turn+2.094f*f)*r*2.19f,Y*r*1.8f,.721f);
                }
                if(++n%10==0)BlMesh("White trunks "+n,true);
            }
        }
        if(verts.Count>0)BlMesh("White trunks end",true);
        int b=0;
        for(int i=0;i<trees.Count;i++){
            var a=trees[i];var next=trees.Skip(i+1).Where(o=>Vector3.Distance(a,o)<37).OrderBy(o=>Vector3.Distance(a,o)).ToList();
            if(!next.Any())continue;
            var p=next[0];float h=R(18,31);
            var d=p-a;var side=Vector3.Cross(Y,d).normalized;
            int prev=-1;
            for(int j=0;j<=18;j++){
                float t=j/18f;var v=a+Y*(10+h*Sin(PI*t))+d*(.5f-.5f*Cos(PI*t));
                var right=Vector3.Cross(side,Y*(h*Cos(PI*t))+d*.5f*Sin(PI*t)).normalized;
                int start=verts.Count;
                for(int k=0;k<12;k++){
                    float ang=k*PI/6,r=(1.29f+2.05f*Pow(Abs(1-2*t),4))*(1+.13f*Sin(5*ang+7*t));
                    BlPt(v+(right*Cos(ang)+side*Sin(ang))*r,t*13,3,.91f,.1f,.26f);
                }
                if(prev>=0)BlBand(prev,start,12,1);prev=start;
            }
            if(++b%21==0)BlMesh("Joined branches "+b,true);
        }
        if(verts.Count>0)BlMesh("Joined branches end",true);
        int islands=0;
        for(int i=0;i<145;i++){
            var p=P(R(-263,-62),-.43f,R(-68,66));float d=BlNear(p);
            if(d<4||d>32)continue;
            float r=Min(R(2.6f,13.3f),d-2.2f);
            Drum(p-Y*2.8f,p,r*1.3f,r,kelpM,11);
            for(int n1=0;n1<80;n1++){
                var v=Horiz(R(0,PI*2));var q=p+v*R(.03f,r*.955f);
                var end=q+Y*R(.93f,3.76f)+X*R(.128f,.641f);
                var u=Vector3.Cross(Y,v)*R(.044f,.185f);
                var h=Vector3.Lerp(q,end,.61f)-X*.161f;
                Color color=n1%8==0?ochre:n1%4==0?wetRust:H("974225");
                Face(q-u,q+u,h+u*.84f,h-u*.84f,Shade(color,.59f));
                Face(h-u*.84f,h+u*.84f,end+u*.018f,end-u*.018f,color);
                if(n1%8==0)Bar(end-Y*.48f,end+Y*.18f,.08f,wetOchre,5);
            }
            if(++islands%15==0)MarkBl("Red fen "+islands);
        }
        if(verts.Count>0)MarkBl("Red fen end");
        File.WriteAllText(BlOut+"/Groves.txt",$"{n} trunks, {b} arches, {islands} rush islands, {bedsBl.Count} additional growing houses.");
    }
 }
}
