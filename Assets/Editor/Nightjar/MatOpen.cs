using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Always cut the two original Bloom rail meshes. BoreBatch saves separate named copies
    // and assigns the same fresh geometry to the MeshFilter and MeshCollider.
    void MatOpening(string title,Vector3 junction,Vector3 along,Vector3 outward){
        var f=GameObject.Find(title).GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+title+".asset");
        string key="Mat opening "+title;
        if(!source||source.subMeshCount!=1||!f.GetComponent<MeshCollider>()||
           (f.sharedMesh!=source&&AssetDatabase.GetAssetPath(f.sharedMesh)!=WorksDir+"/"+key+".asset"))
            throw new Exception("Check old jetty "+title);
        // The cut follows the old grade along the rail. The bottom of the toe strip stays
        // below the new sloping sill and the original walking surface stays intact.
        var p=junction+outward*1.41f;
        var cut=new VoidSpace(p-along*1.52f,p+along*1.52f,.49f,-.045f,1.72f);
        BoreBatch(f,source,new List<VoidSpace>{cut},key);
    }

    // FenReeds emits sixteen independent quads per uncut plant, four at distance.
    // The four batches here contain no cropped stems. Use one mask for both detail levels.
    void MatThin(Vector3[] path){
        bool Inside(Vector3 v){
            if(v.x>=-230.6f&&v.x<=-222.8&&v.z>=-47.7f&&v.z<=-40.3f)return true;
            if(v.x>=-223.4f&&v.x<=-210.6f&&v.z>=-45.8f&&v.z<=-42.2f)return true;
            for(int j=1;j<path.Length;j++){
                var a=path[j-1];var b=path[j];
                if(Min(a.y,b.y)>3.85f)continue;
                var d=Vector3.ProjectOnPlane(b-a,Y);
                float t=Clamp01(Vector3.Dot(v-a,d)/d.sqrMagnitude);
                if(Vector3.ProjectOnPlane(v-a-d*t,Y).sqrMagnitude<2.03f*2.03f)return true;
            }
            return false;
        }
        for(int x=0;x<=1;x++)for(int z=0;z<=1;z++){
            string suffix="Marsh "+x+" "+z;
            var near=GameObject.Find("Fen "+suffix).GetComponent<MeshFilter>();
            var far=near.transform.Find(FarTag).GetComponent<MeshFilter>();
            Mesh Original(string name,MeshFilter f){
                var m=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+name+".asset");
                if(!m||m.subMeshCount!=1||(f.sharedMesh!=m&&AssetDatabase.GetAssetPath(f.sharedMesh)!=WorksDir+"/Mat "+name+".asset"))
                    throw new Exception("Check reed source "+name);
                return m;
            }
            var full=Original("Fen "+suffix,near);var distant=Original("Fen far "+suffix,far);
            int n=full.vertexCount/64;
            if(n*64!=full.vertexCount||n*16!=distant.vertexCount)throw new Exception("Reed grouping "+suffix);
            var keep=new bool[n];var v=full.vertices;
            for(int i=0;i<n;i++){
                keep[i]=true;
                for(int j=0;j<64;j++)if(Inside(v[64*i+j])){keep[i]=false;break;}
            }
            if(keep.All(k=>k)){near.sharedMesh=full;far.sharedMesh=distant;continue;}
            void Copy(MeshFilter f,Mesh m,int size){
                var uv=new List<Vector4>();m.GetUVs(3,uv);
                var pts=m.vertices;var ns=m.normals;var cs=m.colors32;var tri=m.triangles;
                if(uv.Count!=pts.Length||tri.Length!=n*size*3/2)throw new Exception("Reed channels "+suffix);
                var dst=new List<Vector4>();
                for(int i=0;i<n;i++)if(keep[i]){
                    int offset=verts.Count-i*size;
                    for(int j=i*size;j<(i+1)*size;j++){
                        verts.Add(pts[j]);normals.Add(ns[j]);colors.Add(cs[j]);dst.Add(uv[j]);
                    }
                    for(int j=i*size*3/2;j<(i+1)*size*3/2;j++){
                        if(tri[j]/size!=i)throw new Exception("Shared reed vertices "+suffix);
                        indices.Add(tri[j]+offset);
                    }
                }
                var result=WorksMesh("Mat "+m.name);
                result.SetUVs(3,dst);result.bounds=m.bounds;
                EditorUtility.SetDirty(result);f.sharedMesh=result;
            }
            Copy(near,full,64);Copy(far,distant,16);
        }
    }
 }
}

