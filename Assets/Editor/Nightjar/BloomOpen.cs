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
    void BloomDoors(){
        void Cut(string name,params VoidSpace[] openings){
            var f=GameObject.Find(name).GetComponent<MeshFilter>();
            string path=BlOut+"/"+name+".source";
            if(!File.Exists(path))File.WriteAllText(path,AssetDatabase.GetAssetPath(f.sharedMesh));
            var src=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(path));
            if(!src||f.transform.position.sqrMagnitude>.001f||src.subMeshCount!=1)throw new Exception("Opening "+name);
            var v=src.vertices;var ns=src.normals;var cs=src.colors32;var tr=src.triangles;
            var map=new List<int>();var polys=new List<List<Vector3>>();var buf=new List<List<Vector3>>();
            for(int i=0;i<tr.Length;i+=3){
                int a=tr[i],b=tr[i+1],c=tr[i+2];polys.Clear();polys.Add(new List<Vector3>{v[a],v[b],v[c]});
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
            var m=WorksMesh("Bloom Access "+name);
            for(int j=0;j<4;j++){
                var coords=new List<Vector4>();src.GetUVs(j,coords);
                if(coords.Count>0)m.SetUVs(j,map.Select(i=>coords[i]).ToList());
            }
            EditorUtility.SetDirty(m);f.sharedMesh=m;f.GetComponent<MeshCollider>().sharedMesh=m;
        }
        Cut("21 Landing rails",new VoidSpace(P(53.4f,3.6f,-194),P(54.7f,3.6f,-194),1.468f,.14f,2.2f));
        Cut("10 Pearl arcade",new VoidSpace(P(131,0,-16),P(131,0,-25.3f),1.87f,1.06f,4.21f),
            new VoidSpace(P(129,0,-23),P(155,0,-23),2.29f,1.04f,4.19f));
        foreach(int s in sides)Bar(P(54,3.59f,-194+s*1.49f),P(54,4.73f,-194+s*1.49f),.085f,bronze);
        MarkBl("Threshold posts",true);
    }
 }
}
