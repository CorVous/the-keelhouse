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
    [MenuItem("Tools/Nightjar/Build Dial")]
    static void BuildTideOffice(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=WatersScene&&s.path!=DialScene))throw new Exception("Open saved Waters or Dial");
        Directory.CreateDirectory(DialOut);
        if(!File.Exists(DialScene)&&!AssetDatabase.CopyAsset(WatersScene,DialScene))throw new Exception("Could not copy Waters");
        if(s.path!=DialScene)s=EditorSceneManager.OpenScene(DialScene,OpenSceneMode.Single);
        var previous=GameObject.Find("/"+DialRoot);
        if(previous)Object.DestroyImmediate(previous);
        ProtectWatersT(s);
        var k=new Keelhouse{root=new GameObject(DialRoot).transform,seaLine=GaleLine()};
        k.ForeheadT();k.TideFeet();k.TideWays();k.AlmanacOffice();k.TideMachine();k.DialLight();
        var records=new List<string>();int triangles=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g)throw new Exception(r.name);
            int n=g.triangles.Length/3;triangles+=n;records.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        records.Add($"{records.Count} meshes, {triangles} triangles");File.WriteAllLines(DialOut+"/Materials.txt",records);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Could not save Dial");
        k.GaleChecks(DialOut);k.CheckHandT();DialCameras();
    }
    static void ProtectWatersT(Scene s){
        // Allow the package to bake for the new elevation without rebinding an earlier scene's maps.
        string dir=AlmanacDir+"/Water";
        if(!AssetDatabase.IsValidFolder(dir))AssetDatabase.CreateFolder(AlmanacDir,"Water");
        int count=0;
        foreach(var r in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))){
            var a=r.sharedMaterials;bool assigned=false;
            for(int j=0;j<a.Length;j++){
                var m=a[j];if(!m||m.shader.name!=SurfaceShader)continue;
                count++;
                if(!AssetDatabase.GetAssetPath(m).StartsWith(HydroDir+"/",StringComparison.Ordinal))continue;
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
        if(count!=31)throw new Exception("Water material inventory "+count);
    }
    void CheckHandT(){
        var log=new List<string>();int samples=0;
        float lo=90,hi=-90,low=1000;
        var conflicts=new HashSet<string>();
        for(int j=0;j<960;j++){
            float angle=ReadingT(j/20f);lo=Min(lo,angle);hi=Max(hi,angle);
            var q=Quaternion.AngleAxis(angle,Z);
            foreach(var v in new[]{P(0,-81,0),P(-16,-73,0),P(16,-73,0)})low=Min(low,(hubT+q*v).y);
            void Test(Vector3 p,Vector3 size){
                samples++;
                foreach(var hit in Physics.OverlapBox(hubT+q*p,size*.5f,q,~0,QueryTriggerInteraction.Ignore))
                    if(hit.name!="Dial Kingpin"&&conflicts.Add(hit.name))log.Add($"{hit.name} near {hubT+q*p}, box {size}, angle {angle}");
            }
            Test(Y*111,P(20,210,9));Test(-Y*57,P(32,32,32));Test(-Y*77,P(26,8,26));Test(-Y*24,P(24,36,4));
        }
        log.Add($"{samples} oriented hand and ballast checks, range {lo:F2} to {hi:F2} degrees. Lowest point {low:F3} m. Conflicts {conflicts.Count}");
        log.AddRange(conflicts);
        File.WriteAllLines(DialOut+"/Sweep.txt",log);
    }
    [MenuItem("Tools/Nightjar/Photograph Dial")]
    static void DialCameras(){
        if(SceneManager.GetActiveScene().path!=DialScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CaptureDistrict(DialOut,shot=>{
            void F(string n,float x,float h,float z,float a,float y,float b,float f=70)=>shot(n,TW(x,h,z),TW(a,y,b),f);
            shot("01 Facade",P(379,213,3657),P(529,120,3069),61);
            shot("02 Full span",P(720,153,3974),P(530,202,3052),48);
            shot("03 From the crest",Atoll(0,46,3.62f),TW(0,36,-32),87);
            shot("04 Waterway",Atoll(-145,18,35.36f),TW(-45,32,-37),79);
            F("05 Head Reach",-57,1.62f,-221,-42,3,-194);
            F("06 First gate",-42.5f,1.62f,-208,-42.5f,3,-148);
            F("07 Daylight",-42.5f,1.62f,-59,-30,2,17);
            F("08 West turn",-42.5f,1.62f,0,-3,1,3);
            F("09 Office",-23,1.62f,-.56f,-10,2,9);
            F("10 Through the door",-10,1.62f,4.1f,-10,1.61f,11.5f);
            F("11 Inside",-5.61f,1.62f,12.8f,-11,1.27f,9.63f,74);
            F("12 Predictor",-10,1.62f,12.44f,-10,1.59f,10,61);
            F("13 Crossheads",-10.67f,1.78f,11.28f,-10,1.72f,10,54);
            F("14 Wind",-11.28f,1.51f,11.52f,-11,1.61f,10.6f,63);
            F("15 Plot",-12.98f,1.66f,10.96f,-12.84f,1.1f,10.2f,53);
            F("16 Out to sea",-10,1.62f,16.27f,-35,-32,125,82);
            F("17 Upper road",76,8.78f,0,215,40,-2);
            F("18 From the turn",225,43.62f,-19,7,91,-58,78);
            F("19 Return ramp",138,65.14f,-24,39,85,-30,72);
            F("20 Pivot",46,85.12f,-42,0,92,-46,84);
            F("21 Tick marks",97,85.12f,-40,0,201,-60,79);
            F("22 Shoulder",-378,85.12f,-41,-50,66,-8,75);
            F("23 View back",55,85.12f,-21.29f,-41,48,172,74);
            F("24 Scale",202,114,187,0,133,-35,63);
            F("25 A working day",-14.68f,1.62f,13.63f,-9.24f,1.51f,9.61f,75);
            F("26 Brasswork",-9.41f,1.69f,11.21f,-9.67f,1.57f,9.98f,50);
            F("27 In the slot",-132,24,82,-78,-16,-42,72);
            F("29 Drying yard",-470,85.16f,-42,-480,85,-51,61);
            F("30 Eight pressings",-476.81f,85.13f,-50.63f,-476.62f,85.32f,-53.76f,61);
            F("31 Collection",-480.9f,85.18f,-52.46f,-480.85f,85.34f,-53.72f,64);
            F("32 Relief",-9.77f,1.62f,7.52f,-10,1.86f,9.38f,61);
            F("33 Ram house",42.5f,1.62f,-138,57,4,-101,87);
            F("34 Skylight",-477,85.15f,-52,-436,100,-13,76);
            F("28 Counterweight",0,1.63f,16,0,73,-23,88);
        });
    }
 }
}
