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

    [MenuItem("Tools/Nightjar/Build needle")]
    static void NkBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=HazeScene&&s.path!=NkScene))throw new Exception("Open the saved Air or Needle scene");
        if(s.path==HazeScene){
            if(File.Exists(NkScene)||!AssetDatabase.CopyAsset(HazeScene,NkScene))throw new Exception("Check the Needle copy");
            s=EditorSceneManager.OpenScene(NkScene,OpenSceneMode.Single);
        }else File.Copy(NkScene,"Library/NightjarReview/Bridge "+DateTime.UtcNow.Ticks+".unity");
        if(!AssetDatabase.IsValidFolder(NkDir))AssetDatabase.CreateFolder(Dir,"Needle");
        Material NkCopy(Material source,string name){
            if(!source||ShaderUtil.ShaderHasError(source.shader))throw new Exception("Check "+name);
            string path=NkDir+"/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(source){name=name};AssetDatabase.CreateAsset(m,path);}
            return m;
        }
        var deck=GameObject.Find(Root+"/11  Walking network").GetComponent<MeshRenderer>();
        var road=NkCopy(deck.sharedMaterial,"Promenade");
        var ironwork=NkCopy(AssetDatabase.LoadAssetAtPath<Material>(LcDir+"/The Exchange.mat"),"The Needle");
        if(!road.HasProperty("_SpanBox")||!ironwork.HasProperty("_SunAxis"))throw new Exception("Check bridge uniforms "+road.shader.name);
        var old=GameObject.Find("/"+NkName);if(old)Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(NkName).transform,srCoat=ironwork};
        if(Abs(nkP[7]-524.961f)>.01f||Abs(nkP[10]-778.084f)>.01f)throw new Exception("Check bridge bearings");
        k.NkIron();k.NkEdges();k.NkGallery();k.NkDetails();
        var axis=new Vector2(692,460).normalized;
        var field=k.SunField(NkDir+"/Ribs.asset",4096,768,-236,72,912,124,-4,104,axis);
        var a=new Vector4(axis.x,axis.y,104,0);var b=new Vector4(-236,72,912,124);
        ironwork.SetVector("_SunBounds",b);ironwork.SetVector("_SunAxis",a);ironwork.SetFloat("_SunHeight",104);ironwork.SetTexture("_Field",field);
        road.SetVector("_SpanBox",b);road.SetVector("_SpanAxis",a);road.SetTexture("_SpanSun",field);
        deck.sharedMaterial=road;EditorUtility.SetDirty(road);EditorUtility.SetDirty(ironwork);
        File.WriteAllLines(NkOut+"/Paths.tsv",k.routes.Select(r=>r.Item1+"\t"+string.Join("\t",r.Item2.Select(v=>v.ToString("F4")))));
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Bridge save");
        NkCheck();
    }
    [MenuItem("Tools/Nightjar/Check needle")]
    static void NkCheck(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=NkScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Physics.SyncTransforms();CheckReachModels(s);
        new Keelhouse().LcTest(NkOut,NkName);
        var frames=GameObject.Find("/"+NkName).GetComponentsInChildren<MeshFilter>();
        var test=new List<string>();
        foreach(var f in frames){
            var m=f.sharedMesh;
            var uv=new List<Vector4>();m.GetUVs(3,uv);
            if(!m||uv.Count!=m.vertexCount||ShaderUtil.ShaderHasError(f.GetComponent<MeshRenderer>().sharedMaterial.shader))
                throw new Exception(f.name);
        }
        foreach(float d in new[]{-3.8f,-1.5f,0,1.5f,3.8f}){
            for(float t=38;t<nkEnd-26;t+=.5f){
                var p=Nk(t,d);
                foreach(var c in Physics.OverlapCapsule(p+Y*.51f,p+Y*2.51f,.34f,~0,QueryTriggerInteraction.Ignore))
                    if(c.transform.root.name==NkName)test.Add(t+" "+d+" "+c.name);
            }
        }
        File.WriteAllLines(NkOut+"/Clearance.txt",new[]{"Five lines sampled at 0.5 m intervals. New obstacles above 0.17 m and below 2.85 m = "+test.Count}.Concat(test));
        var obstructions=new List<string>();
        var probes=new GameObject("Needle clearance"){hideFlags=HideFlags.HideAndDontSave};
        try{
            foreach(var f in frames.Where(f=>!f.GetComponent<MeshCollider>())){
                var c=probes.AddComponent<MeshCollider>();c.sharedMesh=f.sharedMesh;
                if(f.transform.position!=Vector3.zero||f.transform.rotation!=Quaternion.identity)throw new Exception("Local frame "+f.name);
            }
            Physics.SyncTransforms();
            foreach(var line in File.ReadAllLines(NkOut+"/Paths.tsv")){
                var parts=line.Split('\t');
                var points=parts.Skip(1).Select(p=>p.Trim('(',')').Split(',').Select(x=>float.Parse(x)).ToArray()).Select(g=>P(g[0],g[1],g[2])).ToArray();
                for(int i=1;i<points.Length;i++){
                    int n=CeilToInt(Vector3.Distance(points[i-1],points[i])/.31f);
                    for(int j=0;j<=n;j++){
                        var p=Vector3.Lerp(points[i-1],points[i],j/(float)n);
                        foreach(var obj in Physics.OverlapCapsule(p+Y*.47f,p+Y*1.84f,.31f,~0,QueryTriggerInteraction.Ignore))
                            if(obj.transform.root.name==NkName||obj.gameObject==probes)obstructions.Add($"{parts[0]} {p:F2} {(obj is MeshCollider mc?mc.sharedMesh.name:obj.name)}");
                    }
                }
            }
        }finally{Object.DestroyImmediate(probes);}
        File.WriteAllLines(NkOut+"/Overhead.txt",new[]{"Walks checked including visual meshes. Upper reach 2.15 m. Intersections = "+obstructions.Count}.Concat(obstructions));
        NkPhotos("After");
        HazePhotos("After",NkOut,shot=>{
            Vector3 P1(float s,float x,float h)=>NkLow(s,x,h);
            shot("19 Down",Nk(nkWest,3.27f,1.62f),Nk(nkWest,nkSide,1.2f),78);
            shot("20 Ramp",Nk(nkWest+7,nkSide,.97f),P1(468,nkSide,2.3f),69);
            shot("21 Porch",P1(514,nkSide,1.62f),P1(526,17,1.4f),72);
            shot("22 Movement",P1(nkP[7]-2.68f,16.06f,1.58f),P1(nkP[7]-2.68f,17.85f,1.46f),69);
            shot("23 Pins",P1(nkP[7]+.89f,15.88f,1.43f),P1(nkP[7]+1.94f,17.02f,1.14f),63);
            shot("24 Underpass",P1(nkPass,nkSide,1.61f),P1(nkPass,-6,2.16f),68);
            shot("25 On the way",P1(585,-nkSide,1.6f),P1(608,-16,1.67f),69);
            shot("26 Break",P1(605,-15.53f,1.6f),P1(610,-18.04f,1.49f),72);
            shot("27 Two cups",P1(608.58f,-16.93f,1.17f),P1(609.4f,-18,.89f),61);
            shot("28 Rainward",P1(607.12f,-17.94f,1.12f),P1(604.17f,-61,-4.7f),74);
            shot("29 Return",Nk(nkEast-11,-nkSide,.47f),Nk(nkEast,-nkSide,2.22f),68);
            shot("30 From below",P1(497,39,-12),P1(526,15,4),68);
        },12);
    }
 }
}
