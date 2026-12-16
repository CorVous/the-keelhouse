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
    [MenuItem("Tools/Nightjar/Build Sun")]
    static void BuildCitrus(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=CitrusScene&&s.path!=GillScene))throw new Exception("Open saved Market or Sun");
        Directory.CreateDirectory(CitrusOut);
        if(!File.Exists(CitrusScene)&&!AssetDatabase.CopyAsset(GillScene,CitrusScene))throw new Exception("Could not copy Market");
        if(s.path!=CitrusScene)s=EditorSceneManager.OpenScene(CitrusScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+CitrusRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,GillDir,CitrusDir);
        var k=new Keelhouse{root=new GameObject(CitrusRoot).transform,seaLine=GaleLine()};
        k.CitrusWays();k.Heliostat();k.Limonaia();k.CitrusGrove();k.SunKitchen();k.Cultivar();k.Canopy();File.WriteAllLines(CitrusOut+"/Crop.txt",k.crop);
        var report=new List<string>();int total=0;
        foreach(var r in k.root.GetComponentsInChildren<MeshRenderer>()){
            var m=r.sharedMaterial;var g=r.GetComponent<MeshFilter>().sharedMesh;
            if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader)||!g)throw new Exception(r.name);
            int n=g.triangles.Length/3;total+=n;report.Add(r.name+" | "+n+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        report.Add($"{report.Count} meshes, {total} triangles");File.WriteAllLines(CitrusOut+"/Materials.txt",report);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Sun");
        k.GaleChecks(CitrusOut);CitrusViews();
    }
    [MenuItem("Tools/Nightjar/Photograph Sun")]
    static void CitrusViews(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=CitrusScene)return;
        CitrusMatched(CitrusOut);
        CaptureDistrict(CitrusOut,shot=>{
            void F(string n,float x,float z,float h,float a,float b,float y,float fov=65)=>shot(n,LCit(x,z,h),LCit(a,b,y),fov);
            F("09 Borrowed Sun",-.67f,-19.81f,1.57f,3,-10.45f,2.37f,62);
            F("10 Peels",-.22f,-17.93f,1.58f,-1.88f,-16.51f,1.97f,58);
            F("11 Stall",-.5f,-15.88f,1.66f,-2.49f,-12.71f,1.47f,59);
            F("12 Grafts",-4.39f,-8.31f,1.59f,-5.61f,-15,1.54f,63);
            F("13 Library",-5.76f,-12.48f,1.54f,-6.6f,-13.11f,1.34f,61);
            F("14 Fruit",.58f,-10.4f,1.65f,2.79f,-9.49f,2.49f,61);
            F("15 Light",-.1f,28.34f,1.65f,-.4f,7,1.72f,64);
            F("16 Trellis",1.58f,10.24f,1.6f,3.48f,12.93f,3.61f,72);
            F("17 Portal",-.1f,1.19f,1.54f,9,4.22f,3.6f,68);
            F("18 Sunward",7.47f,4.2f,1.64f,69,38,15,58);
            F("19 Looking up",41,4.34f,1.64f,69,38,25,65);
            F("20 Bearing",69,27,1.67f,68,38,6,72);
            F("21 Scale",73.03f,44.38f,1.59f,75.71f,43.06f,1.07f,65);
            F("22 Backs",96,-12,26,69,37,21,66);
            F("23 Gantry",4,-24,79.62f,58,18,32,62);
            F("24 Aerial",36,9,58,0,-4,2,67);
            F("25 Oil",15.67f,-2.68f,-2.61f,14,25,-2.8f,65);
            F("26 Landing",25.91f,24,-6.87f,24,35,-7,61);
            F("27 Scions",21.71f,35.21f,-6.86f,11.32f,36.41f,-7,65);
            F("28 West",63,4,1.69f,2,1,2.1f,44);
            F("29 South",-.07f,-25.48f,1.63f,2.38f,-9.94f,2.24f,66);
            F("30 Seaward",-.26f,-14.3f,1.58f,7.84f,-7.01f,3.61f,68);
            F("31 Winter",-4.35f,-12.48f,1.66f,7,-10.21f,2.86f,63);
            F("32 Cloister",4.75f,-5.2f,1.62f,5.63f,4.18f,1.65f,64);
            F("33 Channel",79,-48,3,33,7,16,72);
            F("34 Air",243,130,94,21,0,17,39);
            F("35 Summit",103,-49,36,72,36,20,57);
            F("36 Joint",60,32,1.66f,69,38,11,88);
            F("37 Silver",15.95f,34.416f,-6.89f,15.93f,33.4f,-7.22f,44);
            F("38 Fruit table",-1.084f,-12.17f,1.53f,-2.03f,-13.26f,1.43f,53);
            F("39 Apron",.15f,-21.38f,1.56f,2.82f,-14.51f,2.12f,73);
            F("40 Parade",.13f,-12.21f,1.59f,4.7f,-5,2.66f,72);
            F("41 Vine",4.86f,9.67f,1.65f,6.78f,7.58f,2.25f,62);
            F("42 Pillars",4.65f,-24.87f,1.61f,6.2f,-7,2.17f,66);
            F("43 Deck",12,-41,8,32,24,12,73);
            F("44 North",8,32,2.6f,7,10,.62f,59);
            F("45 Sail",3.45f,4.6f,1.65f,32,20,10,58);
            F("46 Wing",14.26f,4,1.63f,69,38,23,66);
            F("47 Canopy",-.28f,-20.43f,1.46f,5.33f,-12.22f,2.56f,78);
            F("48 Far bank",25.68f,10.67f,-6.87f,19,-9,-4,67);
            F("49 Pegs",.42f,-18.32f,1.59f,-1.87f,-15.73f,1.86f,59);
            F("50 Antenna",69,4,1.59f,69,38,28,84);
        });
    }
 }
}
