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
    void Forewater(){
        routes.Add(("Intake station",new[]{P(280,159,2795),P(280,159,2786),P(282.81f,150,2751),P(282.81f,150,2748),P(277,150,2748),P(277,150,2884),P(280,150,2892),P(317.5f,150,2892)}));
        routes.Add(("Two sluices",new[]{P(317.5f,150,2892),P(742.5f,150,2892)}));
        foreach(int s in sides){
            bool west=s<0;
            string title=west?"Neap":"Spring";
            Vector3 Q(float x,float y,float z)=>P(C+x*s,y,z);
            var road=new List<Vector3>{Q(212.5f,150,2897.96f),Q(212.5f,150,2903),Q(212.5f,143,2940),Q(212.5f,133,2980),Q(212.5f,119,3040),Q(212.5f,114,3058)};
            if(west)road.AddRange(new[]{Q(233,108,3073),Q(277,97,3094),Q(314,88,3119),Q(334,80,3150),Q(334,77,3174),Q(319,73,3196),Q(282,63,3212),Q(240,51,3212),Q(181,34,3212),Q(125,18,3212)});
            else road.AddRange(new[]{Q(229,107,3074),Q(268,97,3080),Q(301,89,3095),Q(311,82,3120),Q(311,76,3156),Q(290,66,3190),Q(259,56,3212),Q(218,45,3233),Q(169,33,3243),Q(131,22,3237),Q(100,12,3224)});
            road.Add(Q(76,2,3212));road.Add(Q(64,2,3212));
            var p=road.ToArray();
            if(west)neapWalk=p;else springWalk=p;
            routes.Add((title+" threshold",new[]{Q(212.5f,150,2892),p[0],p[1]}));routes.Add((title+" descent",p));
            Func<int,Vector3> tangent=i=>Vector3.ProjectOnPlane(p[Min(p.Length-1,i+1)]-p[Max(0,i-1)],Y).normalized;
            Vector3 Edge(int i,int sign)=>p[i]+Vector3.Cross(Y,tangent(i))*sign*3.22f;
            Vector3[] Cross(int i)=>new[]{Edge(i,-1)-Y*.82f,Edge(i,1)-Y*.82f,Edge(i,1),Edge(i,-1)};
            for(int j=1;j<p.Length;j++){
                var a=Cross(j-1);var b=Cross(j);
                for(int k=0;k<4;k++){
                    int v=(k+1)%4;
                    if(k==2){
                        Face(a[k],p[j-1],p[j],b[k],seaIvory);
                        Face(p[j-1],a[v],b[v],p[j],seaIvory);
                    }else Face(a[k],a[v],b[v],b[k],k==0?inkSea:slate);
                }
            }
            Cap(Cross(0),gun,false);Cap(Cross(p.Length-1),gun,true);ShorePart(title+" storm road",2,true);
            for(int j=1;j<p.Length;j++){
                float len=Vector3.Distance(p[j],p[j-1]);int n=CeilToInt(len/19);
                foreach(int side in sides){
                    var a=Edge(j-1,side);var b=Edge(j,side);
                    if(j!=p.Length-1||a.z<3212)Rail(a,b);Beam(a-.96f*Y,b-.96f*Y,.49f,.79f,verdSea);
                    Beam(a-.19f*Y,b-.19f*Y,.31f,.46f,bronze);
                    for(int k=0;k<n;k++){
                        float f=k/(float)n;
                        var m=Vector3.Lerp(a,b,f);
                        var q=Vector3.Lerp(p[j-1],p[j],f);
                        var t=Vector3.Lerp(a,b,(k+1f)/n);
                        if(j<5||j>10&&west){
                            var u=q+(m-q)*.976f;
                            Beam(u-Y*.36f,u+Y*4.6f,.26f,.34f,verdSea);
                            Beam(u+Y*4.55f,q+Y*5.64f,.36f,.39f,bronze);
                            Beam(u+Y*2.72f,u+Y*4.95f+(q-u)*.48f,.17f,.22f,verdSea);
                            Beam(u+Y*4.39f,Vector3.Lerp(t,Vector3.Lerp(p[j-1],p[j],(k+1f)/n),.024f)+Y*4.39f,.23f,.34f,verdSea);
                        }
                        if((k+j+(side==1?1:0))%2==0){
                            Bar(m,m+Y*1.59f,.084f,inkSea);
                            Bar(m+Y*1.6f,m+Y*1.98f,.122f,new Color(1,.76f,.38f,.02f));
                            Drum(m+Y*1.98f,m+Y*2.09f,.191f,.068f,bronze,10);
                        }
                        var end=q+Y*(-1.38f);
                        Beam(m-.48f*Y,end,.29f,.38f,gun);
                        Beam(m-.94f*Y,Vector3.Lerp(m,t,.5f)-Y*2.4f,.189f,.26f,verdSea);
                        Beam(t-.94f*Y,Vector3.Lerp(m,t,.5f)-Y*2.4f,.189f,.26f,verdSea);
                        Beam(m-Y*2.4f,t-Y*2.4f,.27f,.32f,verdSea);
                    }
                }
            }
            ShorePart(title+" storm ribs",1,true);
            for(int j=1;j<p.Length-1;j++){
                var q=p[j]-1.36f*Y;
                if(j<=5){
                    if(j==1)continue;
                    foreach(int sign in sides){
                        var end=q+X*(sign*31)-Z*(j==5?9:0);
                        Beam(q,end,1.56f,1.7f,gun);
                        Beam(q+X*(sign*3),end+Y*13,1.18f,1.32f,bronze);
                    }
                }else{
                    var top=q;
                    q-=Y*2.45f;
                    var foot=q-Y*(q.y+32);
                    if(j<9)foot=q-Y*(q.y-36);
                    if(j<9)foot.x=530+85*Mathf.Round((q.x-530)/85);
                    Drum(foot,q,4.37f,1.66f,slate,12);
                    Drum(Vector3.Lerp(foot,q,.79f),q,1.69f,4.27f,stone,12);
                    Bar(q-Y*1.47f,q,.99f*4.28f,verdSea,12);Drum(q,top+Y*.62f,2.67f,1.04f,gun,12);
                    if(j>8)Bar(foot+Y*28,foot+Y*32,4.16f,bronze,12);
                }
            }
            ShorePart(title+" pier roots",8,true);
        }
        // Fixed guides and the paired rails for each lifting screen.
        for(int j=-5;j<=5;j++){
            float x=530+85*j;
            foreach(int sign in sides){
                var p=P(x+sign*14.74f,42,3040);
                Beam(p,p+Y*132,1.41f,4.74f,verdSea);
                Beam(p+Z*1.63f,p+Z*1.63f+Y*132,.54f,1.73f,bronze);
                for(int i=0;i<7;i++){
                    var c=p+Y*(6+17*i);
                    Beam(c,c+Z*4+X*(-sign*2),1,1.21f,gun);
                    Beam(c+Z*4+X*(-sign*2),c+Y*9,1.05f,1.11f,gun);
                }
            }
            for(int k=0;k<4;k++)Box(x,50+15*k,3030,28,2,4,slate);
            for(int i=-3;i<=3;i++)Box(x+i*3.76f,74,3031,1.27f,66,2.5f,bronze);
            Box(x,110,3030,28,3.13f,5.47f,gun);
        }
        ShorePart("Flood gate guides",1,true);
    }
 }
}
