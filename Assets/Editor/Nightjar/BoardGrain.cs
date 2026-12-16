using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Call on the open snapshot copy. Its builder owns the final asset and scene save.
    static void PatchBoardGrain(Scene scene,string folder){
        if(!scene.IsValid()||!scene.isLoaded||scene.path==SrScene||string.IsNullOrEmpty(scene.path)
            ||EditorApplication.isPlayingOrWillChangePlaymode||!AssetDatabase.IsValidFolder(folder)
            ||!folder.StartsWith(Dir+"/",StringComparison.Ordinal)||folder==WorksDir||folder==SrDir)
            throw new Exception("Expected a Keelhouse snapshot and its own asset folder");
        var meshes=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshFilter>(true)).ToArray();
        var changes=new List<(MeshFilter filter,Mesh mesh)>();
        void Map(string name,int boards,string shader){
            var f=meshes.Single(o=>o.name==name);
            var material=f.GetComponent<MeshRenderer>().sharedMaterial;
            if(!material||!material.shader||material.shader.name!=shader||ShaderUtil.ShaderHasError(material.shader)
                ||material.GetFloat("_Finish")!=0||material.GetVector("_Map").x<=0)
                throw new Exception("Check timber material on "+name);
            var source=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+name+".asset");
            string path=folder+"/"+name+".asset";
            var copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!source||!source.isReadable||source.subMeshCount!=1||source.vertexCount!=boards*4
                ||source.HasVertexAttribute(VertexAttribute.TexCoord3)||source.GetTopology(0)!=MeshTopology.Triangles
                ||!f.sharedMesh||(f.sharedMesh!=source&&f.sharedMesh!=copy))
                throw new Exception("Unexpected board source on "+name);
            var v=source.vertices;
            var ix=source.triangles;
            if(ix.Length!=boards*6||source.normals.Length!=v.Length||source.colors32.Length!=v.Length)
                throw new Exception("Missing board data on "+name);
            var uv=new List<Vector4>(v.Length);
            int[] order={0,1,2,0,2,3};
            for(int j=0;j<boards;j++){
                int i=j*4;
                for(int k=0;k<6;k++)if(ix[6*j+k]!=i+order[k])
                    throw new Exception("Changed board topology on "+name+" at "+j);
                // SaltBridge and LandingWalk emit the long edges AB and DC in the same direction.
                float ab=Vector3.Distance(v[i],v[i+1]),dc=Vector3.Distance(v[i+3],v[i+2]);
                float depth=(Vector3.Distance(v[i],v[i+3])+Vector3.Distance(v[i+1],v[i+2]))*.5f;
                if(!(depth>0&&ab>depth&&dc>depth&&Vector3.Dot(v[i+1]-v[i],v[i+2]-v[i+3])>0))
                    throw new Exception("Changed board orientation on "+name+" at "+j);
                float seed=boards+j;
                uv.Add(new Vector4(0,0,seed,41));
                uv.Add(new Vector4(ab,0,seed,41));
                uv.Add(new Vector4(dc,depth,seed,41));
                uv.Add(new Vector4(0,depth,seed,41));
            }
            if(!copy){
                if(File.Exists(path))throw new Exception("Occupied asset path "+path);
                var m=Object.Instantiate(source);
                m.name=name;m.SetUVs(3,uv);
                AssetDatabase.CreateAsset(m,path);
                copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            }
            // Rebuilds reuse the same file only when every original attribute still matches.
            var check=new List<Vector4>();
            if(copy)copy.GetUVs(3,check);
            if(!copy||!check.SequenceEqual(uv)||!copy.vertices.SequenceEqual(v)||!copy.triangles.SequenceEqual(ix)
                ||!copy.normals.SequenceEqual(source.normals)||!copy.colors32.SequenceEqual(source.colors32))
                throw new Exception("Check snapshot board data at "+path);
            changes.Add((f,copy));
        }
        Map("Pans Drain stair boards",36,"Nightjar/Saltern");
        Map("Pans Sluice return boards",258,"Nightjar/Saltern");
        Map("Pans From the pink shelf boards",12,"Nightjar/Saltern");
        Map("Lantern Players door boards",60,"Nightjar/Pageant");
        Map("Lantern Upper balcony boards",252,"Nightjar/Pageant");
        foreach(var item in changes)item.filter.sharedMesh=item.mesh;
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Verified grain on 618 boards across five approaches");
    }
 }
}
