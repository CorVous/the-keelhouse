using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly float[] ribsWet={0,4,7,9,11.4f,16.6f,19,23,28,34,41,48,57,65,76,88,103,118};
    static float Rise(float x,float u){
        float q=Abs(u);
        if(q<11.4f)return Lerp(14.72f,bankY,Ease(4.6f+1.3f*Sin(.11f*x+u*.057f),11.4f,q));
        float bench=Max(1-Ease(21,34,Abs(x-1160)),u>0?.45f*(1-Ease(12,23,Abs(x-1381))):0);
        float cliff=Ease(18+24*bench,107,q);
        float noise=Mathf.PerlinNoise(.047f*x,.045f*u+21);
        return bankY+cliff*(24+44*noise+16*Sin(x*.042f+u*.008f)+14*Sin(x*.015f))
               +Ease(20+22*bench,49+13*bench,q)*noise*7;
    }
    static Vector3 Ground(float x,float q){
        float y=Rise(x,q);
        if(Abs(q)==11.4f||Abs(q)==16.6f)
            q+=Sign(q)*(Abs(q)<14?1:-1)*(.87f+.62f*Sin(x*.18f+q*1.73f)+.34f*Cos(.46f*x+q));
        return Wet(x,q,y);
    }
    static Vector3 BedAt(float x,float u){
        float a=Clamp(x,1000,1463.999f);int i=0;
        while(i<ribsWet.Length-2&&ribsWet[i+1]<Abs(u))i++;
        float z0=ribsWet[i]*Sign(u),z1=ribsWet[i+1]*Sign(u),x0=Floor(a*.25f)*4;
        float h=(a-x0)*.25f,k=InverseLerp(z0,z1,u);
        var b=Ground(x0,z0);var c=Ground(x0+4,z1);
        // Face triangulates a-b-c, a-c-d in the section grid.
        return b*(1-Max(h,k))+c*Min(h,k)+(h>k?Ground(x0+4,z0):Ground(x0,z1))*Abs(h-k);
    }
    partial void Valley(){
        for(int m=0;m<5;m++){
            foreach(int s in sides)for(int i=0;i<ribsWet.Length-1;i++){
                float q=ribsWet[i]*s,r=ribsWet[i+1]*s;
                for(int x=1000;x<1464;x+=4){
                    var a=Ground(x,q);var b=Ground(x,r);var c=Ground(x+4,r);var d=Ground(x+4,q);
                    float dy=Max(Abs(a.y-b.y),Abs(c.y-b.y));
                    int id=i==4?2:i<4?1:i<8?4:dy>8?0:dy>3?1:4;
                    if(id!=m)continue;
                    var col=Shade(H(new[]{"655F60","788475","736F63","827C73","51683D"}[m]),.83f+.22f*Mathf.PerlinNoise(x*.132f,i*.82f));
                    if(s>0)Face(a,b,c,d,col);else Face(a,d,c,b,col);
                }
            }
            if(m==3){
                foreach(int s in sides){
                    void Skirt(Vector3 a,Vector3 b){
                        var u=P(a.x,4,a.z);var v=P(b.x,4,b.z);
                        Face(a,b,v,u,slate);Face(u,v,v-Y*15,u-Y*15,deep);
                        Beam(a-Y*.78f,b-Y*.78f,1.22f,1.4f,gun);
                    }
                    for(int x=1000;x<1464;x+=4){
                        var a=Ground(x,118*s);var b=Ground(x+4,118*s);
                        Skirt(s>0?a:b,s>0?b:a);
                        if(x%24==0)Drum(P(a.x,-13,a.z),a-Y,4,1.4f,slate,8);
                    }
                    int end=s<0?1000:1464;
                    foreach(int t in sides)for(int i=1;i<ribsWet.Length;i++){
                        var a=Ground(end,t*ribsWet[i-1]);var b=Ground(end,t*ribsWet[i]);
                        Skirt(s*t<0?a:b,s*t<0?b:a);
                    }
                    Block(Wet(end,0,12.8f),1.2f,6.1f,19,stone);
                    for(int j=-7;j<=7;j++)Block(Wet(end,j,15.58f),1.39f,1.58f,.26f,gun);
                }
                Block(P(1232,-11,789),449,2,268,deep);
                for(int i=0;i<=10;i++)Block(P(1000+46*i,-12.3f,789),6,4,269,slate);
            }
            RainPart(new[]{"Schist","Shingle","Towpaths","Planting caisson","Peat"}[m],m);
        }
        foreach(int side in sides){
            var path=new List<Vector3>();
            for(int x=1000;x<=1464;x+=4)path.Add(Wet(x,14*side));
            routes.Add((side==1?"Fern bank":"Keeper bank",path.ToArray()));
        }
        foreach(int x in new[]{1012,1160,1240,1368,1452}){
            var o=Wet(x);float w=x==1160?5:3.6f;
            Block(o-Y*.21f,w,.48f,25.8f,plank);
            foreach(int s in sides){
                var a=o+s*X*(w*.5f);
                Beam(a-Z*12.9f-Y*.32f,a+Z*12.9f-Y*.32f,.29f,.63f,wood);
                if(x!=1240||s==1)Rail(a-Z*11,a+Z*11);
                foreach(int t in sides)Bar(a+Z*t*7,a+Z*t*7-4*Y,.26f,iron);
            }
            for(int i=-24;i<=24;i++)Block(o+Z*i*.45f+Y*.039f,w,.021f,.02f,umber);
            routes.Add(("Crossing "+x,new[]{o-14*Z,o+14*Z}));
        }
        RainPart("Alder bridges",5);
        for(int x=1000;x<1464;x+=4)Face(Wet(x,-10,15.52f),Wet(x,10,15.52f),Wet(x+4,10,15.52f),Wet(x+4,-10,15.52f),H("35616B"));
        RainPart("Sluice",9,false);
    }
    partial void EastSpur(){
        var a=Wet(1000,-14);var b=Wet(1464,14);
        Span("Comb descent",new[]{P(904.9f,49,620),P(922,49,620),P(939,45,629),P(951,40,648),P(958,34,678),P(966,28,708),P(971,23,738),P(977,19,762),a-X*13,a+X},5.4f,1.1f,1,34);
        Span("East service gallery",new[]{b-X,b+X*5,b+P(10,1,-6),P(1474,25,768),P(1474,35,736),P(1474,45,704),P(1474,55,672),P(1474,61,650),P(1482,64,634),P(1496,66,625),P(1513,68.5f,625),P(1542,68.5f,625)},5,1.1f,1,34);
        routes.Add(("Inside neck junction",new[]{P(899,49,620),P(915,49,620)}));
        routes.Add(("East corbel",new[]{P(1531,68.5f,625),P(1558,68.5f,625),P(1561,68.5f,701)}));
        var p=P(916,49,622.1f);Block(p+Y*1.43f,5,.82f,.23f,indigo);
        Lettering("RAIN COMB",p+Y*1.45f-Z*.127f,-X,.55f,cream);
        foreach(int s in sides)Bar(p+X*2.27f*s,p+X*2.27f*s+Y*1.94f,.077f,brass);
        RainPart("Guide",6);
    }
 }
}
