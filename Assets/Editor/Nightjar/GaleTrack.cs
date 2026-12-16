using System;
using System.Collections.Generic;
using UnityEditor;
using UdonSharpEditor;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly int[] seaZ={-3272,-2588,-1338,-832,-103,640,890,1748,2846};
    static readonly string[] seaCalls={"CAPE","REEF","DRAFT","POOLS","CLAY","COMB","LOOM","BELL","NORTH"};
    const float seaOffset=297;
    // The approaches straighten before a platform so the car can dock square on either side.
    static float SeaAxis(float z){
        var w=Width(z);
        for(int i=0;i<seaZ.Length;i++){
            float d=Abs(z-seaZ[i]);
            float reach=i==5||i==6?123:262;
            if(d>=reach)continue;
            w=Lerp(Width(seaZ[i]),w,Ease(66,reach,d));
        }
        return C+seaOffset+w;
    }
    static Vector3 Shore(float z,float x=0,float y=0)=>P(SeaAxis(z)+x,walkH+y,z);
    static Track GaleLine(){
        var line=new Track{name="Gale",cars=12,stops=new Stop[seaZ.Length]};
        for(int i=0;i<seaZ.Length;i++){
            int s=i==seaZ.Length-1||i==6||i==3?-1:1;
            line.stops[i]=new Stop(seaCalls[i],Shore(seaZ[i],0,9.52f),s,Shore(seaZ[i]+s*44));
        }
        var ps=new List<Vector3>();
        for(int z=seaZ[0];z<=seaZ.Last();z++)ps.Add(Shore(z,0,9.52f));
        line.BindSpine(ps);return line;
    }
    void HangGale(){
        var sceneRoot=root;var parent=GameObject.Find(Tracks).transform;
        var previous=parent.Find("Gale");if(previous)UnityEngine.Object.DestroyImmediate(previous.gameObject);
        root=ChildAt(parent,"Gale",Vector3.zero);
        var t=seaLine;
        RailSteel(t);
        var service=UdonSharpUndo.AddComponent<KeelRailway>(root.gameObject);
        service.route=t.nodes.ToArray();service.starts=t.starts.ToArray();service.clock=t.times.ToArray();
        service.stopCount=t.Count;service.period=t.period;service.pointers=new Transform[t.Count*2];
        Platforms(t,service);Cabins(t,service);
        UdonSharpEditorUtility.CopyProxyToUdon(service);
        EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(service));
        root=sceneRoot;
    }
    static Vector3 SeaRight(float z)=>Vector3.Cross(Y,Shore(z+1)-Shore(z-1)).normalized;
    static Vector3 EdgeSea(float z,float x)=>Shore(z)+SeaRight(z)*x;
    void SeaWalk(){
        const int lo=-3312,hi=2890;
        var samples=new SortedSet<int>();
        for(int i=lo;i<=hi;i+=8)samples.Add(i);
        foreach(int z in seaZ)foreach(int d in new[]{-56,-42,-18,-9,0,9,18,42,56})
            if(z+d>=lo&&z+d<=hi)samples.Add(z+d);
        samples.Add(hi);
        var pts=samples.ToArray();var run=new List<Vector3>();
        for(int k=0;k<pts.Length;k++){
            int z=pts[k];run.Add(EdgeSea(Clamp(z,lo+2,hi-2),7.63f));
            Vector3[] Row(int u)=>new[]{EdgeSea(u,-15)-Y*2.22f,EdgeSea(u,15)-Y*2.22f,EdgeSea(u,15),EdgeSea(u,-15)};
            if(k==0)Cap(Row(z),slate,false);
            if(k==pts.Length-1){Cap(Row(z),slate,true);Rail(EdgeSea(z,-15),EdgeSea(z,15));}
            if(k==0){Rail(EdgeSea(z,-15),EdgeSea(z,15));continue;}
            int a=pts[k-1];
            Join(Row(a),Row(z),stone,new[]{gun,ox,H("9B9585"),slate});
            foreach(int s in sides){
                var p=EdgeSea(a,s*14.77f);var q=EdgeSea(z,s*14.77f);
                bool portal=seaZ.Any(b=>Abs((a+z)*.5f-b)<9);
                if(!portal||s==1&&Abs((a+z)*.5f+832)>9)Rail(p,q);
                Beam(p-Y*.81f,q-Y*.81f,.73f,1.29f,bronze);
                var f=EdgeSea(a,s*5.08f);var g=EdgeSea(z,s*5.08f);
                Beam(f+Y*.012f,g+Y*.012f,.223f,.024f,s==1?ochre:cream);
                if(!portal&&k%6==0)Block(p+Y*.6f,.32f,1.27f,.32f,gun);
            }
            if(k%68==0||k==pts.Length-1)FinishPart("Sea walk "+k,1);
        }
        routes.Add(("Continuous windward pavement",run.ToArray()));
        foreach(var st in seaLine.stops){
            var c=st.platform-Y*9.52f;var f=st.foot;
            routes.Add((st.name+" underpass",new[]{c-X*14,c+X*7.63f}));
            routes.Add((st.name+" ticket stair approach",new[]{f+Z*st.access*3+X*7.63f,f+Z*st.access*3,f}));
        }
        for(int j=0;j<=78;j++){
            float z=Lerp(lo+14,hi-14,j/78f);
            var p=Shore(z)-Y*3;var e=SeaRight(z);
            var at=P(p.x,-13,p.z);
            Drum(at,p-Y*14,6.83f,3.16f,slate,12);
            Drum(p-Y*14,p,3.17f,9.51f,stone,12);
            Bar(at,at+Y*17,7.07f,gun,12);
            Beam(p-e*15,p+e*15,3.1f,2.76f,slate);
            foreach(int s in sides)Beam(p-Y*20,p+e*s*13,2.43f,2.23f,bronze);
            if(j%3==0){
                var q=P(C+Width(z)+111,39,z);
                Beam(p-Y*9,q,4.49f,5.8f,gun);
                Beam(p-Y*24,q-Y*4,1.32f,1.41f,bronze);
            }
            if(j%12==11||j==78)FinishPart("Swell footings "+j,2);
        }
    }
 }
}
