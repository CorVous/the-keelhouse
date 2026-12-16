using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string StlOut=SfOut+"/Shuttle",StlDir=Dir+"/Shuttle";
    sealed class StlGroup {
        public string name; public Material source,target; public MeshRenderer[] renderers;
        public bool on;
        public void Switch(bool state){
            if(on==state)return;
            foreach(var r in renderers)r.sharedMaterial=state?target:source;
            on=state;
        }
    }
    static List<StlGroup> StlSelect(Scene s){
        var groups=new List<StlGroup>();
        var all=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true)).Where(r=>r.enabled&&r.gameObject.activeInHierarchy&&!r.HasPropertyBlock()&&!r.isPartOfStaticBatch&&r.sharedMaterial&&r.TryGetComponent<MeshFilter>(out var f)&&f.sharedMesh);
        foreach(var set in all.GroupBy(r=>r.sharedMaterial)){
            var m=set.Key;if(m.enableInstancing)continue;
            string path=AssetDatabase.GetAssetPath(m);
            if(!path.StartsWith("Assets/Nightjar/"))continue;
            string id=null;
            if(m.name.StartsWith("Hearth return ")&&m.shader.name=="Nightjar/Cloth district")id="Cloth";
            if(m.name=="Car enamel"||m.name=="Foundry bronze 0")id="Rail";
            if(m.name=="Pale bank")id="Pearl";
            if(m.name=="Black steel")id="Rake";
            if(id==null)continue;
            var eligible=set.Where(r=>r.sharedMaterials.Length==1&&r.GetComponent<MeshFilter>().sharedMesh.subMeshCount==1
              &&GameObjectUtility.AreStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.BatchingStatic)==(id=="Cloth"));
            var runs=eligible.GroupBy(r=>r.GetComponent<MeshFilter>().sharedMesh).Where(g=>g.Count()>=4).SelectMany(g=>g).ToArray();
            if(runs.Length==0)continue;
            var copy=new Material(m){name="Shuttle "+m.name,enableInstancing=true};
            if(!copy.enableInstancing||!copy.shader.isSupported||ShaderUtil.ShaderHasError(copy.shader))throw new Exception("Shader "+m.name);
            groups.Add(new StlGroup{name=id,source=m,target=copy,renderers=runs});
        }
        return groups;
    }
    static void StlViews(string group,Action<string,Vector3,Vector3,float> shot){
        if(group=="Cloth"||group=="World"){
            shot("Arcade",P(65,6.62f,104),P(29,7.45f,104),72);
            shot("Two streets",P(-66,22,121),P(10,5,117),59);
            shot("From the beds",P(46,15,47),P(3,7,121),77);
            shot("Loom lane",P(-41,6.62f,104),P(12,7,105),71);
        }
        if(group=="Rail"||group=="World"){
            shot("Sound platform",P(210.22f,21.21f,100),P(211,21,153),79);
            shot("Rail yard",P(314,52,-34),P(210,21,136),72);
            shot("Long splice",P(300.08f,76.1f,-2518.78f),P(303,84,-2517),80);
            shot("Gale line",P(1867,83,-132),P(1872,80,-94),74);
            shot("Across the hull",P(538,224,-3148),P(564,39,573),74);
        }
        if(group=="Pearl"||group=="World"){
            shot("The strings",P(86,1.61f,7),P(89,1.39f,7),81);
            shot("Growing houses",P(104,14,-39),P(99,1.5f,9),73);
            shot("Last rack",P(127,1.61f,8.2f),P(128,1.61f,6.3f),74);
            shot("Glass orchard",P(54,6,-13),P(109,1.63f,9),70);
        }
        if(group=="Rake"||group=="World"){
            shot("Wrack floor",P(1541.95f,-3.39f,2816.95f),P(1542,0,2861),76);
            shot("Rake gallery",P(1536,44,2758),P(1543,4,2860),76);
            shot("North intake",P(1602,36,2920),P(1532,1,2806),82);
        }
    }
    static void StlManifest(List<StlGroup> groups){
        var list=new List<string>{"group\tmaterial\tmesh\tcount\toriginal\tshader"};
        foreach(var g in groups)foreach(var pair in g.renderers.GroupBy(r=>r.GetComponent<MeshFilter>().sharedMesh)){
            var p=AssetDatabase.GetAssetPath(g.source);
            list.Add($"{g.name}\t{g.source.name}\t{pair.Key.name}\t{pair.Count()}\t{p}\t{g.source.shader.name}");
        }
        File.WriteAllLines(StlOut+"/Batches.tsv",list);
    }
    // Run one domain at a time. First compare only the eligible surfaces, then the full scene.
    // Geometry, render layers and shared material references are restored even after failed probes.
    static void StlMeasure(Scene scene,string group,StlGroup[] items,string output,bool whole,bool snapshots){
        var rt0=RenderTexture.active;
        var cam=new GameObject("Shuttle measurement",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());cam.enabled=false;
        int width=whole?1440:896,height=whole?810:504;
        int mask=cam.cullingMask;
        var target=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,whole?4:1);
        var photo=new Texture2D(width,height,TextureFormat.RGB24,false);
        var roots=items.SelectMany(a=>a.renderers).Select(r=>r.gameObject).Distinct().ToDictionary(o=>o,o=>o.layer);
        var measurements=new List<string>{"view\tpass\tfirst\toff_ms\ton_ms\toff_draw\ton_draw\toff_instanced\ton_instanced"};
        var compare=new List<string>{"view\twidth\theight\tchanged_over_12\tmax_error\tmean_error\tcontrol_error\tcoverage"};
        var timer=new System.Diagnostics.Stopwatch();
        var stats=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.UnityStats")).FirstOrDefault(t=>t!=null);
        Func<int> Counter(string key){
            var prop=stats?.GetProperty(key,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static);
            if(prop==null||prop.PropertyType!=typeof(int))return ()=>-1;
            return ()=> (int)prop.GetValue(null,null);
        }
        var draws=Counter("drawCalls");var inst=Counter("instancedDrawCalls");
        void Toggle(bool state){foreach(var g in items)g.Switch(state);}
        int Delta(int end,int begin)=>begin<0?-1:end>begin?end-begin:end;
        (double,int,int) Timed(bool state){
            Toggle(state);
            // Drop the first render after a material change to exclude renderer invalidation.
            cam.Render();RenderTexture.active=target;photo.ReadPixels(new Rect(0,0,1,1),0,0,false);
            int first=draws(),firstI=inst();
            timer.Restart();
            cam.Render();RenderTexture.active=target;photo.ReadPixels(new Rect(0,0,1,1),0,0,false);
            timer.Stop();return (timer.Elapsed.TotalMilliseconds,Delta(draws(),first),Delta(inst(),firstI));
        }
        byte[] Picture(bool state,string file){
            Toggle(state);cam.Render();RenderTexture.active=target;
            photo.ReadPixels(new Rect(0,0,width,height),0,0,false);photo.Apply(false);
            if(file!=null)File.WriteAllBytes(file,photo.EncodeToJPG(94));
            return photo.GetRawTextureData();
        }
        bool clean=true;
        void View(string label,Vector3 from,Vector3 to,float angle){
            cam.transform.position=from;cam.transform.LookAt(to);cam.fieldOfView=angle;
            Timed(false);Timed(true);
            int passes=whole?8:12;
            for(int j=0;j<passes;j++){
                bool reverse=(j%4==1||j%4==2);
                var a=Timed(reverse);var b=Timed(!reverse);
                if(reverse){var t=a;a=b;b=t;}
                measurements.Add($"{label}\t{j}\t{(reverse?"on":"off")}\t{a.Item1:F4}\t{b.Item1:F4}\t{a.Item2}\t{b.Item2}\t{a.Item3}\t{b.Item3}");
            }
            var before=Picture(false,null);
            var after=Picture(true,snapshots?output+"/"+label+".jpg":null);
            var same=Picture(true,null);
            int changed=0,peak=0,pixels=0;long delta=0,control=0;
            for(int j=0;j<before.Length;j+=3){
                int e=0;bool lit=false;
                for(int k=j;k<j+3;k++){
                    int x=Abs(before[k]-after[k]);
                    delta+=x;control+=Abs(after[k]-same[k]);
                    e=Max(e,x);if(before[k]>2)lit=true;
                }
                peak=Max(peak,e);if(e>12)changed++;if(lit)pixels++;
            }
            if(changed>0)clean=false;
            compare.Add($"{label}\t{width}\t{height}\t{changed}\t{peak}\t{(double)delta/before.Length:F7}\t{(double)control/before.Length:F7}\t{pixels}");
            File.WriteAllLines(output+"/Timing.tsv",measurements);File.WriteAllLines(output+"/Pixels.tsv",compare);
        }
        try{
            Directory.CreateDirectory(output);
            cam.nearClipPlane=.055f;cam.farClipPlane=18000;cam.targetTexture=target;cam.aspect=16f/9;
            if(!whole){
                var busy=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Renderer>(true)).Select(r=>r.gameObject.layer).Distinct().ToList();
                int layer=Enumerable.Range(23,9).Last(i=>!busy.Contains(i));
                foreach(var t in roots.Keys)t.layer=layer;
                cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.cullingMask=1<<layer;
            }
            StlViews(group,View);
        }finally{
            Toggle(false);
            if(!whole)foreach(var kv in roots)kv.Key.layer=kv.Value;
            cam.cullingMask=mask;cam.targetTexture=null;RenderTexture.active=rt0;
            RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(photo);Object.DestroyImmediate(cam.gameObject);
        }
        File.WriteAllText(output+"/Result.txt",clean?"Matched within 12 RGB levels":"Review flagged pixels");
    }
    static void StlRelease(IEnumerable<StlGroup> groups){
        foreach(var g in groups)if(g.target&&!AssetDatabase.Contains(g.target))Object.DestroyImmediate(g.target);
    }
    [MenuItem("Tools/Nightjar/Test Shuttle")]
    static void StlSurvey(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=SfScene)throw new Exception("Open Trials or Spatfall");
        if(s.path==QuScene)s=EditorSceneManager.OpenScene(SfScene);
        if(s.path!=SfScene||!GameObject.Find("/"+CtRoot))throw new Exception("Expected orchard");
        if(!SystemInfo.supportsInstancing)throw new Exception("Unsupported device");
        Directory.CreateDirectory(StlOut);
        var groups=StlSelect(s);
        if(groups.Count==0)throw new Exception("No remaining untested groups");
        var cfg=new[]{"scene\t"+s.path,"device\t"+SystemInfo.graphicsDeviceName,"graphics\t"+SystemInfo.graphicsDeviceType,
            "quality\t"+QualitySettings.names[QualitySettings.GetQualityLevel()],"groups\t"+groups.Count,"renderers\t"+groups.Sum(g=>g.renderers.Length)};
        File.WriteAllLines(StlOut+"/Setup.tsv",cfg);
        StlManifest(groups);
        bool async0=ShaderUtil.allowAsyncCompilation;
        try{
            ShaderUtil.allowAsyncCompilation=false;
            foreach(var family in groups.GroupBy(g=>g.name)){
                StlMeasure(s,family.Key,family.ToArray(),StlOut+"/"+family.Key,false,false);
                CxLog("Shuttle measured "+family.Key);
            }
            StlMeasure(s,"World",groups.ToArray(),StlOut+"/World",true,true);
            if(groups.Any(g=>g.renderers.Any(r=>r.sharedMaterial!=g.source)))throw new Exception("Material restore");
        }finally{ShaderUtil.allowAsyncCompilation=async0;StlRelease(groups);}
        CxLog("Shuttle survey complete. Dirty "+s.isDirty);
    }
    [MenuItem("Tools/Nightjar/Fit Shuttle")]
    static void StlInstall(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=SfScene||!GameObject.Find("/"+CtRoot))throw new Exception("Open Spatfall");
        var keep=File.ReadAllLines(StlOut+"/Keep.txt").Where(l=>l.Length>0).Distinct().ToArray();
        var groups=StlSelect(s);var picked=groups.Where(g=>keep.Contains(g.name)).ToArray();
        if(keep.Length==0||picked.Select(g=>g.name).Distinct().Count()!=keep.Length)throw new Exception("Check selection");
        var lines=new List<string>{"group\trenderers\toriginal\tcopy"};
        var id=DateTime.UtcNow.Ticks.ToString();
        try{
            foreach(string key in keep){
                string path=StlOut+"/"+key;
                if(!File.Exists(path+"/Result.txt")||File.ReadAllLines(path+"/Pixels.tsv").Skip(1).Any(v=>int.Parse(v.Split('\t')[3])!=0))throw new Exception("Review "+key);
            }
            if(!AssetDatabase.IsValidFolder(StlDir))AssetDatabase.CreateFolder(Dir,"Shuttle");
            foreach(var g in picked){
                string src=AssetDatabase.GetAssetPath(g.source);
                string path=StlDir+"/"+Path.GetFileName(src);
                if(File.Exists(path)){
                    var prior=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(!prior||!prior.enableInstancing||prior.shader!=g.source.shader||prior.name!=g.target.name)throw new Exception("Unexpected asset "+path);
                    Object.DestroyImmediate(g.target);g.target=prior;
                }else AssetDatabase.CreateAsset(g.target,path);
                lines.Add($"{g.name}\t{g.renderers.Length}\t{src}\t{path}");
            }
            AssetDatabase.SaveAssets();
            StlMeasure(s,"World",picked,StlOut+"/Selected",true,true);
            // The time-controlled pictures must agree before saving any scene references.
            var diff=File.ReadAllLines(StlOut+"/Selected/Pixels.tsv").Skip(1).Select(v=>v.Split('\t')).ToList();
            if(diff.Count!=16||diff.Any(v=>int.Parse(v[3])>0))throw new Exception("Review comparison before commit");
            File.Copy(SfScene,"Library/NightjarReview/Spatfall before Shuttle "+id+".unity");
            foreach(var g in picked)g.Switch(true);
            EditorSceneManager.MarkSceneDirty(s);
            if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Shuttle");
            File.WriteAllLines(StlOut+"/Installed.tsv",lines);
            CxCheck();CxLog("Shuttle saved "+picked.Sum(g=>g.renderers.Length));
        }finally{StlRelease(groups);}
    }
 }
}
