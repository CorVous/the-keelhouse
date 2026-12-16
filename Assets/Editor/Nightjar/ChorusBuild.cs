using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UdonSharpEditor;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    partial void Install(int i);
    [MenuItem("Tools/Nightjar/Save chorus snapshot")]
    static void SaveChoir(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=ChoirScene||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(ChoirRoot)||!scene.isDirty)return;
        Directory.CreateDirectory("Backups/Chorus");
        File.Copy(ChoirScene,"Backups/Chorus/Chorus-"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(scene);
    }
    [MenuItem("Tools/Nightjar/Build chorus")]
    static void MakeChorus(){
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||scene.isDirty||
            (scene.path!=RailScene&&scene.path!=ChoirScene))throw new Exception("Open the saved Transit or Chorus scene.");
        Directory.CreateDirectory(ChoirOut);
        if(!File.Exists(ChoirScene)&&!AssetDatabase.CopyAsset(RailScene,ChoirScene))throw new Exception("Copy failed");
        if(scene.path!=ChoirScene)scene=EditorSceneManager.OpenScene(ChoirScene,OpenSceneMode.Single);
        var old=GameObject.Find(ChoirRoot);
        if(old){
            var top=old.transform.Find("Swing joint/"+Tongue);
            if(top)top.SetParent(GameObject.Find(VoiceRoot).transform,true);
            Object.DestroyImmediate(old);
        }
        Physics.SyncTransforms();
        var group=new GameObject(ChoirRoot).transform;
        var k=new Keelhouse{root=group};
        var ds=Passages();k.OpenDucts(ds);
        k.root=ChildAt(group,"Service connections",Vector3.zero);
        foreach(var d in ds)k.PassageTo(d);
        for(int i=1;i<=10;i++){
            k.root=ChildAt(group,calls[i],Vector3.zero);
            k.Stage(i,ds);k.Install(i);
        }
        k.root=group;
        k.Concert(UdonSharpUndo.AddComponent<KeelChorus>(group.gameObject));
        Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("Cannot save Chorus");
        k.CheckChorus(ds);
    }
    void CheckChorus(Duct[] ducts){
        var records=new List<string>();
        var roads=new Keelhouse();roads.Paths(true);
        var ring=Enumerable.Range(0,73).Select(i=>Round(i*PI/36,33,6)).ToArray();
        routes.Add(("Listening circle",ring));
        routes.Add(("Instrument chest",new[]{V(33,6,0),V(31.39f,6,0)}));
        routes.Add(("North to windway",new[]{Round(0,33,6),Round(.23f,33,6),Round(.49f,33,6),ducts[0].a}));
        var links=ducts.Where(d=>d.to<0).ToArray();
        foreach(var d in links)routes.Add((d.title+" road",new[]{d.At(d.length-4),d.b,d.road,d.road+X*5}));
        foreach(var path in routes.Concat(roads.routes)){
            var ps=path.Item2;var f=Walk(ps);var b=Walk(ps.Reverse().ToArray());
            float total=0;for(int i=1;i<ps.Length;i++)total+=Vector3.Distance(ps[i],ps[i-1]);
            records.Add($"{path.Item1} {total:F1} m outward {f} back {b}");
            if(f=="pass"&&b=="pass")continue;
            var names=new HashSet<string>();
            for(int j=1;j<ps.Length;j++){
                int n=CeilToInt(Vector3.Distance(ps[j],ps[j-1])/.15f);
                for(int i=0;i<n;i++){
                    var p=Vector3.Lerp(ps[j-1],ps[j],i/(float)n);
                    foreach(var col in Physics.OverlapCapsule(p+Y*.51f,p+Y*1.53f,.336f,~0,QueryTriggerInteraction.Ignore))
                        if(names.Add(col.name))records.Add("  "+p+" "+col.name);
                }
            }
        }
        var parts=root.GetComponentsInChildren<MeshFilter>();
        records.Add(parts.Length+" parts, "+parts.Sum(p=>p.sharedMesh.triangles.Length/3)+" triangles.");
        File.WriteAllLines(ChoirOut+"/Walks.txt",records);
        records.Clear();
        foreach(var rail in Lines())Clearance(rail,records);
        File.WriteAllLines(ChoirOut+"/Rail.txt",records);
    }
    [MenuItem("Tools/Nightjar/Photograph chorus")]
    static void ShowPipes(){
        if(SceneManager.GetActiveScene().path!=ChoirScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var cam=new GameObject("Bore witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=67){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.045f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(ChoirOut+"/"+name+".jpg",image.EncodeToJPG(93));
        }
        try{
            var ds=Passages();
            Shot("01 Cabinet",V(31.71f,7.61f,.11f),V(30.2f,7.55f,0),68);
            Shot("02 Portal",ds[0].a+Y*1.61f,ds[0].At(48)+Y*2,73);
            Shot("03 Vault",ds[0].At(29)+Y*1.64f,ds[0].At(65)+Y*2,81);
            Shot("04 Weir",ds[11].At(331)+Y*1.66f,ds[11].b,65);
            for(int i=1;i<=10;i++){
                var c=Well(i);var q=Pier(i);var d=ds[i-1];
                Shot((i+4).ToString("00")+" "+calls[i],d.At(d.length-32)+Y*1.64f,c+Y*6,76);
                Shot((i+14).ToString("00")+" "+calls[i]+" side",c+Y*1.64f-Balcony(i)*3,q+Y*5,76);
                Shot((i+24).ToString("00")+" "+calls[i]+" stop",q+Y*1.6f-Balcony(i)*2,q+Balcony(i)*4+Y*2,72);
                var right=Vector3.Cross(Y,Balcony(i));
                Shot((i+34).ToString("00")+" "+calls[i]+" table",q+Y*1.65f+Balcony(i)*1.72f+right*2.44f,q+Y*1.42f+Balcony(i)*1.87f+right*3.87f,65);
                Shot((i+44).ToString("00")+" "+calls[i]+" height",q+Y*1.65f,c+Y*16,78);
                if(i==3||i==4||i==7||i==9){
                    var p=c+Balcony(i)*(i==3?5:i==4?17:i==7?26:0)-right*(i==3?26:i==4?38:i==7?26:24);
                    p+=Y*(i==3?-10.2f:i==4?12:i==7?9:8);
                    Shot((i+54).ToString("00")+" "+calls[i]+" perch",p+Y*1.62f,p-Balcony(i)*4.95f+Y*1.56f,88);
                }
            }
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
