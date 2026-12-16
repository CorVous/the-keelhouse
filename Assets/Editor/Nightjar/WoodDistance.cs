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
    Mesh ThinStems(Mesh src){
        var vs=src.vertices;var ns=src.normals;var cs=src.colors32;var tex=src.uv;
        foreach(var s in branchW[src]){
            int n=Max(3,s.width/2),m=Max(2,s.count/2+1);
            for(int j=0;j<=m;j++)for(int k=0;k<=n;k++){
                int a=s.start+RoundToInt(s.count*j/(float)m)*(s.width+1)+RoundToInt(s.width*k/(float)n);
                verts.Add(vs[a]);normals.Add(ns[a]);colors.Add(cs[a]);sunCoord.Add(tex[a]);
                if(j==0||k==0)continue;
                int v=verts.Count-1,h=v-n-1;
                indices.Add(h-1);indices.Add(h);indices.Add(v);indices.Add(h-1);indices.Add(v);indices.Add(v-1);
            }
        }
        var low=new Mesh{name="Distant "+src.name,indexFormat=verts.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
        low.SetVertices(verts);low.SetNormals(normals);low.SetUVs(0,sunCoord);low.SetColors(colors);low.SetTriangles(indices,0);
        verts.Clear();normals.Clear();colors.Clear();indices.Clear();sunCoord.Clear();low.bounds=src.bounds;return low;
    }
    void WoodDistance(){
        var log=new List<string>();
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            var hi=f.sharedMesh;int n=ReachCount(hi);if(n<900)continue;
            Mesh temp=null;float distance=48;
            if(branchW.ContainsKey(hi))temp=ThinStems(hi);
            else if(f.name.EndsWith(" leaves")){temp=ReachLeaves(hi);distance=35;}
            else if(OffshoreMesh.Supported(hi)&&!f.name.Contains("carrier")&&!f.name.Contains("strops")){
                var data=new OffshoreMesh(hi,true);
                if(data.Count>=n*.91f)continue;
                temp=data.Finish(hi);
            }
            if(!temp)continue;
            string path=MangroveDir+"/"+hi.name+" distant.asset";
            var far=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!far){far=temp;AssetDatabase.CreateAsset(far,path);}
            else{EditorUtility.CopySerialized(temp,far);EditorUtility.SetDirty(far);Object.DestroyImmediate(temp);}
            var group=AddDistant(f,far);var levels=group.GetLODs();
            levels[0].screenRelativeTransitionHeight=Min(.67f,group.size/(2.5f*distance));group.SetLODs(levels);
            log.Add($"{hi.name}\t{n}\t{ReachCount(far)}");
        }
        File.WriteAllLines(MangroveOut+"/Distance.tsv",log);
    }
 }
}
