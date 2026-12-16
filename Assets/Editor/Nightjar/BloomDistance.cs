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
    readonly List<(int,int,int,int)> ringsBl=new List<(int,int,int,int)>();
    Mesh LowBl(Mesh high){
        var loops=new List<int>();int first=0;
        // Coarsen continuous strips of growth, retaining the same openings, turns and end faces.
        while(first<ringsBl.Count){
            var (begin,b,n,dir)=ringsBl[first];
            int end=first;
            while(end+1<ringsBl.Count&&ringsBl[end].Item2==ringsBl[end+1].Item1&&
                  ringsBl[end+1].Item3==n&&ringsBl[end+1].Item4==dir)end++;
            int step=n>=160?3:2;
            int a=begin;
            for(int k=first;k<=end;k++){
                int next=ringsBl[k].Item2;
                if(k>first&&k<end-1&&k-first!=(end-first+1)/2-1&&(k-first)%2==1)continue;
                for(int j=0;j<n;j+=step){
                    int l=(j+step)%n;
                    if(dir>0)loops.AddRange(new[]{a+j,a+l,next+l,a+j,next+l,next+j});
                    else loops.AddRange(new[]{a+j,next+j,next+l,a+j,next+l,a+l});
                }
                a=next;
            }
            if(n==24&&end-first==9)for(int j=step;j<n-step;j+=step)loops.AddRange(new[]{a,a+j,a+j+step});
            first=end+1;
        }
        ringsBl.Clear();
        var pos=high.vertices;var nn=high.normals;var tint=high.colors32;var uv=high.uv;
        var ordered=loops.Distinct().ToArray();var map=new int[pos.Length];for(int j=0;j<ordered.Length;j++)map[ordered[j]]=j;
        var m=WorksMesh("Bloom distant "+high.name.Substring(6));
        if(ordered.Length>65534)m.indexFormat=IndexFormat.UInt32;
        m.SetVertices(ordered.Select(i=>pos[i]).ToList());
        m.SetNormals(ordered.Select(i=>nn[i]).ToList());
        m.SetColors(ordered.Select(i=>tint[i]).ToList());
        m.SetUVs(0,ordered.Select(i=>uv[i]).ToList());
        m.SetTriangles(loops.Select(i=>map[i]).ToList(),0);m.RecalculateBounds();
        EditorUtility.SetDirty(m);return m;
    }
    static void PairBl(MeshFilter f,Mesh low){
        var g=f.GetComponent<LODGroup>();
        if(g){
            var far=g.GetLODs()[1].renderers.Single();far.GetComponent<MeshFilter>().sharedMesh=low;
            far.sharedMaterial=f.GetComponent<MeshRenderer>().sharedMaterial;
        }else g=AddDistant(f,low);
        var l=g.GetLODs();
        float range=g.size<2?12:g.size<30?73:176;
        l[0].screenRelativeTransitionHeight=Min(.56f,g.size/(2.50f*(range+g.size*.62f)));
        g.SetLODs(l);
    }
    readonly Dictionary<Mesh,Mesh> shellDistanceBl=new Dictionary<Mesh,Mesh>();
 }
}
