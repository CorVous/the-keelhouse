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
    const float postTop=12.7f,postLow=-8;
    static Vector3 PostPt(float x,float z,float h=0)=>P(500+x,806+h,2340+z);
    static Vector3 OutD(float a)=>P(Cos(a*Deg2Rad),0,Sin(a*Deg2Rad));
    static Vector3 Dv(float a,float r,float h=0)=>PostPt(0,0,h)+OutD(a)*r;
    static readonly Color tileD=H("BE5940"),rustD=H("98432E"),darkD=H("4D2E23"),goldD=H("E7A341"),inkD=H("204661"),paperD=H("FFF1D5"),patinaD=H("427876");
    readonly List<string> toeD=new List<string>();
    Vector3[] bridgeD,secondD;
    void PostBase(Vector3 p,float r){
        var foot=Physics.RaycastAll(p,-Y,276).Where(h=>h.collider.name.Contains("Daylight vault")||h.collider.name.StartsWith("05  Transverse")).OrderBy(h=>h.distance).First();
        toeD.Add($"{p:F2} to {foot.point:F2} {foot.collider.name} {foot.distance:F2} m");
        var v=foot.point;
        Drum(v-Y*r*1.8f,p,r*1.3f,r,inkD,10);
        Drum(v-Y*r*1.9f,v+Y*r*1.45f,r*2.15f,r*1.44f,copper,10);
        Bar(p-Y*2*r,p+Y*.33f,r*1.34f,bronze,10);
        for(float h=14;h<foot.distance-6;h+=24)Bar(p-Y*h,p-Y*(h+1),r*1.475f,bronze,10);
    }
    void PostWalk(string tag,float start,float end,float radius,float h){
        int n=CeilToInt(Abs(end-start)/5);
        routes.Add((tag,Enumerable.Range(0,n+1).Select(i=>Dv(Lerp(start,end,i/(float)n),radius,h)).ToArray()));
    }
    void PostWays(){
        var foot=RailBed(P(398.25f,807,2606))+Y*.032f;
        var first=RailBed(P(404,812,2600))+Y*.028f;
        var high=RailBed(P(404,850,2474))+Y*.028f;
        routes.Add(("From the station",new[]{P(396,812.7f,2650),P(396,812.7f,2641),foot,P(400,807.2f,2603),first}));
        routes.Add(("Road between bridges",new[]{first,P(401,808.2f,2600),P(401,848.13f,2474),high}));
        bridgeD=PostBridge("Basket run",4.2f,first,first+X*9,P(446,806,2595),P(483,802,2568),P(500,799,2508),
            P(486,799,2443),P(498,805,2388),P(500,806,2365),Dv(90,14.11f));
        secondD=PostBridge("Roof shortcut",3.46f,high,high+X*9,P(431,847,2472),P(455,834,2440),P(467,825,2399),
            Dv(120,33,postTop+.71f),Dv(120,23,postTop),Dv(120,14.11f,postTop));
        Loop("Approach wind","High wind",bridgeD[bridgeD.Length/2]+Y*2,8,72,.31f,.66f);
        Loop("Aerial","Cable strain",secondD[secondD.Length/2]-Y,6,42,.15f,.77f);
        foreach(var h in new[]{0,postTop,postLow}){
            float r=h==0?6.6f:h==postTop?7.45f:.11f;
            for(int i=0;i<120;i++){
                float a=i*3;
                Vector3[] Edge(float k)=>new[]{Dv(k,r,h-.57f),Dv(k,14.36f,h-.57f),Dv(k,14.36f,h),Dv(k,r,h)};
                Join(Edge(a),Edge(a+3),rustD,new[]{darkD,rustD,h==postLow?H("814630"):tileD,bronze});
            }
            if(h==postLow)Bar(PostPt(0,0,h-.57f),PostPt(0,0,h),.17f,rustD);
        }
        PostPart("Fired floors",2,true);
        for(int j=0;j<12;j++){
            float a=j*30;
            var p=Dv(a,12.98f,postLow-.61f);
            PostBase(p,.81f);
            Beam(p,Dv(a+30,12.98f,postLow-.61f),.8f,.73f,copper);
            Beam(p-Y*5.66f,Dv(a+30,12.98f,postLow-.71f),.39f,.46f,gun);
            if(j%2==0){
                Beam(p,PostPt(0,0,postLow-.77f),.57f,.81f,gun);
                Beam(p-Y*6,Dv(a,6,postLow-.75f),.37f,.42f,bronze);
            }
        }
        PostBase(PostPt(0,0,postLow-.59f),1.4f);
        PostPart("Tower stools",1,true);
        // Two flights share an arc, discharging at opposite ends of the sorting floor.
        PostRamp(true);PostRamp(false);
        for(int i=0;i<60;i++){
            float a=i*6;
            if(Abs(DeltaAngle(a+3,0))>=18)Rail(Dv(a,6.66f),Dv(a+6,6.66f));
            Rail(Dv(a,7.51f,postTop),Dv(a+6,7.51f,postTop));
            if(Abs(DeltaAngle(a+3,30))>6&&Abs(DeltaAngle(a+3,120))>6)Rail(Dv(a,14.26f,postTop),Dv(a+6,14.26f,postTop));
        }
        foreach(int s in sides){
            Rail(Dv(s*18,6.66f),PostPt(2.3f,2.06f*s));
            Rail(PostPt(2.3f,2.06f*s),PostPt(-.17f,2.06f*s));
            Rail(PostPt(-.17f,2.06f*s),PostPt(-.17f,1.62f*s));
        }
        Block(PostPt(3.31f,0,-.218f),6.98f,.436f,4.19f,wood);
        Bar(PostPt(0,0,-.47f),PostPt(0,0,-.01f),2.28f,gun,32);
        for(int i=0;i<16;i++)Rail(Dv(90+i*11.25f,2.12f),Dv(90+(i+1)*11.25f,2.12f));
        Beam(PostPt(0,0,-.69f),PostPt(7,0,-.69f),.66f,.59f,bronze);
        PostPart("Inner balconies",0,true);
        routes.Add(("Enter the post",new[]{Dv(90,14.7f),Dv(90,9.35f)}));
        PostWalk("Sorting circle",90,450,9.35f,0);
        routes.Add(("Brake",new[]{Dv(0,9.35f),PostPt(3.12f,0)}));
        PostWalk("Top circuit",120,480,10.66f,postTop);
        routes.Add(("To the upper road",new[]{Dv(120,10.66f,postTop),Dv(120,14.7f,postTop)}));
        PostWalk("Records",270,630,8.52f,postLow);
    }
    Vector3[] PostBridge(string label,float w,params Vector3[] keys){
        var run=Curve(keys);routes.Add((label,run));
        Vector3 Edge(int j,int s){
            var p=run[j]+RailSideM(run,j)*s*w*.5f;
            p.y-=(p.z-run[j].z)*.32f*Clamp01((412-p.x)/7);
            return p;
        }
        Vector3[] Slice(int j)=>new[]{Edge(j,-1)-Y*.48f,Edge(j,1)-Y*.48f,Edge(j,1),Edge(j,-1)};
        float len=0;
        for(int i=1;i<run.Length;i++){
            Join(Slice(i-1),Slice(i),wood,new[]{slate,gun,wood,bronze});
            foreach(int s in sides){
                var a=Edge(i-1,s);var b=Edge(i,s);
                if(i>1)Rail(a,b);
                Beam(a-Y*.81f,b-Y*.81f,.33f,.724f,gun);
                if(i%7==0){
                    Bar(b+Y,b+Y*1.37f,.077f,lamp);
                    Bar(b+Y*1.37f,b+Y*1.45f,.147f,bronze);
                }
            }
            len+=Vector3.Distance(run[i],run[i-1]);
            if(len<32||i>=run.Length-5)continue;
            len=0;var q=run[i]-Y*1.47f;PostBase(q,1.42f);
            Beam(Edge(i,-1)-Y*1.24f,Edge(i,1)-Y*1.24f,.81f,.59f,bronze);
            foreach(int s in sides)Beam(q-Y*13,run[Clamp(i+s*6,0,run.Length-1)]-Y*.86f,.72f,.84f,copper);
        }
        Cap(Slice(0),wood,false);Cap(Slice(run.Length-1),wood,true);
        var post=run.First(q=>q.x>415);
        foreach(int s in sides)Bar(post+Z*s*(w*.5f-.07f),post+Z*s*(w*.5f-.07f)+Y*4.05f,.092f,gun);
        Block(post+Y*3.72f,.21f,.84f,w+.67f,inkD);
        Lettering(label=="Basket run"?"RETURN POST":"POST ROOF",post+Y*3.73f-X*.112f,-Z,.414f,paperD);
        Lettering("RIDGE",post+Y*3.73f+X*.112f,Z,.398f,paperD);
        PostPart(label,0,true);return run;
    }
    void PostRamp(bool upper){
        var path=new List<Vector3>();
        float first=upper?-90:30,last=upper?30:-90,end=upper?postTop:postLow;
        string name=upper?"Sky gallery":"Archive walk";
        const int n=48;
        Vector3 Step(float j,float r)=>Dv(LerpUnclamped(first,last,j/n),r,Mathf.Lerp(0,end,(j-3)/42));
        for(int j=-3;j<=n+3;j++){
            float h=j<=3?0:end;
            bool landing=j<=3||j>=n-3;
            float inner=landing?14.18f:15.71f;
            Vector3[] Sec(int k)=>new[]{Step(k,inner)-Y*.437f,Step(k,19.09f)-Y*.437f,Step(k,19.09f),Step(k,inner)};
            var u=Sec(j);var v=Sec(j+1);
            if(j==n+3)break;
            if(upper)Join(u,v,wood,new[]{gun,copper,wood,bronze});else Join(v,u,wood,new[]{gun,copper,wood,bronze});
            if(j>=0&&j<n)path.Add(Step(j,17.39f));
            Rail(u[2],v[2]);
            if(!landing||j==3)Rail(Step(j,15.71f),Step(j+1,15.71f));
            if(j==-3)Rail(u[3],u[2]);if(j==n+2)Rail(v[3],v[2]);
            if(j==3||j==n-3)Rail(Step(j,14.2f),Step(j,15.71f));
            if((j+2)%5==0){
                var baseP=Step(j,14.01f)-Y*.64f;
                Beam(baseP,Step(j,19.2f)-Y*.64f,.41f,.43f,gun);
                Beam(baseP-Y*2.58f,Step(j,18.34f)-Y*.72f,.21f,.27f,bronze);
                Bar(baseP-Y*2.58f,baseP,.21f,inkD,7);
            }
        }
        path.Add(Step(n,17.39f));
        routes.Add((name+" threshold",new[]{Dv(first,9.35f),path[0]}));
        routes.Add((name,path.ToArray()));
        routes.Add((name+" exit",new[]{path.Last(),Dv(last,upper?10.66f:8.52f,end)}));
        PostPart(name,0,true);
    }
 }
}
