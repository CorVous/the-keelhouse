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
    static Material MaterialDw(){
        var shader=Shader.Find("Nightjar/Dew collector");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Dew shader");
        string path=DwDir+"/Copper and antler.mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;m.mainTexture=SurfaceMap(0);
        void Layer(string key,string rel){
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+rel+".jpg");
            if(!tex)throw new Exception(rel);
            m.SetTexture(key,tex);
        }
        Layer("_Linen","Rain Comb/leafy_grass_diff_2k");Layer("_Stone","Rain Comb/concrete_moss_diff_2k");
        Layer("_Bronze","Swifts/Bronze");Layer("_Salt","Swifts/Salt");
        EditorUtility.SetDirty(m);return m;
    }
    [MenuItem("Tools/Nightjar/Build Dew")]
    static void BuildDw(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=FnScene&&s.path!=DwScene))
            throw new Exception("Saved Fen or Dew required");
        if(!File.Exists(DwOut+"/Before/03 Mouth.jpg"))throw new Exception("Capture the survey first");
        if(!AssetDatabase.IsValidFolder(DwDir))AssetDatabase.CreateFolder(Dir,"Dew");
        var surface=MaterialDw();
        if(!File.Exists(DwScene)&&!AssetDatabase.CopyAsset(FnScene,DwScene))throw new Exception("Copy Fen");
        if(s.path!=DwScene)s=EditorSceneManager.OpenScene(DwScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+DwRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,FnDir,DwDir,32);
        var k=new Keelhouse{root=new GameObject(DwRoot).transform,dewSkin=surface};
        k.OpenDw();k.PathsDw(true);k.WindDw();k.PairDw(k.ChainsDw);
        k.MouthDw();k.TablesDw();k.PlantDw();
        var sun=k.SunField(DwDir+"/Daylight.asset",4096,1024,208,-1712,393,112,43,82);
        surface.SetTexture("_Field",sun);EditorUtility.SetDirty(surface);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Dew save");
        ReviewDw();
    }
    [MenuItem("Tools/Nightjar/Save Dew")]
    static void SaveDw(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DwScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Dew");
        File.Copy(DwScene,"Backups/Dew/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Dew save");
    }
    [MenuItem("Tools/Nightjar/Review Dew")]
    static void ReviewDw(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DwScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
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
        k.JettiesFn(false);k.PathsDw(false);k.WetTrials(DwOut);
        var models=GameObject.Find("/"+DwRoot).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(DwOut+"/Inventory.txt",models.Select(f=>f.sharedMesh.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        PhotosDw(DwOut+"/After");DetailDw();
    }
    static void DetailDw(){
        CaptureDistrict(DwOut+"/After",shot=>{
            var a=poolDw;var b=nookDw;var c=nurseryDw;var d=loftDw;
            Vector3 G(float t,float z,float y)=>FirmDw(t,z,y);
            shot("29 Entering",Dew(140,5,1.65f),Dew(159,16,2),80);
            shot("30 Catching air",G(147,20,61.87f),Dew(171,6,5),79);
            shot("31 Toward the wash",G(158,23,60.37f),a+Y*1.23f,75);
            shot("32 Open trough",a+P(-1.16f,1.64f,-.29f),a+P(-4.2f,1,-2.81f),60);
            shot("33 Under the trees",a+P(.4f,1.65f,2.7f),a+P(0,3,-17),78);
            shot("34 Chains",G(182,16,59.68f),Dew(174,6.29f,-3),77);
            shot("35 Shaded",G(184,8,59.14f),b+Y*1.63f,68);
            shot("36 Underbridge",b+P(0,1.65f,-2),a+Y*2,75);
            shot("37 Rest",b+P(0,1.64f,3.1f),b-Z*4,79);
            shot("38 Rising",G(206,29,62.63f),Dew(174,8,2),72);
            shot("39 Over the side",G(226,20,69.23f),Dew(174,21,-3),65);
            shot("40 Seed aisle",c+P(-7.51f,1.65f,.371f),c+P(7,1.59f,0),73);
            shot("41 The bench",c+P(-2.32f,1.6f,.65f),c+P(-.57f,1.19f,3.11f),61);
            shot("42 Three leaves",c+P(-.63f,1.47f,2.21f),c+P(-.22f,1.18f,3.09f),48);
            shot("43 Hanging pots",c+P(1.1f,1.62f,-1.1f),c+P(3.12f,2.75f,-3.5f),58);
            shot("44 Out to the bellows",c+P(-.3f,1.62f,-1.47f),Dew(310,-4,4),84);
            shot("45 Turning",G(332,-16,84.62f),c+Y*2.2f,73);
            shot("46 Loft",d-X*6.77f+Y*1.62f,d+P(2,1.8f,2),75);
            shot("47 Hanging tags",d+P(-1,1.64f,.42f),d+P(-3.8f,2.17f,2.74f),61);
            shot("48 Far view",d+Y*1.62f,Dew(220,0,0),49);
        });
    }
 }
}
