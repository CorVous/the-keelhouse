using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static string StoneEdges(Mesh m){
        var points=new Dictionary<Vector3,int>();
        var edges=new Dictionary<(int,int),(int count,int balance)>();
        var pos=m.vertices;var tris=m.triangles;
        int Id(int i){
            var v=pos[tris[i]];
            if(!points.TryGetValue(v,out var id)){id=points.Count;points.Add(v,id);}
            return id;
        }
        for(int i=0;i<tris.Length;i+=3)for(int j=0;j<3;j++){
            int a=Id(i+j),b=Id(i+(j+1)%3);
            var k=(Min(a,b),Max(a,b));
            edges.TryGetValue(k,out var e);
            edges[k]=(e.count+1,e.balance+(a<b?1:-1));
        }
        int seams=0,reversed=0;
        foreach(var e in edges.Values)if(e.count!=2)seams++;else if(e.balance!=0)reversed++;
        return $"Shell mesh {points.Count} distinct points, {tris.Length/3} triangles, {edges.Count} edges, {seams} unpaired or nonmanifold edges, {reversed} winding faults";
    }
    static string SlingCheck(){
        const string title="10  Two reef slings and outbound caisson";
        var a=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+title+".asset");
        var b=GameObject.Find(Root+"/"+title).GetComponent<MeshFilter>().sharedMesh;
        var p=a.vertices;var q=b.vertices;var n=a.normals;var m=b.normals;
        var c=a.colors32;var d=b.colors32;var ia=a.triangles;var ib=b.triangles;
        int count=0,fail=0;
        foreach(int x in ia)if(p[x].z>=-2300){
            int y=ib[count++];
            if(!p[x].Equals(q[y])||!n[x].Equals(m[y])||!c[x].Equals(d[y]))fail++;
        }
        return $"Suspended cradles {count/3} original triangles, {ib.Length/3} retained, {fail} position, normal or color mismatches";
    }
    void ReefSurvey(){
        var report=new List<string>();
        var stone=root.Find("Fire Tide stone").GetComponent<MeshCollider>();
        var direction=(PoolMark-SightingEye).normalized;
        bool hit=Physics.Raycast(SightingEye+direction*1.56f,direction,out var board,Vector3.Distance(PoolMark,SightingEye)+1,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        report.Add(StoneEdges(stone.sharedMesh));report.Add(SlingCheck());
        report.Add(hit?$"Crosshair on {board.collider.name} at {board.point:F3}, {board.distance+1.56f:F2} m":"No mark");
        foreach(var b in reefPorts){
            var centre=Limestone(b.t,b.a,.45f);
            var end=Limestone(b.t,b.a,1.23f);
            var path=end-centre;var n=path.normalized;
            int open=0,closed=0;
            for(int j=0;j<16;j++){
                float x=Cos(j*PI/8);float y=Sin(j*PI/8);
                foreach(float r in new[]{.12f,.39f,.73f,1.45f}){
                    var a=Limestone(b.t+x*b.dt*r,b.a+y*b.da*r,.48f);
                    var q=Limestone(b.t+x*b.dt*r,b.a+y*b.da*r,1.18f);
                    var v=q-a;
                    bool through=!stone.Raycast(new Ray(a,v.normalized),out var _,v.magnitude)&&!stone.Raycast(new Ray(q,-v.normalized),out var _,v.magnitude);
                    if(r<1&&through)open++;
                    if(r>1&&!through)closed++;
                }
            }
            report.Add($"{b.name} rays {open}/48 open, {closed}/16 rim");
        }
        System.IO.File.WriteAllLines(ReefOut+"/Clearance.txt",report);
    }
    void ReefShots(Action<string,Vector3,Vector3,float> shot){
        SetChannel();
        void View(string name,Vector3 p,Vector3 at,float fov=68)=>shot(name,p+Y*1.62f,at,fov);
        void Hut(string name,float x,float z,float tx,float tz,float h,float f=68)=>View(name,FP(x,z),FP(tx,tz,h),f);
        View("01 Tow",P(218,115,-3043),P(509,32,-2842),66);
        View("02 Swing",P(884,69,-2588),P(581,32,-2666),69);
        View("03 First rib",channel[7],P(487,32,-2857),74);
        View("04 Pilot lines",channel[20],P(425,19,-2856),72);
        View("05 Hole",P(481,8.23f,-2850),FP(0,-1,7),74);
        View("06 Hearth",P(440,3.13f,-2856.4f),FP(-2,0,1.87f),65);
        Hut("07 Arrival",8.22f,-3.46f,-1.6f,.51f,1.74f,63);
        Hut("08 Shelter",4.64f,-.51f,-2.9f,.21f,1.41f,70);
        Hut("09 Hoods",-1.91f,-3.61f,-4.62f,-1.65f,2.24f,57);
        Hut("10 Ash",.51f,-.88f,-2.67f,.06f,1.04f,55);
        Hut("11 Net",1.14f,-2.97f,-.06f,-1.83f,2.25f,54);
        Hut("12 Tackle",.53f,2.99f,-1.06f,1.02f,1.61f,67);
        Hut("13 Boil",-1,1.31f,-2.68f,.06f,1.29f,57);
        Hut("14 Sea",-.41f,3.81f,-2,-3,1.04f,72);
        Hut("15 Out",-4.42f,3.29f,-1.66f,-.64f,1.24f,79);
        Hut("16 Cup",-4.63f,2.39f,-5.76f,2.05f,1.14f,59);
        Hut("17 Shells",3.76f,4.38f,3.94f,5.61f,1.29f,65);
        Hut("18 Last Fire",-.67f,2.81f,-2.71f,-1,1.42f,74);
        Hut("19 Headland",-6,-3.43f,-22,-3,5,71);
        Hut("20 Shelf",-5.02f,-2.22f,-.91f,-1.36f,1.77f,73);
        View("21 West",P(389,2.27f,-2852),P(332,12,-2879),75);
        View("22 Turn",P(352,1.11f,-2852),P(380,42,-2931),72);
        View("23 Return",P(370,1.11f,-2849),FP(-3,0,9),64);
        View("24 Junction",P(332,1.11f,-2944),P(428,23,-2942),76);
        View("25 West side",P(332,1.11f,-2917),P(274,9,-2940));
        View("26 Slats",P(276,7.81f,-2938),P(267,9,-2938));
        View("27 Under cover",P(267,7.81f,-2938),P(380,29,-2901),78);
        View("28 Long pool",P(365,1.91f,-2943),P(429,19,-2946),74);
        View("29 Below",P(419,2.12f,-2946),P(429,25,-2952),79);
        View("30 Threshold",P(462,3.48f,-2951),P(509,42,-2891));
        View("31 Side opening",channel[32],P(411,11,-2946),71);
        View("32 Platform",channel[40],P(421,17,-3031),73);
        View("33 Outer west",P(398,2.11f,-3030),P(326,12,-3035),76);
        View("34 Gate",P(349,1.97f,-3022),P(486,62,-2989),72);
        View("35 End",P(504,8,-3101),P(523,31,-2820));
        View("36 Oculus",channel[23],P(509,151,-2839),74);
        View("37 Dawn",P(299,21,-2852),P(495,47,-2856),85);
        View("38 Above",P(542,261,-2893),P(536,0,-2840),77);
        Hut("39 Beam",4.9f,-3.5f,-3,.61f,3.24f,70);
        Hut("40 Weight",-.42f,3.18f,.06f,.26f,1.51f,51);
        View("41 Low",FP(-.86f,.77f,-.66f),FP(-3.04f,-.19f,1),71);
        View("42 Tea",FP(-1.76f,-2.41f,-.42f),FP(-2.66f,.087f,1.03f),69);
        View("43 East",P(717,41,-2916),P(521,31,-2856),64);
        View("44 Dive",FP(2.2f,-.06f,-.61f),FP(-3.03f,-.62f,1.14f),66);
        shot("45 Sight",SightingEye,PoolMark,32);
        View("46 Marks",P(393,2.52f,-2853),P(408,7,-2842),63);
        View("47 Transit",P(272.82f,7.81f,-2937.51f),P(274.51f,9.17f,-2936.19f),47);
        Hut("48 Last watch",-.86f,-2.79f,-3.44f,1.08f,1.57f,75);
        Hut("49 Inside",-4.98f,3.41f,-1.34f,-.28f,1.21f,68);
        View("50 Bay",P(403,3.13f,-2854.5f),FP(0,1.38f,2.11f),74);
        View("51 Rain holes",P(505,11,-2885),P(447,54,-2974),83);
        View("52 West shore",P(255,68,-2742),P(452,34,-2933),77);
    }
 }
}
