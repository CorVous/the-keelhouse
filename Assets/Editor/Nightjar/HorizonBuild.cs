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
    const string FarTag="Horizon detail";
    [MenuItem("Tools/Nightjar/Save Horizon snapshot")]
    static void SaveHorizon(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=HorizonScene||EditorApplication.isPlayingOrWillChangePlaymode||!scene.isDirty)return;
        Directory.CreateDirectory("Backups/Horizon");
        File.Copy(HorizonScene,"Backups/Horizon/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("Horizon save failed");
    }
    static void ClearHorizon(Scene s){
        foreach(var obj in s.GetRootGameObjects())foreach(var group in obj.GetComponentsInChildren<LODGroup>(true)){
            var l=group.GetLODs();
            if(l.Length!=2||l[1].renderers.Length!=1||!l[1].renderers[0])continue;
            var far=l[1].renderers[0].gameObject;
            if(far.name!=FarTag||far.transform.parent!=group.transform)continue;
            if(far.transform.childCount!=0||far.GetComponents<Component>().Length!=3)throw new Exception("Unexpected edits on "+far.name);
            Object.DestroyImmediate(group);Object.DestroyImmediate(far);
        }
    }
    static Mesh FarAsset(Mesh src,OffshoreMesh data){
        var path=FarDir+"/"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(src))+".asset";
        var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        var result=data.Finish(src);
        if(m){
            EditorUtility.CopySerialized(result,m);EditorUtility.SetDirty(m);Object.DestroyImmediate(result);
        }else{
            m=result;AssetDatabase.CreateAsset(m,path);
        }
        return m;
    }
    static LODGroup AddDistant(MeshFilter f,Mesh m){
        var r=f.GetComponent<MeshRenderer>();
        var far=new GameObject(FarTag,typeof(MeshFilter),typeof(MeshRenderer));
        far.layer=r.gameObject.layer;far.transform.SetParent(r.transform,false);
        far.GetComponent<MeshFilter>().sharedMesh=m;
        var other=far.GetComponent<MeshRenderer>();
        EditorUtility.CopySerialized(r,other);
        other.sharedMaterial=r.sharedMaterial;
        var group=f.gameObject.AddComponent<LODGroup>();
        // Hold the near mesh through the extent of the district, even from a wide headset view.
        var bounds=m.bounds;
        float size=Max(bounds.size.x,bounds.size.y,bounds.size.z);
        float threshold=size/(2.5f*(248+1.17f*bounds.extents.magnitude));
        group.SetLODs(new[]{new LOD(threshold,new Renderer[]{r}),new LOD(0,new Renderer[]{other})});
        group.localReferencePoint=bounds.center;group.size=size;
        group.fadeMode=LODFadeMode.None;
        if(other.gameObject!=far||other.sharedMaterial!=r.sharedMaterial||far.GetComponent<Collider>())throw new Exception("Renderer copy "+f.name);
        return group;
    }
    [MenuItem("Tools/Nightjar/Build Horizon")]
    static void MakeHorizon(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=HorizonScene&&s.path!=ReefScene))
            throw new Exception("Open a saved Reef or Horizon scene.");
        if(s.path==ReefScene){
            if(File.Exists(HorizonScene))throw new Exception("Open Horizon to rebuild it.");
            SurveyHorizon();
            if(!AssetDatabase.CopyAsset(ReefScene,HorizonScene))throw new Exception("Could not copy Reef");
            s=EditorSceneManager.OpenScene(HorizonScene,OpenSceneMode.Single);
        }
        Directory.CreateDirectory(HorizonOut);Directory.CreateDirectory("Backups/Horizon");
        File.Copy(HorizonScene,"Backups/Horizon/"+DateTime.UtcNow.Ticks+".unity");
        if(!AssetDatabase.IsValidFolder(FarDir))AssetDatabase.CreateFolder(Dir,"Horizon");
        ClearHorizon(s);
        var table=new List<string>{"source\tmodel\troot\tasset\tnear\tfar\tsize\tthreshold\tcenterX\tcenterY\tcenterZ\tmaxRoundError"};
        int before=0,after=0,groups=0,models=0,leaves=0,rounds=0,spars=0;
        var candidates=HorizonCandidates(s).ToArray();
        AssetDatabase.StartAssetEditing();
        try{
            foreach(var g in candidates){
                var data=new OffshoreMesh(g.Key);
                if(!WorthKeeping(data))continue;
                var m=FarAsset(g.Key,data);models++;
                foreach(var f in g){
                    var group=AddDistant(f,m);groups++;
                    var pt=group.localReferencePoint;
                    var old=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(g.Key));
                    table.Add($"{old}\t{f.name}\t{f.transform.root.name}\t{g.Key.name}\t{data.Original}\t{data.Count}\t{group.size:R}\t{group.GetLODs()[0].screenRelativeTransitionHeight:R}\t{pt.x:R}\t{pt.y:R}\t{pt.z:R}\t{data.worst:R}");
                    before+=data.Original;after+=data.Count;
                    leaves+=data.leaves;rounds+=data.rounds;spars+=data.spars;
                }
            }
        }finally{AssetDatabase.StopAssetEditing();}
        LayCourses();
        AssetDatabase.SaveAssets();
        var all=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<LODGroup>(true)).ToArray();
        if(all.Length!=groups||groups==0)throw new Exception($"Unexpected LOD count {all.Length}/{groups}");
        foreach(var group in all){
            var l=group.GetLODs();var a=l[0].renderers.Single();var b=l[1].renderers.Single();
            if(!group.enabled||l.Length!=2||l[1].screenRelativeTransitionHeight!=0||!a||!b||a.sharedMaterial!=b.sharedMaterial||
                !b.GetComponent<MeshFilter>().sharedMesh||!b.enabled||!a.enabled||b.transform.parent!=a.transform)throw new Exception("Incomplete group "+group.name);
        }
        File.WriteAllLines(HorizonOut+"/Distance.tsv",table);
        File.WriteAllText(HorizonOut+"/Report.txt",$"{models} models over {groups} renderers. {before} to {after} triangles when all groups are far. {before-after} saved.\n{spars} spars, {rounds} round pieces, {leaves} fronds. All have final threshold zero. LOD bias {QualitySettings.lodBias}.");
        EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        Physics.SyncTransforms();new Keelhouse{seaLine=GaleLine()}.GaleChecks(HorizonOut);
    }
 }
}
