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
    static Material LcFinish(string source,string name){
        var path=LcDir+"/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(AssetDatabase.LoadAssetAtPath<Material>(source));AssetDatabase.CreateAsset(m,path);}
        if(!m||!m.HasProperty("_SunBounds")||ShaderUtil.ShaderHasError(m.shader))throw new Exception("Check Lace shader "+source);
        m.SetVector("_SunBounds",new Vector4(154,-126,348,260));
        if(m.HasProperty("_SunBase"))m.SetFloat("_SunBase",-4);
        if(m.HasProperty("_SunHeight"))m.SetFloat("_SunHeight",48);
        EditorUtility.SetDirty(m);return m;
    }
    [MenuItem("Tools/Nightjar/Build Lace")]
    static void LcBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=FlScene&&s.path!=LcScene))throw new Exception("Saved Flow or Lace required");
        if(!AssetDatabase.IsValidFolder(LcDir))AssetDatabase.CreateFolder(Dir,"Lace");
        if(!File.Exists(LcScene)&&!AssetDatabase.CopyAsset(FlScene,LcScene))throw new Exception("Copy Flow");
        if(s.path!=LcScene)s=EditorSceneManager.OpenScene(LcScene,OpenSceneMode.Single);
        if(!Directory.Exists(MoOut+"/Before")&&GameObject.Find("/"+LcName))MoPhotos("Before");
        var old=GameObject.Find("/"+LcName);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,FlDir,LcDir,52);
        var k=new Keelhouse{root=new GameObject(LcName).transform,srCoat=LcFinish(MatDir+"/Indigo.mat","The Exchange"),shellCoat=LcFinish(BlDir+"/Pale bank.mat","Lining")};
        var homes=Enumerable.Range(0,36).Select(LcHome).ToArray();
        k.LcWays(homes);
        for(int i=0;i<homes.Length;i++)k.LcShell(homes[i],i);
        k.LcPorches(homes);k.LcCloth(homes);k.LcUpper(homes);k.LcHall();k.LcRooms(homes);k.LcBackwater(homes);k.LcMarket();k.MoBuild();
        var mask=k.SunField(LcDir+"/Cast.asset",3072,2304,154,-126,348,260,-4,48);
        k.srCoat.SetTexture("_Field",mask);k.shellCoat.SetTexture("_Roof",mask);EditorUtility.SetDirty(k.srCoat);EditorUtility.SetDirty(k.shellCoat);
        k.moCoat.SetTexture("_Roof",mask);EditorUtility.SetDirty(k.moCoat);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Lace");
        File.WriteAllLines(LcOut+"/Paths.tsv",k.routes.Select(r=>r.Item1+"\t"+string.Join("\t",r.Item2.Select(v=>v.ToString("F4")))));
        File.WriteAllLines(LcOut+"/Houses.txt",homes.Select(p=>p.ToString("F4")));
        var baker=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Mochie.WaterMaps")).FirstOrDefault(t=>t!=null);
        baker?.GetMethod("BakeStale",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)?.Invoke(null,null);
        AssetDatabase.SaveAssets();
        EditorApplication.delayCall+=LcReview;
    }
    [MenuItem("Tools/Nightjar/Save Lace")]
    static void LcSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LcScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(LcScene,"Library/NightjarReview/Lace "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Lace");
    }
    [MenuItem("Tools/Nightjar/Review Lace")]
    static void LcReview(){
        var s=SceneManager.GetActiveScene();if(s.path!=LcScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();var k=new Keelhouse();k.LcTest();
        MoPhotos("After");
        LcViews("After");
        CaptureDistrict(LcOut+"/After",shot=>{
            shot("13 Canal",P(9,5.16f,198),P(9,10.7f,257),76);
            shot("14 Ironwork",P(-11,3.62f,199),P(-10,14,225),66);
            shot("15 By boat",P(8,1.38f,224),P(-2,3.1f,261),70);
            shot("16 Opposite court",P(9,5.1f,326),P(9,11,278),76);
            shot("17 Cloth",P(-11,3.62f,206),P(-6,3.35f,211),67);
            shot("18 Kitchen",P(-12,3.62f,222),P(-16,3.25f,225),66);
            shot("19 Aisle",P(29.55f,3.62f,215),P(30,4,241),66);
            shot("20 Roof",P(-37,30,342),P(8,15,260),66);
            shot("21 The long court",P(-61,15,150),P(-43,6,230),72);
            shot("22 From the bridge",P(-81,5,201),P(-56,5,220),65);
            shot("23 Spool",P(111,3.6f,320),P(62,6,306),67);
            shot("24 At the landing",P(-100,1.19f,155),P(-105,5,187),65);
            shot("25 Above the turn",P(139,14.8f,279),P(7,7,260),67);
            shot("26 Behind the market",P(-30,12,267),P(-12,14,256),72);
            shot("27 Before the lamps",P(9,15.4f,115),P(8,9.5f,221),62);
            shot("28 Barges",P(7,3.44f,283),P(24,8,316),75);
            shot("29 Patching",P(-8.27f,3.55f,211),P(-6.33f,2.8f,211.25f),65);
            shot("30 Tiles",P(38.4f,3.48f,309),P(35.56f,2.74f,309),67);
            shot("150 Thread",P(-15.4f,3.5f,211),P(-18.6f,3.57f,211.1f),64);
            for(int i=0;i<36;i++){
                var o=LcHome(i);int sgn=i%2==0?1:-1;
                int first=(i+i/4)%3;var f=first==0?sgn*X:first==1?Z:-Z;
                if(i%3==0)shot((31+i)+" Inside",o+f*1.35f+P(.94f*sgn,1.61f,0),o-f*3.24f+Y*1.21f,71);
                else shot((31+i)+" Inside",o+P(sgn*4.54f,1.62f,.09f),o+P(-1.2f*sgn,1.23f,.07f),78);
                if(i%3==1){
                    shot((71+i)+" Front",o+P((12.7f+2.1f*Cos(i))*sgn,1.62f+3.9f*(i%4==0?1:0),i%2==0?8.26f:-7.65f),o+P(0,3.9f,0),76);
                    shot((111+i)+" Loft",o+P(-3.51f*sgn,5.92f,3.5f),o+Y*5.57f,70);
                    shot((151+i)+" Lookout",o+P(-3.71f*sgn,5.91f,.07f),o+P(-15.76f*sgn,5.45f,.48f),68);
                    shot((191+i)+" Window",o+P(.15f*sgn,5.83f,.43f),o+P(3.58f*sgn,5.56f,0),69);
                    if(i==1||i==10||i==31||i==28)shot((231+i)+" Low",o+P(-4.24f*sgn,5.31f,.07f),o+P(-15.76f*sgn,5.33f,.07f),70);
                }
            }
        });
    }
    void LcTest(string folder=LcOut,string district=LcName){
        var test=new List<string>();float total=0;
        var rows=File.ReadAllLines(folder+"/Paths.tsv").ToList();
        foreach(var row in rows){
            var fields=row.Split('\t');
            var path=fields.Skip(1).Select(t=>{var a=t.Trim('(',')').Split(',').Select(x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();return P(a[0],a[1],a[2]);}).ToArray();
            for(int i=1;i<path.Length;i++)total+=Vector3.Distance(path[i-1],path[i]);
            foreach(var h in new[]{1.13f,1.85f})foreach(var direction in new[]{"reverse","forward"}){
                Array.Reverse(path);
                var o=new GameObject("Walk probe"){hideFlags=HideFlags.HideAndDontSave};
                o.transform.position=path[0]+Y*.32f;
                try{
                    var cc=o.AddComponent<CharacterController>();cc.height=h;cc.center=Y*h*.5f;cc.radius=h<1.4f?.225f:.33f;
                    cc.skinWidth=.025f;cc.stepOffset=.28f;cc.minMoveDistance=0;cc.slopeLimit=40;Physics.SyncTransforms();
                    for(int j=0;j<13;j++)cc.Move(-Y*.062f);
                    var goal=path[0];bool ok=Vector3.Distance(goal,o.transform.position)<.24f;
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
        var surfaces=GameObject.Find("/"+district).GetComponentsInChildren<MeshFilter>();
        var stats=surfaces.Select(m=>$"{m.name} {ReachCount(m.sharedMesh)} {m.GetComponent<MeshRenderer>()?.sharedMaterial?.name}").ToList();
        stats.Add($"{total:F1}m routes {surfaces.Length} pieces {surfaces.Sum(m=>ReachCount(m.sharedMesh))} triangles including detail variants");
        File.WriteAllLines(folder+"/Meshes.txt",stats);File.WriteAllLines(folder+"/Treads.txt",test);
    }
 }
}
