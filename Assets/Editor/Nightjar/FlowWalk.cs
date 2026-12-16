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
    readonly List<Vector3> flPaths=new List<Vector3>();
    readonly List<Vector3> flPads=new List<Vector3>();
    bool FlNear(Vector3 p,float r){
        foreach(var q in flPaths)if(Abs(q.x-p.x)<r&&Abs(q.z-p.z)<r)return true;
        return false;
    }
    void FlWay(string title,params Vector3[] knots){
        var path=EasedW(knots);routes.Add((title,path));flPaths.AddRange(path);
        var edge=new Vector3[path.Length];
        for(int i=0;i<path.Length;i++)edge[i]=Vector3.Cross(Y,path[Min(i+1,path.Length-1)]-path[Max(0,i-1)]).normalized*1.64f;
        for(int i=1;i<path.Length;i++){
            var a=path[i-1];var b=path[i];var r=edge[i-1];var s=edge[i];
            Face(a-r,b-s,b+s,a+r,wetPine);
            Face(a+r-Y*.25f,b+s-Y*.25f,b-s-Y*.25f,a-r-Y*.25f,srDark);
            foreach(int j in sides)Face(a+r*j,a+r*j-Y*.25f,b+s*j-Y*.25f,b+s*j,srDark);
        }
        SrPart(title+" walkway",0,true);
        SrPair(()=>{
            float run=0;
            for(int i=1;i<path.Length;i++){
                var a=path[i-1];var b=path[i];var r=edge[i-1];var s=edge[i];
                float length=(b-a).magnitude;
                int count=srFar?1:CeilToInt(length/.34f);
                for(int j=0;j<count;j++){
                    float u=j/(float)count,v=(j+.979f)/count;
                    var z=Y*.019f;
                    var p=Vector3.Lerp(a-r,b-s,u)+z;var q=Vector3.Lerp(a+r,b+s,u)+z;
                    var l=Vector3.Lerp(a+r,b+s,v)+z;var t=Vector3.Lerp(a-r,b-s,v)+z;
                    var hue=Shade(srPine,.87f+.17f*Sin((i*47+j)*2.84f));
                    if(srFar){Face(p,q,l,t,srPine);continue;}
                    WetTag(0);int prev=verts.Count;Face(p,q,l,t,hue);if(prev==verts.Count)continue;
                    float x=++wetBoard;
                    wetUv.Add(new Vector4(0,x+.015f,3.28f,41));wetUv.Add(new Vector4(3.28f,x+.015f,3.28f,41));
                    wetUv.Add(new Vector4(3.28f,x+.985f,3.28f,41));wetUv.Add(new Vector4(0,x+.985f,3.28f,41));
                }
                run+=length;
                bool pile=run>8||i==path.Length-1;
                if(pile)run=0;
                bool rail=i>1&&i<path.Length-1&&!flPads.Any(p=>(p-a).sqrMagnitude<52||(p-b).sqrMagnitude<52);
                foreach(int j in sides){
                    var p=a+r*j;var q=b+s*j;float high=rail?1.04f:0;
                    if(pile){
                        var foot=P(q.x,-6,q.z);
                        Bar(foot,q+Y*high,.146f,srDark,srFar?4:7);
                        if(q.y>20)Beam(q-Y*4,b-s*j-Y*.41f,.15f,.16f,srTeal);
                    }
                    if(!rail)continue;
                    if(!pile)Bar(q-Y*.28f,q+Y*high,.077f,srDark,srFar?4:6);
                    if(srFar)Beam(p+Y*.89f,q+Y*.89f,.064f,.068f,wetRope);
                    else{
                        Bar(p-Y*.18f,p+Y*.98f,.073f,srDark,6);
                        Bar(q+Y*.79f,q+Y*.99f,.096f,i%4==0?srTeal:wetRope,7);
                        var mid=(p+q)*.5f+Y*(.89f-.027f*length);
                        Beam(p+Y*.89f,mid,.048f,.052f,wetRope);Beam(mid,q+Y*.89f,.048f,.052f,wetRope);
                    }
                }
            }
            SrPart(title+" wood");
        });
    }
    void FlDeck(string label,Vector3 p){
        Block(p-Y*.196f,9,.41f,9,srDark);
        foreach(int s in sides)foreach(int t in sides){
            var q=p+X*s*4.16f+Z*t*4.16f;
            Bar(P(q.x,-9,q.z),q,.21f,srDark,7);
        }
        SrPart(label+" platform",0,true);
        for(int i=0;i<28;i++){
            var a=p+X*(i*9f/28-4.5f)+Y*.042f;
            WetBoard(a-Z*4.5f,a+Z*4.5f,a+Z*4.5f+X*.315f,a-Z*4.5f+X*.315f,srPine);
        }
        SrPart(label+" pier");
    }
    void FlHut(string name,Vector3 p,Color hue,bool prop){
        var o=p+Y*.044f-X*2.57f;
        Vector3 RoofAt(float x,float z)=>o+X*x*1.86f+Z*z*3.46f+Y*(3.49f-1.16f*Abs(x)+.54f*z*z-.32f*Sin(PI*Abs(x))+.052f*Sin(19*z));
        for(int i=-8;i<8;i++)for(int j=-16;j<16;j++){
            var a=RoofAt(i/8f,j/16f);var b=RoofAt(i/8f,(j+1)/16f);
            var c=RoofAt((i+1)/8f,(j+1)/16f);var d=RoofAt((i+1)/8f,j/16f);
            var col=Shade(hue,j%8==0?.63f:1+.08f*Sin(.9f*i));
            Face(a,b,c,d,col);Face(d,c,b,a,Shade(col,.76f));
        }
        foreach(int s in sides){
            var q=o+Z*3.46f*s;Bar(q,RoofAt(0,s)+Y*.2f,.084f,srDark,8);
            foreach(int t in sides){
                Bar(q+X*1.86f*t,RoofAt(t,s),.062f,bronze,7);
                WetCord(RoofAt(t,s),q+X*t*1.89f+Z*s*.8f,.1f,.026f,wetRope,4);
            }
            var post=p+X*3.34f+Z*3.01f*s;
            foreach(int j in sides)Bar(post+j*X*.48f,post+Y*2.28f,.069f,srDark,7);
        }
        Bar(p+X*3.34f+Y*2.12f-Z*3.4f,p+X*3.34f+Y*2.12f+Z*3.4f,.063f,wetRope,7);
        for(int i=0;i<32;i++){
            var a=p+X*3.34f+Y*2.16f+Z*(i*.18f-2.82f);
            var b=a+X*.11f-Y*R(.54f,1.38f);
            var c=b-Y*.47f-X*.077f;var r=Z*.076f;var tint=Shade(matStraw,R(.63f,1.2f));
            Face(a-r,a+r,b+r,b-r,tint);Face(b-r,b+r,c+r*.2f,c-r*.5f,tint);
            Bar(a-Z*.052f,a+Z*.052f,.096f,bronze,6);
        }
        WorkTable(o-X*.89f+Z*1.8f,1.21f,1.39f,.79f,srPine);
        Stoneware(o-X*.74f+Z*1.5f+Y*.8f,.19f,glaze,false);Lantern(o-X*.81f+Z*2.1f+Y*1.17f,false);
        for(int i=0;i<6;i++)RingAt(o-X*1.1f-Z*1.8f+Y*(.034f+.061f*i),.42f,.036f,wetRope,18);
        SrPart(name+" canvas",0,true);
        if(prop)EggObject("Skimmers/Skimmers",o,-16,12,27,FlDir);
    }
    Vector3 FlNode(int i,float u,float v)=>FlP(i,u,v)+Y*.79f;
    void FlTrack(string tag,Vector3[] stops,float[] samples){
        for(int i=0;i<5;i++){
            float u=samples[i];var rim=FlNode(i,u,1);
            FlWay(tag+" "+(i+1),stops[i],FlNode(i,u,.82f),rim,rim+Z*5,rim+Z*18-Y*(flLevel[i]-flLevel[i+1]),stops[i+1]);
        }
    }
    void FlPaths(){
        var h=FlNode(0,.72f,.56f);var d=FlNode(2,.45f,.52f);var b=FlNode(5,.5f,.43f);
        var west=new[]{h,FlNode(1,.27f,.53f),d,FlNode(3,.26f,.52f),FlNode(4,.33f,.46f),b};
        var east=new[]{h,FlNode(1,.86f,.48f),d,FlNode(3,.79f,.55f),FlNode(4,.87f,.47f),b};
        flPads.AddRange(west);flPads.AddRange(east);
        var turn=P(769,42,919);flPads.Add(turn);
        var hut=d+Z*8.98f;flPads.Add(hut);
        FlWay("Fern continuation",P(1001,16.5f,813.34f),P(997,16.51f,813.34f),P(989,15.74f,807.45f),P(952,14.55f,807.45f),P(889,14.55f,807.45f),P(856,14.39f,818),h);
        FlTrack("Reed walk",west,new[]{.54f,.37f,.29f,.19f,.44f});
        FlTrack("Plume walk",east,new[]{.81f,.73f,.62f,.76f,.67f});
        FlWay("Kite ascent",east[1],east[1]+X*4+Z*9,P(851,22.5f,968),P(823,29.5f,994),P(769,40,951),turn+Z*8,turn,turn+X*9,P(914,65.3f,919),P(916.12f,65.3f,919));
        FlDeck("Transfer",turn);FlDeck("Folding",h);FlDeck("Junction",d);FlDeck("Skimmers",hut);FlHut("Indigo",hut,matBlue,true);
        routes.Add(("Sorting table",new[]{d,hut,hut-X*1.62f}));
        FlDeck("Mouth",b);
        var tip=FlNode(5,.5f,1);FlWay("Rain lip",b,tip+Z*4);
        TideRamp("Rain fan",tip+Z*24-Y*(tip.y+2.47f),tip+Z*3.78f,1.49f);
        foreach(int i in new[]{1,3,4}){
            FlDeck("Reed "+i,west[i]);FlDeck("Plume "+i,east[i]);
            foreach(int t in sides){
                var q=t<0?west[i]:east[i];
                FlWay("Wade "+i+" "+t,q+X*t*4.34f,q+X*t*10-Y*1.166f);
            }
        }
    }
 }
}
