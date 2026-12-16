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
    readonly List<Vector3> bedsBl=new List<Vector3>();
    void GrowHouseBl(Vector3 c,int i){
        const int n=72;
        float w=5.13f+1.19f*Sin(1.613f*i),h=6.19f+1.62f*Cos(4.17f*i)+i%4;
        int first=verts.Count,prev=-1;
        void Layer(float t,float thick,float light,float inner){
            int start=verts.Count;
            for(int j=0;j<n;j++){
                float a=2*PI*j/n;
                float door=Max(0,1-Pow(Abs(Sin(a))/.576f,2));
                float eye=Max(0,1-Pow(Abs(Cos(a+.14f*Sin(i)))/.313f,2));
                float baseY=-1.33f+Pow(door,.34f)*5.55f+Pow(eye,.47f)*(2.66f+1.18f*Sin(i+a));
                float peak=Max(baseY+.72f,h+1.86f*Sin(a+i)+.79f*Cos(3*a+2*i)+.24f*Cos(7*a));
                float y=Lerp(baseY,peak,t);
                float v=(y+1.33f)/(peak+1.33f);
                float twist=a*(6+i%6)+i+v*(1.66f+i%7);
                float flutes=.064f*Cos(twist)+.036f*Sin(3*a+i)+.024f*Cos(twist*2);
                float roll=Pow(v,2.35f);
                float r=w*(1+flutes-roll*(.328f+.11f*Cos(i))+.068f*Pow(Abs(2*t-1),9)-thick+.087f*Pow(1-v,7)*Sin(11*a));
                float lean=w*.167f*roll;
                var p=c+P(r*Cos(a)+lean*Sin(i),y,r*Sin(a)+lean*Cos(i));
                BlPt(p,t*7+.34f*Sin(twist*.56f),1,light,inner,.5f+.48f*Cos(i*1.71f));
            }
            if(prev>=0)BlBand(prev,start,n,-1);prev=start;
        }
        Layer(0,.056f,1,.41f);Layer(.014f,0,1,0);Layer(.044f,.018f,.79f,0);
        for(int j=0;j<14;j++)Layer(.07f+.066f*j,0,1,0);
        Layer(.952f,.011f,.79f,0);Layer(.984f,-.012f,1,0);Layer(1,.043f,1,.52f);
        Layer(.986f,.091f,.99f,1);for(int j=0;j<13;j++)Layer(.957f-.076f*j,.105f,.93f,1);
        Layer(.011f,.093f,.9f,1);BlBand(prev,first,n,-1);
    }
    void ForkBl(Vector3 o,int j){
        float turn=Sin(j*4.12f)*.44f;
        var side=P(Cos(turn),0,Sin(turn));var fore=Vector3.Cross(side,Y);
        float top=23+4.5f*Cos(j*.95f);
        Vector3 Q(float x,float y,float z=0)=>o+side*x+Y*y+fore*z;
        var red=H("A83D21");
        Drum(Q(0,-3),Q(0,.37f),3.32f,2.93f,stone,14);
        Block(Q(0,.51f),4.3f,.47f,4.3f,gun);
        foreach(int t in sides){
            foreach(int s in sides)Beam(Q(s,0,t),Q(.706f*s,top,t*.706f),.183f,.18f,red);
            for(int b=0;b<10;b++){
                float y=b*top/10,h=(b+1)*top/10;
                float u=1-.0294f*b,v=u-.0294f;
                Beam(Q(-u,y,u*t),Q(v,h,v*t),.101f,.128f,red);Beam(Q(u,y,u*t),Q(-v,h,v*t),.099f,.13f,red);
                Beam(Q(u*t,y,-u),Q(v*t,h,v),.09f,.12f,red);Beam(Q(u*t,y,u),Q(v*t,h,-v),.1f,.12f,red);
            }
            Beam(Q(-6,top,.74f*t),Q(16,top,.74f*t),.157f,.192f,red);
            Beam(Q(0,top,t*.74f),Q(0,top+5.65f),.153f,.17f,red);
            Bar(Q(-5,top,t*.74f),Q(0,top+5.65f),.047f,iron);
            Bar(Q(0,top+5.65f),Q(13,top+1.43f),.048f,iron);
            for(int k=0;k<16;k++){
                Beam(Q(k,top,.74f*t),Q(k+.5f,top+1.46f),.091f,.116f,red);
                Beam(Q(k+.5f,top+1.46f),Q(k+1,top,.74f*t),.103f,.094f,red);
            }
        }
        Beam(Q(0,top+1.44f),Q(16,top+1.44f),.174f,.161f,red);
        Block(Q(-4.56f,top-.71f),2.27f,1.71f,2.31f,slate);
        Block(Q(1.93f,top-1.39f),1.96f,2.68f,2.039f,red);
        Block(Q(1.93f,top-1.09f),2.11f,1.41f,2.131f,deep);
        float fork=8.45f+2.07f*Sin(j*3.7f);
        foreach(int s in sides)Bar(Q(11+.29f*s,top),Q(11+.29f*s,fork+1.52f),.036f,gun);
        Block(Q(11,fork+1.47f),.85f,.957f,.55f,iron);Bar(Q(11,fork),Q(11,fork+1.43f),.151f,bronze);
        for(int b=0;b<18;b++){
            Vector3 F(int k)=>Q(11+1.18f*Cos(k*PI/18),fork-1.18f+1.18f*Sin(k*PI/18));
            Bar(F(b),F(b+1),.192f,gilt,7);
        }
        foreach(int s in sides)Bar(Q(11+1.18f*s,fork-1.18f),Q(11+1.18f*s,fork-7.31f),.192f,gilt,9);
    }
    void BanksBl(bool place){
        JettyBl("Ferry rail",P(131,0,4),P(131,0,-23));LandingBl(P(131,0,-23),5.94f,6);
        JettyBl("Ferry dock",P(131,0,-23),P(154,0,-23));LandingBl(P(154,0,-23),5,5);

        var piers=new Vector3[4,3];
        for(int i=0;i<4;i++){
            float z=new[]{-13,38,83,122}[i];
            var p=new List<Vector3>();
            if(i==0)p.Add(P(154,0,-23));
            if(i==1)p.Add(P(90,0,45.5f));
            if(i==3){p.Add(P(91.28f,5.48f,134));p.Add(P(96,4.37f,132));p.Add(P(106,1.57f,126));}
            foreach(int x in new[]{108,132,159,177,215,237,258,280,303,327}){
                if(i==0&&x<159)continue;
                if(i==2&&x==108)continue;
                float offset=6.12f*Sin(.062f*x+1.74f*i)+2.1f*Cos(x*.043f);
                bool hub=x==159||x==258||x==327;
                var o=P(x,.25f+.27f*Cos(x*.033f+i*4),z+offset);
                if(i==3&&x==108)o=P(117,.19f,126);
                if(x==159&&i==0)o=P(166,0,-19);
                if(x==177&&i==0)continue;
                p.Add(o);
                if(hub){
                    piers[i,x==159?0:x==258?1:2]=o;LandingBl(o,7.86f,7.86f);
                }else{
                    bedsBl.Add(o);LandingBl(o,7,6.88f);
                }
            }
            JettyBl(new[]{"The sounding run","White beds","The young bank","The fifth tide"}[i],p.ToArray());
        }
        for(int c=0;c<3;c++){
            for(int j=0;j<3;j++){
                var a=piers[j,c];var b=piers[j+1,c];
                JettyBl("Canal "+c+" "+j,a,Vector3.Lerp(a,b,.45f)+X*(c==2?6:-4),b);
            }
        }
        if(!place)return;
        for(int i=0;i<bedsBl.Count;i++){
            GrowHouseBl(bedsBl[i],i+1);
            if(i%5==4||i==bedsBl.Count-1)BlMesh("Tuning beds "+i,true);
        }
        int no=0;
        foreach(var o in new[]{P(120,0,25),P(133,0,62),P(222,0,7),P(275,0,57),P(301,0,95),P(113,0,104),P(228,0,103),P(296,0,-39),P(162,0,142)})ForkBl(o,no++);
        MarkBl("Tuning forks",true);
        for(int i=0;i<bedsBl.Count;i++){
            var o=bedsBl[i]+Z*2.57f;
            SeatBl(bedsBl[i]-Z*2.57f,X,i%2==0?bronze:plank);
            if(i%4==0){
                foreach(int s in sides)Bar(o+X*s*1.63f,o+X*s*1.63f+Y*2.36f,.078f,iron);
                Beam(o+Y*2.36f-X*1.71f,o+Y*2.36f+X*1.71f,.12f,.129f,wood);
                for(int j=0;j<6;j++){
                    var b=o+X*(.54f*j-1.35f);Bar(b+Y*.67f,b+Y*2.38f,.018f,bronze);
                    for(int t=0;t<3;t++)Drum(b+Y*(.68f+.49f*t),b+Y*(.82f+.49f*t),.182f,.087f,(t+j)%2==0?rose:milk,9);
                }
            }else if(i%4==1){
                Block(o+Y*.46f,3.46f,.92f,.76f,wetPine);
                for(int l=0;l<5;l++){
                    var b=o+X*(l*.574f-1.15f)+Y*.92f;
                    Drum(b,b+Y*.29f,.19f,.237f,kelpM,12);
                    Bar(b+Y*.29f,b+Y*.311f,.194f,deep,12);
                }
            }else if(i%4==2){
                foreach(int s in sides)Bar(o+X*s*1.32f,o+X*s*1.32f+Y*2.47f,.082f,wetPine);
                for(int j=0;j<4;j++)Beam(o-X*1.37f+Y*(.41f+.53f*j),o+X*1.37f+Y*(.41f+.53f*j),.64f,.086f,wood);
                for(int j=0;j<9;j++){
                    var b=o+X*(j%3-1)*.86f+Y*(.565f+.53f*(j/3));
                    Block(b,.613f,.216f,.42f,(i+j)%3==1?wetOchre:navyM);Block(b,.071f,.231f,.455f,cream);
                }
            }else SeatBl(o,X,milk);
        }
        MarkBl("Seed collection",true);
    }
 }
}
