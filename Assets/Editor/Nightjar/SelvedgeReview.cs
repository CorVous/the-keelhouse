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

    const string SvOut=Out+"/Selvedge",SvScene="Assets/Scenes/Keelhouse Selvedge.unity";
    static bool SvGossamer(Mesh m){
        var path=AssetDatabase.GetAssetPath(m);
        if(path.StartsWith(GsDir+"/",StringComparison.Ordinal))return true;
        if(!path.StartsWith(Dir+"/Selvedge/",StringComparison.Ordinal))return false;
        string original=AssetDatabase.GUIDToAssetPath(Path.GetFileNameWithoutExtension(path));
        if(!original.StartsWith(GsDir+"/",StringComparison.Ordinal))return false;
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(original);
        return source&&m.bounds==source.bounds&&m.name==source.name&&ReachCount(m)==ReachCount(source);
    }
    [MenuItem("Tools/Nightjar/Check Selvedge")]
    static void SvReview(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=SvScene&&s.path!=QuScene&&s.path!=BhScene)throw new Exception("Select Trials, Bridle or Selvedge");
        var lines=File.ReadAllLines(SvOut+"/Render streams.tsv").Skip(1).Select(row=>row.Split('\t')).ToArray();
        if(lines.Length==0)throw new Exception("Missing manifest");
        if(s.path!=SvScene)s=EditorSceneManager.OpenScene(SvScene);
        if(s.path!=SvScene||s.isDirty)throw new Exception("Check the saved scene");
        var filters=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshFilter>(true)).Where(f=>f.sharedMesh).ToLookup(f=>f.sharedMesh);
        var links=new Dictionary<MeshFilter,Mesh>();
        var restore=new Dictionary<MeshFilter,Mesh>();
        long before=0,after=0;
        var stats=new List<string>{"mesh\tfilters\tsource bytes\tcandidate bytes\ttriangles"};
        foreach(var a in lines){
            var current=AssetDatabase.LoadAssetAtPath<Mesh>(a[14]);
            var original=AssetDatabase.LoadAssetAtPath<Mesh>(a[13]);
            if(!current||!original||current.name!=original.name||current.bounds!=original.bounds||
                current.subMeshCount!=1||current.GetIndexCount(0)!=original.GetIndexCount(0)||
                current.vertexCount!=int.Parse(a[4])||original.vertexCount!=int.Parse(a[3])||
                !current.GetVertexAttributes().SequenceEqual(original.GetVertexAttributes())||
                current.indexFormat!=(UnityEngine.Rendering.IndexFormat)int.Parse(a[8])||
                filters[current].Count()!=int.Parse(a[2])||filters[original].Any())
                throw new Exception("Stream mismatch "+a[13]);
            long x=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(original),y=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(current);
            before+=x;after+=y;
            stats.Add($"{original.name}\t{a[2]}\t{x}\t{y}\t{ReachCount(original)}");
            foreach(var f in filters[current]){links.Add(f,original);restore.Add(f,current);}
        }
        File.WriteAllLines(SvOut+"/Imported.tsv",stats);
        CheckReachModels(s);
        try{
            foreach(var pair in links)pair.Key.sharedMesh=pair.Value;
            GsCapture(s,true,false,SvOut);
        }finally{
            foreach(var pair in restore)pair.Key.sharedMesh=pair.Value;
        }
        GsCapture(s,false,false,SvOut);
        var report=new List<string>{$"{links.Count} renderers. {lines.Length} imported compact meshes.",
            $"Unity profiler mesh bytes   original {before}   compact {after}   difference {(before-after)/1048576.0:F2} MiB"};
        CheckReachModels(s);
        Physics.SyncTransforms();
        Clearance(SaltLine(),report);
        report.Add("Scene dirty "+s.isDirty);
        File.WriteAllLines(SvOut+"/Check.txt",report);
    }
    static void SvViews(Action<string,Vector3,Vector3,float> shot){
        shot("48 Archive descent",BhPoint(1,29,1,1.61f),BhPoint(1,90,-2,1.61f),72);
        shot("49 Rain gallery",BhPoint(4,26,-.91f,1.61f),BhPoint(4,31,2,1.75f),72);
        shot("50 Nursery",P(-145,438,-86),P(94,350,-86),81);
        shot("51 Windlass",WsP(1,21,-.75f,1.61f),WsP(1,46,15,15),87);
    }
 }
}
