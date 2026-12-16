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

    // Both resolutions build the same continuous double wall. In the aperture patches
    // the two grids turn into one another through a ring of flared growth.
    void LcShell(Vector3 o,int k){
        Mesh Scribe(int step){
            const int cols=96,rows=20;
            bool high=LcHigh(k);
            int dir=k%2==0?-1:1;
            float phase=k*2.391f;
            var holes=new List<(int j,int i,int w,int h)>();
            holes.Add((12,high?8:10,k%4==2?6:8,6));
            if(high||k%3==0)holes.Add((60,high?10:12,6,6));
            // At a diagonal the flank is broad all the way down to the tide.
            if(k%4!=2)holes.Add((94-2,10,4,4));
            if(k%4==2||k%5==0)holes.Add((30,12,6,4));
            int V(float j,float i,float dent,float lum,float inside){
                float a=(j-12)*PI/48,t=.035f+.93f*i/rows;
                // Hold the rear opening to eye level even where a tall crest sweeps over it.
                float focus=SmoothStep(0,1,Clamp01((9-Abs(j-60))/4));
                if(high&&focus>0){
                    float lo=LcValve(o,k,a,0,0).y-o.y,hi=LcValve(o,k,a,1,0).y-o.y;
                    float bottom=Min(lo+.035f*(hi-lo),hi-.34f);
                    float top=hi-.035f*(hi-lo);
                    float sill=Min(3.94f,top-.53f),lintel=Min(7.79f,top-.175f);
                    float y=i<4?LerpUnclamped(bottom,sill,i/4):i>16?LerpUnclamped(lintel,top,(i-16)/4):Lerp(sill,lintel,(i-4)/12);
                    if(i<0)y=Lerp(lo,bottom,1+i/.7526f);
                    if(i>20)y=Lerp(top,hi,(i-20)/.7526f);
                    t=Lerp(t,InverseLerp(lo,hi,y),focus);
                }
                var p=LcValve(o,k,a,t,dent);
                float rib=Sin(a*(6+k%5)+k-t*3.2f);
                return BlPt(p,t*5.54f+.13f*rib+.081f*(p.y-o.y),1,lum*(.966f+.034f*rib),inside,.44f+.397f*Sin(phase));
            }
            var used=new Dictionary<(int,int,int),int>();
            int Skin(int n,int j,int i){
                j=(j+cols)%cols;
                var key=(n,j,i);
                if(used.TryGetValue(key,out int idx))return idx;
                float a=(j-12)*PI/48;
                float swirl=a*(6+k%5)+phase-3.72f*i/rows;
                float shine=.974f+.042f*Cos(swirl)+.03f*Sin(2*swirl);
                return used[key]=V(j,i,n*.486f,n==0?shine:.969f,n);
            }
            void Quad(int a,int b,int c,int d,int orientation){
                if(orientation<0){int swap=b;b=d;d=swap;}
                indices.Add(a);indices.Add(b);indices.Add(c);
                indices.Add(a);indices.Add(c);indices.Add(d);
            }
            void Seam(int[] old,int[] next,int sign){
                for(int i=0;i<old.Length;i++){
                    int j=(i+1)%old.Length;
                    Quad(old[i],old[j],next[j],next[i],sign);
                }
            }
            for(int i=0;i<rows;i+=step)for(int j=0;j<cols;j+=step){
                if(holes.Any(h=>j>=h.j-h.w&&j<h.j+h.w&&i>=h.i-h.h&&i<h.i+h.h))continue;
                for(int n=0;n<=1;n++)
                    Quad(Skin(n,j,i),Skin(n,j+step,i),Skin(n,j+step,i+step),Skin(n,j,i+step),n==0?dir:-dir);
            }
            foreach(int end in new[]{0,rows}){
                int sign=end==rows?dir:-dir;
                int[] Ring(int n)=>Enumerable.Range(0,cols/step).Select(j=>Skin(n,j*step,end)).ToArray();
                var last=Ring(0);
                void Turn(float delta,float inset,float lum,float inside){
                    int[] v=new int[cols/step];
                    for(int j=0;j<cols;j+=step)v[j/step]=V(j,end+(end==0?-delta:delta),inset,lum,inside);
                    Seam(last,v,sign);last=v;
                }
                if(step==1)Turn(.12f,-.194f,.82f,.04f);
                Turn(.52f,-.24f,1.17f,.14f);
                Turn(.7526f,.023f,1.19f,.4f);
                if(step==1)Turn(.68f,.363f,.95f,.87f);
                Seam(last,Ring(1),sign);
            }
            foreach(var h in holes){
                var edge=new List<(int j,int i)>();
                for(int j=-h.w;j<h.w;j+=step)edge.Add((j,-h.h));
                for(int i=-h.h;i<h.h;i+=step)edge.Add((h.w,i));
                for(int j=h.w;j>-h.w;j-=step)edge.Add((j,h.h));
                for(int i=h.h;i>-h.h;i-=step)edge.Add((-h.w,i));
                int[] Boundary(int n)=>edge.Select(p=>Skin(n,h.j+p.j,h.i+p.i)).ToArray();
                var prev=Boundary(0);
                void Eye(float extent,float dent,float lum,float glass){
                    var ring=new int[edge.Count];
                    for(int m=0;m<ring.Length;m++){
                        float x=edge[m].j/(float)h.w,y=edge[m].i/(float)h.h;
                        float f=extent/Sqrt(x*x+y*y);
                        float a=x*f,b=y*f;
                        float taper=1-.16f*b*Sin(phase)-.061f*Cos(3*Atan2(b,a)+phase);
                        float j=h.j+h.w*(a*taper+.054f*b*Cos(phase));
                        float i=h.i+h.h*(b+.105f*a*Sin(phase+.37f));
                        ring[m]=V(j,i,dent-.133f*b,lum,glass);
                    }
                    Seam(prev,ring,dir);prev=ring;
                }
                if(step==1)Eye(.791f,-.045f,.81f,.06f);
                Eye(.687f,-.296f,1.12f,.12f);
                if(step==1)Eye(.623f,-.337f,1.16f,.24f);
                Eye(.551f,-.094f,1.02f,.7f);
                Eye(.552f,.299f,.82f,.98f);
                if(step==1)Eye(.611f,.535f,1.08f,.96f);
                Eye(.7f,.579f,1.01f,1);
                Seam(prev,Boundary(1),dir);
            }
            // Require a watertight shell including every return at both resolutions.
            var edges=new HashSet<(int,int)>();
            for(int j=0;j<indices.Count;j++){
                int a=indices[j],b=indices[j%3==2?j-2:j+1];
                if(!edges.Remove((b,a))&&!edges.Add((a,b)))throw new Exception("Repeated edge on shell "+k);
            }
            if(edges.Count!=0)throw new Exception("Open boundary on shell "+k);
            var mesh=WorksMesh("Bloom "+(step==1?"":"distant ")+"Lace valve "+(k+1));
            mesh.SetUVs(0,shellLines);shellLines.Clear();mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
            return mesh;
        }
        var near=Scribe(1);var low=Scribe(2);
        var obj=Mount(root,near,shellCoat,Vector3.zero,true);
        PairBl(obj.GetComponent<MeshFilter>(),low);
    }
 }
}
