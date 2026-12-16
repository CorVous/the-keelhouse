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
    void BasinBl(){
        // Split just the first sea quad along the footprint of the cavern. Keep one level and one map.
        var sea=GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshFilter>();
        var src=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/Waters/13  Tidal datum.asset");
        var v=src.vertices;var c=src.colors32;var srcTri=src.triangles;
        if(v.Length!=92||v[0].x> -10000||v[2].x<0)throw new Exception("Check sea partition");
        for(int j=0;j<v.Length;j++){verts.Add(v[j]);colors.Add(c[j]);normals.Add(Y);}
        indices.AddRange(srcTri.Skip(6));
        const int n=96;
        var centre=wetVault+Y*WetSea;
        void Patch(float a,float b,float d,float e)=>Face(P(a,WetSea,d),P(a,WetSea,e),P(b,WetSea,e),P(b,WetSea,d),tide);
        float x=centre.x,z=centre.z;
        Patch(v[0].x,x-69,v[0].z,v[2].z);Patch(x+69,v[2].x,v[0].z,v[2].z);
        Patch(x-69,x+69,v[0].z,z-74);Patch(x-69,x+69,z+74,v[2].z);
        int top=verts.Count;
        for(int j=0;j<n;j++){
            float a=j*2*PI/n;
            var dir=P(Cos(a),0,Sin(a));
            verts.Add(centre+Vector3.Scale(dir,P(58,1,64)));
            verts.Add(centre+Vector3.Scale(dir,P(69,1,74))/Max(Abs(dir.x),Abs(dir.z)));
            colors.Add(tide);colors.Add(tide);normals.Add(Y);normals.Add(Y);
            int first=top+2*j,next=top+2*((j+1)%n);
            indices.AddRange(new[]{first,next,next+1,first,next+1,first+1});
        }
        int hub=verts.Count;verts.Add(centre);colors.Add(tide);normals.Add(Y);
        var inner=new List<int>();
        for(int j=0;j<n;j++)inner.AddRange(new[]{hub,top+2*((j+1)%n),top+2*j});
        var m=WorksMesh("Bloom Sea");
        m.subMeshCount=2;m.SetTriangles(inner,1);
        m.uv=m.vertices.Select(p=>new Vector2(p.x,p.z)).ToArray();
        m.tangents=m.vertices.Select(p=>new Vector4(1,0,0,-1)).ToArray();
        EditorUtility.SetDirty(m);
        var renderer=sea.GetComponent<MeshRenderer>();
        var mat=renderer.sharedMaterial;
        var path=BlDir+"/Water/Listening pool.mat";
        var pool=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!pool){pool=new Material(mat);AssetDatabase.CreateAsset(pool,path);}
        pool.CopyPropertiesFromMaterial(mat);
        pool.SetColor("_Color",H("475465"));pool.SetColor("_DepthTint",H("0F2130"));
        pool.SetFloat("_NormalStr0",.13f);pool.SetFloat("_NormalStr1",.087f);pool.SetFloat("_ReflStrength",.36f);
        pool.SetColor("_ReflTint",H("42556F"));pool.SetColor("_SpecTint",H("7F90BB"));
        EditorUtility.SetDirty(pool);sea.sharedMesh=m;renderer.sharedMaterials=new[]{mat,pool};
    }
 }
}
