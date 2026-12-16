using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const float poolLevel=1.48f;
    static Vector3 Bath(float x,float h,float z)=>P(SeaAxis(-832)+112+x,h,-832+z);
    static Vector3 Dry(float x,float z)=>Bath(x,poolLevel,z);
    Vector3 Coil(int i,float offset=0){
        float f=i/108f;float a=f*3*PI+PI;
        return Bath(-48,Lerp(walkH,poolLevel,f),0)+Horiz(a)*(36+offset);
    }
    void SaltSpiral(){
        var ramp=new List<Vector3>{Bath(-98,walkH,0),Bath(-91,walkH,0),Bath(-86,walkH,0)};
        for(int i=0;i<=108;i++)ramp.Add(Coil(i));
        ramp.Add(Dry(-12,5));ramp.Add(Dry(-10,8));ramp.Add(Dry(-6,9));
        Span("Pools spiral",ramp.ToArray(),4.45f,.69f,1,0,-9,(j,s)=>s<0&&(j==15||j==16));
        routes.Add(("Station to pools",new[]{Shore(-832,7.63f),ramp[1]}));
        for(int j=0;j<12;j++){
            int i=j==2?10:j*6;
            var v=Coil(i,-4.43f);
            var bottom=P(v.x,-15,v.z);
            Drum(bottom,v+Y*3.6f,1.44f,.86f,cream,14);
            Bar(bottom,bottom+Y*19,2.13f,indigo,14);
            for(int k=i;k<=108;k+=72){
                var a=Coil(k,-4.43f)-Y*1.31f;var b=Coil(k,2.43f)-Y*1.31f;
                Beam(a,b,1.15f,.87f,gun);Beam(a-Y*4,b,.69f,.63f,brass);
                Bar(a-Y*1.27f,a-Y*.45f,1.32f,bronze,12);
            }
            Bar(v+Y*3.62f,v+Y*3.95f,.91f,blueLamp,12);
        }
        for(int j=1;j<108;j++){
            var a=Coil(j,2.28f)-Y*.36f;var b=Coil(j+1,2.28f)-Y*.36f;
            Beam(a,b,.41f,1.21f,j%9==0?ox:jade);
        }
        LidoPart("Helical stair",1);
        var hub=Bath(-48,0,0);
        Drum(hub-Y*13,hub+Y*58,9.2f,5.13f,salt,28);
        for(int j=0;j<7;j++){
            var a=hub+Y*(9+j*7);
            Drum(a,a+Y*2.61f,9-j*.45f,9-j*.45f,j%2==1?H("BE4236"):ox,28);
        }
        Bar(hub+Y*57,hub+Y*59,7,gun,32);
        Bar(hub+Y*59,hub+Y*64,3.84f,lamp,24);
        Drum(hub+Y*64,hub+Y*68,5,.47f,glaze,24);
        for(int j=0;j<12;j++){
            var a=hub+Horiz(j*PI/6)*4;
            Bar(a+Y*58,a+Y*64,.13f,gun);
        }
        LidoPart("West leading light",0);
        Loop("Seaward draft","Lower air",hub+Y*46,24,79,.53f,1.28f);
    }
    static float ReachPool(float x)=>7+25*Pow(Clamp01(1-(x-12)/76),.77f);
    partial void GaleBaths(){
        SaltSpiral();
        // Landward apron. Two side passages frame a flush ramp down to the shallow shelf.
        foreach(int s in sides){
            Block(Bath(2,-4.26f,25.25f*s),20,11.48f,42.5f,cream);
            Block(Bath(12.15f,.34f,18*s),.39f,2.4f,28,indigo);
            Rail(Dry(-7.79f,s*12),Dry(-7.79f,s*46));
        }
        Rail(Dry(-7.79f,-12),Dry(-7.79f,6));
        Block(Bath(-2,-4.26f,0),12,11.48f,8,cream);
        var start=Dry(4,0);var end=Bath(12,-.036f,0);
        LidoPart("Bath threshold",1);
        Span("Sunken steps",new[]{start-X*.06f,start,end,end+X*.32f},7.67f,.6f,3);
        routes.Add(("From the spiral",new[]{Dry(-9,9),Dry(0,9),Dry(0,0),Dry(4,0)}));
        routes.Add(("Sunken return",new[]{Dry(2,0),start,end,Bath(16,-.036f,0)}));
        // Curved stone sea walls intercept waves before they reach the bathing ledge.
        for(int i=0;i<38;i++){
            int x=12+2*i,u=x+2;
            foreach(int s in sides){
                Vector3[] Cross(int a){
                    float z=ReachPool(a)*s;
                    return new[]{Bath(a,-11,z),Bath(a,-11,z+14.5f*s),Dry(a,z+14.5f*s),Dry(a,z)};
                }
                var p=Cross(x);var q=Cross(u);
                if(s<0)Join(p,q,cream,new[]{gun,stone,cream,glaze});else Join(q,p,cream,new[]{gun,stone,cream,glaze});
                if(i==0)Cap(p,stone,s>0);
                if(i==37)Cap(q,stone,s<0);
            }
        }
        Block(Bath(99.25f,-4.26f,0),22.5f,11.48f,43,cream);
        Drum(Bath(110,-10,0),Dry(110,0),22,21.5f,cream,48);
        LidoPart("Curved terraces",1);
        foreach(int s in sides){
            var edge=new List<Vector3>{Dry(0,38*s)};
            if(s<0){edge.Add(Dry(0,-43.71f));edge.Add(Dry(9,-43.71f));edge.Add(Dry(11.49f,-40));}
            for(int i=0;i<38;i++){
                int x=12+2*i,u=x+2;
                var a=Dry(x,s*ReachPool(x));var b=Dry(u,s*ReachPool(u));
                var l=Z*s;
                Beam(a+l*.31f,b+l*.31f,.63f,.037f,glaze);
                Beam(a+l*.78f,b+l*.78f,.31f,.042f,indigo);
                edge.Add(a+l*5);
                Beam(a+l*10.64f+Y*.18f,b+l*10.64f+Y*.18f,1.21f,.39f,shell);
                Beam(a+l*11.49f+Y*.39f,b+l*11.49f+Y*.39f,1.11f,.78f,tide);
                Beam(a+l*12.71f+Y*.58f,b+l*12.71f+Y*.58f,1.72f,1.16f,cream);
                Beam(a+l*14.24f-Y*1.44f,b+l*14.24f-Y*1.44f,1.08f,6.27f,shell);
                Beam(a+l*14.24f+Y*1.69f,b+l*14.24f+Y*1.69f,1.23f,.19f,glaze);
            }
            edge.Add(Dry(89,12*s));edge.Add(Dry(99,12*s));
            routes.Add((s==1?"North terrace":"South terrace",edge.ToArray()));
            Rail(Dry(-7.8f,46*s),Dry(12,46*s));
            Rail(Dry(88,21.31f*s),Dry(110,21.31f*s));

        }
        for(int i=0;i<24;i++){
            Vector3 Bow(int j)=>Dry(110,0)+Horiz(-PI*.5f+j*PI/24)*21.27f;
            Rail(Bow(i),Bow(i+1));
            Beam(Bow(i)-Y*1.42f,Bow(i+1)-Y*1.42f,1.06f,2.68f,indigo);
        }
        routes.Add(("Long shore",new[]{Dry(0,-38),Dry(0,38)}));
        routes.Add(("Two ends of the bow",new[]{Dry(99,-12),Dry(99,12)}));
        routes.Add(("Foam lookout",new[]{Dry(99,0),Dry(129,0)}));
        LidoPart("Azure margins",0);
        for(int x=12;x<88;x+=2){
            Vector3[] Tiles(int a){
                float w=ReachPool(a)+.13f;
                return new[]{Bath(a,-5,-w),Bath(a,-5,w),Bath(a,-.036f,w),Bath(a,-.036f,-w)};
            }
            Join(Tiles(x+2),Tiles(x),pearl);
        }
        Block(Bath(12,-2.96f,0),.12f,5.8f,64,glaze);
        for(int j=-2;j<=2;j++){
            Block(Bath(49,-.025f,2.59f*j),68,.014f,.16f,indigo);
            foreach(int s in sides)Block(Bath(49+34*s,-.025f,2.59f*j),.19f,.014f,1.52f,indigo);
        }
        routes.Add(("Across the shallow basin",new[]{end+X, Bath(83,-.036f,0)}));
        LidoPart("Lane mosaic",3);
        Face(Bath(4,.372f,-4),Bath(4,.372f,4),Bath(12,.372f,4),Bath(12,.372f,-4),tide);
        for(int x=12;x<88;x+=2)Face(Bath(x,.372f,-ReachPool(x)),Bath(x,.372f,ReachPool(x)),
            Bath(x+2,.372f,ReachPool(x+2)),Bath(x+2,.372f,-ReachPool(x+2)),tide);
        LidoPart("Held tide",4,false);
        Loop("Circulation pump","Runoff",Bath(12,.63f,-4.33f),6,37,.32f,.87f);
        Loop("Reef wash","Runoff",Bath(125,1,-8),5,52,.42f,.66f);
        Arcade();BlueCup();LanternRoom();Bathers();WindLight();
    }
 }
}
