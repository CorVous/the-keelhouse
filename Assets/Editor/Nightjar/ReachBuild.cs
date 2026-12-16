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
    const string ReachScene="Assets/Scenes/Keelhouse Reach.unity",ReachDir=Dir+"/Reach",ReachOut=Out+"/Reach";
    const string ReachFolder=ReachDir+"/Models";
    static int ReachCount(Mesh m)=>Enumerable.Range(0,m.subMeshCount).Sum(i=>(int)m.GetIndexCount(i)/3);
    static IEnumerable<LODGroup> ReachGroups(Scene scene)=>scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<LODGroup>(true));
    static void CheckReachModels(Scene scene){
        foreach(var group in ReachGroups(scene)){
            var l=group.GetLODs();
            if(group.transform.root.name=="White Forest shores"&&!group.transform.Find(GsTag)){
                CheckLittoralTree(group,l);continue;
            }
            if(l.Length>=2&&l[l.Length-1].renderers.Single().name==GsTag){
                GsVerify(l);
                if(l.Length==3){l=new[]{l[0],l[1]};l[1].screenRelativeTransitionHeight=0;}
            }
            var a=l[0].renderers.Single();var b=l[1].renderers.Single();
            var hi=a.GetComponent<MeshFilter>().sharedMesh;var lo=b.GetComponent<MeshFilter>().sharedMesh;
            if(!group.enabled||l.Length!=2||l[1].screenRelativeTransitionHeight!=0||l[0].screenRelativeTransitionHeight<=0||
                !a.enabled||!b.enabled||(hi.subMeshCount==1?a.sharedMaterial!=b.sharedMaterial:hi.subMeshCount!=lo.subMeshCount)||b.transform.parent!=a.transform||b.GetComponent<Collider>()||
                b.transform.localPosition!=Vector3.zero||b.transform.localRotation!=Quaternion.identity||b.transform.localScale!=Vector3.one||
                ReachCount(hi)<=ReachCount(lo)||ReachCount(lo)==0)throw new Exception("Incomplete group "+group.name);
        }
    }
    static void ReachInstall(Scene s){ 
        // Leave the mixed water levels on their original geometry.
        if(!AssetDatabase.IsValidFolder(ReachDir))AssetDatabase.CreateFolder(Dir,"Reach");
        if(!AssetDatabase.IsValidFolder(ReachFolder))AssetDatabase.CreateFolder(ReachDir,"Models");
        ForkSurfaceMaps(s,CitrusDir,ReachDir);
        CheckWaterPairs(s);
        var existing=ReachGroups(s).ToArray();
        var leaves=s.GetRootGameObjects().Single(g=>g.name==CitrusRoot).GetComponentsInChildren<MeshFilter>()
           .Where(f=>f.GetComponent<MeshRenderer>().sharedMaterial.name=="Leaves"&&f.sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord0)).ToArray();
        if(leaves.Length!=11)throw new Exception("Unexpected orchard mesh count "+leaves.Length);
        var sources=HorizonCandidates(s).SelectMany(g=>g).Concat(leaves.Where(f=>!f.sharedMesh.name.StartsWith("Sun Thyme "))).Concat(existing.Select(g=>g.GetComponent<MeshFilter>()).Where(f=>f.sharedMesh.subMeshCount==1))
            .GroupBy(f=>f.sharedMesh).OrderBy(g=>g.Key.name).ToArray();
        var inventory=new List<string>{"root\tname\toriginal\tprevious\tdistant\tsource\tdistance asset\tmodel"};
        int models=0,added=0,updated=0,saved=0;
        AssetDatabase.StartAssetEditing();
        try{
            foreach(var src in sources){
                var high=src.Key;
                bool leaf=high.HasVertexAttribute(VertexAttribute.TexCoord0);
                var data=leaf?null:new OffshoreMesh(high,true);
                int count=leaf?high.vertexCount/4:data.Count;
                int original=ReachCount(high);
                Mesh output=null;
                string id=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(high));
                foreach(var f in src){
                    var old=f.GetComponent<LODGroup>();
                    MeshFilter child=old?old.GetLODs()[1].renderers.Single().GetComponent<MeshFilter>():null;
                    int prior=old?ReachCount(child.sharedMesh):original;
                    if(prior-count<(old?90:400)||count>prior*(old ? .94f : .81f))continue;
                    if(!output){
                        var result=leaf?ReachLeaves(high):data.Finish(high);
                        if(ReachCount(result)!=count)throw new Exception("Triangle count "+high.name);
                        var path=ReachFolder+"/"+id+".asset";
                        output=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                        if(output){
                            EditorUtility.CopySerialized(result,output);EditorUtility.SetDirty(output);Object.DestroyImmediate(result);
                        }else{
                            output=result;AssetDatabase.CreateAsset(output,path);
                        }
                        models++;
                    }
                    if(old){
                        child.sharedMesh=output;updated++;
                    }else{
                        var group=AddDistant(f,output);
                        var levels=group.GetLODs();
                        // Close canopy stays intact for wide headset views. Switch
                        // the orchard earlier than the long structural elements.
                        if(f.transform.root.name==CitrusRoot){
                            levels[0].screenRelativeTransitionHeight=group.size/(2.5f*(119+1.2f*high.bounds.extents.magnitude));
                            group.SetLODs(levels);
                        }
                        added++;
                    }
                    inventory.Add($"{f.transform.root.name}\t{f.name}\t{original}\t{prior}\t{count}\t{id}\t{output.name}\t{(old?"updated":"new")}");
                    saved+=prior-count;
                }
            }
        }finally{AssetDatabase.StopAssetEditing();}
        File.WriteAllLines(ReachOut+"/Models.tsv",inventory);
        File.WriteAllText(ReachOut+"/Result.txt",$"{models} assets. {existing.Length} inherited pairs, {added} new and {updated} refined. {saved} fewer triangles with every group at distance. Bias {QualitySettings.lodBias}.\n");
        if(ReachGroups(s).Count()!=existing.Length+added||added==0)throw new Exception("Missing distance groups");
        CheckReachModels(s);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Reach");
    }
    static void CheckWaterPairs(Scene target){
        var names=new[]{"Draft Spray return","Stepped evaporation pans"};
        var present=ReachGroups(target).Where(g=>names.Contains(g.name)).ToArray();
        if(present.Length==0){
            // Read the original multi-material LOD assignments, including
            // water-specific distant layers, from the saved source scene.
            var source=EditorSceneManager.OpenScene(CitrusScene,OpenSceneMode.Additive);
            try{
                SceneManager.SetActiveScene(target);
                foreach(string name in names){
                    var g=ReachGroups(source).Single(t=>t.name==name);
                    var dest=target.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true)).Single(r=>r.name==name);
                    var levels=g.GetLODs();
                    if(levels.Length!=2||levels[1].renderers.Single().name!=FarTag||dest.GetComponent<LODGroup>())throw new Exception("Check "+name);
                    var far=Object.Instantiate(levels[1].renderers[0].gameObject,dest.transform,false);
                    far.name=FarTag;
                    if(far.scene!=target||far.GetComponents<Component>().Length!=3)throw new Exception(name);
                    var r=far.GetComponent<MeshRenderer>();var mats=r.sharedMaterials;
                    for(int j=0;j<mats.Length;j++)if(mats[j].shader.name==SurfaceShader){
                        var path=AssetDatabase.GetAssetPath(mats[j]).Replace(CitrusDir+"/Water/",ReachDir+"/Water/");
                        if(!path.StartsWith(ReachDir+"/Water/"))throw new Exception(path);
                        mats[j]=AssetDatabase.LoadAssetAtPath<Material>(path);
                        if(!mats[j])throw new Exception(path);
                    }
                    r.sharedMaterials=mats;
                    var copy=dest.gameObject.AddComponent<LODGroup>();
                    levels[0].renderers=new Renderer[]{dest};levels[1].renderers=new Renderer[]{r};
                    copy.SetLODs(levels);copy.fadeMode=g.fadeMode;
                    copy.localReferencePoint=g.localReferencePoint;copy.size=g.size;
                }
            }finally{EditorSceneManager.CloseScene(source,true);}
        }
        var water=target.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))
            .Select(r=>r.sharedMaterials.Where(m=>m&&m.shader.name==SurfaceShader).ToArray()).Where(a=>a.Length>0).ToArray();
        if(water.Length!=22||water.SelectMany(a=>a).Distinct().Count()!=31||
            water.SelectMany(a=>a).Any(m=>!AssetDatabase.GetAssetPath(m).StartsWith(ReachDir+"/Water/")))throw new Exception("Incomplete Reach water inventory");
        if(present.Length==0){
            EditorSceneManager.MarkSceneDirty(target);
            if(!EditorSceneManager.SaveScene(target))throw new Exception("Save water groups");
        }
    }
    [MenuItem("Tools/Nightjar/Check Reach water pairs")]
    static void RestoreReachSurfaces(){
        var s=ReadyReach();if(s.path!=ReachScene)throw new Exception("Open Reach");
        CheckWaterPairs(s);CheckReachModels(s);
        File.WriteAllText(ReachOut+"/Water pairs.txt","Verified 22 water surfaces and 31 desktop materials including both multi-material distance groups.");
    }
    static Scene ReadyReach(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=CitrusScene&&s.path!=ReachScene))throw new Exception("Open saved Sun or Reach");
        Directory.CreateDirectory(ReachOut);
        return s;
    }
    [MenuItem("Tools/Nightjar/Build Reach")]
    static void BuildReach(){
        var s=ReadyReach();
        if(s.path==CitrusScene){
            if(File.Exists(ReachScene))throw new Exception("Reach already exists.");
            ReachCapture(s,true);
            if(!AssetDatabase.CopyAsset(CitrusScene,ReachScene))throw new Exception("Could not copy Sun");
            s=EditorSceneManager.OpenScene(ReachScene,OpenSceneMode.Single);
        }
        if(!File.Exists(ReachOut+"/Baseline.tsv"))throw new Exception("No Sun baseline");
        if(ReachGroups(s).Count()!=312){
            if(s.isDirty||!File.ReadAllBytes(CitrusScene).SequenceEqual(File.ReadAllBytes(ReachScene)))throw new Exception("Use Review Reach on a finished copy");
            // A failed model import can leave generated components on an unmodified scene.
            Directory.CreateDirectory("Backups/Reach");
            if(!EditorSceneManager.SaveScene(s,"Assets/Scenes/Reach partial "+DateTime.UtcNow.Ticks+".unity",true))throw new Exception("Could not preserve partial build");
            EditorSceneManager.OpenScene(CitrusScene,OpenSceneMode.Single);
            s=EditorSceneManager.OpenScene(ReachScene,OpenSceneMode.Single);
            if(ReachGroups(s).Count()!=312)throw new Exception("Unexpected source scene");
        }
        ReachInstall(s);
        ReviewReach();
    }
    [MenuItem("Tools/Nightjar/Review Reach")]
    static void ReviewReach(){
        var s=ReadyReach();
        if(s.path!=ReachScene)throw new Exception("Open Reach");
        CheckReachModels(s);
        Physics.SyncTransforms();new Keelhouse{seaLine=GaleLine()}.GaleChecks(ReachOut);
        ReachCapture(s,false);
    }
    [MenuItem("Tools/Nightjar/Save Reach")]
    static void SaveReach(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=ReachScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);
        Directory.CreateDirectory("Backups/Reach");
        File.Copy(ReachScene,"Backups/Reach/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
    }
 }
}
