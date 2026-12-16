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
    const string WetScene="Assets/Scenes/Keelhouse Low Road.unity",WetDir=Dir+"/Low Road",WetOut=Out+"/Low Road",WetRoot="The low road";
    const float WetSea=-.608f,WetDeck=-.324f,WetNet=-1.182f;
    class WetGate {
        internal string name;
        internal Vector3 p,outward,along;
        internal float half;
        internal Vector3 At(float x,float d,float y)=>p+along*x+outward*d+Y*(y-p.y);
        internal Vector3 Top(float x=0)=>At(x,half,p.y);
        internal Vector3 End=>At(0,6.58f,WetDeck);
    }
    Vector3[] northWet,southWet;
    WetGate[] wetGates;
    static Vector3 LeftWet(Vector3[] p,int j)=>Vector3.Cross(p[Min(j+1,p.Length-1)]-p[Max(0,j-1)],Y).normalized;
    void WetLayout(){
        northWet=Curve(FP(-8.96f,-3.5f),FP(-14,-3.5f),P(389,2.27f,-2852),P(370,1.11f,-2849),
            P(352,1.11f,-2852),P(343,1.11f,-2867),P(336,1.11f,-2891),P(332,1.11f,-2917),P(332,1.11f,-2936.04f));
        SetChannel();var e=channel[32]-X*2.12f;
        southWet=Curve(P(339.96f,1.11f,-2944),P(347,1.11f,-2944),P(365,1.91f,-2943),P(391,2.1f,-2944),
            P(419,2.12f,-2946),P(433,2.23f,-2946),P(462,3.48f,-2951),P(496,7.19f,-2945),e-X*9-Y*.61f,e-X*4,e);
        WetGate Gate(string name,Vector3[] path,int index,float radius){
            var n=LeftWet(path,index);
            return new WetGate{name=name,p=path[index],half=radius,outward=n,along=Vector3.Cross(Y,n)};
        }
        wetGates=new[]{Gate("Ten",northWet,17,1.58f),Gate("Menders",northWet,55,1.58f),Gate("Twenty",southWet,9,1.605f)};
    }
    // Clip the handrails alone. The source is the same on every rebuild. Rebind deck grain
    // using the original UVs, including the board indices in the third and fourth components.
    void WetBreaks(){
        var records=new List<string>{"Renderer\tLevel\tSource\tResult\tOld\tNew\tPlank vertices"};
        foreach(string walk in new[]{"Fire Follow the tide","Fire Long pool"})
        foreach(string label in new[]{walk,walk+" rope and boards"}){
            var parent=GameObject.Find("Last Fire/"+label);
            if(!parent)throw new Exception(label);
            var list=wetGates.Where((r,j)=>walk=="Fire Long pool"?j==2:j!=2).ToList();
            foreach(var mf in parent.GetComponentsInChildren<MeshFilter>(true)){
                bool far=mf.transform!=parent.transform;
                string title="Wet gap "+label+(far?" far":" near");
                string path=WetOut+"/"+title+".source";
                if(!File.Exists(path)){
                    if(mf.sharedMesh.name.StartsWith("Wet gap "))throw new Exception("Recover original uncut mesh "+title);
                    File.WriteAllText(path,AssetDatabase.GetAssetPath(mf.sharedMesh));
                }
                var original=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(path));
                if(!original||original.subMeshCount!=1||mf.transform.position.sqrMagnitude>.001f)throw new Exception(title);
                var walls=list.Select(r=>new VoidSpace(r.At(0,.91f,r.p.y),r.At(0,2.27f,r.p.y),1.132f,-.212f,2.22f)).ToList();
                var sourceUV=new List<Vector4>();var fresh=new List<Vector4>();original.GetUVs(3,sourceUV);
                var v=original.vertices;var ns=original.normals;var c=original.colors32;var tr=original.triangles;
                var polygons=new List<List<Vector3>>();var scratch=new List<List<Vector3>>();
                for(int j=0;j<tr.Length;j+=3){
                    int a=tr[j],b=tr[j+1],d=tr[j+2];
                    polygons.Clear();polygons.Add(new List<Vector3>{v[a],v[b],v[d]});
                    // Only the two tiers of railing are cut. UV3 identifies every individual tread.
                    bool board=sourceUV.Count>0&&(sourceUV[a].w>40||sourceUV[b].w>40||sourceUV[d].w>40);
                    if(!board)foreach(var w in walls){
                        scratch.Clear();
                        foreach(var tri in polygons)w.Subtract(tri,scratch);
                        var swap=polygons;polygons=scratch;scratch=swap;
                    }
                    foreach(var poly in polygons){
                        int start=verts.Count;
                        foreach(var q in poly){
                            int k=q.Equals(v[b])?b:q.Equals(v[d])?d:a;
                            verts.Add(q);normals.Add(ns[k]);colors.Add(c[k]);
                            if(sourceUV.Count!=0){
                                if(!q.Equals(v[k])&&sourceUV[k].w>40)throw new Exception("Rail opening touches deck "+label);
                                fresh.Add(sourceUV[k]);
                            }
                        }
                        for(int m=2;m<poly.Count;m++){
                            if(Vector3.Cross(poly[m-1]-poly[0],poly[m]-poly[0]).sqrMagnitude<1e-12f)continue;
                            indices.Add(start);indices.Add(start+m-1);indices.Add(start+m);
                        }
                    }
                }
                if(sourceUV.Count>0&&!fresh.Where(t=>t.w>40).SequenceEqual(tr.Select(k=>sourceUV[k]).Where(t=>t.w>40)))
                    throw new Exception("Timber coordinates changed "+title);
                var result=WorksMesh(title);
                if(fresh.Count>0)result.SetUVs(3,fresh);
                EditorUtility.SetDirty(result);mf.sharedMesh=result;
                if(mf.TryGetComponent<MeshCollider>(out var col))col.sharedMesh=result;
                records.Add($"{label}\t{(far?"far":"near")}\t{AssetDatabase.GetAssetPath(original)}\t{AssetDatabase.GetAssetPath(result)}\t{ReachCount(original)}\t{ReachCount(result)}\t{fresh.Count(q=>q.w>40)}");
            }
        }
        File.WriteAllLines(WetOut+"/Openings.tsv",records);
    }
 }
}
