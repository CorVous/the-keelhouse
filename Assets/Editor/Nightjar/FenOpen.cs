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
    void OpenFn(){
        void Cut(string name,params VoidSpace[] openings){
            var f=GameObject.Find(name).GetComponent<MeshFilter>();
            string path=FnOut+"/"+name+".source";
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
            var m=WorksMesh("Fen access "+name);
            for(int j=0;j<4;j++){
                var coords=new List<Vector4>();src.GetUVs(j,coords);
                if(coords.Count>0)m.SetUVs(j,map.Select(i=>coords[i]).ToList());
            }
            EditorUtility.SetDirty(m);f.sharedMesh=m;f.GetComponent<MeshCollider>().sharedMesh=m;
        }
        Cut("Bloom 18 The low fork",new VoidSpace(waterEnds[1],fenHide,1.63f,-.049f,2.1f));
        Cut("Bloom 25 The listening path",new VoidSpace(waterEnds[2],rainStage,1.63f,-.049f,2.1f));
    }
    void JettiesFn(bool make){
        LandingBl(reedYard,11.4f,9.5f);LandingBl(fenHide,6.61f,5);LandingBl(rainStage,7.52f,7.47f);
        JettyBl("Tapping floor",waterEnds[0],reedYard);
        JettyBl("Nest approach",waterEnds[1],fenHide);
        JettyBl("Rain stage",waterEnds[2],rainStage);
        if(make){roadPrefixBl="Fen ";BuildRoadsBl();return;}
        foreach(int sign in sides){
            routes.Add(("Tapping bench "+sign,new[]{reedYard-Z*3,reedYard,reedYard+X*(sign*1.49f),reedYard+P(sign*1.42f,0,2.72f)}));
            routes.Add(("Bird screen "+sign,new[]{fenHide-Z*2,fenHide,fenHide+P(sign*1.46f,0,1.12f)}));
            routes.Add(("Rain cups "+sign,new[]{rainStage+Z*3,rainStage,rainStage+P(sign*1.21f,0,-.67f),rainStage-Z*2}));
        }
    }
 }
}
