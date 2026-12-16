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
    static void HorizonViews(Action<string,Vector3,Vector3,float> frame){
        frame("01 Lark north",P(204.86f,26.62f,-3254),P(204.86f,26.62f,-3020),70);
        frame("02 Lark south",P(204.86f,26.62f,-3254),P(204.86f,26.62f,-3400),70);
        frame("03 Cape northwest",P(1482.34f,70.12f,-3228),P(1382.34f,70.12f,-3128),70);
        frame("04 Reef north",P(1547.14f,70.12f,-2544),P(1547.14f,70.12f,-2444),70);
        frame("05 Lockwater north",P(209.8f,13.34f,56),P(209.8f,13.34f,156),70);
        frame("06 Intake south",P(282.81f,151.62f,2751),P(282.81f,151.62f,2651),70);
        frame("07 Rain Comb",P(1006,32,785),P(1210,56,792),64);
        frame("08 Living bank",Wet(1290,14,18.1f),P(1220,27,789),74);
        frame("09 Signal shelter",P(267,9.43f,-2938),P(380,29,-2901),78);
        frame("10 Fire",FP(-.86f,-2.79f,1.62f),FP(-3.44f,1.08f,1.57f),75);
        frame("11 Shore",P(3210,766,-1820),P(1430,167,-232),56);
        frame("12 West side",P(255,68,-2742),P(452,34,-2933),77);
        frame("13 Crown",P(299.63f,113.29f,-1636),P(299.63f,113.29f,-1536),70);
        frame("14 Bow",P(900,1120,-4630),P(530,406,-1004),57);
        frame("15 Long side",P(4628,1579,-395),P(561,279,246),66);
        frame("16 Pans south",P(463.3f,988.71f,1436),P(463.3f,988.71f,1336),70);
        frame("17 Orbital",P(-3600,4200,8145),P(500,310,0),52);
        frame("18 North intake",P(1439.59f,70.12f,2802),P(1339.59f,70.12f,2702),70);
        frame("19 Yard",P(530,145,-3793),P(505,86,-2690),70);
        frame("20 Caisson",P(885,85,-2450),P(408,31,-2928),70);
        frame("21 Gutter",P(206.07f,26.62f,-3262),P(206.19f,25,-3259.47f),57);
        frame("22 Gale",Shore(569,8,1.63f),Shore(690,1,8),69);
        frame("23 Stair foot",Shore(-2588,9,1.63f),Mouth(1,149,8),68);
        frame("24 Sea plates",Shore(1725,12.74f,1.62f),Shore(1728,14.08f),60);
        frame("25 Lockwater",P(87,3.07f,50),P(87,2,68),74);
        frame("26 Pans",P(461,994.62f,1482),P(458,992,1516),68);
    }
    [MenuItem("Tools/Nightjar/Inspect Horizon")]
    static void HorizonCapture(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=HorizonScene||EditorApplication.isPlayingOrWillChangePlaymode||scene.isDirty)throw new Exception("Open saved Horizon");
        var shader=Shader.Find("Hidden/Nightjar/Horizon recorder");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Missing recorder shader");
        var groups=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<LODGroup>(true)).ToArray();
        if(groups.Length==0)throw new Exception("No distance groups");
        void Force(int index){ foreach(var g in groups)g.ForceLOD(index); }
        var main=GameObject.Find("Main Camera").GetComponent<Camera>();
        var cam=new GameObject("Horizon review",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(main);cam.enabled=false;
        cam.nearClipPlane=.055f;cam.farClipPlane=18000;
        var previous=RenderTexture.active;
        const int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var photo=new Texture2D(w,h,TextureFormat.RGB24,false);
        var report=new List<string>{"view\tmeanRGB8\tmaxRGB8\tpixels over 12\tpixels\tcontrol mean"};
        var details=new List<string>{"view\thigh triangles\tauto triangles\tsaved\tpercent\thigh filters\tauto filters\tfull groups\tdistant groups\tvanished groups\tduplicate groups\tchanged singles"};
        void View(Vector3 eye,Vector3 target,float angle,RenderTexture buffer){
            cam.targetTexture=buffer;cam.aspect=16f/9;cam.fieldOfView=angle;
            cam.transform.position=eye;cam.transform.LookAt(target);
        }
        Color32[] Pic(string file){
            cam.Render();RenderTexture.active=rt;
            photo.ReadPixels(new Rect(0,0,w,h),0,0);photo.Apply();
            if(file!=null)File.WriteAllBytes(HorizonOut+"/"+file+".jpg",photo.EncodeToJPG(95));
            return photo.GetPixels32();
        }
        void Compare(string name,Vector3 eye,Vector3 target,float angle){
            View(eye,target,angle,rt);Force(0);
            var a=Pic(name+" original");var control=Pic(null);
            Force(-1);var b=Pic(name);
            long sum=0,time=0;int peak=0,changed=0;
            for(int i=0;i<a.Length;i++){
                int r=Abs(a[i].r-b[i].r),g=Abs(a[i].g-b[i].g),bl=Abs(a[i].b-b[i].b);
                int d=Max(r,Max(g,bl));peak=Max(peak,d);if(d>12)changed++;
                sum+=r+g+bl;time+=Abs(a[i].r-control[i].r)+Abs(a[i].g-control[i].g)+Abs(a[i].b-control[i].b);
            }
            report.Add($"{name}\t{sum/(3.0*a.Length):F6}\t{peak}\t{changed}\t{a.Length}\t{time/(3.0*a.Length):F6}");
        }
        try{
            HorizonViews(Compare);
            File.WriteAllLines(HorizonOut+"/Pixels.tsv",report);
            HorizonCounts(scene,groups,cam,shader,details,View,Force);
            File.WriteAllLines(HorizonOut+"/Submitted.tsv",details);
            File.WriteAllText(HorizonOut+"/Images.txt",$"{report.Count-1} paired renders. {details.Count-1} selection checks. Bias {QualitySettings.lodBias}.\n"+details[1]);
        }finally{
            Force(-1);RenderTexture.active=previous;cam.targetTexture=null;
            RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(photo);Object.DestroyImmediate(cam.gameObject);
        }
    }
    static void HorizonCounts(Scene s,LODGroup[] groups,Camera cam,Shader shader,List<string> results,
        Action<Vector3,Vector3,float,RenderTexture> view,Action<int> force,
        Action<Action<string,Vector3,Vector3,float>> cameras=null,Action<string,MeshRenderer[]> selected=null){
        var renderers=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))
            .Where(r=>r.TryGetComponent(out MeshFilter f)&&f.sharedMesh&&(selected!=null||f.sharedMesh.subMeshCount==1)&&Enumerable.Range(0,f.sharedMesh.subMeshCount).All(i=>f.sharedMesh.GetTopology(i)==MeshTopology.Triangles)).ToArray();
        if(renderers.Length>=128*64)throw new Exception("Recorder too small");
        var slot=new Dictionary<Renderer,int>();
        var restore=new Dictionary<MeshRenderer,MaterialPropertyBlock>();
        var counts=new int[renderers.Length+1];
        var targetRT=RenderTexture.GetTemporary(128,128,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear,1);
        var tex=new Texture2D(128,128,TextureFormat.RGBA32,false,true);
        var active=RenderTexture.active;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
        cam.allowMSAA=false;cam.allowHDR=false;
        HashSet<int> Read(){
            cam.RenderWithShader(shader,"");
            RenderTexture.active=targetRT;tex.ReadPixels(new Rect(0,0,128,128),0,0);
            tex.Apply();var data=tex.GetPixels32();
            var ids=new HashSet<int>();
            for(int i=0;i<data.Length;i++)if(data[i].r>200)ids.Add(i);
            // Direct3D texture targets can use the opposite vertical origin. Reserve the upper half.
            if(ids.Count>0&&ids.Min()>=8192)ids=new HashSet<int>(ids.Select(i=>i^(127<<7)));
            if(ids.Count==0||ids.Contains(0)||ids.Max()>renderers.Length)throw new Exception("Bad recorder readback "+ids.Count+" ids, peak "+ids.DefaultIfEmpty().Max());
            return ids;
        }
        try{
            var block=new MaterialPropertyBlock();
            for(int i=0;i<renderers.Length;i++){
                var r=renderers[i];slot.Add(r,i+1);counts[i+1]=ReachCount(r.GetComponent<MeshFilter>().sharedMesh);
                var original=new MaterialPropertyBlock();r.GetPropertyBlock(original);restore.Add(r,original.isEmpty?null:original);
                r.GetPropertyBlock(block);block.SetFloat("_SurveyIndex",i+1);r.SetPropertyBlock(block);
            }
            var pairs=groups.Select(g=>g.GetLODs().Select(l=>slot[l.renderers.Single()]).ToArray()).ToArray();
            var every=new HashSet<int>(pairs.SelectMany(p=>p));
            void Check(string name,Vector3 eye,Vector3 at,float fov){
                view(eye,at,fov,targetRT);
                force(0);var before=Read();
                force(-1);var after=Read();
                selected?.Invoke(name,after.Select(i=>renderers[i-1]).ToArray());
                int missing=0,dupes=0,high=0,low=0;
                foreach(var pair in pairs){
                    if(before.Contains(pair[1]))throw new Exception("Forced high was ignored "+name);
                    bool a=after.Contains(pair[0]),b=after.Contains(pair[1]);
                    if(a&&b)dupes++;
                    if(!a&&!b&&before.Contains(pair[0]))missing++;
                    if(a)high++;if(b)low++;
                }
                int delta=before.Except(after).Concat(after.Except(before)).Count(i=>!every.Contains(i));
                int src=before.Sum(i=>counts[i]),dst=after.Sum(i=>counts[i]);
                results.Add($"{name}\t{src}\t{dst}\t{src-dst}\t{100.0*(src-dst)/src:F2}\t{before.Count}\t{after.Count}\t{high}\t{low}\t{missing}\t{dupes}\t{delta}");
            }
            if(cameras==null)HorizonViews(Check);else cameras(Check);
        }finally{
            foreach(var item in restore)item.Key.SetPropertyBlock(item.Value);
            force(-1);RenderTexture.active=active;cam.targetTexture=null;RenderTexture.ReleaseTemporary(targetRT);Object.DestroyImmediate(tex);
        }
    }
 }
}
