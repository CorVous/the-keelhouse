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
    [MenuItem("Tools/Nightjar/Build Flow")]
    static void FlBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=HvScene&&s.path!=FlScene))throw new Exception("Saved Havens or Flow required");
        if(!AssetDatabase.IsValidFolder(FlDir))AssetDatabase.CreateFolder(Dir,"Flow");
        if(!File.Exists(FlScene)&&!AssetDatabase.CopyAsset(HvScene,FlScene))throw new Exception("Copy Havens");
        if(s.path!=FlScene)s=EditorSceneManager.OpenScene(FlScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+FlName);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,MatDir,FlDir,32);
        var k=new Keelhouse{root=new GameObject(FlName).transform,srCoat=AssetDatabase.LoadAssetAtPath<Material>(MatDir+"/Indigo.mat")};
        k.FlFeed();k.FlCanal();k.FlPaths();
        for(int i=0;i<6;i++)k.FlField(i);
        k.FlOutside();k.FlDrops();
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Flow");
        File.WriteAllLines(FlOut+"/Paths.tsv",k.routes.Select(r=>r.Item1+"\t"+string.Join("\t",r.Item2.Select(v=>v.ToString("F4")))));
        var baker=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Mochie.WaterMaps")).FirstOrDefault(t=>t!=null);
        baker?.GetMethod("BakeStale",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)?.Invoke(null,null);
        AssetDatabase.SaveAssets();
        EditorApplication.delayCall+=FlReview;
    }
    [MenuItem("Tools/Nightjar/Save Flow")]
    static void FlSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=FlScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(FlScene,"Library/NightjarReview/Flow "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Flow");
    }
    [MenuItem("Tools/Nightjar/Review Flow")]
    static void FlReview(){
        var s=SceneManager.GetActiveScene();if(s.path!=FlScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse();k.FlTest();
        var dir=FlOut+"/After";FlViews(dir);
        CaptureDistrict(dir,shot=>{
            shot("03 Outside bend",P(1471,38,780),P(1461,20,794),71);
            shot("15 Aqueduct",P(886,18,823),P(955,15,793),68);
            shot("16 Rain stairs",P(769,43.65f,919),P(639,9,1020),72);
            shot("17 Above the reed walk",P(696,172,1445),P(654,6,1096),69);
            shot("18 Plumes",P(912,68,916),P(664,9,893),62);
            var p=k.FlNode(2,.45f,.52f)+Z*8.98f;
            shot("19 Indigo",p+P(2,2.11f,6),p+P(-1,1.3f,0),67);
            shot("20 Sieves",p+P(-1.95f,1.26f,1.64f),p+P(-2.57f,.31f,0),55);
            var a=k.FlNode(1,.42f,1);
            shot("21 White water",a+P(8,1.31f,14),a-Y*.8f,63);
            shot("22 Landing",k.FlNode(5,.5f,1)+P(7,-1,20),k.FlNode(5,.5f,1),72);
            shot("23 Under the net",P(1306,19,781),P(1410,25,793),72);
            k.flNorth=true;
            shot("24 Two fans",P(530,293,4035),P(530,8,3452),68);
            shot("25 From the crest",P(592.8f,3.62f,3259),P(592,14,3360),64);
            shot("26 Cutwater",P(131,21,3400),P(106,20,3369),70);
            shot("27 Salt garden",P(350,47,3699),P(530,11,3494),65);
            shot("28 Wind",k.FlNode(3,.85f,.53f)+Z*8.98f+P(2,2,8),k.FlNode(3,.85f,.53f)+Z*8.98f+Y,65);
            shot("29 The outer step",k.FlNode(5,.5f,1)+P(8,-1,20),k.FlNode(5,.5f,1),66);
            shot("30 The intake",P(1090,76,3738),P(560,20,3390),68);
            shot("31 Brine veil",P(512,15.92f,3431),P(692,12,3468),70);
            k.flNorth=false;
            shot("32 Grass",P(644,11.64f,1044),P(603,11,1072),68);
            shot("33 From the foam",P(649,10,1008),P(623,12,980),64);
            shot("34 Neither shore",P(632,25,1144),P(641,11,1008),62);
            shot("35 Top gate",P(1454,17.31f,788),P(1461,18,794),70);
            shot("36 Spillway",P(983,15.4f,805),P(999,15.68f,799),61);
        });
    }
    void FlTest(){
        var test=new List<string>();float total=0;
        var rows=File.ReadAllLines(FlOut+"/Paths.tsv").ToList();
        foreach(bool outer in new[]{false,true}){
            flNorth=outer;
            var head=FlNode(5,.5f,1)+Z*3.78f;
            var toe=head+Z*20.22f-Y*(head.y+2.47f);
            var wet=Vector3.Lerp(toe,head,InverseLerp(toe.y,head.y,-1.21f));
            rows.Add((outer?"Salt":"Rain")+" sea recovery\t"+wet.ToString("F4")+"\t"+head.ToString("F4")+"\t"+(head-Z*1.81f).ToString("F4"));
        }
        flNorth=false;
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
        var surfaces=GameObject.Find("/"+FlName).GetComponentsInChildren<MeshFilter>();
        var stats=surfaces.Select(m=>$"{m.name} {ReachCount(m.sharedMesh)} {m.GetComponent<MeshRenderer>()?.sharedMaterial?.name}").ToList();
        stats.Add($"{total:F1}m routes {surfaces.Length} pieces {surfaces.Sum(m=>ReachCount(m.sharedMesh))} triangles including detail variants");
        File.WriteAllLines(FlOut+"/Meshes.txt",stats);File.WriteAllLines(FlOut+"/Treads.txt",test);
    }
 }
}
