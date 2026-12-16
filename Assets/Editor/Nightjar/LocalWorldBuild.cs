using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Concurrent;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using VRC.SDK3.Editor;
using VRC.SDKBase.Editor;
using VRC.Editor;
using VRC.Core;
namespace Nightjar {
    internal sealed partial class Keelhouse {
        static bool exporting;
        static string ExportJournal=>SceneManager.GetActiveScene().path switch {
            HvScene=>HvOut,
            TideScene=>TideOut,
            MatScene=>MatOut,
            EggScene=>EggOut,
            SrScene=>SrOut,
            LitScene=>LitOut,
            MudScene=>MudOut,
            DwScene=>DwOut,
            FnScene=>FnOut,
            HhScene=>HhOut,
            BlScene=>BlOut,
            WetScene=>WetOut,
            TowScene=>TowOut,
            SwiftScene=>SwiftOut,
            MangroveScene=>MangroveOut,
            ButtonScene=>ButtonOut,
            ReachScene=>ReachOut,
            CitrusScene=>CitrusOut,
            GillScene=>GillOut,
            PlanScene=>PlanOut,
            LayScene=>LayOut,
            DialScene=>DialOut,
            WatersScene=>WatersOut,
            ShoreScene=>ShoreOut,
            RidgeScene=>RidgeOut,
            SlingsScene=>SlingsOut,
            LanternScene=>LanternOut,
            PansScene=>PansOut,
            HorizonScene=>HorizonOut,
            ReefScene=>ReefOut,
            NorthScene=>NorthOut,
            BellScene=>BellOut,
            CapeScene=>CapeOut,
            DraftScene=>DraftOut, WitnessScene=>WitnessOut, GaleScene=>GaleOut, MillScene=>MillOut, RainScene=>RainOut,
            HeelScene=>HeelOut, LiftScene=>LiftOut, ChoirScene=>ChoirOut, RailScene=>RailOut,
            WorksScene=>Journal, _=>throw new InvalidOperationException("Open a Keelhouse walkthrough scene.")
        };
        // Run editor build callbacks in editor updates. BuildAssetBundles pumps the
        // player loop itself and cannot safely run from UnitySynchronizationContext.Exec.
        sealed class EditorQueue : SynchronizationContext {
            readonly ConcurrentQueue<Action> queue=new ConcurrentQueue<Action>();
            public override void Post(SendOrPostCallback cb,object state)=>queue.Enqueue(()=>cb(state));
            public void Pump(){
                if(!queue.TryDequeue(out Action action))return;
                // Keep the native Unity context for the build pipeline and its compiler.
                action();
            }
        }
        static async Task<string> ExportFile(IVRCSdkWorldBuilderApi builder){
            var queue=new EditorQueue();
            EditorApplication.update+=queue.Pump;
            try{
                var previous=SynchronizationContext.Current;
                Task<string> task;
                try{
                    SynchronizationContext.SetSynchronizationContext(queue);
                    task=builder.Build();
                }finally{SynchronizationContext.SetSynchronizationContext(previous);}
                return await task;
            }finally{EditorApplication.update-=queue.Pump;}
        }
        [MenuItem("Tools/Nightjar/Verify exported file")]
        static void RecheckFile(){
            var log=ExportJournal+"/Build.txt";
            var file=File.ReadAllLines(log).First(s=>s.EndsWith(".vrcw")&&File.Exists(s));
            VerifyBundle(file);
        }
        static void VerifyBundle(string path){
            var log=ExportJournal+"/Bundle check.txt";
            File.WriteAllText(log,Path.GetFileName(path));
            var report=UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget("Library/LastBuild.buildreport")
                .OfType<UnityEditor.Build.Reporting.BuildReport>().FirstOrDefault();
            if(report){
                var info=report.summary;
                File.AppendAllText(log,$"\nReport {info.result}, {info.totalErrors} errors, {info.totalWarnings} warnings. Output {info.outputPath}");
                foreach(var step in report.steps)foreach(var msg in step.messages)
                    if(msg.type!=LogType.Log)File.AppendAllText(log,"\n"+step.name+" "+msg.type+" "+msg.content);
            }
            var bundle=AssetBundle.LoadFromFile(path);
            if(!bundle)throw new IOException("Unity could not open the SDK export.");
            try{
                var scenes=bundle.GetAllScenePaths();
                File.AppendAllText(log,$"\nWorld bundle loaded. Scene count {scenes.Length}: "+string.Join(", ",scenes));
                if(scenes.Length!=1)throw new IOException("Expected one world scene.");
            }finally{bundle.Unload(true);}
        }
        [MenuItem("Tools/Nightjar/Verify collision settings")]
        static void CheckSettings(){
            if(SceneManager.GetActiveScene().path!=WorksScene||EditorApplication.isPlayingOrWillChangePlaymode||BuildPipeline.isBuildingPlayer)return;
            bool layers=UpdateLayers.AreLayersSetup();
            bool matrix=UpdateLayers.IsCollisionLayerMatrixSetup();
            var log=Journal+"/Collision.txt";
            File.WriteAllText(log,$"SDK layers {layers}, collision matrix {matrix} before validation.\n");
            if(layers&&matrix)return;
            if(Enumerable.Range(22,10).Any(i=>!string.IsNullOrWhiteSpace(LayerMask.LayerToName(i))))
                throw new InvalidOperationException("Custom layers in use. Preserve them before setup.");
            const string snapshots="Backups/WorksPhysics";
            Directory.CreateDirectory(snapshots);
            foreach(var name in new[]{"TagManager.asset","DynamicsManager.asset"}){
                var path="ProjectSettings/"+name;var backup=snapshots+"/"+name;
                if(!File.Exists(backup))File.Copy(path,backup);
            }
            if(!layers)UpdateLayers.SetupEditorLayers();
            if(!UpdateLayers.IsCollisionLayerMatrixSetup())UpdateLayers.SetupCollisionLayerMatrix();
            AssetDatabase.SaveAssets();
            File.AppendAllText(log,$"SDK layers {UpdateLayers.AreLayersSetup()}, collision matrix {UpdateLayers.IsCollisionLayerMatrixSetup()} after setup. Gravity {Physics.gravity}");
        }
        [MenuItem("Tools/Nightjar/Measure local world")]
        static async void BuildLocal(){
            var current=SceneManager.GetActiveScene();
            if(exporting||current.isDirty||SceneManager.sceneCount!=1||
                EditorApplication.isPlayingOrWillChangePlaymode||BuildPipeline.isBuildingPlayer)
                throw new InvalidOperationException("Open a saved Keelhouse walkthrough scene in Edit mode first.");
            var log=ExportJournal+"/Build.txt";
            exporting=true;
            try{
                File.WriteAllText(log,"Preparing local VRChat SDK build. "+EditorUserBuildSettings.activeBuildTarget);
                if(!VRCSdkControlPanel.window)EditorApplication.ExecuteMenuItem("VRChat SDK/Show Control Panel");
                for(int i=0;i<30&&!VRCSdkControlPanel.window;i++)await Task.Delay(300);
                if(!VRCSdkControlPanel.window||!VRCSdkControlPanel.TryGetBuilder<IVRCSdkWorldBuilderApi>(out var builder))
                    throw new InvalidOperationException("World SDK panel unavailable.");
                await Task.Delay(1600);
                if(SceneManager.GetActiveScene().path!=current.path||SceneManager.GetActiveScene().isDirty)
                    throw new InvalidOperationException("Scene changed while waiting.");
                // A freshly opened panel can return a builder before its scene discovery pass.
                if(builder is VRCSdkControlPanelWorldBuilder found&&!found.IsValidBuilder(out string why)){
                    var sdk3=new VRCSdkControlPanelWorldBuilderV3();
                    sdk3.RegisterBuilder(VRCSdkControlPanel.window);
                    if(!sdk3.IsValidBuilder(out string sdkIssue))throw new InvalidOperationException(why+" "+sdkIssue);
                    builder=sdk3;
                }
                File.AppendAllText(log,"\nSDK build requested.");
                int issues=0;
                void Issue(string message,string trace,LogType t){
                    if(t!=LogType.Error&&t!=LogType.Exception&&t!=LogType.Assert)return;
                    issues++;
                    File.AppendAllText(log,"\n"+t+" "+message);
                }
                Application.logMessageReceived+=Issue;
                string path;
                try{path=await ExportFile(builder);}
                finally{Application.logMessageReceived-=Issue;}
                if(string.IsNullOrEmpty(path)||!File.Exists(path))throw new IOException("No new local world bundle returned.");
                var f=new FileInfo(path);
                File.AppendAllText(log,$"\nSDK local build {f.Name} {f.Length} bytes, {f.Length/1000000d:F2} MB, {f.Length/1048576d:F2} MiB.\n"+path);
                File.AppendAllText(log,$"\nUnity build errors {issues}");
                VerifyBundle(path);
            }catch(Exception ex){
                File.AppendAllText(log,"\n"+ex.GetType().Name+" "+ex.Message);
                foreach(var p in ex.GetType().GetProperties()){
                    if((p.Name=="Errors"||p.Name=="Issues"||p.Name=="ValidationErrors")&&p.GetValue(ex) is System.Collections.IEnumerable issues)
                        foreach(var problem in issues)File.AppendAllText(log,"\n"+problem);
                }
            }finally{exporting=false;}
        }
    }
}
