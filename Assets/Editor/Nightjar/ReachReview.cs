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
    static void ReachViews(Action<string,Vector3,Vector3,float> frame){
        HorizonViews(frame);
        frame("27 Lemon house",LCit(-.67f,-19.81f,1.57f),LCit(3,-10.45f,2.37f),62);
        frame("28 Under the trees",LCit(-.28f,-20.43f,1.46f),LCit(5.33f,-12.22f,2.56f),78);
        frame("29 Mirror",LCit(14.26f,4,1.63f),LCit(69,38,23),66);
        frame("30 West from dial",LCit(63,4,1.69f),LCit(2,1,2.1f),44);
        frame("31 Grafting bench",LCit(15.95f,34.416f,-6.89f),LCit(15.93f,33.4f,-7.22f),44);
        frame("32 Orchard arch",SunRoad+Y*1.6f-X*2,LCit(20,16,15),56);
        frame("33 Crown to Slings",P(205.38f,90.79f,-1676),SunRoad+Y*1.6f,70);
        frame("34 Slings south",P(206.2f,18.96f,-219),SunRoad+Y*1.6f,70);
        frame("35 Lockwater west",P(209.8f,13.32f,56),P(-240,14,56),70);
        frame("36 Lockwater south",P(209.8f,13.32f,56),SunRoad+Y*1.6f,70);
        frame("37 Upper approach",LCit(-12,-24,79.6f),LCit(10,0,2),69);
        frame("38 Down the bridge",Vector3.Lerp(SunRoad,LCit(82,4),.78f)+Y*1.6f,LCit(0,4,1.6f),65);
        frame("39 Frame detail",LCit(69,4,1.59f),LCit(69,38,28),84);
        frame("40 Across to the trees",Vector3.Lerp(SunRoad,LCit(82,4),.3f)+Y*1.6f,LCit(0,4,1.6f),68);
        frame("41 Lower shell",GaugePt(34,49,15),GaugePt(28,54,15),68);
        frame("42 Lip of the organ",Well(5)+P(390,1090,-630),Well(5)+Y*920,65);
    }
    static void ReachCapture(Scene scene,bool baseline){
        string dir=ReachOut+(baseline?"/Before":"/After");
        const string raw="Library/NightjarReview/Reach/";
        Directory.CreateDirectory(dir);Directory.CreateDirectory(raw);
        var shader=Shader.Find("Hidden/Nightjar/Horizon recorder");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Recorder shader");
        var groups=ReachGroups(scene).ToArray();
        var main=GameObject.Find("Main Camera").GetComponent<Camera>();
        var cam=new GameObject("Reach review",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(main);cam.enabled=false;
        cam.nearClipPlane=.055f;cam.farClipPlane=18000;
        const int w=1440,h=810;
        var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var photo=new Texture2D(w,h,TextureFormat.RGB24,false);
        var report=new List<string>{"view\tmeanRGB8\tmaxRGB8\tpixels over 12\tpixels\tcontrol mean"};
        var details=new List<string>{"view\thigh triangles\tauto triangles\tsaved\tpercent\thigh filters\tauto filters\tfull groups\tdistant groups\tvanished groups\tduplicate groups\tchanged singles"};
        var regions=new List<string>{"view\troot\ttriangles\tfilters"};
        void Force(int index){foreach(var g in groups)g.ForceLOD(index);}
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
        void Selected(string name,MeshRenderer[] seen){
            foreach(var g in seen.GroupBy(r=>r.transform.root.name))
                regions.Add($"{name}\t{g.Key}\t{g.Sum(r=>ReachCount(r.GetComponent<MeshFilter>().sharedMesh))}\t{g.Count()}");
        }
        try{
            Force(-1);ReachViews(Compare);
            if(!baseline)File.WriteAllLines(ReachOut+"/Pixels.tsv",report);
            HorizonCounts(scene,groups,cam,shader,details,View,Force,ReachViews,Selected);
            File.WriteAllLines(dir+"/Regions.tsv",regions);
            File.WriteAllLines(ReachOut+(baseline?"/Baseline.tsv":"/Submitted.tsv"),details);
        }finally{
            Force(-1);RenderTexture.active=active;cam.targetTexture=null;
            RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(photo);Object.DestroyImmediate(cam.gameObject);
        }
    }
 }
}
