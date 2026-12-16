using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Clinker planking follows a full midship section and fine, rising ends.
    static float SectionU(float d)=>(d-42)/12;
    static float Breadth(float d){
        float u=SectionU(d);
        return .084f+2.84f*Pow(Max(0,1-u*u),.79f)*(1-.116f*u);
    }
    static Vector3 PlankPoint(int side,float d,float t,float proud=0){
        float u=SectionU(d);
        float x=Breadth(d)*(.041f+.959f*Sin(t*1.64f))+proud;
        float y=-1.83f+2.87f*Pow(t,1.53f)+Pow(u,4)*(1.32f-.53f*t);
        return Slip(side*x,d,y);
    }
    void GreenBoat(){
        float[] frames={30,30.3f,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,53,53.7f,54};
        foreach(int s in sides){
            for(int j=1;j<frames.Length;j++){
                float a=frames[j-1],b=frames[j];
                bool gate=s==1&&a>=37&&b<=40;
                int boards=gate?6:8;
                for(int k=0;k<boards;k++){
                    float l=k/8f,u=(k+1)/8f;
                    Color c=k==7?ivy:k==6?cream:k==1?peel:k==0?ox:k%2==0?H("086951"):H("108662");
                    var p=PlankPoint(s,a,l,.04f);var q=PlankPoint(s,b,l,.04f);
                    var t=PlankPoint(s,a,u);var v=PlankPoint(s,b,u);
                    Face(p,q,v,t,c);
                    Face(p,q,PlankPoint(s,b,l),PlankPoint(s,a,l),eel);
                    Face(PlankPoint(s,a,l,-.07f),PlankPoint(s,b,l,-.07f),PlankPoint(s,b,u,-.07f),PlankPoint(s,a,u,-.07f),k>=6?plank:wood);
                    if(j>1&&j<frames.Length-1&&k>=4)
                        Beam(PlankPoint(s,a,l,-.147f),PlankPoint(s,a,u,-.147f),.108f,.119f,umber);
                }
                if(!gate){
                    var p=PlankPoint(s,a,1);var q=PlankPoint(s,b,1);
                    Beam(p,q,.32f,.157f,cork);
                    Beam(p+Y*.083f,q+Y*.083f,.19f,.036f,brass);
                    if(a>=32&&a<=51){
                        var o=p+Y*.131f;
                        Bar(o-Y*.168f,o+Y*.049f,.041f,gun,7);
                        if(a%3==0){
                            Bar(p-X*.209f,p+X*.209f,.053f,bronze,10);
                            Bar(p+Y*.161f-X*.084f,p+Y*.161f+X*.084f,.037f,gun,7);
                        }
                    }
                }
            }
        }
        foreach(float d in new[]{30,54})Beam(Slip(0,d,-.67f),Slip(0,d,2.04f),.277f,.26f,wood);
        Beam(Slip(0,31,-1.76f),Slip(0,53,-1.76f),.38f,.27f,umber);
        foreach(float d in new[]{37,40})Beam(PlankPoint(1,d,.72f),PlankPoint(1,d,1),.18f,.19f,brass);
        CapePart("Cormorant strakes",0);
        for(int j=1;j<frames.Length;j++){
            float a=frames[j-1],b=frames[j];
            Vector3[] Sole(float d){
                float w=Breadth(d)*.96f;
                return new[]{Slip(-w,d),Slip(w,d),Slip(w,d,-.139f),Slip(-w,d,-.139f)};
            }
            Join(Sole(a),Sole(b),wood,new[]{plank,wood,wood,wood});
            for(int k=-6;k<=6;k++){
                float x=k*.369f;
                if(Abs(x)+.02f>Min(Breadth(a),Breadth(b))*.96f)continue;
                Face(Slip(x,a,.011f),Slip(x+.014f,a,.011f),Slip(x+.014f,b,.011f),Slip(x,b,.011f),H("37251B"));
            }
        }
        // Two removable shores socket into the gap in the gunwale.
        Beam(Slip(3.13f,37,-.112f),Slip(3.13f,40,-.112f),1.84f,.21f,wood);
        foreach(float d in new[]{37.16f,39.84f})Rail(Slip(2.77f,d),Slip(3.92f,d));
        foreach(int s in sides){
            for(int j=0;j<8;j++){
                float d=33.45f+2.22f*j;
                if(s==1&&(j==2||j==3))continue;
                float x=Min(Breadth(d-1),Breadth(d+1))*.66f*s;
                var q=Slip(x,d);
                Beam(q+Y*.469f+Z*.881f,q+Y*.469f-Z*.881f,.573f,.102f,cork);
                foreach(var t in sides)Block(q+Z*t*.637f+Y*.246f,.418f,.49f,.152f,marine);
                Block(q+Y*.26f,.447f,.314f,1.33f,ivy);
                Block(q+Y*.297f-X*s*.228f,.03f,.106f,.224f,brass);
            }
        }
        foreach(float d in new[]{32.1f,50.85f}){
            var q=Slip(0,d);
            Block(q+Y*.52f,1.24f,1.04f,.964f,wood);
            Block(q+Y*1.06f,1.36f,.14f,1.06f,cork);
            foreach(int s in sides)Bar(q+X*.44f*s+Y*1.11f,q+X*.44f*s+Y*1.42f,.079f,brass,10);
        }
        CapePart("Boarding boards",0);
        for(int i=0;i<6;i++){
            float d=40+(i%3)*1.17f;
            var a=Slip(-2.34f+i/3*.18f,d-3.96f,.721f+(i%3)*.075f);
            var b=a-Z*6.21f-Y*1.366f;
            Bar(a,b,.044f,cork,8);
            Drum(b,b-Z*1.036f-Y*.228f,.056f,.116f,wood,6);
            Bar(a,a-Z*.39f-Y*.086f,.058f,marine,8);
        }
        foreach(float d in new[]{35,45}){
            var p=Slip(-2.49f,d,.75f);
            Bar(p-X*.357f,p+X*.54f,.046f,gun,8);
            Bar(p+X*.54f,p+X*.54f+Y*.43f,.041f,gun,8);
        }
        var bow=Slip(0,50.85f,1.19f);
        Bar(bow,bow+Y*.19f,.24f,brass,28);
        Bar(bow+Y*.19f,bow+Y*.201f,.217f,bone,32);
        for(int j=0;j<32;j++){
            var v=Rad(j*PI/16);
            Beam(bow+v*.207f+Y*.206f,bow+v*(j%4==0?.127f:.168f)+Y*.206f,.011f,.006f,gun);
        }
        foreach(int t in sides)Beam(bow+Y*.215f,bow+Z*.172f*t+Y*.215f,.041f,.015f,t<0?ox:gun);
        Lettering("CORMORANT",bow-Y*.45f+Z*.49f,-X,.138f,cream);
        foreach(int s in sides){
            var post=Slip(s*1.48f,46.7f,.7f);
            for(int j=0;j<4;j++)RingAt(post+Y*(j*.06f),.347f+j*.022f,.051f,rope,20);
            foreach(int d in new[]{35,43,48}){
                var c=PlankPoint(s,d,.776f,.29f);
                Bar(c-Y*.524f,c+Y*.39f,.189f,canvasWhite,12);
                Bar(c-Y*.529f,c-Y*.406f,.195f,ox,12);
                Bar(c+Y*.253f,c+Y*.394f,.195f,ox,12);
                Bar(c+Y*.389f,PlankPoint(s,d,1),.029f,rope,7);
                Line(PlankPoint(s,d,1),PlankPoint(s,d+1,1),.21f,.028f,rope);
            }
        }
        var helm=Slip(0,32.1f,1.26f);
        Bar(helm-Y*.24f,helm+Y*.26f,.129f,gun,14);
        Bar(helm+Y*.26f,helm+Y*.17f-X*1.13f-Z*.52f,.061f,wood,10);
        Bar(helm+Y*.17f-X*1.13f-Z*.52f,helm+Y*.14f-X*1.32f-Z*.615f,.077f,bronze,10);
        CapePart("Oars and compass",4,false);
        for(int t=-1;t<=1;t++){
            float x=t*15;
            float d=t==0?42:t<0?67:118;
            foreach(int s in sides){
                Beam(Slip(x+1.2f*s,d-9,-2.086f),Slip(x+1.2f*s,d+9,-2.086f),.239f,.28f,gun);
                for(int j=-2;j<=2;j++){
                    var a=Slip(x,d+j*3.8f,-2.02f);
                    Beam(a,a+X*s*1.19f,.26f,.264f,bronze);
                    var outboard=a+X*s*2.97f+Y*1.387f;
                    Beam(a+X*s*1.19f,outboard,.274f,.242f,peel);
                    Beam(outboard,outboard-X*s*.918f+Y*.039f,.482f,.193f,wood);
                }
            }
        }
        CapePart("Launch cradles",1);
        routes.Add(("Board Cormorant",new[]{Slip(5.5f,38.5f),Slip(3.76f,38.5f),Slip(2,38.5f),Slip(0,38.5f)}));
        routes.Add(("Stern to compass",new[]{Slip(0,33.23f),Slip(0,39),Slip(0,48),Slip(0,49.81f)}));
    }
 }
}
