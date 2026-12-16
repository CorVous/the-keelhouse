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

    const string GsScene="Assets/Scenes/Keelhouse Gossamer.unity",GsOut=Out+"/Gossamer";
    [MenuItem("Tools/Nightjar/Survey Gossamer")]
    static void GsSite(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=WaScene&&s.path!=QuScene&&s.path!=GsScene)throw new Exception("Expected Waders or Trials");
        if(!File.Exists(GsScene)&&!AssetDatabase.CopyAsset(WaScene,GsScene))throw new Exception("Waders copy");
        if(s.path!=GsScene)s=EditorSceneManager.OpenScene(GsScene);
        GsCapture(s,true);
    }
    static void GsViews(Action<string,Vector3,Vector3,float> frame){
        ReachViews((name,eye,at,fov)=>{
            if(new[]{1,3,5,6,7,13,16,22,25,33,35,36}.Contains(int.Parse(name.Substring(0,2))))frame(name,eye,at,fov);
        });
        frame("43 Rushes",P(769,43.65f,919),P(639,9,1020),72);
        frame("44 Boardwalk",P(644,11.64f,1044),P(603,11,1072),68);
        frame("45 Salt Harp",P(530,4.06f,3861),P(525,22,3744),64);
        frame("46 Ferns",Dew(140,5,1.65f),Dew(159,16,2),80);
        frame("47 Underbridge",nookDw+P(0,1.65f,-2),poolDw+Y*2,75);
    }
    static void GsCapture(Scene scene,bool baseline,bool matched=false,string output=GsOut){
        string dir=output+(baseline?"/Before":"/After");
        string raw="Library/NightjarReview/"+Path.GetFileName(output)+"/";
        Directory.CreateDirectory(dir);Directory.CreateDirectory(raw);
        var shader=Shader.Find("Hidden/Nightjar/Horizon recorder");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Recorder shader");
        var groups=ReachGroups(scene).ToArray();
        var main=GameObject.Find("Main Camera").GetComponent<Camera>();
        var cam=new GameObject("Gossamer review",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(main);cam.enabled=false;
        cam.nearClipPlane=.055f;cam.farClipPlane=18000;
        const int w=1440,h=810;
        var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var photo=new Texture2D(w,h,TextureFormat.RGB24,false);
        var report=new List<string>{"view\tmeanRGB8\tmaxRGB8\tpixels over 12\tpixels\tcontrol mean"};
        var times=new List<string>{"view\tmedian ms\tms1\tms2\tms3\tms4\tms5"};
        var clock=new System.Diagnostics.Stopwatch();
        void View(Vector3 eye,Vector3 target,float angle,RenderTexture buffer){
            cam.targetTexture=buffer;cam.aspect=16f/9;cam.fieldOfView=angle;
            cam.transform.position=eye;cam.transform.LookAt(target);
        }
        byte[] Pic(string name){
            cam.Render();RenderTexture.active=rt;photo.ReadPixels(new Rect(0,0,w,h),0,0);photo.Apply();
            if(name!=null)File.WriteAllBytes(dir+"/"+name+".jpg",photo.EncodeToJPG(95));
            return photo.GetRawTextureData();
        }
        void Compare(string name,Vector3 eye,Vector3 target,float angle){
            View(eye,target,angle,rt);
            var elapsed=new double[5];
            for(int k=-2;k<5;k++){
                clock.Restart();cam.Render();RenderTexture.active=rt;
                photo.ReadPixels(new Rect(0,0,1,1),0,0,false);
                clock.Stop();if(k>=0)elapsed[k]=clock.Elapsed.TotalMilliseconds;
            }
            times.Add($"{name}\t{elapsed.OrderBy(t=>t).ElementAt(2):F2}\t"+string.Join("\t",elapsed.Select(t=>t.ToString("F2"))));
            var b=Pic(name);
            if(baseline){File.WriteAllBytes(raw+name+".rgb",b);return;}
            var a=File.ReadAllBytes(raw+name+".rgb");var control=Pic(null);
            long sum=0,time=0;int peak=0,changed=0;
            for(int i=0;i<a.Length;i+=3){
                int d=0;
                for(int j=i;j<i+3;j++){
                    int err=Abs(a[j]-b[j]);sum+=err;d=Max(d,err);
                    time+=Abs(control[j]-b[j]);
                }
                peak=Max(peak,d);if(d>12)changed++;
            }
            report.Add($"{name}\t{sum/(double)a.Length:F6}\t{peak}\t{changed}\t{a.Length/3}\t{time/(double)a.Length:F6}");
        }

        try{
            GsViews(Compare);
            if(output==SvOut)SvViews(Compare);
            if(output==TbbOut)TbbTargets(Compare);
            File.WriteAllLines(dir+"/Timing.tsv",times);
            if(!baseline)File.WriteAllLines(output+"/Pixels.tsv",report);
            if(!matched)GsRecord(scene,groups,cam,shader,View,dir);
        }finally{
            RenderTexture.active=active;cam.targetTexture=null;
            RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(photo);Object.DestroyImmediate(cam.gameObject);
        }
    }
    static void GsRecord(Scene s,LODGroup[] groups,Camera cam,Shader shader,Action<Vector3,Vector3,float,RenderTexture> view,string dir){
        var renderers=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))
            .Where(r=>r.TryGetComponent(out MeshFilter f)&&f.sharedMesh&&Enumerable.Range(0,f.sharedMesh.subMeshCount).All(i=>f.sharedMesh.GetTopology(i)==MeshTopology.Triangles)).ToArray();
        const int n=256;
        if(renderers.Length>=n*n/2)throw new Exception("Recorder too small");
        var levels=new Dictionary<Renderer,int>();
        foreach(var g in groups){var l=g.GetLODs();for(int i=0;i<l.Length;i++)foreach(var r in l[i].renderers)if(r)levels[r]=i;}
        var restore=new Dictionary<MeshRenderer,MaterialPropertyBlock>();
        var target=RenderTexture.GetTemporary(n,n,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear,1);
        var tex=new Texture2D(n,n,TextureFormat.RGBA32,false,true);
        var active=RenderTexture.active;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
        cam.allowMSAA=false;cam.allowHDR=false;
        var inventory=new List<string>{"id\troot\tname\tmesh\tlevel\ttriangles\tvertices\tmaterials\tbytes\tbounds\tpath"};
        var views=new List<string>{"view\tfilters\ttriangles\tvertices\tunique meshes\tmesh bytes"};
        var recorded=new List<string>{"view\tid\tdistance"};
        var meshes=renderers.Select(r=>r.GetComponent<MeshFilter>().sharedMesh).ToArray();
        var bytes=meshes.Distinct().ToDictionary(m=>m,m=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(m));
        try{
            var block=new MaterialPropertyBlock();
            for(int i=0;i<renderers.Length;i++){
                var r=renderers[i];var m=meshes[i];
                var original=new MaterialPropertyBlock();r.GetPropertyBlock(original);restore.Add(r,original.isEmpty?null:original);
                r.GetPropertyBlock(block);block.SetFloat("_SurveyIndex",i+1);r.SetPropertyBlock(block);
                var mats=string.Join("|",r.sharedMaterials.Select(a=>a?a.name:"-"));
                int level=levels.TryGetValue(r,out var j)?j:-1;
                inventory.Add($"{i}\t{r.transform.root.name}\t{r.name}\t{m.name}\t{level}\t{ReachCount(m)}\t{m.vertexCount}\t{mats}\t{bytes[m]}\t{r.bounds.size}\t{AssetDatabase.GetAssetPath(m)}");
            }
            File.WriteAllLines(dir+"/Inventory.tsv",inventory);
            GsViews((name,eye,at,fov)=>{
                view(eye,at,fov,target);cam.RenderWithShader(shader,"");
                RenderTexture.active=target;tex.ReadPixels(new Rect(0,0,n,n),0,0);
                var data=tex.GetPixels32();var ids=new List<int>();
                for(int i=0;i<data.Length;i++)if(data[i].r>200)ids.Add((i>=n*n/2?(i^(255<<8)):i)-1);
                if(ids.Count==0||ids.Min()<0||ids.Max()>=meshes.Length||ids.Count!=ids.Distinct().Count())throw new Exception("Bad readback "+name);
                var unique=ids.Select(i=>meshes[i]).Distinct().ToArray();
                views.Add($"{name}\t{ids.Count}\t{ids.Sum(i=>ReachCount(meshes[i]))}\t{ids.Sum(i=>meshes[i].vertexCount)}\t{unique.Length}\t{unique.Sum(m=>bytes[m])}");
                foreach(int i in ids)recorded.Add($"{name}\t{i}\t{Sqrt(renderers[i].bounds.SqrDistance(eye)):F2}");
            });
            File.WriteAllLines(dir+"/Seen.tsv",recorded);
            File.WriteAllLines(dir+"/Views.tsv",views);
        }finally{
            foreach(var p in restore)p.Key.SetPropertyBlock(p.Value);
            RenderTexture.active=active;cam.targetTexture=null;RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(tex);
        }
    }
 }
}
