using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly int[] pipesH={889,1025,1220,1150,1335,1428,1265,1185,1060,982,794};
    static readonly float[] stages={6,16,5,28,18,46,30,9,17,35,12};
    static Vector3 Well(int j){
        float z=990+j*151;
        return P(C-Width(z)+114+(j%2)*164,stages[j],z);
    }
    sealed class Duct {
        internal Vector3 a,b,u,v,road;
        internal float length;
        internal string title;
        internal int from,to;
        internal Duct(string id,int i,int j,Vector3 end){
            from=i;to=j;title=id;
            var direction=Vector3.ProjectOnPlane(end-Well(i),Y).normalized;
            a=Well(i)+direction*(i==0?33:8.6f);
            road=end;
            b=end-direction*(j<0?6:8.6f);
            u=direction;v=Vector3.Cross(Y,u);
            length=Vector3.Dot(u,b-a);
        }
        internal Vector3 At(float t)=>Vector3.LerpUnclamped(a,b,t/length);
    }
    static Duct[] Passages(){
        var lines=new List<Duct>();
        for(int i=0;i<10;i++)lines.Add(new Duct("Windway "+(i+1).ToString("00"),i,i+1,Well(i+1)));
        Vector3 RoadPoint(float x,float y,float z)=>RailBed(P(x,y+1,z))+.056f*Y;
        lines.Add(new Duct("Bellows feeder",5,-1,RoadPoint(191.29f,108,1745)));
        lines.Add(new Duct("North feeder",10,-1,RoadPoint(261,158,2500)));
        return lines.ToArray();
    }
    // Convex cuts run in the actual direction and grade of a duct, preserving the
    // original vertex tint and normal on every surviving fragment of the shell.
    sealed class VoidSpace {
        internal Bounds span;
        internal Vector3 pivot;
        internal List<Vector4> cuts=new List<Vector4>();
        internal void Plane(Vector3 n,float d)=>cuts.Add(new Vector4(n.x,n.y,n.z,d));
        internal VoidSpace(int i,bool organ){
            pivot=Well(i);
            float radius=organ?55:67;
            span=new Bounds(pivot,P(2*radius+1,3400,2*radius+1));
            for(int j=0;j<32;j++)Plane(Rad((j+.5f)*PI/16),radius);
        }
        internal VoidSpace(Duct line){
            pivot=line.a;
            var dy=Y-line.u*((line.b.y-pivot.y)/line.length);
            Plane(dy,8.94f);Plane(-dy,3.38f);
            Plane(line.v,5.64f);Plane(-line.v,5.64f);
            Plane(line.u,line.length);Plane(-line.u,1.2f);
            span=new Bounds(pivot,Vector3.zero);span.Encapsulate(line.b);span.Expand(P(15,22,15));
        }
        internal VoidSpace(Vector3 a,Vector3 b,float halfWidth,float below,float above){
            pivot=a;
            var f=Vector3.ProjectOnPlane(b-a,Y);float len=f.magnitude;f/=len;
            var up=Y-f*((b.y-a.y)/len);var right=Vector3.Cross(Y,f);
            Plane(up,above);Plane(-up,below);Plane(right,halfWidth);Plane(-right,halfWidth);
            Plane(f,len);Plane(-f,0);
            span=new Bounds(a,Vector3.zero);span.Encapsulate(b);span.Expand(P(2*halfWidth+1,Max(above,below)*2+1,2*halfWidth+1));
        }
        internal void Subtract(List<Vector3> p,List<List<Vector3>> output){
            var bounds=new Bounds(p[0],Vector3.zero);
            foreach(var point in p)bounds.Encapsulate(point);
            if(!span.Intersects(bounds)){output.Add(p);return;}
            foreach(var plane in cuts){
                float D(Vector3 q){
                    var delta=q-pivot;return plane.x*delta.x+plane.y*delta.y+plane.z*delta.z-plane.w;
                }
                bool some=false,all=true;
                foreach(var a in p){bool outside=D(a)>0;some|=outside;all&=outside;}
                if(!some)continue;
                if(all){output.Add(p);return;}
                var inner=new List<Vector3>();var outer=new List<Vector3>();
                var prev=p[p.Count-1];float before=D(prev);
                foreach(var q in p){
                    float after=D(q);
                    if((after>0)!=(before>0)){
                        var hit=Vector3.Lerp(prev,q,before/(before-after));inner.Add(hit);outer.Add(hit);
                    }
                    (after>0?outer:inner).Add(q);
                    prev=q;before=after;
                }
                if(outer.Count>2)output.Add(outer);
                p=inner;if(p.Count<3)return;
            }
        }
    }
    void OpenDucts(Duct[] ducts){
        void Cut(MeshFilter f,bool first){
            bool organ=f.name.StartsWith("06 ");
            string original=first?f.name:"Pierced "+f.name;
            var source=AssetDatabase.LoadAssetAtPath<Mesh>(VoiceAssets+"/"+original+".asset");
            if(!source)throw new Exception("Missing "+original);
            var volumes=new List<VoidSpace>();
            if(!first)for(int i=1;i<=10;i++)volumes.Add(new VoidSpace(i,organ));
            foreach(var d in ducts)if(!first||d.from==0)volumes.Add(new VoidSpace(d));
            BoreBatch(f,source,volumes,"Bored "+f.name);
        }
        foreach(var f in GameObject.Find(Root).GetComponentsInChildren<MeshFilter>())
            if(new[]{"01 ","03 ","05 ","06 ","08 "}.Any(s=>f.name.StartsWith(s)))Cut(f,false);
        foreach(var f in GameObject.Find(VoiceRoot).GetComponentsInChildren<MeshFilter>())
            if(f.name=="Gallery substructure"||f.name=="Air door colonnade")Cut(f,true);
    }
    void BoreBatch(MeshFilter f,Mesh source,List<VoidSpace> volumes,string title){
            var vs=source.vertices;var ns=source.normals;var cs=source.colors32;var ids=source.triangles;
            var input=new List<List<Vector3>>();var output=new List<List<Vector3>>();
            for(int i=0;i<ids.Length;i+=3){
                int a=ids[i];input.Clear();input.Add(new List<Vector3>{vs[a],vs[ids[i+1]],vs[ids[i+2]]});
                foreach(var volume in volumes){
                    if(input.Count==0)break;
                    output.Clear();
                    foreach(var p in input)volume.Subtract(p,output);
                    var swap=input;input=output;output=swap;
                }
                foreach(var poly in input){
                    int start=verts.Count;
                    foreach(var q in poly){verts.Add(q);normals.Add(ns[a]);colors.Add(cs[a]);}
                    for(int j=2;j<poly.Count;j++){
                        if(Vector3.Cross(poly[j-1]-poly[0],poly[j]-poly[0]).sqrMagnitude<1e-9f)continue;
                        indices.Add(start);indices.Add(start+j-1);indices.Add(start+j);
                    }
                }
            }
            var mesh=WorksMesh(title);
            f.sharedMesh=mesh;
            if(f.TryGetComponent<MeshCollider>(out var collider))collider.sharedMesh=mesh;
    }
 }
}
