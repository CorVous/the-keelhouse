using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Color fired=H("BA5739"), paleFire=H("DE8552"), soot=H("5E3630"), midnight=H("273863"), poolGreen=H("278F8A");
    // Twelve tapered courses enclose a continuous hollow flue. Each arched opening
    // is cut into both faces of the shell and has its own radial brick reveals.
    void Hood(Vector3 c,float r,float top,float face,bool large,bool oven){
        int count=96;
        float angleStep=2*PI/count;
        int half=oven?6:4;
        float u=oven?.28f:.49f;
        float crown=oven?3.08f:4.34f;
        float spring=crown-r*Sin(half*angleStep);
        var clay=oven?soot:large?fired:H("BF734F");
        float[] heights=oven?new[]{0,3.17f,3.57f,4.32f,top}:new[]{0,4.39f,8.43f,top*.44f,top*.56f,top*.68f,top*.84f,top};
        float[] scales=oven?new[]{1f,1,.92f,.78f,.61f}:new[]{1f,1,1,.927f,.67f,.435f,.346f,.311f};
        Vector3 Radial(int j)=>Rad(face+j*angleStep);
        Vector3 Point(int j,float h,float radius)=>c+Radial(j)*radius+Y*h;
        float Edge(int i){
            float a=Sin(i*angleStep)/Sin(half*angleStep);
            return spring+(crown-spring)*Sqrt(Max(0,1-a*a));
        }
        for(int j=-48;j<48;j++){
            bool entry=j>=-half&&j<half;
            bool loft=large&&!oven&&j>=21&&j<27;
            for(int t=0;t<heights.Length-1;t++){
                float a=t==0&&entry?Edge(j):heights[t],b=t==0&&entry?Edge(j+1):heights[t],h=heights[t+1];
                if(loft&&t==1){a=b=7.96f;}
                float r0=r*scales[t],r1=r*scales[t+1];
                var p=Point(j,a,r0);var q=Point(j+1,b,r0);
                var g=Point(j,a,r0-u);var l=Point(j+1,b,r0-u);
                var high=Point(j,h,r1);var highB=Point(j+1,h,r1);
                var inside=Point(j,h,r1-u);var insideB=Point(j+1,h,r1-u);
                Face(p,high,highB,q,clay);
                Face(g,l,insideB,inside,oven?H("5C3B34"):H("995035"));
                if(t==heights.Length-2)Face(high,inside,insideB,highB,soot);
                if(t==0&&entry||t==1&&loft)Face(p,q,l,g,soot);
                if(t==0&&loft){
                    var m=Point(j,5.4f,r);var n=Point(j+1,5.4f,r);var f=Point(j,5.4f,r-u);var k=Point(j+1,5.4f,r-u);
                    Face(high,m,n,highB,clay);Face(inside,insideB,k,f,clay);Face(m,f,k,n,clay);
                }
            }
            if(!entry)continue;
            var brickColor=j%3==0?ochre:paleFire;
            Vector3 ArchBrick(int i,float add,float reach){
                float f=Asin(Clamp(Sin(i*angleStep)/Sin(half*angleStep),-1,1));
                return c+Rad(face+Asin(Clamp((crown-spring+add)*Sin(f)/r,-1,1)))*(r+reach)+Y*(spring+(crown-spring+add)*Cos(f));
            }
            Vector3[] Cut(int i)=>new[]{ArchBrick(i,0,0),ArchBrick(i,0,.139f),ArchBrick(i,.33f,.139f),ArchBrick(i,.33f,0)};
            Join(Cut(j),Cut(j+1),brickColor);
        }
        foreach(int s in sides){
            int i=s*half;
            var a=Point(i,0,r);var b=Point(i,0,r-u);
            Face(a,b,b+Y*spring,a+Y*spring,soot);
            Beam(a+Radial(i)*.06f,a+Radial(i)*.06f+Y*spring,.23f,.23f,paleFire);
            if(large&&!oven){
                var p=Point(24+3*s,5.4f,r);var q=p-Radial(24+3*s)*u;
                Face(p,p+Y*2.56f,q+Y*2.56f,q,soot);
            }
        }
        for(int j=1;j<heights.Length;j++){
            var p=c+Y*(heights[j]-.067f);
            RingAt(p,r*scales[j]+.044f,oven?.076f:.138f,gun,64);
            if(j==1||j==4||j==heights.Length-1)RingAt(p+Y*.19f,r*scales[j]+.018f,.071f,iron,64);
            if(!oven)for(int i=0;i<12;i++){
                var foot=p+Radial(8*i)*(r*scales[j]+.09f);
                Block(foot,.16f,.34f,.16f,bronze);
                if(j>1&&!large){
                    var prev=Point(i*8,heights[j-1],r*scales[j-1]+.1f);
                    Beam(prev,foot,.15f,.16f,gun);
                }
            }
        }
    }
    void Hovels(){
        var c=Firing;var outwards=Rad(-PI*.25f);var left=Rad(PI*.25f);
        Hood(c,6,28,-PI*.25f,true,false);
        Hood(c,3.07f,5.24f,-PI*.25f,true,true);
        Bar(c+Y*5.18f,c+Y*5.4f,2.81f,soot,48);
        FirePart("Cold oven and bottle",1);
        var outer=Wt(-9,45);
        Hood(outer,5.51f,36,0,false,false);
        Hood(outer,2.84f,5.78f,0,false,true);
        Drum(outer+Y*5.74f,outer+Y*7.65f,1.78f,.49f,gun,24,false);
        Bar(outer+Y*7.6f,outer+Y*16,.51f,gun,20);
        FirePart("Second firing",1);
        var door=c+outwards*5.81f;
        foreach(int s in sides){
            var hinge=door+left*s*1.59f;
            var free=hinge+outwards*1.48f+left*s*.27f;
            for(int i=0;i<8;i++){
                var a=Vector3.Lerp(hinge,free,i*.125f);
                var b=Vector3.Lerp(hinge,free,(i+1)*.125f);
                float h=2.98f+.95f*Sqrt(1-Pow((8-i)*.121f,2));
                Beam(a+Y*h*.5f,b+Y*h*.5f,.124f,h-.052f,i%2==0?wood:umber);
            }
            foreach(float h in new[]{.36f,1.61f,2.57f}){
                Beam(hinge+Y*h,free+Y*h,.179f,.141f,iron);
                Bar(hinge+Y*(h-.18f),hinge+Y*(h+.18f),.121f,gun);
                for(int i=1;i<5;i++){
                    var t=Vector3.Lerp(hinge,free,.212f*i)+Y*h;
                    Bar(t-left*.104f,t+left*.104f,.04f,brass,6);
                }
            }
            var handle=free-outwards*.19f+left*s*.12f+Y*1.17f;
            Bar(handle-left*.15f,handle+left*.16f,.047f,bronze);
            for(int j=0;j<16;j++){
                Vector3 T(int i)=>handle-Y*.124f+(Y*Cos(i*PI/8)+outwards*Sin(i*PI/8))*.146f;
                Bar(T(j),T(j+1),.021f,gun,6);
            }
        }
        FirePart("Oaken wickets",2);
        KilnWalk();
        var ring=new List<Vector3>{c,c+outwards*4.42f};
        for(int i=1;i<=40;i++)ring.Add(c+Rad(-PI*.25f+i*PI/20)*4.42f);
        routes.Add(("Hovel annulus",ring.ToArray()));
        routes.Add(("Enter the cool kiln",new[]{Wt(0,16.2f),c+outwards*9.1f,c}));
        routes.Add(("West service lane",new[]{Wt(-19,16),Wt(-19,51)}));
        routes.Add(("The next firing",new[]{Wt(0,35),Wt(0,45),outer+X*3.63f}));
        for(int j=0;j<7;j++){
            var a=outer+X*2.76f+Z*(j-3)*.34f;
            Block(a+Y*1.16f,.28f,2.32f,.32f,j%2==1?soot:fired);
            Beam(a+X*.22f+Y*.12f,a+X*.22f+Y*2.32f,.07f,.09f,gun);
        }
        Block(outer+X*2.96f+Y*1.38f,.19f,.17f,2.58f,gun);
        foreach(int j in new[]{-1,1})Block(outer+X*3.07f+Y*1.8f+Z*.39f*j,.13f,.067f,.32f,lamp);
        for(int i=0;i<=6;i++){
            var a=c+outwards*1.61f+left*(i-3)*.5f;
            Bar(a+Y*2.93f,a+Y*5.27f,.023f,gun,5);
            Lantern(a+Y*2.73f,false);
        }
        Loop("Kiln throat","Lower air",outer+Y*2,5,26,.38f,.65f);
        FirePart("Kiln props",3);
    }
    void KilnWalk(){
        Vector3 G(int i,float extra=0)=>Firing+Rad(PI*(21+i)/24)*(7.37f+extra)+Y*(5.4f*Clamp01(i/21f));
        var path=new List<Vector3>();
        for(int i=0;i<=40;i++)path.Add(G(i));
        Span("Potters gallery",path.ToArray(),2.19f,.247f,0,0,-9,(j,s)=>s<0&&(j==33||j==34));
        Span("Inside the chimney",new[]{G(33,-1),G(33,-5.17f)},1.86f,.22f,0);
        routes.Add(("Upper threshold",new[]{G(33),G(33,-5.3f),Firing+Y*5.4f}));
        var lead=(G(0)-G(1));lead.y=0;lead.Normalize();
        routes.Add(("Potters stair foot",new[]{Wt(-19,32),G(0)+lead*3,G(0),G(3)}));
        for(int i=1;i<40;i+=2){
            if(i>=18&&i<=24)continue;
            var p=G(i,1.06f)-Y*.37f;
            var a=G(i,-1.55f)-Y*.37f;
            Beam(a,p,.161f,.27f,iron);
            Beam(a-Y*1.73f,p,.114f,.149f,bronze);
            if(i>=9){
                var d=(p-a).normalized;
                for(int j=0;j<12;j++){
                    Vector3 Knot(int k)=>a+d*.81f-Y*.597f+.336f*(d*Cos(k*PI/6)+Y*Sin(k*PI/6));
                    Beam(Knot(j),Knot(j+1),.08f,.081f,gun);
                }
            }
        }
        var stop=Rad(PI*61/24+PI/2)*.66f;
        Beam(G(40)-Y*.12f,G(40)+stop-Y*.12f,2.19f,.24f,plank);
        foreach(int side in sides)Rail(G(40,1.07f*side),G(40,1.07f*side)+stop);
        Rail(G(40,-1.07f)+stop,G(40,1.07f)+stop);
        for(int j=0;j<32;j++){
            if(j==3||j==4)continue;
            Vector3 Edge(int k)=>Firing+Rad(k*PI/16)*2.71f+Y*5.4f;
            Rail(Edge(j),Edge(j+1));
        }
        FirePart("Cast brackets",3);
        // Keep a fired impression of each coast here after the reef leaves.
        var p0=Firing+Y*5.4f;
        for(int i=0;i<13;i++){
            var a=PI*(.43f+i*.134f);var d=Rad(a);
            var p=p0+d*2.04f;
            Bar(p,p+Y*.82f,.056f,bronze);
            Bar(p,p+Y*.12f,.206f,gun,12);
            Bar(p+Y*.82f,p+Y*.87f,.25f,brass,20);
            var center=p+Y*.87f;
            for(int j=0;j<22;j++){
                Vector3 Wave(int k,float radius,float y){
                    float u=k*PI/11;
                    float r=radius*(1+.23f*Sin(3*u+i)+.14f*Cos(6*u+i*.3f));
                    return center+Rad(u)*r+Y*y*(.082f+.039f*Sin(u*3+i)+.019f*Sin(8*u));
                }
                var q=Wave(j,.202f,0);var s=Wave(j,.18f,1);var t=Wave(j+1,.18f,1);
                Face(q,s,t,Wave(j+1,.202f,0),pearl);
                Face(s,Wave(j,.073f,1),Wave(j+1,.073f,1),t,i==5?ochre:salt);
                Face(Wave(j,.073f,1),center,center,Wave(j+1,.073f,1),glaze);
            }
            for(int j=0;j<3;j++){
                var q=center-d*.24f+Y*(.01f+.031f*j);
                Bar(q,q-Y*.04f,.019f,ochre,5);
            }
        }
        FirePart("Thirteen old coasts",6);
        Loop("Thirteen islands","Shell chimes",p0+Y*.61f,1,7,.25f,.63f);
    }
 }
}
