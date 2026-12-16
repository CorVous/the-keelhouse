using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class Keelhouse
    {
        const string AOStage="Assets/Scenes/Passage Lighting.unity";
        const string AOLog=Files+"/Lighting.txt";
        static ftRenderLightmap rendererAO;
        static ftRenderLightmap previousBaker;
        static string oldOutput;
        static bool priorVerbose;
        // This project's legacy ftrace fails during initialisation. The RTX fallback completed both passes.
        static void UsePassageRTX(Scene scene){
            var storage=scene.GetRootGameObjects().Select(o=>o.GetComponent<ftLightmapsStorage>()).Single(x=>x!=null);
            if(storage.renderSettingsAsset!=null)throw new InvalidOperationException("External Bakery settings are in use.");
            if(storage.renderSettingsRTXMode)return;
            storage.renderSettingsRTXMode=true;
            EditorUtility.SetDirty(storage);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save Bakery settings.");
        }
        [MenuItem("Tools/Nightjar/Set passage RTX")]
        static void ConfigurePassageRTX(){
            var current=SceneManager.GetActiveScene();
            if(!IsPassageScene(current)||current.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||
                Lightmapping.isRunning||ftRenderLightmap.bakeInProgress)throw new InvalidOperationException("Open the saved passage by itself.");
            var stage=EditorSceneManager.OpenScene(AOStage,OpenSceneMode.Additive);
            try{UsePassageRTX(stage);}
            finally{EditorSceneManager.CloseScene(stage,true);}
            UsePassageRTX(current);
            if(ftRenderLightmap.instance)ftRenderLightmap.instance.LoadRenderSettings();
        }
        [MenuItem("Tools/Nightjar/Bake passage occlusion")]
        static void BakePassage(){
            var current=SceneManager.GetActiveScene();
            if(!IsPassageScene(current)||
               EditorApplication.isPlayingOrWillChangePlaymode||Lightmapping.isRunning||ftRenderLightmap.bakeInProgress)
                throw new InvalidOperationException("Open only the passage in Edit mode.");
            var source=GameObject.Find(Hub);
            var models=source.GetComponentsInChildren<MeshFilter>().Where(m=>
                m.GetComponent<MeshRenderer>().shadowCastingMode!=UnityEngine.Rendering.ShadowCastingMode.Off&&
                !m.name.StartsWith("22 ")&&!m.name.StartsWith("23 ")&&!m.name.StartsWith("24 ")&&!m.name.StartsWith("25 "))
                .Select(m=>m.sharedMesh).ToArray();
            if(models.Length<20)throw new Exception("Missing parts");
            if(current.isDirty&&!EditorSceneManager.SaveScene(current))throw new Exception("Passage save failed");
            bool existing=File.Exists(AOStage);
            var stage=existing?EditorSceneManager.OpenScene(AOStage,OpenSceneMode.Single):
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            if(existing){
                var parts=stage.GetRootGameObjects().Where(o=>!o.GetComponent<ftLightmapsStorage>()).ToArray();
                if(parts.Length!=models.Length||parts.Any(o=>o.transform.childCount!=0||
                    o.transform.localToWorldMatrix!=Matrix4x4.identity||!o.GetComponent<BakeryLightmapGroupSelector>())||
                    !new HashSet<Mesh>(models).SetEquals(parts.Select(o=>o.GetComponent<MeshFilter>()?.sharedMesh))){
                    EditorSceneManager.OpenScene(Study,OpenSceneMode.Single);
                    throw new Exception("The lighting stage differs from the passage. Review the stage before baking.");
                }
            }else{
                var group=ScriptableObject.CreateInstance<BakeryLightmapGroup>();
                group.name="NacreOcclusion";group.mode=BakeryLightmapGroup.ftLMGroupMode.Vertex;
                group.renderMode=BakeryLightmapGroup.RenderMode.AmbientOcclusionOnly;
                group.renderDirMode=BakeryLightmapGroup.RenderDirMode.None;
                AssetDatabase.CreateAsset(group,Assets+"/NacreOcclusion.asset");
                var plain=AssetDatabase.GetBuiltinExtraResource<Material>("Default-Material.mat");
                foreach(var m in models){
                    var ob=new GameObject(m.name,typeof(MeshFilter),typeof(MeshRenderer));
                    ob.GetComponent<MeshFilter>().sharedMesh=m;
                    ob.GetComponent<MeshRenderer>().sharedMaterial=plain;
                    GameObjectUtility.SetStaticEditorFlags(ob,StaticEditorFlags.ContributeGI);
                    ob.AddComponent<BakeryLightmapGroupSelector>().lmgroupAsset=group;
                }
                EditorSceneManager.SaveScene(stage,AOStage);
            }
            try{
                previousBaker=ftRenderLightmap.instance;
                priorVerbose=ftRenderLightmap.verbose;oldOutput=ftRenderLightmap.outputPath;
                rendererAO=ScriptableObject.CreateInstance<ftRenderLightmap>();
                ftRenderLightmap.rtxMode=true;
                ftRenderLightmap.verbose=false;
                ftRenderLightmap.useScenePath=false;
                ftRenderLightmap.outputPath="Nightjar/Keelhouse/Passage/Bakery";
                ftRenderLightmap.renderDirMode=ftRenderLightmap.RenderDirMode.None;
                ftRenderLightmap.lightProbeMode=ftRenderLightmap.LightProbeMode.Legacy;
                ftRenderLightmap.hackAOSamples=64;
                ftRenderLightmap.hackAOIntensity=1;
                ftRenderLightmap.hackAORadius=3.2f;
                ftRenderLightmap.bounces=0;
                ftRenderLightmap.clientMode=false;
                rendererAO.denoise=false;
                rendererAO.userRenderMode=ftRenderLightmap.RenderMode.AmbientOcclusionOnly;
                rendererAO.unloadScenesInDeferredMode=false;
                rendererAO.SaveRenderSettings();
                // LoadRenderSettings also selects the actual executable from the saved RTX mode.
                rendererAO.LoadRenderSettings();
                if(!ftRenderLightmap.rtxMode)throw new InvalidOperationException("Skipping bake because RTX mode is unavailable.");
                EditorSceneManager.SaveScene(stage);
                File.WriteAllText(AOLog,"Started Bakery vertex occlusion for "+models.Length+" static meshes.");
                ftRenderLightmap.OnFinishedFullRender+=AODone;
                rendererAO.RenderButton(false);
                if(!ftRenderLightmap.bakeInProgress)throw new Exception("Bakery did not start");
            }catch{ReturnToPassage();throw;}
        }
        static void AODone(object obj,EventArgs ev){
            ftRenderLightmap.OnFinishedFullRender-=AODone;
            EditorApplication.delayCall+=Transfer;
        }
        [MenuItem("Tools/Nightjar/Apply passage occlusion")]
        static void Transfer(){
            if(SceneManager.GetActiveScene().path!=AOStage)return;
            if(ftRenderLightmap.bakeInProgress){EditorApplication.delayCall+=Transfer;return;}
            var storage=ftRenderLightmap.FindRenderSettingsStorage();
            var report=new List<string>{"Bakery ambient occlusion • vertex bake • 64 samples • 3.2 m radius"};
            for(int i=0;i<storage.bakedRenderers.Count;i++){
                var target=storage.bakedRenderers[i];
                if(!target||i>=storage.bakedVertexColorMesh.Count||!storage.bakedVertexColorMesh[i])continue;
                var stream=storage.bakedVertexColorMesh[i];
                var m=target.GetComponent<MeshFilter>().sharedMesh;
                if(!AssetDatabase.GetAssetPath(m).StartsWith(Assets+"/")||stream.vertexCount!=m.vertexCount)continue;
                var values=stream.colors32;
                report.Add($"{m.name} {values.Length} samples, {values.Min(c=>c.r)} to {values.Max(c=>c.r)}");
                m.uv3=values.Select(c=>new Vector2(c.r/255f,1)).ToArray();
                EditorUtility.SetDirty(m);
            }
            File.WriteAllLines(AOLog,report);
            AssetDatabase.SaveAssets();
            ReturnToPassage();
        }
        [MenuItem("Tools/Nightjar/Return to passage")]
        static void ReturnToPassage(){
            if(SceneManager.GetActiveScene().path!=AOStage||ftRenderLightmap.bakeInProgress)return;
            ftRenderLightmap.OnFinishedFullRender-=AODone;
            if(rendererAO){Object.DestroyImmediate(rendererAO);rendererAO=null;}
            if(oldOutput!=null){ftRenderLightmap.outputPath=oldOutput;ftRenderLightmap.verbose=priorVerbose;}
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            EditorSceneManager.OpenScene(Study,OpenSceneMode.Single);
            ftRenderLightmap.instance=previousBaker;
            if(previousBaker)previousBaker.LoadRenderSettings();
            ViewPassage();
        }
    }
}
