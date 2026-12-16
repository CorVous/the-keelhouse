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
    const string BlScene="Assets/Scenes/Keelhouse Bloom.unity",BlDir=Dir+"/Bloom",BlOut=Out+"/Bloom",BlRoot="The living banks";
    Material shellSteps;
    static Material CoatV(string label,bool isStep){
        var path=BlDir+"/"+label+".mat";
        var shader=Shader.Find("Nightjar/Bank nacre");if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Bank nacre");
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var growth=AssetDatabase.LoadAssetAtPath<Texture2D>(SlingsDir+"/Growth layers.asset");if(!growth)throw new Exception("No growth texture");
        m.SetTexture("_Growth",growth);m.SetFloat("_Steps",isStep?1:0);EditorUtility.SetDirty(m);return m;
    }
    [MenuItem("Tools/Nightjar/Build Bloom")]
    static void MakeBloom(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=WetScene&&s.path!=BlScene))throw new Exception("Saved Low Road or Bloom required");
        Directory.CreateDirectory(BlOut);
        if(s.path==WetScene)PhotosBl(BlOut+"/Before");
        if(!File.Exists(BlScene)&&!AssetDatabase.CopyAsset(WetScene,BlScene))throw new Exception("Copy Low Road");
        if(s.path!=BlScene)s=EditorSceneManager.OpenScene(BlScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+BlRoot);if(old)Object.DestroyImmediate(old);
        if(!AssetDatabase.IsValidFolder(BlDir))AssetDatabase.CreateFolder(Dir,"Bloom");
        if(!File.Exists(BlDir+"/Water/Listening pool.mat")||GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshRenderer>().sharedMaterials.Length==1)
            ForkSurfaceMaps(s,WetDir,BlDir);
        var k=new Keelhouse{root=new GameObject(BlRoot).transform,shellCoat=CoatV("Pale bank",false),shellSteps=CoatV("Polished steps",true)};
        k.wetSurface=AssetDatabase.LoadAssetAtPath<Material>(WetDir+"/Tide marks.mat");
        k.BasinBl();k.BloomDoors();k.BanksBl(true);k.ForestBl(true);k.VaultBl();k.NewQuayBl(true);k.BuildRoadsBl();
        k.BedsV();k.GalleryV(0,true);k.GalleryV(2,true);k.ShoresV();
        var rays=k.SunField(BlDir+"/Canals.asset",2048,2048,63,58,432,230,-3,48);
        foreach(var m in new[]{k.shellCoat,k.shellSteps}){m.SetTexture("_Roof",rays);EditorUtility.SetDirty(m);}
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Bloom save");
        LookBl();
    }
    [MenuItem("Tools/Nightjar/Save Bloom")]
    static void SaveBl(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=BlScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Bloom");
        File.Copy(BlScene,"Backups/Bloom/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Bloom save");
    }
    [MenuItem("Tools/Nightjar/Review Bloom")]
    static void LookBl(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=BlScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};k.WetLayout();k.WetRows();k.BanksBl(false);k.ForestBl(false);k.NewQuayBl(false);k.GalleryV(0,false);k.GalleryV(2,false);
        void Go(string name,params Vector3[] pts)=>k.routes.Add((name,pts));
        Vector3 L(float x,float z)=>P(x,0,z);
        Go("West beds",L(87,41),L(87,25),L(86,22),L(86,9),L(86,-7),L(71,-7));
        Go("Crane walk",L(81,25),L(101,25),L(101,7),L(116,7),L(116,-7));
        Go("Fifth",L(86,7),L(101,7),L(131,7),L(131,9));
        Go("Lamp",P(-194,.62f,-279),P(-194,.62f,-280),P(-196.96f,.62f,-281),P(-196.96f,.62f,-284),P(-194,.62f,-284));
        Go("Upper beds",L(71,-7),L(73.99f,-5.54f));Go("Last stair",L(101,25),L(102.34f,26.66f),L(103.51f,26.46f));
        Go("Ferry",L(131,9),L(131,-23),L(154,-23));Go("Tail",k.Curve(Loom(3,-9.96f),P(440,154,-1529),P(454,147,-1561),P(439,137,-1592),P(451,137,-1632),P(456,141,-1645),P(456,141,-1656.08f)));
        Go("Through the slings",k.Curve(P(491,128,-1309.06f),P(491,128,-1300),P(499,127,-1279),P(543,118,-1216),P(567,113,-1176),P(615,114,-1103),P(621,115,-1081),P(621,115,-1067.93f)));
        Go("Seed tunnel",k.Curve(P(621,115,-1054.04f),P(621,115,-1047),P(608,115,-1022),P(613,108,-999),P(632,104,-978),NurseryM(0,-15.96f)));
        File.WriteAllLines(BlOut+"/Bearings.tsv",k.routes.Select(r=>r.Item1+"\t"+string.Join(" ",r.Item2.Select(p=>FormattableString.Invariant($"{p.x:F2},{p.y:F2},{p.z:F2}")))));
        File.WriteAllLines(BlOut+"/Starts.tsv",k.bedsBl.Select(p=>FormattableString.Invariant($"{p.x:F2},{p.y:F2},{p.z:F2}")));
        var survey=new List<string>();
        for(int z=300;z>=-450;z-=5){
            var row="";
            for(int x=-250;x<=460;x+=5){
                bool Ob(float y,float h)=>Physics.CheckBox(P(x,y,z),P(2.5f,h,2.5f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                row+=Ob(2,2.44f)?"#":Ob(15,10)?"o":Ob(47,22)?"+":".";
            }
            survey.Add(z+" "+row);
        }
        File.WriteAllLines(BlOut+"/Soundings.txt",survey);
        Go("Menders",P(486,130,-1332),P(491,128,-1327),P(491,128,-1316));
        Go("Nursery",P(621,115,-1061),P(621,115,-1054));
        var report=new List<string>();
        foreach(var f in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshFilter>(true)).Where(f=>f.sharedMesh&&f.sharedMesh.name.StartsWith("Bloom ")).GroupBy(f=>f.sharedMesh)){
            var m=f.Key;
            report.Add(m.name+" | "+ReachCount(m)+" | "+f.Count()+" | "+f.Count(o=>o.GetComponent<MeshCollider>()&&o.GetComponent<MeshCollider>().sharedMesh==m));
        }
        File.WriteAllLines(BlOut+"/Inventory.txt",report);
        File.WriteAllLines(BlOut+"/Rails near ferry.txt",Physics.OverlapBox(P(131,.66f,4),P(2,1,1)).Select(c=>c.name+" "+c.bounds+" "+c.transform.parent));
        k.WetTrials(BlOut);PhotosBl(BlOut+"/After");
    }
    static void PhotosBl(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,s=>{
            s("01 Beds",P(50,16,-35),P(91,4,8),51);
            s("02 West",P(83,1.62f,-7),P(70,3.25f,-6),64);
            s("03 Water",P(58,1.23f,-17),P(71,2.58f,-7),53);
            s("04 Steps",P(71.24f,1.61f,-8.16f),P(71.15f,2.54f,-3.36f),83);
            s("05 Balcony",P(70.03f,4.1f,-4.24f),P(74,2.3f,-8),84);
            s("06 Nursery",P(71.7f,1.62f,-6.3f),P(67.9f,1.71f,-7.2f),63);
            s("07 Young",P(69.08f,1.61f,-7.06f),P(67.89f,1.67f,-7.31f),62);
            s("08 Fork",P(86,1.62f,19.28f),P(86,2.23f,9),71);
            s("09 Three",P(91.23f,1.62f,25),P(101,3.48f,25),76);
            s("10 Graft",P(116,1.62f,5.47f),P(116,3.96f,-7),67);
            s("11 East",P(120,1.62f,7),P(131,2.87f,8.64f),65);
            s("12 Inside",P(130,1.62f,11.64f),P(131,2.91f,5.65f),81);
            s("13 Gate",P(790,86,-4820),P(517,306,-1510),37);
            s("14 Outgoing",P(446,27,-3448),P(500,68,-2974),46);
            s("15 Crown",P(822,347,-3288),P(530,79,-2850),57);
            s("16 Hearth",P(299,21,-2852),P(495,47,-2856),85);
            s("17 Long Pool",P(365,3.53f,-2943),P(429,19,-2946),74);
            s("18 Slings",P(163,362,-1208),P(560,133,-1240),69);
            s("19 Menders",P(366,190,-1815),P(454,156,-1515),58);
            s("20 Nursery mouth",P(543,119.62f,-1216),P(621,122,-1061),57);
            s("21 Fly",P(653,173,-1230),P(532,122,-1190),81);
            s("22 Lip",P(438,151.62f,-1385),P(481,134,-1316),71);
            s("23 White",S(4.7f,29,2.68f),S(-1.1f,57,7),76);
            s("24 Foot",S(1,32,2.61f),S(-9,38,3.1f),77);
            s("25 From watch",P(124,29,56),P(99,3,11),57);
            s("26 Loft",Loom(5,-7,1.62f),P(475,142,-1354),70);
            s("27 The roofs",P(111,22,-25),P(96,2,12),65);
            s("29 Orchard",P(136,18,-41),P(210,6,73),54);
            s("30 At work",P(323,11,-49),P(263,4,88),53);
            s("31 New lane",P(92,1.68f,45.4f),P(136,3,42),69);
            s("32 Low crossing",P(259,2,-12),P(309,4,-18),66);
            s("33 On the fork",P(-43,4,-104),P(-101,13,-121),74);
            s("34 Forest",P(-309,86,-39),P(-145,19,-166),68);
            s("35 The grove",P(-133,15.62f,-135),P(-202,18,-108),73);
            s("36 High trail",P(-263,9.62f,-109),P(-211,16,-90),75);
            s("37 Lower roots",P(-95,5.86f,-203),P(-151,10,-194),68);
            s("38 Red water",P(-152,2.82f,18),P(-222,3,-7),73);
            s("39 Reed beds",P(-91,2.62f,-16),P(-158,3,16),68);
            s("40 West",P(-43,6.62f,66),P(-144,1,15),74);
            s("41 Chimes",P(-194,2.26f,-275),P(-194,5.63f,-303),57);
            s("42 Listening",P(-194,1.82f,-282.27f),P(-195,8,-315),62);
            s("43 Last bend",P(-194,2.47f,-242),P(-194,5,-304),61);
            s("44 Drops",P(-191,1.19f,-285),P(-184,7,-300),45);
            s("45 Bench",P(-196,2.24f,-285),P(-191,1.8f,-281),65);
            s("46 Skylight",P(-194,2,-285),P(-194,44,-303),86);
            s("47 North terrace",P(37,20,170),P(0,7,114),55);
            s("48 At home",P(11,6.63f,101.06f),P(11,6.75f,96.1f),73);
            s("49 Sleeping",P(-.36f,6.63f,112),P(-3.74f,6.44f,114.24f),74);
            s("50 Cloth",P(65,6.62f,104),P(29,7.45f,104),72);
            s("51 Dyed",P(42.39f,6.62f,105.61f),P(42.39f,6.57f,110),75);
            s("52 Old quay",P(-41,6.62f,104),P(12,7,105),71);
            s("53 Water court",P(-29,2,117),P(12,7,117),69);
            s("54 First turn",P(65.85f,6.62f,62.12f),P(65.85f,7,115),71);
            s("Survey north",P(78,279,32),P(78,0,33),64);
            s("Survey east",P(211,213,-184),P(211,0,-183),72);
            s("Survey west",P(-60,213,-184),P(-60,0,-183),72);
            s("28 Bank",P(63,5,26),P(90,2.8f,10),58);
        });
    }
 }
}
