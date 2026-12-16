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
    const float surfaceW=.62f;
    static Vector3 GP(float x,float z,float y=surfaceW)=>P(x,y,z);
    static Vector3 SquareW(int i){
        switch(i){
            case 0:return GP(18,54,20);
            case 1:return GP(-29,-24);
            case 2:return GP(-9,-39);
            case 3:return GP(8,-39);
            case 4:return GP(8,23);
            case 5:return GP(0,39);
            case 6:return GP(18,-34,20);
            case 7:return GP(-8,10);
            default:throw new Exception();
        }
    }
    static Vector3[] EasedW(Vector3[] path){
        var a=new List<Vector3>{path[0]};
        for(int j=1;j<path.Length-1;j++){
            Vector3 p=path[j],u=path[j-1]-p,v=path[j+1]-p;
            float d=Min(5.5f,Min(u.magnitude,v.magnitude)*.44f);
            if(d<1.55f||Vector3.Dot(u.normalized,v.normalized)<-.999f){a.Add(p);continue;}
            int n=Max(3,CeilToInt(Vector3.Angle(-u,v)/12));
            for(int i=0;i<=n;i++){
                float t=i/(float)n;
                a.Add(p+d*(u.normalized*(1-t)*(1-t)+v.normalized*t*t));
            }
        }
        a.Add(path.Last());var points=new List<Vector3>{path[0]};
        for(int i=1;i<a.Count;i++){
            int m=CeilToInt(Vector3.Distance(a[i-1],a[i])/3.14f);
            for(int j=1;j<=m;j++)points.Add(Vector3.Lerp(a[i-1],a[i],j/(float)m));
        }
        return points.ToArray();
    }
    static Vector3[] WoodRoute(int j){
        var a=SquareW(0);var b=SquareW(1);var c=SquareW(2);var d=SquareW(3);
        var e=SquareW(4);var f=SquareW(5);var g=SquareW(6);var h=SquareW(7);
        var top=GP(RoadW(54),54,20);var low=GP(RoadW(-59),-59,20);
        Vector3[] path;
        switch(j){
            case 0:path=new[]{top,top-X*13,a};break;
            case 1:path=new[]{a,GP(6,54,20),GP(-29,54,14.6f),GP(-29,43,12.43f),GP(-33,20,8),GP(-29,-14),b};break;
            case 2:path=new[]{b,GP(-29,-39),c};break;
            case 3:path=new[]{c,d};break;
            case 4:path=new[]{low,low-X*12,GP(50,-59,13.9f),GP(23,-55,5.1f),GP(8,-53),d};break;
            case 5:path=new[]{d,GP(8,-34),GP(10.1f,-26),GP(7.98f,-16),GP(7.64f,-5),GP(7.64f,-1.25f),GP(7.64f,1.25f),GP(7.64f,5),GP(8.9f,14),GP(8,18),e};break;
            case 6:path=new[]{e,GP(8,39),f};break;
            case 7:path=new[]{f,GP(-10,39),GP(-7.82f,27),GP(-8,17),h};break;
            case 8:path=new[]{h,GP(-8,4),GP(-6.67f,-1),GP(-8.93f,-11),GP(-7.53f,-19),GP(-9,-30),c};break;
            case 9:path=new[]{a,g};break;
            case 10:path=new[]{g,GP(31,-34,20),GP(31,-25,17.21f),GP(29,16,2.91f),GP(29,23),GP(19,23),e};break;
            case 11:path=new[]{h,GP(-16,10),GP(-20,13),GP(-20,18)};break;
            default:throw new Exception();
        }
        return EasedW(path);
    }
    static readonly string[] woodWays={"Clay gate","West descent","South elbow","Under the nose","Pools gate","Along the load","To the spare berth","Inside bend","Wet gallery","Crane walk","Eastern descent","Egret blind"};
    void GrovesWalk(){
        for(int i=0;i<woodWays.Length;i++){
            var way=WoodRoute(i);
            routes.Add((woodWays[i],way.Select(p=>GroveOrigin+p).ToArray()));
        }
        routes.Add(("To the shutters",new[]{MW(-20,18,surfaceW),MW(-20,22.44f,surfaceW)}));
        routes.Add(("Loading plank",new[]{MW(7.64f,0,surfaceW),MW(6.22f,0,surfaceW),MW(4.34f,0,1.38f),MW(1.42f,0,1.38f)}));
        routes.Add(("Along East Lock",new[]{MW(RoadW(-80),-80,20),MW(RoadW(74),74,20)}));
    }
    void BerthPiles(Vector3 p,float r){
        var toe=P(p.x,-8.2f,p.z);
        Drum(toe,p-Y*.32f,r*1.36f,r,ironW,10);
        Drum(p-Y*.91f,p-Y*.46f,r*1.38f,r*1.38f,bronze,10);
        if(p.y>5)Drum(toe+Y*7.85f,toe+Y*8.24f,r*1.39f,r*1.39f,slipW,10);
    }
    void Quays(bool soilAccess=false){
        int[][] gates={new[]{0,1,2},new[]{2,3},new[]{0,1,3},new[]{0,2,3},new[]{1,2,3},new[]{0,1},new[]{1,3},new[]{0,2,3}};
        if(soilAccess)gates[1]=new[]{0,2,3};
        for(int j=0;j<8;j++){
            var p=SquareW(j);
            StageM(p,6,6,gates[j].Select(side=>(side,0f,2.9f)).ToArray(),marlW);
            foreach(int x in sides)foreach(int z in sides)BerthPiles(p+P(x*2.52f,0,z*2.49f),.238f);
        }
        StageM(GP(-20,20.96f),6,6,new[]{(2,0f,2.9f)},H("A77F4E"));
        foreach(int x in sides)foreach(int z in sides)BerthPiles(GP(-20+x*2.51f,20.96f+z*2.51f),.21f);
        StageM(GP(1.41f,0,1.38f),3.18f,3.18f,new[]{(1,0f,2.54f)},marlW);
        var lip=new[]{GP(6.25f,0),GP(4.34f,0,1.38f),GP(2.95f,0,1.38f)};
        for(int t=1;t<lip.Length;t++){
            var a=lip[t-1];var b=lip[t];
            var v=Vector3.Cross(Y,b-a).normalized;
            Vector3[] End(Vector3 p)=>new[]{p-v*1.25f-Y*.13f,p+v*1.25f-Y*.13f,p+v*1.25f,p-v*1.25f};
            Join(End(a),End(b),goldB);
            foreach(int s in sides)Rail(a+v*1.24f*s,b+v*1.24f*s);
        }
        foreach(int sx in sides)foreach(int sz in sides)Block(P(1.41f+sx*1.29f,.36f,sz*1.32f),.179f,1.68f,.179f,gun);
        if(soilAccess){QuayMouth();return;}
        MangrovePart("Quays",4,true);
        for(int j=0;j<woodWays.Length;j++){
            var run=WoodRoute(j).ToList();
            // Trim to the actual platform edges while leaving the walk test centre to centre.
            float start=(j==0||j==4)?6.82f:2.94f;
            void Shorten(float metres){
                var v=run[0];var w=(run[1]-v).normalized;
                while(run.Count>2&&Vector3.Distance(v,run[1])<metres+.045f)run.RemoveAt(0);
                run[0]=v+w*metres;
            }
            Shorten(start);
            if(j!=11){run.Reverse();Shorten(2.94f);run.Reverse();}
            var pts=run.ToArray();
            Vector3 Side(int i)=>Vector3.Cross(Y,pts[Min(i+1,pts.Length-1)]-pts[Max(0,i-1)]).normalized;
            Vector3 At(int i,int s)=>pts[i]+Side(i)*s*1.42f;
            Vector3[] Section(int i)=>new[]{At(i,-1)-Y*.31f,At(i,1)-Y*.31f,At(i,1)-Y*.029f,At(i,-1)-Y*.029f};
            float length=0;
            for(int i=1;i<pts.Length;i++){
                var u=pts[i-1];var v=pts[i];
                length+=(v-u).magnitude;
                Join(Section(i-1),Section(i),ironW,new[]{ironW,bronze,nightB,bronze});
                foreach(int s in sides){
                    var q=At(i-1,s);var r=At(i,s);
                    Beam(q-Y*.202f,r-Y*.202f,.122f,.312f,ironW);
                    if(j==5&&s<0&&Abs(q.z+1.25f)<.023f&&Abs(r.z-1.25f)<.023f)continue;
                    Beam(q+Y*1.032f,r+Y*1.032f,.078f,.071f,bronze);
                    Beam(q+Y*.457f,r+Y*.457f,.032f,.037f,kelpW);
                    Beam(q-Y*.174f,q+Y*1.034f,.066f,.066f,ironW);
                    if(i==pts.Length-1)Beam(r-Y*.178f,r+Y*1.059f,.075f,.075f,ironW);
                    if(i%4==1)Drum(q+Y*.91f,q+Y*1.06f,.064f,.063f,goldB,8);
                }
                if(length>=(v.y>4?10.7f:6.29f)&&i<pts.Length-1){
                    length=0;
                    BerthPiles(v,v.y>5?.39f:.191f);
                    Beam(At(i,-1)-Y*.371f,At(i,1)-Y*.371f,.294f,.32f,kelpW);
                    foreach(int s in sides)Beam(v-Y*1.94f,At(i,s)-Y*.274f,.127f,.19f,bronze);
                }
            }
            Cap(Section(0),gun,false);Cap(Section(pts.Length-1),gun,true);
            MangrovePart(woodWays[j]+" iron",4,true);
            float boards=0;
            for(int i=1;i<pts.Length;i++){
                var a=At(i-1,-1);var b=At(i-1,1);var c=At(i,1);var d=At(i,-1);
                float next=boards+Vector3.Distance(pts[i-1],pts[i])/.228f;
                Face(a,b,c,d,H("CE9661"));
                sunCoord.AddRange(new[]{new Vector2(0,boards),new Vector2(2.84f,boards),new Vector2(2.84f,next),new Vector2(0,next)});
                boards=next;
            }
            MangrovePart(woodWays[j]+" boards",5);
        }
    }
 }
}
