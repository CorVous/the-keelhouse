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
    // Recognize the closed sections made by Beam and Drum directly in their original index order.
    // Keep clipped surfaces, conjoined lofts and unrecognized triangles exactly as supplied.
    sealed partial class OffshoreMesh {
        readonly int[] ix,remap;
        readonly Vector3[] pos,nrm;
        readonly Color32[] tint;
        readonly List<Vector3> v=new List<Vector3>(),normal=new List<Vector3>();
        readonly List<Color32> color=new List<Color32>();
        readonly List<int> tri=new List<int>();
        readonly bool planting;
        public int spars,rounds,leaves,originals;
        public int Count=>tri.Count/3;
        public int Original=>ix.Length/3;
        public float worst;
        public static bool Supported(Mesh m){
            if(!m||!m.isReadable||m.subMeshCount!=1||m.GetTopology(0)!=MeshTopology.Triangles||m.blendShapeCount!=0)return false;
            return m.vertexAttributeCount==3&&m.HasVertexAttribute(VertexAttribute.Normal)&&
                m.HasVertexAttribute(VertexAttribute.Color)&&m.GetVertexAttributeFormat(VertexAttribute.Color)==VertexAttributeFormat.UNorm8;
        }
        public OffshoreMesh(Mesh m,bool reach=false){
            compact=reach;
            planting=m.name=="Rain Fern banks";
            ix=m.triangles;pos=m.vertices;nrm=m.normals;tint=m.colors32;remap=new int[pos.Length];
            if(compact&&m.name.StartsWith("Sun Row ")&&m.name.EndsWith(" fruit"))FruitRun();
            for(int i=citrusEnd;i<ix.Length;){
                int end=Section(i);
                if(end==i&&planting)end=Frond(i);
                if(end>i){i=end;continue;}
                originals++;
                for(int j=0;j<3;j++){
                    int p=ix[i++];
                    if(remap[p]==0)remap[p]=1+Add(pos[p],nrm[p],tint[p]);
                    tri.Add(remap[p]-1);
                }
            }
            if(4*(spars+rounds)>Count||Count>Original||Count==0)throw new Exception("Unexpected section tally "+m.name);
        }
        int Add(Vector3 p,Vector3 n,Color32 c){
            v.Add(p);normal.Add(n);color.Add(c);return v.Count-1;
        }
        void Face4(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 col){
            var dir=Vector3.Cross(c-a,d-b).normalized;
            int i=Add(a,dir,col);Add(b,dir,col);Add(c,dir,col);Add(d,dir,col);
            tri.Add(i);tri.Add(i+1);tri.Add(i+2);tri.Add(i);tri.Add(i+2);tri.Add(i+3);
        }
        Vector3 At(int k)=>pos[ix[k]];
        bool Quad(int k)=>k+5<ix.Length&&((compact&&SplitQuad(k))||(ix[k+3]==ix[k]&&ix[k+4]==ix[k+2]&&ix[k+1]==ix[k]+1&&ix[k+2]==ix[k]+2&&ix[k+5]==ix[k]+3));
        // Both end polygons must be planar and convex. Their exact perimeter replaces the fan.
        void Lid(Vector3[] ring,bool reverse,Color32 c){
            int start=v.Count;
            var dir=Vector3.Cross(ring[1]-ring[0],ring[2]-ring[0]).normalized;
            if(reverse)dir=-dir;
            for(int i=0;i<ring.Length;i++){
                Add(ring[i],dir,c);
                if(i<2)continue;
                tri.Add(start);tri.Add(start+(reverse?i:i-1));tri.Add(start+(reverse?i-1:i));
            }
        }
        int Section(int first){
            if(!Quad(first))return first;
            int k=first;
            var col=tint[ix[first]];
            while(true){
                if(!Quad(k)||k>=first+6*48||!tint[ix[k]].Equals(col))return first;
                if(k!=first&&(!At(k).Equals(At(k-5))||!At(k+5).Equals(At(k-4))))return first;
                k+=6;
                if(At(k-5).Equals(At(first))&&At(k-4).Equals(At(first+5)))break;
            }
            int n=(k-first)/6;
            if(n<4||k+6*n>ix.Length)return first;
            var beg=At(k);var end=At(k+3*n);
            for(int j=0;j<n;j++){
                int a=k+3*j,b=a+3*n,e=first+j*6;
                if(!At(a).Equals(beg)||!At(b).Equals(end)||!At(a+1).Equals(At(e+1))||!At(a+2).Equals(At(e))||
                    !At(b+1).Equals(At(e+5))||!At(b+2).Equals(At(e+2))||!tint[ix[a]].Equals(col)||!tint[ix[b]].Equals(col))return first;
            }
            var axis=(end-beg).normalized;
            if(axis.sqrMagnitude<.9f)return first;
            var a0=At(first)-beg;var b0=At(first+5)-end;
            float ra=a0.magnitude,rb=b0.magnitude,r=Max(ra,rb);
            var u=a0.normalized;var w=Vector3.Cross(axis,u).normalized;
            if(Min(ra,rb)<.005f||w.sqrMagnitude<.9f)return first;
            for(int j=0;j<n;j++){
                var a=At(first+6*j)-beg;var b=At(first+6*j+5)-end;
                var a1=At(first+6*j+1)-beg;var b1=At(first+6*j+2)-end;
                if(Abs(Vector3.Dot(a,axis))>.002f||Abs(Vector3.Dot(b,axis))>.002f||
                   Vector3.Dot(axis,Vector3.Cross(a,a1))<=0||Vector3.Dot(axis,Vector3.Cross(b,b1))<=0)return first;
                if(n==4)continue;
                var d=u*Cos(2*PI*j/n)+w*Sin(2*PI*j/n);
                if((a-ra*d).sqrMagnitude>4e-6f||(b-rb*d).sqrMagnitude>4e-6f)return first;
            }
            if(compact&&n==4&&r<.145f&&Narrow(first,beg,end,col)){spars++;return k+6*n;}
            int sides=n;
            // Every spar survives. Smaller round fittings get a closed prism with bounded radial error.
            if(n>4)for(int j=compact?3:4;j<n;j++){
                float error=r*(1-Cos(PI/j));
                if(error>(compact ? .122f : .092f))continue;
                sides=j;worst=Max(worst,error);break;
            }
            var front=new Vector3[sides];var back=new Vector3[sides];
            for(int j=0;j<sides;j++){
                var d=u*Cos(2*PI*j/sides)+w*Sin(2*PI*j/sides);
                front[j]=n==sides?At(first+6*j):beg+ra*d;
                back[j]=n==sides?At(first+6*j+5):end+rb*d;
            }
            for(int j=0;j<sides;j++){
                int q=(j+1)%sides;
                Face4(front[j],front[q],back[q],back[j],col);
            }
            Lid(front,true,col);Lid(back,false,col);
            if(n==4)spars++;else rounds++;
            return k+6*n;
        }
        // RainGreen.RainFern: retain the attachment, arch and tip of each individual frond.
        int Frond(int first){
            if(!Quad(first))return first;
            bool fine=Quad(first+6)&&!Quad(first+12);
            int count=fine?10:4;
            int Step(int i)=>first+(fine&&i>0?12*i-6:i*6);
            int end=Step(count);
            if(end>ix.Length)return first;
            for(int i=1;i<count;i++){
                int a=Step(i-1),b=Step(i);
                if(!Quad(b)||(At(a+5)+At(a+2)-At(b)-At(b+1)).sqrMagnitude>.000004f)return first;
                if(fine&&(Quad(b+6)||Quad(b+9)||!At(b+6).Equals(At(b+9))||!At(b+7).Equals(At(b+10))))return first;
            }
            var prevL=At(first);var prevR=At(first+1);
            foreach(int j in fine?new[]{2,5,8,10}:new[]{2,4}){
                int e=Step(j-1);
                var l=At(e+5);var r=At(e+2);
                if(fine&&j<count){
                    var spread=At(e+8)-At(e+11);
                    if(Vector3.Dot(spread,l-r)<0)spread=-spread;
                    l+=spread*.24f;r-=spread*.24f;
                }
                Face4(prevL,prevR,r,l,tint[ix[e]]);
                prevL=l;prevR=r;
            }
            leaves++;return end;
        }
        public Mesh Finish(Mesh source){
            var result=new Mesh{name=(compact?"Reach ":"Horizon ")+source.name,indexFormat=v.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
            result.SetVertices(v);result.SetNormals(normal);result.SetColors(color);result.SetTriangles(tri,0);
            Bounds bounds=source.bounds;bounds.Encapsulate(result.bounds);result.bounds=bounds;
            return result;
        }
    }
 }
}
