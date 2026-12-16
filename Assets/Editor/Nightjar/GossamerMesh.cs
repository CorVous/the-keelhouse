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

    // Collapse only within one spatial cell. Geometric seams share a position,
    // but the original corners retain their own normals, colour and texture coordinates.
    const float GsPitch=.48f;
    static Mesh GsReduce(Mesh m,out float shift){
        shift=0;
        if(!m.isReadable||m.subMeshCount!=1||m.GetTopology(0)!=MeshTopology.Triangles||m.blendShapeCount!=0)return null;
        var v=m.vertices;var q=m.triangles;int n=v.Length;
        if(n<3||q.Length<2400)return null;
        var key=new Dictionary<Vector3Int,int>();var id=new int[n];
        var lo=new Vector3[n];var hi=new Vector3[n];
        for(int i=0;i<n;i++){
            var cell=Vector3Int.RoundToInt(v[i]/GsPitch);
            if(!key.TryGetValue(cell,out int slot)){
                slot=key.Count;key.Add(cell,slot);lo[slot]=hi[slot]=v[i];
            }else{
                lo[slot]=Vector3.Min(lo[slot],v[i]);hi[slot]=Vector3.Max(hi[slot],v[i]);
            }
            id[i]=slot;
        }
        var at=new Vector3[key.Count];
        for(int j=0;j<at.Length;j++)at[j]=(lo[j]+hi[j])*.5f;
        var indices=new List<int>();var src=new List<int>();var map=new int[n];
        int Take(int i){
            if(map[i]==0){src.Add(i);map[i]=src.Count;}
            return map[i]-1;
        }
        for(int j=0;j<q.Length;j+=3){
            int a=q[j],b=q[j+1],c=q[j+2];
            if(id[a]==id[b]||id[b]==id[c]||id[c]==id[a])continue;
            indices.Add(Take(a));indices.Add(Take(b));indices.Add(Take(c));
        }
        // Reject collapses which would lose the object, materially shorten it,
        // or consume more buffer space than the smaller submission warrants.
        if(indices.Count<36||indices.Count>q.Length*.48f||src.Count>n*.58f)return null;
        var pts=src.Select(i=>at[id[i]]).ToArray();
        var bounds=new Bounds(pts[0],Vector3.zero);
        foreach(var p in pts)bounds.Encapsulate(p);
        for(int i=0;i<3;i++){
            float margin=Max(.69f,.035f*m.bounds.size[i]);
            if(bounds.min[i]-m.bounds.min[i]>margin||m.bounds.max[i]-bounds.max[i]>margin)return null;
        }
        for(int i=0;i<n;i++)shift=Max(shift,(v[i]-at[id[i]]).magnitude);
        if(shift>.417f)throw new Exception("Cluster radius");
        T[] Keep<T>(T[] list)=>src.Select(i=>list[i]).ToArray();
        var mesh=new Mesh{name="Gossamer "+m.name};
        if(pts.Length>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices=pts;
        if(m.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Normal))mesh.normals=Keep(m.normals);
        if(m.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Tangent))mesh.tangents=Keep(m.tangents);
        if(m.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color)){
            if(m.GetVertexAttributeFormat(UnityEngine.Rendering.VertexAttribute.Color)==UnityEngine.Rendering.VertexAttributeFormat.UNorm8)mesh.colors32=Keep(m.colors32);
            else mesh.colors=Keep(m.colors);
        }
        for(int i=0;i<8;i++){
            var attr=UnityEngine.Rendering.VertexAttribute.TexCoord0+i;
            if(!m.HasVertexAttribute(attr))continue;
            int dim=m.GetVertexAttributeDimension(attr);
            if(dim==2){var uv=new List<Vector2>();m.GetUVs(i,uv);mesh.SetUVs(i,Keep(uv.ToArray()));}
            else if(dim==3){var uv=new List<Vector3>();m.GetUVs(i,uv);mesh.SetUVs(i,Keep(uv.ToArray()));}
            else{var uv=new List<Vector4>();m.GetUVs(i,uv);mesh.SetUVs(i,Keep(uv.ToArray()));}
        }
        mesh.SetTriangles(indices,0,false);mesh.bounds=m.bounds;
        return mesh;
    }

 }
}
