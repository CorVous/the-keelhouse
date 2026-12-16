using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Port-side service slip. Starboard is the boarding side for the outgoing reef.
    static Vector3 Tug(float x,float y,float t)=>P(312+x,2.1f+y,-3356+t);
    partial void LaunchYard(){
        var start=P(202,25,-3344);
        var run=Curve(start,P(202,25,-3360),P(212,22.45f,-3379),P(238,15.9f,-3385),
            P(277,5,-3385),P(286,2.1f,-3384));
        Span("Slip descent",run.Where((p,i)=>i%3==0||i==run.Length-1).ToArray(),4.5f,.56f,0,18,-43);
        routes.Add(("Towpath seam",new[]{P(202,25,-3336),start,P(202,25,-3351)}));
        var returnPath=Curve(P(293,2.1f,-3314),P(293,2.1f,-3289),P(276,6.5f,-3265),P(248,15,-3231),P(221,23,-3201),P(207.23f,25,-3198));
        Span("Return from slip",returnPath.Where((p,i)=>i%3==0||i==returnPath.Length-1).ToArray(),3.91f,.55f,1,21,-43);
        routes.Add(("Towpath north join",new[]{P(218,23.63f,-3200),P(207.23f,25,-3198),P(202,25,-3198)}));
        Block(P(293,1.56f,-3351),14,1.08f,74,wood);
        for(int i=0;i<10;i++){
            var p=P(293,1.19f,-3386+i*7.87f);
            Beam(p-X*7.57f,p+X*7.57f,.82f,.84f,iron);
            foreach(int s in sides){
                var q=p+X*s*6.33f;
                Drum(q-41*Y,q,.71f,.57f,gun,10);
                if(i%2==0){
                    Drum(q+Y*.9f,q+1.72f*Y,.34f,.32f,iron,12);
                    Drum(q+1.74f*Y,q+1.89f*Y,.44f,.46f,gilt,12);
                }
            }
        }
        Rail(P(286.2f,2.1f,-3381),P(286.2f,2.1f,-3314));
        Rail(P(286,2.1f,-3387.8f),P(300,2.1f,-3387.8f));
        foreach(int s in sides){
            var p=P(293+s*5.9f,2.1f,-3322);
            Beam(p,p+Y*8,.43f,.43f,ox);Beam(p+Y*6.1f,p+Y*8-X*2*s,.26f,.23f,bronze);
        }
        Block(P(293,10.07f,-3322),13.51f,.43f,.47f,iron);
        PlaceTile(3,P(293,7.74f,-3322.14f),4.88f,Quaternion.AngleAxis(90,Y));
        foreach(int s in sides)Bar(P(293+s*1.22f,9.64f,-3322.14f),P(293+s*1.22f,10.07f,-3322.14f),.048f,gun);
        // The capstan shed is open on the seaward side to allow the tail to run out.
        foreach(int s in sides)foreach(int k in sides){
            var p=P(289.13f+s*2.46f,2.1f,-3366+k*7.32f);
            Beam(p,p+Y*5.11f,.264f,.264f,wood);
            Beam(p+Y*3.39f,p+Y*5-X*s*1.51f,.18f,.18f,wood);
        }
        foreach(int s in sides)Beam(P(289.13f+s*3.1f,7.11f,-3366),P(289.13f,8.42f,-3366),16.61f,.22f,ox);
        foreach(float t in new[]{-3370,-3363}){
            var b=P(289.32f,2.1f,t);
            Drum(b,b+Y*.38f,1.48f,1.46f,gun,18);
            Drum(b+Y*.38f,b+Y*1.89f,1.19f,1.05f,bronze,18);
            Drum(b+Y*1.83f,b+Y*2.1f,1.35f,1.4f,gun,18);
            for(int j=0;j<10;j++)RingAt(b+Y*(.48f+j*.133f),1.221f-.011f*j,.136f,rope,20);
            Bar(b+Y*2.11f,b+Y*2.35f,.62f,gilt,14);
        }
        FinishPart("Tow office and capstan floor",0);
        routes.Add(("Capstan quay",new[]{run.Last(),P(294,2.1f,-3384),P(294,2.1f,-3347),P(293,2.1f,-3314)}));
        Workboat();
        HollowFreight();
        Loop("Idling quay","Runoff",P(301,1,-3359),3,39,.53f,.86f);
        Loop("Cleats under load","Cable strain",P(295,3,-3365),2,37,.41f,.77f);
    }
    void Workboat(){
        var sections=new(float t,float w)[]{(-18,1.1f),(-16,3.7f),(-11,5.96f),(-6,6.33f),(8,6.33f),(14,5.6f),(17,4.72f)};
        Vector3[] Hull(float t,float w){
            Vector3 H(float scale,float y)=>Tug(w*scale,y,t);
            return new[]{H(-.53f,-5.91f),H(.53f,-5.91f),H(.91f,-3.8f),H(1,-.49f),
                H(1.03f,-.33f),H(1,0),H(-1,0),H(-1.03f,-.33f),H(-1,-.49f),H(-.91f,-3.8f)};
        }
        Vector3[] previous=null;
        foreach(var sec in sections){
            var cut=Hull(sec.t,sec.w);
            if(previous==null)Cap(cut,iron,false);
            else Join(previous,cut,gun,new[]{gun,ox,glaze,black,ochre,slate,ochre,black,glaze,ox});
            previous=cut;
        }
        Cap(previous,glaze,true);
        foreach(int s in sides){
            for(int j=1;j<sections.Length;j++){
                var a=sections[j-1];var b=sections[j];
                Vector3 Edge(float t,float w)=>Tug(s*(w-.19f),0,t);
                if(s<0&&b.t==14){
                    Rail(Edge(8,a.w),Edge(8.46f,6.24f));
                    Rail(Edge(11.65f,5.84f),Edge(14,b.w));
                }else Rail(Edge(a.t,a.w),Edge(b.t,b.w));
            }
            for(int j=-2;j<=2;j++){
                var p=Tug(s*6.51f,-1.21f,j*4);
                Eyelet(p,.83f,.245f,.44f,black,20);
                Bar(Tug(s*6.1f,.12f,j*4),p+Y*.72f,.067f,rope,7);
            }
            var p0=Tug(-5,.02f,s*12);
            Drum(p0,p0+Y*.59f,.21f,.21f,iron,12);
            Bar(p0+Y*.59f,p0+Y*.69f,.29f,gilt,12);
            Line(p0+Y*.53f,P(299.33f,2.85f,s<0?-3370.26f:-3338.78f),.98f,.075f,rope);
            Block(Tug(s*3.54f,.46f,-2),.16f,.92f,11,cream);
            Block(Tug(s*3.54f,3.03f,-2),.19f,.5f,11,cream);
            for(int j=0;j<=5;j++)Block(Tug(s*3.54f,1.78f,-7.5f+2.2f*j),.18f,2,.133f,wood);
            Block(Tug(s*2.21f,1.64f,3.5f),2.65f,3.28f,.18f,cream);
            Bar(Tug(s*2.6f,3.27f,1.9f),Tug(s*2.6f,7.11f,1.9f),.68f,ox,16);
            Bar(Tug(s*2.6f,6.54f,1.9f),Tug(s*2.6f,7.13f,1.9f),.7f,gun,16);
            var c=Tug(s*2.44f,0,-1.6f);
            Block(c+Y*.36f,1.18f,.71f,4.21f,wood);
            Block(c+Y*.77f,1.2f,.143f,4.17f,indigo);
            Block(c+Y*1.03f+X*s*.55f,.134f,.59f,4.19f,indigo);
        }
        Block(Tug(0,.47f,-7.5f),7.21f,.94f,.18f,wax);
        for(int i=-2;i<=2;i++)Block(Tug(i*1.34f,1.98f,-7.5f),.11f,2.19f,.137f,wood);
        Block(Tug(0,3.16f,-7.5f),7.18f,.51f,.178f,cream);
        Block(Tug(0,3.37f,-2),8,.31f,12.7f,ox);
        Bar(Tug(0,3.47f,-2),Tug(0,11,-2),.168f,bronze);
        Beam(Tug(-2,9,-2),Tug(2,9,-2),.145f,.145f,cream);
        Block(Tug(0,.48f,-6.5f),4.14f,.96f,.83f,wood);
        Block(Tug(0,1,-6.5f),4.25f,.116f,.92f,bronze);
        foreach(int j in new[]{-1,0,1}){
            var p=Tug(1.43f*j,1.07f,-6.57f);
            Drum(p,p+Y*.15f,.24f,.2f,brass,16);
            Drum(p+Y*.149f,p+Y*.163f,.184f,.184f,wax,16);
            var w=p+.171f*Y;Beam(w,w+P(.1f,.001f,j*.106f),.019f,.012f,gun);
        }
        var helm=Tug(0,1.14f,-5.79f);
        Bar(helm-Z*.62f,helm,.067f,gun);
        for(int j=0;j<32;j++){
            Vector3 H(int i)=>helm+P(Sin(i*PI/16),Cos(i*PI/16),0)*.418f;
            Beam(H(j),H(j+1),.051f,.052f,wood);
            if(j%4==0)Beam(helm,H(j)*1.26f-helm*.26f,.046f,.046f,brass);
        }
        Rail(Tug(-1,0,-18),Tug(1,0,-18));Rail(Tug(-4.56f,0,17),Tug(4.56f,0,17));
        FinishPart("Tug Lark hull and wheelhouse",2);
        foreach(int s in sides)Block(Tug(s*3.54f,1.87f,-2),.035f,1.91f,10.99f,pearl);
        Block(Tug(0,1.91f,-7.51f),7.04f,1.99f,.033f,pearl);
        FinishPart("Lark windows",-2);
        Span("Gangplank",new[]{P(299.87f,2.1f,-3346),Tug(-5.63f,0,10)},2.71f,.22f,0);
        routes.Add(("Board Lark",new[]{P(294,2.1f,-3346),Tug(-4,0,10),Tug(0,0,10),Tug(0,0,4),Tug(0,0,-4.81f)}));
        routes.Add(("Lark bow",new[]{Tug(-4,0,10),Tug(-4.73f,0,3),Tug(-4.73f,0,-8),Tug(0,0,-14),Tug(4.65f,0,-8),Tug(4.8f,0,7),Tug(0,0,10)}));
    }
    void HollowFreight(){
        var start=Vector3.Lerp(P(895,83,-2450),P(879,37,-2910),.3f);
        var way=Curve(start-X*6.69f,P(852,68.97f,-2588),P(760,58,-2566),P(674,46,-2560),
            P(593,33,-2574),P(558,27,-2599),P(550,23,-2635));
        var ramp=way.Where((p,i)=>i%4==0||i==way.Length-1).ToArray();
        Span("Inspection swing bridge",ramp,4.76f,.84f,2);
        routes.Add(("Harbour arm join",new[]{start,ramp[0],ramp[1]}));
        // The bridge hangs over the channel from a second transverse rail.
        var head=P(744,171,-2562);
        foreach(int s in sides){
            var p=P(744+354*s,171,-2562);
            Beam(head,p,6.71f,9.3f,iron);
            Beam(head+Y*20,p+Y*20,4.26f,5,bronze);
            for(int j=0;j<12;j++){
                var q=head+X*(s*j*29.5f);var t=q+X*s*29.5f;
                Beam(q,t+Y*20,1.73f,2.04f,ox);Beam(q+Y*20,t,1.73f,2.04f,ox);
            }
            if(s==1){
                Beam(p,p-Y*184,11,13,slate);
                Beam(p-Y*80,p-X*80,7.48f,7.21f,bronze);
            }else{
                // Opposite end seats in the existing port derrick, leaving the vessel's mouth open.
                Beam(p,P(104,442,-2520),9,8,iron);
                Beam(p+Y*20,P(108,530,-2480),6.4f,6.4f,ox);
            }
        }
        for(int j=2;j<ramp.Length;j+=4){
            var q=ramp[j];var u=Vector3.Cross(Y,q-ramp[j-1]).normalized;
            if(q.z < -2603)continue;
            Beam(q-u*4-Y,q+u*4-Y,.41f,.63f,brass);
            foreach(int s in sides){
                var up=P(q.x+s*4,171,-2562);
                Bar(q+u*s*3.54f-Y,up,.21f,iron);
                Block(up-Y*5,1.8f,3.18f,3.23f,ochre);
            }
        }
        FinishPart("Transfer truss",2);
        var way2=Curve(ramp.Last(),P(548,21,-2660),P(538,15,-2730),P(521,12,-2790),P(503,11,-2833),
            P(508,11,-2892),P(526,12,-2947),P(522,10,-3011),P(507,8,-3077),P(504,8,-3094));
        var floats=way2.Where((p,i)=>i%5==0||i==way2.Length-1).ToArray();
        Span("Reef keelway",floats,5.2f,.71f,0);
        for(int j=0;j<floats.Length;j++){
            var p=floats[j];
            if(j%3==0||j==floats.Length-1){
                Block(P(p.x,-.68f,p.z),12.1f,2.69f,13.81f,iron);
                foreach(int s in sides){
                    var foot=P(p.x+s*4.45f,.61f,p.z);
                    Beam(foot,p+X*s*2.33f-Y*.81f,.59f,.6f,copper);
                    Beam(foot,p-X*s*2.33f-Y*.81f,.37f,.36f,gun);
                }
                Block(p-Y*.91f,6.42f,.61f,1.04f,bronze);
                var post=p+2.52f*X;
                Bar(post,post+Y*3.46f,.089f,iron);Lantern(post+Y*3.52f,false);
            }
        }
        var end=floats.Last();Block(end-Z*5-Y*.52f,15,1.04f,10.56f,wood);
        Block(P(end.x,-.7f,end.z-6),15,2.33f,10.41f,iron);
        foreach(int s in sides){
            Rail(end+X*s*7.4f,end+X*s*7.4f-Z*10.18f);
            Rail(end+X*s*7.4f,end+X*s*2.6f);
            foreach(int k in new[]{1,8})Bar(end+X*6*s-Z*k-Y*.93f,P(end.x+6*s,0,end.z-k),.38f,bronze,9);
        }
        Rail(end-X*7.4f-Z*10.18f,end+X*7.4f-Z*10.18f);
        FinishPart("Floating crib and ballast gauges",2);
        Ballast(floats);
        routes.Add(("Trial nose",new[]{floats[floats.Length-2],end,end-Z*8.6f}));
        Loop("Air in the new reef","Lower air",P(521,19,-2809),20,160,.63f,.79f);
    }
    void Ballast(Vector3[] floats){
        // The wet cells follow the actual lobed section of the departing reef.
        Vector3 Rib(float t,float a,float k){
            float r=155*k*(1-.32f*t*t)*(1+.078f*Cos(9*a+.7f*t)+.06f*Sin(3*a));
            return P(530+r*Cos(a-.21f)+20.925f*t,31+r*Sin(a-.21f)*.82f+13.95f*Cos(PI*t),-2856+221.65f*t);
        }
        foreach(float t in new[]{-.921f,-.634f,-.19f,.22f,.593f,.902f}){
            for(int j=0;j<54;j++){
                float a=j*PI/27,b=(j+1)*PI/27;
                Vector3[] Profile(float u)=>new[]{Rib(t-.033f,u,.626f),Rib(t-.019f,u,.551f),Rib(t+.019f,u,.551f),Rib(t+.033f,u,.626f)};
                Join(Profile(a),Profile(b),bone,new[]{pearl,j%5==0?bronze:stone,bone,slate});
                if(j<29){
                    Beam(Rib(t,a,.544f),Rib(t,b,.544f),1.48f,1.7f,glaze);
                    if(j%4==2)Beam(Rib(t,a,.537f),Rib(t,b,.537f),.48f,.51f,blueLamp);
                }
            }
        }
        for(int s=0;s<2;s++){
            float a=s==0?.61f:2.95f;
            for(int j=0;j<32;j++){
                float t=j/16f-1;
                Bar(Rib(t,a,.522f),Rib(t+.0625f,a,.522f),.94f,bronze);
                Bar(Rib(t,a+.049f,.524f),Rib(t+.0625f,a+.049f,.524f),.57f,glaze);
            }
            foreach(float t in new[]{-.92f,-.63f,-.19f,.22f,.59f,.90f}){
                var p=Rib(t,a,.522f);var basePt=P(p.x,-6,p.z);
                Drum(basePt,p,4.9f,2.07f,s==1?ox:glaze,14);
                foreach(float y in new[]{2f,5.5f,7f,9f,14f}){
                    var q=basePt+Y*(6+y);
                    Drum(q,q+Y*.71f,4.92f,4.92f,y==9?lamp:bronze,14);
                }
                Beam(p,Rib(t,a,.621f),3,4,iron);
            }
        }
        FinishPart("Ballast ring frames",3);
        // Tie the twin pilot lines to the port rail and leave the starboard view open.
        for(int i=0;i<floats.Length-1;i++){
            var a=floats[i];var b=floats[i+1];
            var bracket=a-X*2.54f;
            Bar(bracket-Y*.71f,bracket+Y*2.59f,.09f,iron,6);
            Line(bracket+Y*2.57f,b-X*2.54f+Y*2.57f,.45f,.049f,bronze);
            if(i%3==0){
                var h=bracket+Y*1.56f;
                Block(h,.37f,.78f,.72f,glaze);
                Bar(h,h+X*.221f,.24f,brass,16);
                Bar(h+.22f*X,h+X*.235f,.201f,wax,16);
                Beam(h+X*.24f,h+X*.24f+P(0,.15f,Sin(i)*.12f),.021f,.022f,ox);
            }
        }
        Bar(floats.Last()-X*2.54f,floats.Last()-X*2.54f+Y*2.58f,.09f,iron,6);
        var point=floats.Last()-Z*6+X*4;
        Drum(point,point+Y*.8f,.89f,.71f,stone,16);
        Drum(point+Y*.79f,point+Y*.89f,.94f,.94f,bronze,32);
        PlaceTile(2,point+.911f*Y,1.92f,Quaternion.AngleAxis(90,Z));
        FinishPart("Air manifold indicators",2);
    }
    partial void SeaShots(Action<string,Vector3,Vector3,float> shot){
        shot("15 Slip",P(294,3.73f,-3376),P(316,6,-3356),71);
        shot("16 Tug",P(275,7.17f,-3386),P(311,6,-3352),65);
        shot("17 Dispatch",P(293,3.71f,-3330),P(293,6.87f,-3322),64);
        shot("18 Bridge",Tug(.73f,1.62f,-2.68f),Tug(0,1.29f,-6.62f),81);
        shot("19 Swing",P(884,70.54f,-2588),P(581,32,-2666),69);
        shot("20 Inshore",P(558,28.63f,-2599),P(544,28,-2689),77);
        shot("21 Throat",P(504,12.65f,-2841),P(518,26,-2980),79);
        shot("22 Departure",P(504,9.64f,-3102),P(518,29,-2953),78);
    }
 }
}
