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

    const string GsDir=Dir+"/Gossamer",GsTag="Gossamer long view";
    static void GsVerify(LOD[] levels){
        int j=levels.Length-1;
        var c=levels[j].renderers.Single();var b=levels[j-1].renderers.Single();
        var m=c.GetComponent<MeshFilter>().sharedMesh;var src=b.GetComponent<MeshFilter>().sharedMesh;
        if(!c.enabled||c.name!=GsTag||!SvGossamer(m)||
            levels[j].screenRelativeTransitionHeight!=0||levels[j-1].screenRelativeTransitionHeight<=0||
            levels[j-1].screenRelativeTransitionHeight>=(j==2?levels[0].screenRelativeTransitionHeight:1)||
            c.transform.parent!=levels[0].renderers.Single().transform||c.GetComponent<Collider>()||
            !c.sharedMaterials.SequenceEqual(b.sharedMaterials)||c.gameObject.layer!=b.gameObject.layer||
            c.transform.localPosition!=Vector3.zero||c.transform.localRotation!=Quaternion.identity||c.transform.localScale!=Vector3.one||
            ReachCount(m)<12||ReachCount(m)>.48f*ReachCount(src)||m.bounds!=src.bounds)throw new Exception("Mismatched Gossamer "+src.name);
    }
    [MenuItem("Tools/Nightjar/Build Gossamer")]
    static void GsBuild(){
        var scene=SceneManager.GetActiveScene();
        // A script reload can interrupt the final validation after all models are installed.
        if(scene.path==GsScene&&SceneManager.sceneCount==1&&!EditorApplication.isPlayingOrWillChangePlaymode&&
            File.Exists(GsOut+"/Models.tsv")&&!File.Exists(GsOut+"/After/Views.tsv")&&
            ReachGroups(scene).Count(g=>g.transform.Find(GsTag))==File.ReadAllLines(GsOut+"/Models.tsv").Length-1){
            GsCommit(scene);return;
        }
        HpClean();
        if(scene.path!=GsScene||!File.Exists(GsOut+"/Before/Views.tsv"))throw new Exception("Survey Gossamer first");
        if(ReachGroups(scene).Any(g=>g.transform.Find(GsTag)))throw new Exception("Already installed");
        CheckReachModels(scene);
        if(!AssetDatabase.IsValidFolder(GsDir))AssetDatabase.CreateFolder(Dir,"Gossamer");
        var renderers=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>()).ToArray();
        var levels=new Dictionary<Renderer,LODGroup>();
        foreach(var g in ReachGroups(scene))foreach(var l in g.GetLODs())foreach(var part in l.renderers)levels[part]=g;
        var made=new Dictionary<Mesh,Mesh>();
        var log=new List<string>{"root\tsource\tlevels\ttriangles before\ttriangles after\tvertices before\tvertices after\tthreshold\tmax movement m"};
        var jobs=new List<(MeshRenderer r,LODGroup g,Mesh far,float threshold)>();
        var parents=new HashSet<Transform>();int index=0;string file=null;
        foreach(var r in renderers){
            if(!r.enabled||r.sharedMaterials.Length!=1||!r.sharedMaterial||r.sharedMaterial.renderQueue>2500||
                !r.TryGetComponent(out MeshFilter f)||!f.sharedMesh||r.sharedMaterial.shader.name.IndexOf("water",StringComparison.OrdinalIgnoreCase)>=0)continue;
            Mesh src=f.sharedMesh;
            if(src.subMeshCount!=1||ReachCount(src)<800||!AssetDatabase.GetAssetPath(src).StartsWith(Dir+"/",StringComparison.Ordinal))continue;
            levels.TryGetValue(r,out var g);var l=g?g.GetLODs():null;
            if(g&&(l.Length!=2||l[1].renderers.Single()!=r||g.transform!=l[0].renderers.Single().transform))continue;
            if(!g&&r.GetComponent<LODGroup>())continue;
            var scale=r.transform.lossyScale;
            if((scale-Vector3.one).sqrMagnitude>.00001f)continue;
            float size=g?g.size:Max(src.bounds.size.x,Max(src.bounds.size.y,src.bounds.size.z));
            if(size<=0)continue;
            var origin=g?g.localReferencePoint:src.bounds.center;
            float range=1050+src.bounds.extents.magnitude+(origin-src.bounds.center).magnitude;
            float cut=Min(.65f,size/range);
            if(g)cut=Min(cut,l[0].screenRelativeTransitionHeight*.65f);
            if(cut<.00015f)continue;
            float shift=0;
            if(!made.TryGetValue(src,out var far)){
                far=GsReduce(src,out shift);made.Add(src,far);
                if(far){
                    if(index%48==0){
                        file=AssetDatabase.GenerateUniqueAssetPath(GsDir+"/Distance "+(index/48).ToString("D2")+".asset");
                        AssetDatabase.CreateAsset(far,file);
                    }else AssetDatabase.AddObjectToAsset(far,file);
                    index++;
                }
            }
            if(!far)continue;
            if(!parents.Add(g?g.transform:r.transform))throw new Exception("Renderer repeated");
            jobs.Add((r,g,far,cut));
            log.Add($"{r.transform.root.name}\t{src.name}\t{(g?3:2)}\t{ReachCount(src)}\t{ReachCount(far)}\t{src.vertexCount}\t{far.vertexCount}\t{cut:F8}\t{shift:F5}");
        }
        File.WriteAllLines(GsOut+"/Models.tsv",log);
        if(jobs.Count==0)throw new Exception("No candidates");
        AssetDatabase.SaveAssets();
        foreach(var job in jobs){
            var r=job.r;var g=job.g;
            if(!g){
                g=AddDistant(r.GetComponent<MeshFilter>(),job.far);
                var l=g.GetLODs();l[1].renderers.Single().gameObject.name=GsTag;
                l[0].screenRelativeTransitionHeight=job.threshold;g.SetLODs(l);
            }else{
                var go=new GameObject(GsTag,typeof(MeshFilter),typeof(MeshRenderer));
                go.layer=r.gameObject.layer;go.transform.SetParent(g.transform,false);
                go.GetComponent<MeshFilter>().sharedMesh=job.far;
                var far=go.GetComponent<MeshRenderer>();EditorUtility.CopySerialized(r,far);
                var l=g.GetLODs();l[1].screenRelativeTransitionHeight=job.threshold;
                g.SetLODs(new[]{l[0],l[1],new LOD(0,new Renderer[]{far})});
            }
            GsVerify(g.GetLODs());
        }
        GsCommit(scene);
    }
    static void GsCommit(Scene scene){
        CheckReachModels(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("Save Gossamer");
        GsCheck();
    }
    [MenuItem("Tools/Nightjar/Tune Gossamer")]
    static void GsTune(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=GsScene)throw new Exception("Check scene");
        var groups=ReachGroups(s).Where(g=>g.transform.Find(GsTag)).ToArray();
        var data=File.ReadAllLines(GsOut+"/Models.tsv");
        if(groups.Length!=data.Length-1)throw new Exception("Group count");
        var cuts=new Dictionary<LODGroup,LOD[]>();
        var log=new List<string>{data[0].Replace("max movement m","max movement bound m")};
        foreach(var g in groups){
            var l=g.GetLODs();int j=l.Length-2;
            var r=l[j].renderers.Single();var src=r.GetComponent<MeshFilter>().sharedMesh;
            var far=l[j+1].renderers.Single().GetComponent<MeshFilter>().sharedMesh;
            float range=1050+src.bounds.extents.magnitude+(g.localReferencePoint-src.bounds.center).magnitude;
            float cut=Min(.65f,g.size/range);
            if(j==1)cut=Min(cut,l[0].screenRelativeTransitionHeight*.65f);
            l[j].screenRelativeTransitionHeight=cut;
            cuts.Add(g,l);
            log.Add($"{r.transform.root.name}\t{src.name}\t{l.Length}\t{ReachCount(src)}\t{ReachCount(far)}\t{src.vertexCount}\t{far.vertexCount}\t{cut:F8}\t{GsPitch*Sqrt(3)/2:F5}");
        }
        string record=GsOut+"/Initial";Directory.CreateDirectory(record);
        foreach(string file in new[]{"Before/Timing.tsv","After/Timing.tsv","After/Views.tsv","Models.tsv","Pixels.tsv"}){
            var name=record+"/"+file.Replace('/','-');
            if(!File.Exists(name))File.Copy(GsOut+"/"+file,name);
        }
        // Keep both renders in one editor tick to control wave phase. The original
        // inventory is from the untouched scene. Only the camera comparison is repeated.
        try{
            foreach(var g in groups){
                var tmp=g.GetLODs();tmp[tmp.Length-2].screenRelativeTransitionHeight=.0000001f;g.SetLODs(tmp);
            }
            GsCapture(s,true,true);
        }finally{foreach(var g in groups)g.SetLODs(cuts[g]);}
        File.WriteAllLines(GsOut+"/Models.tsv",log);
        File.WriteAllText(GsOut+"/Quality.txt","LOD bias "+QualitySettings.lodBias+"  quality "+QualitySettings.names[QualitySettings.GetQualityLevel()]);
        GsCommit(s);
    }
    [MenuItem("Tools/Nightjar/Check Gossamer")]
    static void GsCheck(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=GsScene)throw new Exception("Open Gossamer first");
        CheckReachModels(s);
        if(ReachGroups(s).Count(g=>g.transform.Find(GsTag))!=File.ReadAllLines(GsOut+"/Models.tsv").Length-1)throw new Exception("Missing models");
        GsCapture(s,false);
    }
 }
}
