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

    static void WkClean(){
        var s=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||s.isDirty||SceneManager.sceneCount!=1)throw new Exception("Finish the open test or save edits");
    }
    [MenuItem("Tools/Nightjar/Return to quay")]
    static void WkReturn(){
        WkClean();if(SceneManager.GetActiveScene().path==WkScene)EditorSceneManager.OpenScene(QuScene);
    }
    [MenuItem("Tools/Nightjar/Build wicks")]
    static void WkBuild(){
        WkClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=NkScene&&s.path!=WkScene)throw new Exception("Open Trials, Needle or Wicks");
        if(!AssetDatabase.IsValidFolder(WkDir))AssetDatabase.CreateFolder(Dir,"Wicks");
        Directory.CreateDirectory(WkOut);
        if(!File.Exists(WkScene)&&!AssetDatabase.CopyAsset(NkScene,WkScene))throw new Exception("Needle copy");
        if(s.path!=WkScene)s=EditorSceneManager.OpenScene(WkScene);
        var k=new Keelhouse();k.WkSurvey();
        var old=GameObject.Find("/"+WkName);
        if(old){
            File.Copy(WkScene,"Library/NightjarReview/Wicks "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }else k.WkViews("Before");
        k.root=new GameObject(WkName).transform;k.srCoat=AssetDatabase.LoadAssetAtPath<Material>(MatDir+"/Indigo.mat");
        if(!k.srCoat)throw new Exception("Mat surface");
        k.WkBeds();
        var baseRoot=k.root;
        for(int i=0;i<6;i++){
            k.root=new GameObject(wkNames[i]).transform;k.root.SetParent(baseRoot,false);
            var original=k.srCoat;string path=WkDir+"/Floor "+i+".mat";
            var local=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!local){local=new Material(original){name="Wick "+wkNames[i]};AssetDatabase.CreateAsset(local,path);}
            k.srCoat=local;k.WkFloor(i);
            var p=k.WkPoint(i,wkLen[i]*.5f,3.7f,wkDepth[i]*.5f);
            float u=16-p.x-.42f*p.y,v=10-p.z-.295f*p.y;
            var field=k.SunField(WkDir+"/Awning "+i+".asset",768,512,u,v,32,20,-4,32,Vector2.right);
            local.SetVector("_SunBounds",new Vector4(u,v,32,20));local.SetFloat("_SunHeight",32);
            local.SetVector("_SunAxis",new Vector4(1,0,32,0));local.SetTexture("_Field",field);
            EditorUtility.SetDirty(local);k.srCoat=original;
        }
        k.root=baseRoot;
        var rows=k.wkLines.Concat(k.routes.Select(r=>r.Item1+"\t"+string.Join("\t",r.Item2.Select(v=>v.ToString("F4"))))).ToArray();
        File.WriteAllLines(WkOut+"/Paths.tsv",rows);
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Wicks");
        WkCheck();
    }
    [MenuItem("Tools/Nightjar/Check wicks")]
    static void WkCheck(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=WkScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Wicks");
        Physics.SyncTransforms();
        var k=new Keelhouse{root=GameObject.Find("/"+WkName).transform};k.WkSurvey();
        var filters=k.root.GetComponentsInChildren<MeshFilter>();var meshes=filters.Select(f=>f.sharedMesh).Distinct().ToArray();
        var summary=new List<string>();
        foreach(var f in filters)if(!f.sharedMesh||!f.GetComponent<Renderer>().sharedMaterial||ShaderUtil.ShaderHasError(f.GetComponent<Renderer>().sharedMaterial.shader))throw new Exception(f.name);
        foreach(var m in meshes)summary.Add($"{m.name}\t{ReachCount(m)}\t{filters.Count(f=>f.sharedMesh==m)}\t{AssetDatabase.GetAssetPath(m)}");
        File.WriteAllLines(WkOut+"/Meshes.tsv",summary);
        k.WkTest();k.WkViews("After");
        Debug.Log("Wick fields "+filters.Length+" renderers, "+meshes.Length+" unique meshes.");
    }
    void WkTest(string folder=WkOut){
        var test=new List<string>();float total=0;
        var rows=File.ReadAllLines(folder+"/Paths.tsv");
        foreach(var row in rows){
            var fields=row.Split('\t');
            var path=fields.Skip(1).Select(t=>{var a=t.Trim('(',')').Split(',').Select(x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();return P(a[0],a[1],a[2]);}).ToArray();
            for(int i=1;i<path.Length;i++)if(!fields[0].Contains("sea recovery"))total+=Vector3.Distance(path[i-1],path[i]);
            foreach(var h in new[]{1.13f,1.85f})foreach(var direction in new[]{"reverse","forward"}){
                Array.Reverse(path);
                var o=new GameObject("Walk probe"){hideFlags=HideFlags.HideAndDontSave};
                o.transform.position=path[0]+Y*.32f;
                try{
                    var cc=o.AddComponent<CharacterController>();cc.height=h;cc.center=Y*h*.5f;cc.radius=h<1.4f?.225f:.33f;
                    cc.skinWidth=.025f;cc.stepOffset=.28f;cc.minMoveDistance=0;cc.slopeLimit=40;Physics.SyncTransforms();
                    for(int j=0;j<13;j++)cc.Move(-Y*.062f);
                    bool ok=true;var goal=path[0];
                    for(int i=1;i<path.Length&&ok;i++){
                        int n=CeilToInt((path[i]-path[i-1]).magnitude/.16f);
                        for(int j=1;j<=n;j++){
                            goal=Vector3.Lerp(path[i-1],path[i],j/(float)n);
                            cc.Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(goal-o.transform.position,Y),.196f));cc.Move(-Y*.12f);
                            if(Vector3.Distance(goal,o.transform.position)>.24f){ok=false;break;}
                        }
                    }
                    test.Add($"{fields[0]} {h} {direction} actual {o.transform.position:F3} target {goal:F3} {(ok?"PASS":"FAIL")}");
                }finally{Object.DestroyImmediate(o);}
            }
        }

        File.WriteAllLines(folder+"/Treads.txt",test);
    }
    void WkViews(string suffix){
        HazePhotos(suffix,WkOut,shot=>{
            shot("01 High walk",P(769,43.65f,919),P(639,9,1020),72);
            shot("02 All six",P(696,172,1445),P(654,6,1096),69);
            shot("03 Over the fall",P(632,25,1144),P(641,11,1008),62);
            shot("04 Low",P(644,11.64f,1044),P(603,11,1072),68);
            var q=FlNode(1,.42f,1);
            shot("05 The sill",q+P(8,1.31f,14),q-Y*.8f,63);
            shot("06 Sea landing",FlNode(5,.5f,1)+P(7,-1,20),FlNode(5,.5f,1),72);
            for(int i=0;i<6;i++){
                Vector3 V(float x,float y,float z)=>WkPoint(i,x,y,z);
                string name=wkNames[i];float w=wkLen[i],d=wkDepth[i];
                shot((7+3*i).ToString("00")+" "+name+" approach",V(-3.04f,1.61f,.85f),V(.4f*w,1.76f,d*.46f),68);
                shot((8+3*i).ToString("00")+" "+name+" bench",V(w*.34f,1.53f,1.36f),V(w*.43f,1.19f,i==0?3f:3.4f),63);
                shot((9+3*i).ToString("00")+" "+name+" side",V(w+5.61f,6.45f,-9),V(.48f*w,1.57f,d*.42f),61);
            }
        },24);
        if(suffix=="After"){
            HazePhotos("Details",WkOut,shot=>{
                shot("01 Counterweight",WkPoint(5,13.01f,1.47f,2.51f),WkPoint(5,13.56f,1.22f,3.23f),57);
                shot("02 Cup",WkPoint(5,16.67f,1.24f,6.07f),WkPoint(5,16.71f,.71f,7.17f),59);
                shot("03 Reels",WkPoint(3,6.26f,1.61f,1.27f),WkPoint(3,4.17f,1.36f,4.47f),69);
                shot("04 To the lamps",WkPoint(5,19,1.58f,8.57f),WkPoint(5,9.73f,1.56f,4.47f),72);
            },4);
        }
    }

 }
}
