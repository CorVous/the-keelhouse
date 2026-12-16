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
    void OpenDw(){
        void Cut(MeshFilter f,string name,List<VoidSpace> openings){
            string path=DwOut+"/"+name+".source";
            if(!File.Exists(path))File.WriteAllText(path,AssetDatabase.GetAssetPath(f.sharedMesh));
            var src=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(path));
            if(!src||f.transform.position.sqrMagnitude>.001f||src.subMeshCount!=1)throw new Exception("Opening "+name);
            var v=src.vertices;var ns=src.normals;var cs=src.colors32;var tr=src.triangles;
            var map=new List<int>();var polys=new List<List<Vector3>>();var buf=new List<List<Vector3>>();
            for(int i=0;i<tr.Length;i+=3){
                int a=tr[i],b=tr[i+1],c=tr[i+2];
                // Skip short rail posts in the opening, including the buried foot.
                bool Post(Vector3 p){
                    float t=p.x-bellowsDw.a.x;
                    float lateral=p.z-bellowsDw.a.z;
                    if(Abs(Abs(lateral)-2.16f)>.14f||p.y<Dew(t).y-.23f)return false;
                    if(lateral<0)return Abs(t-280)<1.9f||Abs(t-336)<1.9f;
                    return Abs(t-140)<1.9f||Abs(t-238)<1.9f||Abs(t-420)<1.9f||Abs(t-462)<1.9f;
                }
                if(Post(v[a])&&Post(v[b])&&Post(v[c]))continue;
                polys.Clear();polys.Add(new List<Vector3>{v[a],v[b],v[c]});
                foreach(var cut in openings){
                    buf.Clear();foreach(var poly in polys)cut.Subtract(poly,buf);var box=polys;polys=buf;buf=box;
                }
                foreach(var poly in polys){
                    int start=verts.Count;
                    foreach(var q in poly){
                        int j=q.Equals(v[b])?b:q.Equals(v[c])?c:a;
                        map.Add(j);verts.Add(q);colors.Add(cs[j]);normals.Add(ns[j]);
                    }
                    for(int u=2;u<poly.Count;u++){
                        if(Vector3.Cross(poly[u-1]-poly[0],poly[u]-poly[0]).sqrMagnitude<1e-11f)continue;
                        indices.Add(start);indices.Add(start+u-1);indices.Add(start+u);
                    }
                }
            }
            var m=WorksMesh("Dew access "+name);
            for(int j=0;j<4;j++){
                var coords=new List<Vector4>();src.GetUVs(j,coords);
                if(coords.Count>0)m.SetUVs(j,map.Select(i=>coords[i]).ToList());
            }
            EditorUtility.SetDirty(m);f.sharedMesh=m;if(f.TryGetComponent<MeshCollider>(out var solid))solid.sharedMesh=m;
            EditorUtility.SetDirty(f);
        }
        var body=GameObject.Find("Bellows feeder wind deck");
        var openings=new List<VoidSpace>();
        foreach(float t in new[]{140,238,280,336,420,462}){
            int side=t>=280&&t<=336?-1:1;
            // Use deck grade along the opening. Leave the walk surface and its UVs intact.
            openings.Add(new VoidSpace(Dew(t-1.89f,2.1f*side),Dew(t+1.89f,2.1f*side),.54f,-.013f,2.42f));
        }
        Cut(body.GetComponent<MeshFilter>(),"Bridge",openings);
        Cut(body.transform.Find(FarTag).GetComponent<MeshFilter>(),"Far bridge",openings);
    }
 }
}
