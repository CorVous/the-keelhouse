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
    const string TowScene="Assets/Scenes/Keelhouse Tow.unity",TowOut=Out+"/Tow",TowDir=Dir+"/Tow",TowRoot="Range lights and fairleads";
    readonly Material[] towFinish=new Material[2];
    void TowMesh(string label,int kind){
        var mesh=WorksMesh("Tow "+label);
        Mount(root,mesh,towFinish[kind],Vector3.zero,true);
    }
    void TowMetal(Scene s){
        var shader=Shader.Find("Nightjar/First light");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Missing gate shader");
        var surfaces=AssetDatabase.LoadAssetAtPath<Material>(SwiftDir+"/Structure/Chalk.mat");
        for(int n=0;n<2;n++){
            var title=n==0?"Stone":"Red lead";
            var path=TowDir+"/"+title+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(shader){name=title};AssetDatabase.CreateAsset(m,path);}
            foreach(string key in new[]{"_VaultSkin","_SaltSkin","_PaintSkin","_GripSkin"}){
                var t=surfaces.GetTexture(key);if(!t)throw new Exception(key);
                m.SetTexture(key,t);
            }
            m.SetFloat("_Metalwork",n);
            towFinish[n]=m;EditorUtility.SetDirty(m);
        }
        var offshore=new Dictionary<Material,Material>();
        int single=0,cranes=0;
        foreach(var r in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))){
            if(r.name=="09  Tow gate and paired derricks"){r.sharedMaterial=towFinish[0];single++;continue;}
            var a=r.sharedMaterials;bool changed=false;
            for(int i=0;i<a.Length;i++){
                var m=a[i];if(!m)continue;
                if(m.shader.name=="Nightjar/Last Fire"&&m.GetFloat("_Offshore")<.5f){
                    if(!offshore.TryGetValue(m,out var fresh)){
                        string path=TowDir+"/"+m.name+".mat";
                        fresh=AssetDatabase.LoadAssetAtPath<Material>(path);
                        if(!fresh){fresh=new Material(m){name=m.name};AssetDatabase.CreateAsset(fresh,path);}
                        fresh.CopyPropertiesFromMaterial(m);fresh.SetFloat("_Offshore",1);EditorUtility.SetDirty(fresh);
                        offshore.Add(m,fresh);
                    }
                    a[i]=fresh;changed=true;continue;
                }
                if(AssetDatabase.GetAssetPath(m)!=LayDir+"/Jib.mat"&&m!=towFinish[1])continue;
                a[i]=towFinish[1];changed=true;cranes++;
            }
            if(changed)r.sharedMaterials=a;
        }
        if(single!=1||cranes<2)throw new Exception($"Expected gate and derricks. Found {single} {cranes}");
    }
    [MenuItem("Tools/Nightjar/Build Tow")]
    static void MakeTow(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=SwiftScene&&s.path!=TowScene))throw new Exception("Open a saved Swifts or Tow");
        Directory.CreateDirectory(TowOut);
        if(s.path==SwiftScene)TowLooks(TowOut+"/Before");
        if(!File.Exists(TowScene)&&!AssetDatabase.CopyAsset(SwiftScene,TowScene))throw new Exception("Copy Swifts");
        if(s.path!=TowScene)s=EditorSceneManager.OpenScene(TowScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+TowRoot);
        if(old)Object.DestroyImmediate(old);
        if(!AssetDatabase.IsValidFolder(TowDir))AssetDatabase.CreateFolder(Dir,"Tow");
        ForkSurfaceMaps(s,SwiftDir,TowDir);
        var k=new Keelhouse{root=new GameObject(TowRoot).transform,seaLine=GaleLine()};
        k.TowMetal(s);
        foreach(int sign in sides){
            k.Fairleads(sign);k.WaveTeeth(sign);k.TowSignals(sign);k.Kingpins(sign);
        }
        var list=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!mesh||mesh!=r.GetComponent<MeshCollider>().sharedMesh)throw new Exception(r.name);
            int n=ReachCount(mesh);total+=n;list.Add(r.name+" | "+n+" | "+m.name);
        }
        list.Add(list.Count+" meshes, "+total+" triangles");File.WriteAllLines(TowOut+"/Materials.txt",list);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Tow save");
        ViewTow();
    }
    [MenuItem("Tools/Nightjar/Save Tow")]
    static void SaveTowSnapshot(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=TowScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Tow");
        File.Copy(TowScene,"Backups/Tow/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Tow save");
    }
    [MenuItem("Tools/Nightjar/Review Tow")]
    static void ViewTow(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=TowScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};
        k.SwiftWalk();k.GrovesWalk();k.MarketRetest();
        k.routes.Add(("Cape road",new[]{P(875,25,-3342),P(875,25,-3369),P(882,27,-3396),P(902,29,-3412),P(942,33,-3417),P(1030,41,-3417),P(1120,49,-3417),Horn(0),P(1200,57,-3417),P(1317,64,-3417),P(1350,67,-3400),P(1366,68.5f,-3370),P(1366,68.5f,-3312)}));
        k.routes.Add(("West Heel",new[]{P(202,25,-3254),P(202,25,-3250),AtGate(0,33)}));
        k.routes.Add(("Top crossing",new[]{LP(298,0,4),LP(298),LP(530),LP(822),LP(822,0,4)}));
        k.GaleChecks(TowOut);
        var bad=new HashSet<string>();int count=0;
        foreach(int sign in sides){
            var b=LayBase(sign);
            for(int j=0;j<=512;j++)foreach(int t in sides){
                var p=b+X*2.08f*t+Y*((layY-b.y)*j/512+1.76f);
                foreach(var c in Physics.OverlapBox(p,P(1.794f,2.08f,1.796f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
                    if(c.transform.root.name==TowRoot)bad.Add(sign+" "+c.name);
                count++;
            }
        }
        File.WriteAllLines(TowOut+"/Wells.txt",new[]{$"{count} cabin volume checks against new structure. Obstructions {bad.Count}"}.Concat(bad));
        TowLooks(TowOut+"/After");
    }
    static void TowLooks(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            shot("01 Gate",P(790,86,-4820),P(517,306,-1510),37);
            shot("02 From water",P(203,8,-3992),P(-10,141,-3344),46);
            shot("03 First light",P(92,195,-3537),P(10,183,-3370),48);
            shot("04 Rollers",P(959,36,-3417),P(1014,84,-3384),62);
            shot("05 Taking spray",P(1200,58.62f,-3417),P(1250,81,-3368),72);
            shot("06 Cape",P(1161,18,-3745),P(1152,112,-3339),50);
            shot("07 Twin cranes",P(530,305,-3570),P(530,344,-2450),46);
            shot("08 High from west",P(-345,688,-2882),P(495,448,-2480),59);
            shot("09 Ropewalk",LS(829,1.61f,.53f),LS(128,1.61f,0),72);
            shot("10 Outbound",P(530,61,-3941),P(543,129,-2620),55);
            shot("11 Approach",P(-640,249,-4112),P(216,175,-3080),55);
            shot("12 Sea",P(5910,3030,-5690),P(535,287,-440),29);
        });
    }
 }
}
