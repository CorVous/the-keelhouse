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
    const string SrName="The Second Wash";
    [MenuItem("Tools/Nightjar/Build Wash")]
    static void SrBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=LitScene&&s.path!=SrScene))throw new Exception("Saved Littoral or Wash required");
        if(!File.Exists(SrOut+"/Before/01 East Lock.jpg"))throw new Exception("Wash survey first");
        if(!AssetDatabase.IsValidFolder(SrDir))AssetDatabase.CreateFolder(Dir,"Wash");
        string path=SrDir+"/Washed linen.mat";
        var shader=Shader.Find("Nightjar/Second Wash");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Wash shader");
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;m.mainTexture=SurfaceMap(0);
        foreach(var pair in new[]{("_Linen","Spindle/rough_linen_diff_2k"),("_Stone","Rain Comb/concrete_moss_diff_2k"),("_Bronze","Swifts/Bronze"),("_Salt","Swifts/Salt")}){
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+pair.Item2+".jpg");
            if(!tex)throw new Exception(pair.Item2);m.SetTexture(pair.Item1,tex);
        }
        if(!File.Exists(SrScene)&&!AssetDatabase.CopyAsset(LitScene,SrScene))throw new Exception("Copy Littoral");
        if(s.path!=SrScene)s=EditorSceneManager.OpenScene(SrScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+SrName);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,LitDir,SrDir,32);
        var k=new Keelhouse{root=new GameObject(SrName).transform,srCoat=m};
        k.SrEntrance();k.SrBase();k.SrWays(true);k.SrFarm();
        for(int i=0;i<3;i++)k.SrPair(()=>k.SrRoof(i));
        k.SrPosts();k.SrContents();k.SrRoom(true);
        k.SrTideTree(1,P(1020,0,-1472),9.66f,107,.37f);
        k.SrTideTree(2,P(1094,0,-1440),7.07f,73,1.64f);
        k.SrTideTree(3,P(1111,0,-1402),11.67f,132,3.31f);
        k.SrTideTree(4,P(1047,0,-1356),6.35f,63,2.4f);
        var field=k.SunField(SrDir+"/Afternoon.asset",2048,2048,-878,1545,320,384,-4,62);
        m.SetTexture("_Field",field);EditorUtility.SetDirty(m);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Wash");
        SrReview();
    }
    [MenuItem("Tools/Nightjar/Save Wash")]
    static void SrSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=SrScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(SrScene,"Library/NightjarReview/Wash "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Wash");
    }
    [MenuItem("Tools/Nightjar/Review Wash")]
    static void SrReview(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=SrScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};k.WetLayout();k.WetRows();
        foreach(var line in File.ReadAllLines(BlOut+"/Bearings.tsv")){
            var pair=line.Split('\t');
            var pts=pair[1].Split(' ').Select(t=>{
                var a=t.Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                return P(a[0],a[1],a[2]);
            }).ToArray();k.routes.Add((pair[0],pts));
        }
        k.routes.Add(("Menders",new[]{P(486,130,-1332),P(491,128,-1327),P(491,128,-1316)}));
        k.routes.Add(("Nursery",new[]{P(621,115,-1061),P(621,115,-1054)}));
        k.GalleryHh(false);
        for(int i=0;i<10;i++){
            Vector3 At(float x,float z)=>HhBase(i)+P(x,.035f,HhSign(i)*z);
            k.routes.Add(("Window "+i,new[]{At(0,4),At(0,8),At(0,11.07f)}));
            k.routes.Add(("Work "+i,new[]{At(0,7.99f),At(1.04f,8.2f)}));
            k.routes.Add(("Rest "+i,new[]{At(0,7.92f),At(-1.23f,8.14f)}));
        }
        for(int i=0;i<8;i++){
            Vector3 At(float x,float z)=>HhCounter(i)+P(x,.035f,(i<4?1:-1)*z);
            k.routes.Add(("Shop "+i,new[]{At(0,3),At(.99f,5.83f),At(.99f,9.31f),At(-1,9.31f),At(-1,5.83f),At(0,3)}));
        }
        k.JettiesFn(false);k.PathsDw(false);k.SoilWalk(false);k.MudVisit();k.SrWays(false);k.SrRoom(false);k.WetTrials(SrOut);



        var models=GameObject.Find("/"+SrName).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(SrOut+"/Inventory.txt",models.Select(f=>f.sharedMesh.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        SrRescue();SrShots(SrOut+"/After");
        CaptureDistrict(SrOut+"/After",shot=>{
            void V(string name,float x,float y,float z,float a,float h,float b,float fov=68)=>shot(name,P(x,y,z),P(a,h,b),fov);
            V("13 The Second Wash",1055,3.61f,-1464,1057,4.54f,-1448,74);
            V("14 The drum",1056.43f,3.55f,-1461.93f,1057.89f,3.44f,-1460.34f,58);
            V("15 Lines",1056.8f,3.89f,-1460,1057.99f,3.87f,-1459.61f,53);
            V("16 One bundle",1057.12f,3.61f,-1449.13f,1057.96f,3.02f,-1448.53f,56);
            V("17 Hanging strips",1062.8f,3.53f,-1452,1066.34f,3.85f,-1450,65);
            V("18 Under canvas",1061,3.58f,-1448,1061,5.33f,-1464);
            V("19 Sorting",1066.6f,3.6f,-1434,1067.68f,2.83f,-1436.35f,51);
            V("20 Between bays",1064,3.6f,-1428.15f,1085,2.53f,-1428.15f,62);
            V("21 For two",1083,2.95f,-1428.15f,1087.24f,2,-1428.15f);
            V("22 Steam side",1086.9f,2.55f,-1429.66f,1087.51f,2.132f,-1428.77f,56);
            V("23 Short route",1052,3.55f,-1457,1038.9f,1.06f,-1457);
            V("24 Pontoon",1039,1.78f,-1452,1040,2.06f,-1436);
            V("25 Across the trays",1003.58f,1.97f,-1443,1059,4,-1438,61);
            V("26 Beneath the spars",1035.7f,.23f,-1440.48f,1032,-.6f,-1436.71f);
            V("27 From the sleepers",1039,1.78f,-1416,1058,6,-1432,74);
            V("28 River flags",1044,13,-1474,1065,6,-1445,69);
            V("29 Whole quay",984,32,-1498,1047,1,-1421);
            V("30 Station turn",1095,53.38f,-1338,1095,46,-1305);
            V("31 Landing",1073,2.72f,-1292,1073,7,-1252);
            V("32 North tree",1031,3.66f,-1269,1023,2.18f,-1261);
            V("33 Underpass",1077,2.89f,-1348,1062,4,-1393);
            V("34 Looking west",1060,3.58f,-1428,1046,2.19f,-1428);
            V("35 The floats",1038.97f,1.78f,-1427,1035,.03f,-1423,52);
            V("36 Homeward",1056.22f,3.54f,-1402,1055,5.6f,-1447);
        });
    }
 }
}
