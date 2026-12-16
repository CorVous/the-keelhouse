using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 FP(float x,float z,float h=0)=>P(416+x,3.13f+h,-2851+z);
    static Vector3 FireControl=>FP(-.04f,1.77f,1.25f);
    Vector3[] channel;
    readonly System.Random grainRng=new System.Random(27197);
    float Flake(float a,float b)=>Lerp(a,b,(float)grainRng.NextDouble());
    void Moor(Vector3 a,float radius=.19f){
        var b=P(a.x,.29f,a.z);
        if(a.y>.71f)Bar(b-Y*.96f,a-Y*.05f,radius,wood,8);
        Bar(a-Y*.6f,a+Y*1.1f,radius,wood,8);
        Bar(a+Y*.76f,a+Y*.92f,radius*1.11f,rope,10);
        Bar(a+Y*1.084f,a+Y*1.139f,radius*1.12f,bronze,10);
    }
    // Laid planks, runners and level flotation tanks. Keep a single smooth underside mesh for collision.
    void Pontoon(string id,float width,params Vector3[] keys){
        var p=Curve(keys);
        Vector3 Side(int j)=>Vector3.Cross(Y,p[Min(p.Length-1,j+1)]-p[Max(0,j-1)]).normalized;
        Vector3 End(int j,int k)=>p[j]+Side(j)*k*width*.5f;
        Vector3[] Row(int j)=>new[]{End(j,-1)-Y*.397f,End(j,1)-Y*.397f,End(j,1),End(j,-1)};
        for(int j=0;j<p.Length-1;j++){
            Join(Row(j),Row(j+1),umber,new[]{wood,plank,reedDark,wood});
            foreach(int s in sides)Beam(End(j,s)-Y*.441f,End(j+1,s)-Y*.441f,.21f,.31f,marine);
        }
        Cap(Row(0),wood,false);Cap(Row(p.Length-1),wood,true);
        for(int j=0;j<p.Length-1;j+=2){
            int k=Min(j+2,p.Length-1);
            foreach(int s in sides){
                var a=End(j,s);var b=End(k,s);
                if(j>0||id!="Lower float")Moor(a,.104f);
                if(k==p.Length-1)Moor(b,.104f);
                Beam(a+Y*.393f,b+Y*.393f,.052f,.044f,rope);
            }
            if(j%6==2){
                var foot=P(p[j].x,-.432f,p[j].z);
                var right=Side(j);var f=Vector3.Cross(right,Y);
                Beam(foot-f*2.09f,foot+f*2.09f,width+1.03f,1.511f,gun);
                foreach(int s in sides){
                    var a=foot+right*s*width*.45f;var b=End(j,s)-Y*.39f;
                    Beam(a,b,.299f,.28f,wood);Beam(a,b-right*s*width,.228f,.228f,copper);
                }
            }
        }
        ReefPart(id,0,true);
        for(int j=0;j<p.Length-1;j++){
            const int segments=5;
            for(int k=0;k<segments;k++){
                float v=Flake(.018f,.056f),h=Flake(.012f,.023f);
                Vector3 Pt(float t,int s)=>Vector3.Lerp(End(j,s),End(j+1,s),t)+Side(j)*s*v+Y*h;
                float a=k*.2f,b=a+.193f;
                var col=Color.Lerp(wood,strawWr,Flake(.24f,.78f));
                Face(Pt(a,-1),Pt(b,-1),Pt(b,1),Pt(a,1),col);
            }
        }
        for(int j=0;j<p.Length-1;j+=2){
            int k=Min(j+2,p.Length-1);
            foreach(int s in sides)Line(End(j,s)+Y*.83f,End(k,s)+Y*.83f,.163f,.047f,rope);
        }
        ReefPart(id+" rope and boards",0,false);
        routes.Add((id,p));
    }
    void SetChannel(){
        var way=Curve(P(550,23,-2635),P(548,21,-2660),P(538,15,-2730),P(521,12,-2790),P(503,11,-2833),
            P(508,11,-2892),P(526,12,-2947),P(522,10,-3011),P(507,8,-3077),P(504,8,-3094));
        var list=new List<Vector3>();for(int j=0;j<way.Length;j++)if(j%5==0||j==way.Length-1)list.Add(way[j]);
        channel=list.ToArray();
    }
    void HearthWays(){
        SetChannel();
        var gates=new List<VoidSpace>();
        foreach(int i in new[]{22,32,40}){
            var q=channel[i];
            gates.Add(new VoidSpace(q-X*1.19f-Y*.14f,q-X*4.1f-Y*.14f,2.19f,0,3.66f));
        }
        // Start from the original, unmodified meshes on every rebuild.
        foreach(string name in new[]{"Reef keelway frames","Air manifold indicators"}){
            var f=GameObject.Find(Branch+"/"+name).GetComponent<MeshFilter>();
            BoreBatch(f,AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+name+".asset"),gates,"Reef openings "+name);
        }
        routes.Add(("Inside inspection walk",channel));
        Vector3 Exit(int i)=>channel[i]-X*2.12f;
        foreach(int i in new[]{22,32,40})routes.Add(("Pilot line "+i,new[]{channel[i-1],channel[i],Exit(i),Exit(i)-X*1.87f}));
        Pontoon("Hearth approach",3.46f,Exit(22),Exit(22)-X*3.1f,P(481,8.23f,-2850),P(458,5.21f,-2856),
                P(440,3.13f,-2856.4f),FP(14,-3.5f),FP(8.96f,-3.5f));
        // Wide working raft with an unobstructed strip between the hearth and the south railing.
        Block(FP(0,0,-.421f),18,.842f,14,wood);
        foreach(int s in sides){
            float x=s*8.92f;
            Rail(FP(x,-7),FP(x,-5.31f));Rail(FP(x,-1.69f),FP(x,7));
            Rail(FP(-8.94f,7*s),FP(8.94f,7*s));
            for(int j=-2;j<=2;j++){
                var a=FP(j*3.61f,s*5.68f,-3.67f);
                Block(a,2.84f,1.87f,2.46f,marine);
                Beam(a,a+Y*2.91f,.47f,.45f,gun);
                Beam(a-X*1.19f,a+X*1.19f+Y*2.91f,.28f,.26f,bronze);
            }
        }
        for(int j=-2;j<=2;j++)Beam(FP(j*3.61f,-7,-1.16f),FP(j*3.61f,7,-1.16f),.49f,.76f,gun);
        ReefPart("Diver raft",0,true);
        routes.Add(("Front of the fire",new[]{FP(12,-3.5f),FP(8,-3.5f),FP(-7,-3.5f),FP(-12,-3.5f)}));
        Pontoon("Follow the tide",3.16f,FP(-8.96f,-3.5f),FP(-14,-3.5f),P(389,2.27f,-2852),P(370,1.11f,-2849),
            P(352,1.11f,-2852),P(343,1.11f,-2867),P(336,1.11f,-2891),P(332,1.11f,-2917),P(332,1.11f,-2936.04f));
        var crossing=P(332,1.11f,-2944);
        Block(crossing-Y*.395f,16,.79f,16,wood);
        foreach(int s in sides){
            Rail(crossing+Z*s*7.94f-X*7.93f,crossing+Z*s*7.94f-X*1.73f);
            Rail(crossing+Z*s*7.94f+X*1.73f,crossing+Z*s*7.94f+X*7.93f);
            Rail(crossing+X*7.94f+Z*1.73f*s,crossing+X*7.94f+Z*7.93f*s);
            Beam(crossing+X*5*s-Z*7-Y*1.7f,crossing+X*5*s+Z*7-Y*1.7f,2.43f,1.96f,glaze);
        }
        foreach(int s in sides)Rail(crossing-X*7.94f+Z*1.78f*s,crossing-X*7.94f+Z*7.94f*s);
        ReefPart("Long pool crossing",0,true);
        Pontoon("Long pool",3.21f,crossing+X*7.96f,P(347,1.11f,-2944),P(365,1.91f,-2943),P(391,2.1f,-2944),
            P(419,2.12f,-2946),P(433,2.23f,-2946),P(462,3.48f,-2951),P(496,7.19f,-2945),Exit(32)-X*9-Y*.61f,Exit(32)-X*4,Exit(32));
        Pontoon("Tow gate",3.24f,crossing-Z*7.96f,P(332,1.11f,-2960),P(337,1.65f,-2993),P(349,1.97f,-3022),P(371,2.09f,-3030),
            P(398,2.11f,-3030),P(424,2.13f,-3030),P(451,3.34f,-3032),P(491,7.3f,-3032),Exit(40)-X*9-Y*.27f,Exit(40)-X*4,Exit(40));
        routes.Add(("Outer junction",new[]{crossing+Z*10,crossing-Z*10}));
        routes.Add(("From the pool",new[]{crossing+X*12,crossing,crossing+Z*10}));
    }
 }
}
