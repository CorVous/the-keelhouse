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
    [MenuItem("Tools/Nightjar/Build Splice")]
    static void BuildLay(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=DialScene&&s.path!=LayScene))throw new Exception("Open saved Dial or Splice");
        Directory.CreateDirectory(LayOut);
        if(!File.Exists(LayScene)&&!AssetDatabase.CopyAsset(DialScene,LayScene))throw new Exception("Could not copy Dial");
        if(s.path!=LayScene)s=EditorSceneManager.OpenScene(LayScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/"+LayRoot);
        if(previous)Object.DestroyImmediate(previous);
        ProtectLayWater(s);
        var k=new Keelhouse{root=new GameObject(LayRoot).transform,seaLine=GaleLine()};
        k.CraneLifts();k.SpliceSpan();k.CraneHeads();k.LongBed();k.LayCabins();k.LayDevice();k.LayLight();
        var records=new List<string>();int triangles=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g)throw new Exception(r.name);
            int n=g.triangles.Length/3;triangles+=n;records.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        records.Add($"{records.Count} meshes, {triangles} triangles");File.WriteAllLines(LayOut+"/Materials.txt",records);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Could not save Splice");
        k.GaleChecks(LayOut);k.CheckLiftClearance();LayCameras();
    }
    static void ProtectLayWater(Scene s)=>ForkSurfaceMaps(s,AlmanacDir,LayDir);
    static void ForkSurfaceMaps(Scene s,string original,string target,int expected=31){
        // Allow the package to bake for the new elevation without rebinding an earlier scene's maps.
        string dir=target+"/Water";
        if(!AssetDatabase.IsValidFolder(dir))AssetDatabase.CreateFolder(target,"Water");
        int count=0;
        foreach(var r in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))){
            var a=r.sharedMaterials;bool assigned=false;
            for(int j=0;j<a.Length;j++){
                var m=a[j];if(!m||m.shader.name!=SurfaceShader)continue;
                count++;
                if(!AssetDatabase.GetAssetPath(m).StartsWith(original+"/Water/",StringComparison.Ordinal))continue;
                string path=dir+"/"+m.name+".mat";
                var copy=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!copy){
                    copy=new Material(m){name=m.name};
                    foreach(string t in new[]{"_WaterMap","_WaterMapMoments","_WaterMapHeights","_WaterMapShoreFix"})if(copy.HasProperty(t))copy.SetTexture(t,null);
                    copy.SetOverrideTag("MochieWaterMap","");
                    AssetDatabase.CreateAsset(copy,path);
                }
                a[j]=copy;assigned=true;
            }
            if(assigned)r.sharedMaterials=a;
        }
        if(count!=expected)throw new Exception("Water material inventory "+count);
    }
    void CheckLiftClearance(){
        var failures=new HashSet<string>();int count=0;
        foreach(int s in sides){
            var b=LayBase(s);var shaft=root.Find(s<0?"Port lift":"Starboard lift");
            for(int j=0;j<=512;j++)foreach(int t in sides){
                var p=b+X*2.08f*t+Y*((layY-b.y)*j/512+1.76f);
                foreach(var c in Physics.OverlapBox(p,P(1.794f,2.08f,1.796f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){
                    if(!c.transform.IsChildOf(shaft))failures.Add(s+" "+c.name);
                }
                count++;
            }
        }
        File.WriteAllLines(LayOut+"/Wells.txt",new[]{$"{count} cabin volume checks. Obstructions {failures.Count}"}.Concat(failures));
    }
    [MenuItem("Tools/Nightjar/See Splice")]
    static void LayCameras(){
        if(SceneManager.GetActiveScene().path!=LayScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CaptureDistrict(LayOut,shot=>{
            void F(string n,float x,float h,float z,float a,float y,float b,float f=70)=>shot(n,LP(x,h,z),LP(a,y,b),f);
            shot("01 Twin cranes",P(530,305,-3570),P(530,344,-2450),46);
            shot("02 High from west",P(-345,688,-2882),P(495,448,-2480),59);
            shot("03 High from east",P(1150,614,-2860),P(846,554,-2484),64);
            shot("04 Across",LS(829,1.61f,.53f),LS(128,1.61f,0),72);
            foreach(int s in sides){
                string N(int j,string name)=>(j+(s<0?0:6)).ToString("D2")+" "+name+(s<0?" west":" east");
                var b=LayBase(s);var r=LayRoad(s);var mid=b+Y*(layY-b.y)*.5f;
                shot(N(5,"Road"),r+P(0,.21f,-9),r-X*s*22,72);
                shot(N(6,"Access"),r+Y*1.62f-X*s*8,b-14*Z+Y*2,70);
                shot(N(7,"Landing"),b+Y*1.62f-Z*12,b+Y*1.8f,64);
                shot(N(8,"Stop"),mid+Y*1.62f-Z*7,mid+Y*.81f-Z*15,75);
                var pin=mid+Y*1.23f-Z*18.205f;var shellTop=P(530,71,-2856);
                var axis=(shellTop-pin).normalized;
                shot(N(9,"Sight"),pin+axis*(.39f/axis.y),shellTop,68);
                shot(N(10,"Exit"),LP(b.x,1.62f,6.7f),LP(b.x-7,1.71f,.1f),83);
            }
            F("17 Ropewalk",769.67f,1.562f,.26f,753,1.74f,-3.35f,78);
            F("18 Laying top",768,1.42f,-.21f,765.86f,.93f,-1.74f,60);
            F("19 Watch desk",765.88f,1.64f,.084f,763.99f,1.61f,2.13f,63);
            F("20 Kettle",762.61f,1.58f,1.19f,763.1f,1.28f,2.05f,62);
            F("21 Machine",778,1.66f,-.87f,778.31f,1.13f,1.93f,69);
            F("22 Trial",774.69f,1.71f,1.04f,776.25f,1.39f,1.88f,68);
            F("23 Weight",781.45f,1.31f,.55f,780.796f,1.01f,1.93f,68);
            F("24 Suspended",530,1.62f,.2f,324,14,-19,78);
            F("25 Reef",529,1.62f,-8.69f,530,-518,-347,78);
            F("26 High wire",612,68,-150,503,-2,6,56);
            F("27 Red rim",210,1.62f,.22f,142,6,7,60);
            F("28 Anchor",162,1.61f,.182f,157,.98f,-1,70);
            F("29 End",112,1.62f,1,153,2,0,76);
            F("31 Knot room",124.11f,1.63f,.08f,125.3f,1.76f,2.17f,76);
            F("32 Four turns",126.29f,1.73f,1.15f,126.18f,1.89f,2.18f,80);
            F("33 Yarn store",932.1f,1.62f,-.42f,937.51f,1.44f,1.86f,73);
            F("34 Grille",529.7f,1.62f,.81f,530,.79f,-6.41f,71);
            F("35 Turquoise",771,1.78f,-2.726f,570,-195,-476,76);
            F("36 Lift gap",298,1.61f,-.7f,298,1.39f,9,73);
            F("37 Across the roof",522,7.8f,-18,609,1.8f,3,70);
            F("30 Other way",305,1.62f,.219f,559,8,-7,69);
        });
    }
 }
}
