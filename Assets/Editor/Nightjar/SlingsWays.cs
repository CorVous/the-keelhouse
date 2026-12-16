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
    static Vector3 Loom(float x,float z,float h=0)=>P(437+x,154+h,-1510+z);
    static Vector3 RackM(float x,float z,float h=0)=>P(421+x,155.6f+h,-1479+z);
    static Vector3 NurseryM(float x,float z,float h=0)=>P(632+x,104+h,-952+z);
    static Vector3 LookM(float x,float z,float h=0)=>P(431+x,165+h,-1450+z);
    readonly List<string> bearingM=new List<string>();
    // Look up the stone directly for every strut. The inner surface has openings above and below the staging.
    void BraceToStone(Vector3 top,Vector3 down,float width,bool east=false){
        var hull=root.Find(east?"Slings Seed case":"Slings Mending shell").GetComponent<MeshCollider>();
        if(!hull.Raycast(new Ray(top,down.normalized),out var pin,156)){
            bearingM.Add($"Miss {top:F2} toward {down:F2}");return;
        }
        var p=pin.point;var axis=(top-p).normalized;
        bearingM.Add($"{top:F2} to {p:F2} {pin.distance:F2} m");
        Beam(p-axis*.21f,top,width,width,gun);
        Drum(p-axis*.33f,p+axis*.63f,width*2.45f,width*1.56f,bronze,9);
    }
    void StageM(Vector3 p,float w,float d,(int side,float mid,float span)[] gates,Color deck){
        Block(p-Y*.31f,w,.62f,d,deck);
        for(int j=0;j<4;j++){
            bool ew=j<2;
            float s=j%2==0?-1:1,limit=(ew?d:w)*.5f-.052f;
            Vector3 At(float k)=>p+(ew?X:Z)*(((ew?w:d)*.5f-.052f)*s)+(ew?Z:X)*k;
            float lo=-limit;
            foreach(var gate in gates.Where(a=>a.side==j).OrderBy(a=>a.mid)){
                float hi=gate.mid-gate.span*.5f;
                if(hi>lo+.1f)Rail(At(lo),At(hi));lo=gate.mid+gate.span*.5f;
            }
            if(lo<limit-.1f)Rail(At(lo),At(limit));
            Beam(At(-limit)-Y*.729f,At(limit)-Y*.729f,.33f,.38f,umberM);
        }
        for(int j=0;j<4;j++){
            var v=p+X*((j/3f-.5f)*(w-.64f));
            Beam(v-Z*(d*.5f)-Y*.82f,v+Z*(d*.5f)-Y*.82f,.48f,.62f,gun);
        }
    }
    Vector3[] SpanM(string label,float width,int mode,params Vector3[] keys){
        var run=Curve(keys);
        routes.Add((label,run));
        Vector3 Edge(int j,int s){
            var side=Vector3.Cross(Y,run[Min(j+1,run.Length-1)]-run[Max(j-1,0)]).normalized;
            var p=run[j]+side*(s*.5f*width);
            if(mode==1&&p.x<310)p+=Y*(p.z-run[j].z)*.2897f*Clamp01(1-(run[j].x-run[0].x)/6);
            if(mode==3&&p.x>865)p-=Y*(p.z-run[j].z)*.05f;
            return p;
        }
        Vector3[] Cross(int j)=>new[]{Edge(j,-1)-Y*.48f,Edge(j,1)-Y*.48f,Edge(j,1),Edge(j,-1)};
        float carry=0;
        for(int j=1;j<run.Length;j++){
            Join(Cross(j-1),Cross(j),deckM,new[]{slate,wood,mode==1?navyM:deckM,wood});
            foreach(int s in sides){
                var a=Edge(j-1,s);var b=Edge(j,s);
                if(mode!=1||j>1)Rail(a,b);
                Beam(a-Y*.56f,b-Y*.56f,.24f,.317f,umberM);
                if(j%9==0){
                    Bar(b+Y*1.05f,b+Y*1.41f,.073f,lamp,8);
                    Bar(b+Y*1.41f,b+Y*1.47f,.114f,gun);
                }
            }
            carry+=Vector3.Distance(run[j-1],run[j]);
            if(j==1||carry<14.7f)continue;
            carry=0;
            var v=run[j]-Y*.76f;
            if(mode==0||mode==2||mode==1&&v.x>368){
                Beam(Edge(j,-1)-Y*.677f,Edge(j,1)-Y*.677f,.54f,.61f,bronze);
                var east=mode==2;
                if(east&&v.z< -1058||!east&&v.z< -1651||!east&&v.z> -1319)continue;
                foreach(int s in sides)BraceToStone(Edge(j,s)-Y*.62f,-Y+X*s*.1f,.338f,east);
            }
        }
        Cap(Cross(0),wood,false);Cap(Cross(run.Length-1),wood,true);
        MendPart(label,mode==1?1:0,true);
        return run;
    }
    static readonly Color deckM=H("BF8D61");
    void MendWays(){
        var a=InclineM(-1510);var b=InclineM(-1450);
        var approach=RailBed(P(299.63f,113,-1636))+Y*.032f;
        routes.Add(("Crown to the works",new[]{P(302,117.6f,-1680),P(302,117.6f,-1671),approach,InclineM(-1633,1.9f),InclineM(-1627,5.1f),InclineM(-1510,5.1f),a}));
        routes.Add(("Outside the shell",new[]{a,InclineM(-1510,5.22f),InclineM(-1450,5.22f),b}));
        StageM(Loom(0,0),24,20,new[]{(0,0f,4.73f),(3,-7f,3.78f),(2,3f,3.53f)},navyM);
        StageM(RackM(0,0),14,32,new[]{(2,3f,3.81f),(1,10f,3.84f)},deckM);
        StageM(LookM(0,0),22,14,new[]{(0,0f,4.73f),(2,6f,3.94f),(3,0f,4.3f)},navyM);
        foreach(int s in sides)foreach(int q in sides){
            BraceToStone(Loom(10*s,q*8,-.82f),-Y+X*s*.22f,.61f);
            BraceToStone(LookM(10*s,q*6,-.82f),-Y+X*s*.14f,.51f);
        }
        // The movable bobbins hang below head height. Keep a clear, railed working envelope.
        Rail(RackM(-1.69f,-15.97f),RackM(-1.69f,-7.91f));
        Rail(RackM(-1.69f,-7.91f),RackM(-6.99f,-7.91f));
        foreach(float z in new[]{-15,-9,-4,3,11,15})foreach(int s in sides){
            var p=RackM(s*6.49f,z,-.91f);
            BraceToStone(p,-X-Y*.61f,.458f);
        }
        MendPart("Three landings",0,true);
        SpanM("Through the sill",4.54f,1,a,a+X*8,P(335,148,-1510),P(363,148.45f,-1510),P(405,153.92f,-1510),Loom(-11.92f,0));
        SpanM("Through the lintel",4.54f,1,b,b+X*9,P(347,166,-1450),P(399,165,-1450),LookM(-10.93f,0));
        foreach(var p in new[]{a,b}){
            var end=P(p.z< -1500?368:359,p.y-.914f,p.z);
            var from=p-Y*.947f;
            for(int s=-1;s<=1;s+=2){
                var offset=Z*s*1.96f;
                Beam(from+offset,end+offset,.553f,.712f,gun);
                for(int j=0;j<9;j++){
                    Vector3 Pt(float t,float k)=>Vector3.Lerp(from,end,t)+offset-Y*(k*(1.05f+Sin(t*PI)*4.8f));
                    float u=j/9f,v=(j+1f)/9;
                    Beam(Pt(u,1),Pt(v,1),.48f,.48f,slipBlue);
                    Beam(Pt(u,0),Pt(v,1),.25f,.23f,bronze);
                    Beam(Pt(u,1),Pt(v,0),.25f,.23f,bronze);
                }
            }
            var post=p+X*7.2f;
            foreach(int s in sides)Bar(post+Z*s*2.15f-Y*.55f,post+Z*s*2.15f+Y*4.36f,.128f,gun);
            Block(post+Y*3.91f,.245f,.861f,5.14f,navyM);
            Lettering(p.z< -1500?"MENDERS LOFT":"UPPER EYE",post+Y*3.94f-X*.13f,-Z,.427f,milkM);
            Lettering("CROWN",post+Y*3.94f+X*.13f,Z,.421f,cream);
        }
        MendPart("Approach trusses",1,true);
        SpanM("Bobbin landing",3.42f,0,Loom(-7,9.95f),Loom(-7,11.61f,.13f),RackM(3,-17.83f,-.14f),RackM(3,-15.94f));
        SpanM("Loop to the lintel",3.62f,0,RackM(6.91f,10),P(435,155.62f,-1469),P(446,157.3f,-1474),P(456,159.1f,-1470),
            P(454,161.3f,-1462),P(444,163.2f,-1461),P(437,164.88f,-1460),LookM(6,-6.93f));
        routes.Add(("From chalk to thread",new[]{Loom(-13,0),Loom(-7,0),Loom(-7,10.34f)}));
        routes.Add(("Between weights",new[]{RackM(3,-16.42f),RackM(3,-11),RackM(3,10),RackM(7.36f,10)}));
        routes.Add(("Upper landing",new[]{LookM(-11.41f,0),LookM(6,0),LookM(6,-7.31f)}));
        routes.Add(("North turn",new[]{LookM(6,0),LookM(0,0),LookM(0,7.34f)}));
        Loop("Hollow note","Lower air",Loom(-44,0,2),7,51,.28f,.72f);
        Loop("Storm light","High wind",LookM(-34,0,2),7,47,.22f,.58f);
    }
 }
}
