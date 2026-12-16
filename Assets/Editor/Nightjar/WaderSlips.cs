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
    void WaSlip(WaStop r){
        var n=r.front;var d=r.across;
        Vector3 V(float t,float x,float y=0)=>r.At(t,x,y);
        if(r.added){
            // The foot is nearly flush with the shale. The timber overlaps the main walk at the head.
            var a=V(0,-1.19f);var b=V(1,-1.28f);var c=V(1,1.28f);var e=V(0,1.19f);
            Face(a,b,c,e,srPine);
            Face(e-Y*.19f,c-Y*.19f,b-Y*.19f,a-Y*.19f,srDark);
            foreach(int s in sides)Face(V(0,s*1.19f),V(0,s*1.19f,-.19f),V(1,s*1.28f,-.19f),V(1,s*1.28f),srDark);
            SrPart("Step "+r.Name,0,true);
        }
        SrPair(()=>{
            if(r.added){
                if(srFar)Face(V(0,-1.19f,.03f),V(1,-1.28f,.03f),V(1,1.28f,.03f),V(0,1.19f,.03f),srPine);
                else for(int i=0;i<22;i++){
                    float u=i/22f,v=(i+.957f)/22,w=1.19f+u*.09f;
                    var c=Color.Lerp(srPine,srDark,u*.58f+.13f*Sin(i*32));
                    WetBoard(V(u,-w,.029f),V(u,w,.029f),V(v,w,.029f),V(v,-w,.029f),c,.061f);
                    if(i%4==1)Beam(V(u,-1.08f,.044f),V(u,1.08f,.044f),.053f,.024f,srGold);
                }
                foreach(int s in sides){
                    var a=V(0,1.175f*s);var b=V(1,1.245f*s);
                    Beam(a-Y*.115f,b-Y*.115f,.16f,.247f,srDark);
                    Beam(a+Y*.943f,b+Y*.943f,.104f,.12f,srPine);
                    Beam(a+Y*.59f,b+Y*.59f,.063f,.079f,srTeal);
                    for(int j=0;j<=4;j++){
                        var p=Vector3.Lerp(a,b,j*.25f);
                        Beam(P(p.x,r.toe.y-.293f,p.z),p+Y*1.039f,.149f,.143f,srDark);
                        if(!srFar){
                            WetTag(0);Bar(p+Y*.92f,p+Y*1.08f,.111f,srTeal,8);WetTag(1);
                        }
                    }
                }
            }
            WetTag(0);
            // A forked end is visible above the rushes. Four long ivory stripes survive the distant mesh.
            foreach(int s in sides){
                float t=r.added?.74f:.5f;
                var p=V(t,s*(r.added?1.214f:1.58f));
                float h=s==1?4.44f:2.55f;
                int count=srFar?5:10;
                Bar(P(p.x,r.toe.y-.331f,p.z),p+Y*1.14f,.107f,srTeal,count);
                int bands=s==1?9:5;
                for(int j=0;j<bands;j++){
                    var a=p+Y*Lerp(1.14f,h,j/(float)bands);var b=p+Y*Lerp(1.14f,h,(j+1f)/bands);
                    Bar(a,b,.129f,j%2==0?srRed:srCloth,count);
                }
                var q=p+Y*h;
                Drum(q-Y*.08f,q+Y*.094f,.167f,.196f,srGold,count);
                WetTag(12);
                if(s<0){
                    if(!srFar){
                        // The marks below the rail give the wader a depth reading in ten centimetre intervals.
                        for(int j=1;j<=10;j++){
                            var tick=P(p.x,r.toe.y+.1f*j,p.z);
                            Bar(tick,tick+Y*.024f,.112f,j==4?srRed:srCloth,9);
                        }
                        WetTag(12);
                    }
                    continue;
                }
                var mark=p+Y*2.617f;
                // The salt tenders count round brass beads. The freshwater crews use flat amber slats.
                Beam(mark,mark+d*.81f,.085f,.107f,srTeal);
                Beam(mark-Y*.38f,mark+d*.58f,.079f,.081f,srTeal);
                for(int j=0;j<=r.bay%6;j++){
                    var bead=mark+d*(.24f+j*.105f);
                    if(r.bay>=6)Bar(bead-d*.033f,bead+d*.033f,.099f,srGold,srFar?4:9);
                    else Beam(bead-Y*.066f,bead+Y*(.231f-.023f*j),.058f,.071f,srGold);
                }
                WetTag(12);
                var neck=q+Y*.094f;
                Bar(neck,neck+Y*.53f,.183f,H("FFD890"),count);WetTag(6);
                Drum(neck+Y*.53f,neck+Y*.76f,.386f,.112f,srTeal,count);
                if(!srFar)foreach(int i in sides)foreach(int j in sides){
                    var leg=neck+d*.149f*i+n*.149f*j;
                    Bar(leg,leg+Y*.534f,.024f,srTeal,5);
                }
                WetTag(1);
                var outer=d*(r.added?1.79f:2.19f);
                var centre=r.At(t,0,1.48f)+outer;
                var hanger=p+Y*1.94f;
                Beam(hanger,hanger+d*.671f,.069f,.09f,srDark);
                if(!srFar){
                    WetLoop(centre,d,.388f,.081f,srRed,20);
                    foreach(int j in sides){
                        foreach(int k in sides){
                            var brace=(d*j+Y*k)*.274f;
                            var cross=(d*j-Y*k)*.068f;
                            Bar(centre+brace-cross,centre+brace+cross,.092f,srCloth,9);
                        }
                    }
                    Bar(centre+Y*.36f,centre+Y*.496f,.034f,srGold,6);WetTag(12);
                    for(int j=0;j<4;j++)WetLoop(centre-Y*.29f-n*(.019f*j+.102f),d,.254f,.019f,wetRope,14);
                    WetCord(centre+d*.25f-Y*.29f,centre+Y*.36f,.48f,.021f,wetRope,7);
                    WetTag(0);
                }else{
                    for(int j=0;j<9;j++){
                        Vector3 Ring(int k)=>centre+.391f*(d*Cos(k*PI/4.5f)+Y*Sin(k*PI/4.5f));
                        Beam(Ring(j),Ring(j+1),.149f,.143f,j%2==0?srRed:srCloth);
                    }
                    WetTag(12);
                }
            }
            SrPart("Wader "+r.Name,0);
        });
    }
 }
}
