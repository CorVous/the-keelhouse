using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    partial void Spindle();
    [MenuItem("Tools/Nightjar/Save upper snapshot")]
    static void HighSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LiftScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(LiftRoot))return;
        Directory.CreateDirectory("Backups/HighWater");
        File.Copy(LiftScene,"Backups/HighWater/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Build upper works")]
    static void BuildLifts(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=ChoirScene&&s.path!=LiftScene))
            throw new Exception("Open only the saved Chorus or High Water scene.");
        if(!File.Exists(LiftScene)&&!AssetDatabase.CopyAsset(ChoirScene,LiftScene))throw new Exception("Cannot copy scene");
        if(s.path!=LiftScene)s=EditorSceneManager.OpenScene(LiftScene,OpenSceneMode.Single);
        var prior=GameObject.Find(LiftRoot);if(prior)Object.DestroyImmediate(prior);
        var group=new GameObject(LiftRoot).transform;
        var k=new Keelhouse{root=group};
        k.HighCuts();k.CageMeshes();
        for(int i=0;i<11;i++){
            k.root=ChildAt(group,calls[i],Vector3.zero);k.LiftMachine(i);
            for(int j=0;j<3;j++)k.LiftDock(i,j);
            k.HighHub(i,false);k.HighHub(i,true);
            if(i<10)k.Crossing(i);
        }
        k.root=ChildAt(group,"Spindle",Vector3.zero);k.Spindle();
        k.root=group;Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.HighCheck();
    }
    void HighCheck(){
        var log=new List<string>();
        var roads=new Keelhouse();roads.Paths(true);
        var ducts=Passages();
        foreach(var d in ducts)routes.Add(("Old "+d.title,new[]{d.from==0?d.a:Well(d.from),d.a,d.b,d.to<0?d.road:Well(d.to)}));
        routes.Add(("Listening circle",Enumerable.Range(0,73).Select(j=>Round(j*PI/36,33,6)).ToArray()));
        for(int i=1;i<=10;i++)routes.Add((calls[i]+" lower deck",new[]{Well(i),Pier(i)}));
        foreach(var r in routes.Concat(roads.routes)){
            var p=r.Item2;string f=Walk(p),b=Walk(p.Reverse().ToArray());
            float len=0;for(int j=1;j<p.Length;j++)len+=Vector3.Distance(p[j-1],p[j]);
            log.Add($"{r.Item1} {len:F1} m outward {f} return {b}");
            if(f=="pass"&&b=="pass")continue;
            var seen=new HashSet<string>();
            for(int j=1;j<p.Length;j++){
                int n=CeilToInt(Vector3.Distance(p[j-1],p[j])/.17f);
                for(int a=0;a<=n;a++){
                    var point=Vector3.Lerp(p[j-1],p[j],a/(float)n);
                    foreach(var hit in Physics.OverlapCapsule(point+.48f*Y,point+1.53f*Y,.332f,~0,QueryTriggerInteraction.Ignore))
                        if(seen.Add(hit.name))log.Add("   "+hit.name+" at "+point);
                }
            }
        }
        File.WriteAllLines(LiftOut+"/Tests.txt",log);log.Clear();
        for(int i=0;i<11;i++){
            var u=Ax(i);var v=Vector3.Cross(u,Y);var pos=Well(i)+u*axisRadius[i];
            foreach(int lane in sides){
                var names=new HashSet<string>();
                float h=Lip(i)-pos.y;
                var mid=pos+v*lane*2.08f+Y*(h*.5f+1.77f);
                foreach(var col in Physics.OverlapBox(mid,P(1.761f,h*.5f+2.11f,1.78f),Quaternion.LookRotation(v),~0,QueryTriggerInteraction.Ignore)){
                    if(col.name=="Tern car"||col.name=="Oyster car")continue;
                    names.Add(col.name);
                }
                log.Add($"{i+1} {lane} {h:F1} m hits {names.Count} "+string.Join(" ",names));
            }
        }
        File.WriteAllLines(LiftOut+"/Shafts.txt",log);log.Clear();
        foreach(var rail in Lines())Clearance(rail,log);
        File.WriteAllLines(LiftOut+"/Rail.txt",log);
        log.Clear();var fs=root.GetComponentsInChildren<MeshFilter>();
        foreach(var g in root.Find("Spindle").GetComponentsInChildren<MeshRenderer>()){
            var mat=g.sharedMaterial;
            if(!mat.mainTexture)continue;
            log.Add(g.name+" | "+mat.name+" | "+AssetDatabase.GetAssetPath(mat.mainTexture));
        }
        log.Add($"Upper level {fs.Length} pieces. {fs.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles at full detail.");
        File.WriteAllLines(LiftOut+"/Materials.txt",log);
    }
    partial void StreetViews(Action<string,Vector3,Vector3,float> shot);
    [MenuItem("Tools/Nightjar/Photograph upper works")]
    static void UpperPhotos(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=LiftScene)return;
        var cam=new GameObject("Lift witness",typeof(Camera)).GetComponent<Camera>();cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1440,h=810;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=70){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.055f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(LiftOut+"/"+name+".jpg",image.EncodeToJPG(94));
        }
        try{
            var a=Well(5)+Ax(5)*axisRadius[5];var u=Ax(5);
            Shot("01 At the lung",a-u*9+Y*1.64f,a+Y*2,77);
            Shot("02 Cage",a-u*3+Y*1.63f-2*Vector3.Cross(u,Y),a+Y*1.36f-2*Vector3.Cross(u,Y),83);
            Shot("03 Crossing",HalfWay(4)+Y*1.61f,HalfWay(5),67);
            Shot("04 Crown",LipCenter(5)+Y*1.62f,LipCenter(5)+u*43,74);
            Shot("05 Eastward",LipCenter(5)-u*67+Y*1.62f,Well(2)+Y*1111,83);
            Shot("06 Across the mouths",LipCenter(7)-Ax(7)*67+Y*1.62f,LipCenter(4),76);
            Shot("07 Throat",HalfWay(5)+Y*10,HalfWay(5)-X*46,74);
            Shot("08 Bellows route",Well(5)+Y*1.61f,a+Y*3,67);
            Shot("09 First voice",Well(0)+Ax(0)*33+Y*1.61f,Well(0)+Ax(0)*46+Y*2,71);
            var level=HalfWay(5)+u*axisRadius[5];
            Shot("38 Destinations",level-u*7+Y*1.62f,level+Y*2.12f,64);
            new Keelhouse().StreetViews(Shot);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
