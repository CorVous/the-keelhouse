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
    sealed partial class OffshoreMesh {
        readonly bool compact;
        int citrusEnd;
        // The clipping pass expands uncut quads into two triangles. Rejoin only
        // identical corners with the original face normal and colour.
        bool SplitQuad(int i){
            if(ix[i+3]==ix[i]||!At(i).Equals(At(i+3))||!At(i+2).Equals(At(i+4)))return false;
            for(int k=1;k<6;k++)if(!tint[ix[i]].Equals(tint[ix[i+k]])||!nrm[ix[i]].Equals(nrm[ix[i+k]]))return false;
            return true;
        }
        bool Narrow(int f,Vector3 a,Vector3 b,Color32 col){
            var p=At(f);var x=At(f+1)-p;var y=At(f+6+1)-At(f+1);
            if((At(f+5)-p-b+a).sqrMagnitude>.000004f||(At(f+12)-p-x-y).sqrMagnitude>.000004f||
                (At(f+18)-p-y).sqrMagnitude>.000004f||Abs(Vector3.Dot(x.normalized,y.normalized))>.01f)return false;
            // A triangular cross-section retains the long axis, both closed
            // ends and projected width of a thin rail, post or branch.
            Vector3[] Profile(Vector3 q)=>new[]{q-x*.575f-y*.379f,q+x*.575f-y*.379f,q+y*.758f};
            var first=Profile(a);var last=Profile(b);
            for(int k=0;k<3;k++)Face4(first[k],first[(k+1)%3],last[(k+1)%3],last[k],col);
            Lid(first,true,col);Lid(last,false,col);
            return true;
        }
        // A Citron has seven rings of eight. Keep the poles and widest belt of
        // every lemon. The flowers following this run use the ordinary mesh path.
        void FruitRun(){
            int f=0;
            while(f+336<=ix.Length&&At(f).Equals(At(f+3))&&At(f).Equals(At(f+6))&&!Quad(f)){
                for(int j=0;j<8;j++){
                    if(!At(f).Equals(At(f+3*j))||!At(f+312).Equals(At(f+312+3*j)))throw new Exception("Unexpected citrus lid");
                    for(int row=0;row<6;row++)if(!Quad(f+24+row*48+j*6))throw new Exception("Unexpected citrus belt");
                }
                var low=At(f);var high=At(f+312);
                var col=tint[ix[f]];
                var centre=Vector3.Lerp(low,high,.497f);
                var mid=new Vector3[6];
                for(int j=0;j<6;j++){
                    float t=j*8f/6;
                    int k=FloorToInt(t);
                    var edge=Vector3.Lerp(At(f+168+k*6),At(f+168+((k+1)%8)*6),t-k);
                    mid[j]=centre+(edge-centre)*1.166f;
                }
                for(int i=0;i<6;i++){
                    var a=mid[i];var b=mid[(i+1)%6];
                    void Facet(Vector3 p,Vector3 q,Vector3 r){
                        var n=Vector3.Cross(q-p,r-p).normalized;
                        tri.Add(Add(p,n,col));tri.Add(Add(q,n,col));tri.Add(Add(r,n,col));
                    }
                    Facet(low,b,a);Facet(high,a,b);
                }
                f+=336;
            }
            if(f==0)throw new Exception("No fruit found");
            citrusEnd=f;
        }
    }

    static Mesh ReachLeaves(Mesh m){
        var src=m.vertices;var ns=m.normals;var t=m.triangles;var c=m.colors32;
        if(src.Length%8!=0||t.Length!=src.Length*3)throw new Exception(m.name);
        int count=src.Length/8;
        var v=new Vector3[4*count];var n=new Vector3[v.Length];var colors=new Color32[v.Length];
        var uv=new Vector2[v.Length];var indices=new int[count*6];
        for(int i=0;i<count;i++){
            int a=i*8,b=i*4;
            for(int k=0;k<24;k++)if(t[24*i+k]!=a+bladeTris[k])throw new Exception("Unrecognised leaf "+m.name);
            v[b]=src[a];v[b+2]=src[a+7];
            n[b]=ns[a];n[b+2]=ns[a+7];
            uv[b]=Vector2.zero;uv[b+2]=Vector2.up;
            foreach(int side in sides){
                int j=side<0?1:3;
                v[b+j]=Vector3.LerpUnclamped(src[a+2],Vector3.Lerp(src[a+j],src[a+5+side],.32f),1.18f);
                n[b+j]=ns[a+j];uv[b+j]=new Vector2(side,.5f);
            }
            for(int k=0;k<4;k++)colors[b+k]=c[a+k];
            int start=i*6;
            indices[start]=b;indices[start+1]=b+1;indices[start+2]=b+2;
            indices[start+3]=b;indices[start+4]=b+2;indices[start+5]=b+3;
        }
        var mesh=new Mesh{name="Reach "+m.name,indexFormat=v.Length>65534?IndexFormat.UInt32:IndexFormat.UInt16};
        mesh.vertices=v;mesh.normals=n;mesh.colors32=colors;mesh.uv=uv;mesh.triangles=indices;
        var bounds=m.bounds;bounds.Encapsulate(mesh.bounds);mesh.bounds=bounds;
        return mesh;
    }
 }
}
