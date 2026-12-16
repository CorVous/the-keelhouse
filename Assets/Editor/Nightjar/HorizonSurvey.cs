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
    const string HorizonScene="Assets/Scenes/Keelhouse Horizon.unity",HorizonOut=Out+"/Horizon",FarDir=Dir+"/Horizon";
    static bool WorthKeeping(OffshoreMesh piece){
        int saved=piece.Original-piece.Count;
        return saved>=780&&saved*4>=piece.Original;
    }
    static IEnumerable<IGrouping<Mesh,MeshFilter>> HorizonCandidates(Scene scene){
        var held=new HashSet<Renderer>();
        foreach(var root in scene.GetRootGameObjects()){
            foreach(var a in root.GetComponentsInChildren<KeelShade>(true))held.Add(a.boards);
            foreach(var b in root.GetComponentsInChildren<KeelBreath>(true))held.Add(b.vanes);
        }
        bool Eligible(MeshFilter f){
            var m=f.sharedMesh;
            if(!m||!AssetDatabase.GetAssetPath(m).StartsWith(Dir+"/")||m.GetIndexCount(0)<1800||!OffshoreMesh.Supported(m))return false;
            var r=f.GetComponent<MeshRenderer>();
            if(!r||held.Contains(r)||r.additionalVertexStreams||!r.enabled||r.sharedMaterials.Length!=1||r.lightmapIndex>=0&&r.lightmapIndex<65534)return false;
            return r.sharedMaterial&&r.sharedMaterial.renderQueue<=2500&&!r.GetComponentInParent<LODGroup>()&&!r.isPartOfStaticBatch;
        }
        return scene.GetRootGameObjects().Where(o=>o.name!="Nightjar - Lockwater").SelectMany(o=>o.GetComponentsInChildren<MeshFilter>(true))
            .Where(Eligible).GroupBy(f=>f.sharedMesh).OrderBy(g=>g.Key.name);
    }
    [MenuItem("Tools/Nightjar/Survey distant geometry")]
    static void SurveyHorizon(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=ReefScene||EditorApplication.isPlayingOrWillChangePlaymode||scene.isDirty)throw new Exception("Open saved Reef for survey");
        Directory.CreateDirectory(HorizonOut);
        int before=0,after=0,kept=0,instances=0,spars=0,rounds=0,leaves=0;
        var log=new List<string>{"mesh\tinstances\tnear\tfar\tsaved\tbeams\tround\tfronds\tuntouched triangles\tuse"};
        foreach(var g in HorizonCandidates(scene)){
            var a=new OffshoreMesh(g.Key);int copies=g.Count();bool keep=WorthKeeping(a);
            if(keep){
                kept++;instances+=copies;
                before+=a.Original*copies;after+=a.Count*copies;
                spars+=a.spars*copies;rounds+=a.rounds*copies;leaves+=a.leaves*copies;
            }
            log.Add($"{g.Key.name}\t{copies}\t{a.Original}\t{a.Count}\t{copies*(a.Original-a.Count)}\t{a.spars}\t{a.rounds}\t{a.leaves}\t{a.originals}\t{keep}");
        }
        File.WriteAllLines(HorizonOut+"/Survey.tsv",log);
        File.WriteAllText(HorizonOut+"/Estimate.txt",$"{kept} of {log.Count-1} sections across {instances} renderers, {before} to {after} triangles, {before-after} saved. {spars} beams, {rounds} round pieces, {leaves} fronds.");
    }
 }
}
