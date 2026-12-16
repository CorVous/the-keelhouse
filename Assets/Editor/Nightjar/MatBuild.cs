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
    [MenuItem("Tools/Nightjar/Build Mat")]
    static void MatBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=EggScene&&s.path!=MatScene))throw new Exception("Saved Sieve or Mat required");
        if(!File.Exists(MatOut+"/Before/01 The lower fork.jpg"))throw new Exception("Survey Mat first");
        if(!AssetDatabase.IsValidFolder(MatDir))AssetDatabase.CreateFolder(Dir,"Mat");
        if(!File.Exists(MatScene)&&!AssetDatabase.CopyAsset(EggScene,MatScene))throw new Exception("Copy Sieve");
        if(s.path!=MatScene)s=EditorSceneManager.OpenScene(MatScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+MatName);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,EggDir,MatDir,32);
        string path=MatDir+"/Indigo.mat";
        var shader=Shader.Find("Nightjar/Last Mat");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Mat shader");
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(AssetDatabase.LoadAssetAtPath<Material>(SrDir+"/Washed linen.mat"));AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        string rushPath=MatDir+"/Reed screen.jpg";
        if(File.Exists(rushPath)){
            var ti=AssetImporter.GetAtPath(rushPath) as TextureImporter;
            if(!ti)throw new Exception("Import the reed screen first");
            // The fibres wander a little at the two ends. Turn each length back on itself.
            if(ti.wrapModeU!=TextureWrapMode.Mirror||ti.wrapModeV!=TextureWrapMode.Mirror||
                !ti.mipmapEnabled||!ti.sRGBTexture||ti.anisoLevel!=4||ti.maxTextureSize!=2048){
                ti.wrapMode=TextureWrapMode.Mirror;
                ti.mipmapEnabled=true;ti.sRGBTexture=true;ti.anisoLevel=4;
                ti.maxTextureSize=2048;ti.SaveAndReimport();
            }
        }
        var rush=AssetDatabase.LoadAssetAtPath<Texture2D>(rushPath);
        if(rush)m.SetTexture("_Rush",rush);
        m.SetFloat("_UseRush",rush?1:0);
        var k=new Keelhouse{root=new GameObject(MatName).transform,srCoat=m};
        k.MatWays(true);
        k.MatSlip(true);k.MatHouse(true);k.MatScreens();
        var field=k.SunField(MatDir+"/Mist.asset",1536,2048,248,101,54,108,-4,26);
        m.SetTexture("_Field",field);EditorUtility.SetDirty(m);
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Mat");
        MatReview();
    }
    [MenuItem("Tools/Nightjar/Save Mat")]
    static void MatSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MatScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(MatScene,"Library/NightjarReview/Mat "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Mat");
    }
    [MenuItem("Tools/Nightjar/Review Mat")]
    static void MatReview(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MatScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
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
        k.JettiesFn(false);k.PathsDw(false);k.SoilWalk(false);k.MudVisit();k.SrWays(false);k.SrRoom(false);k.EggWalk(false);k.MatWays(false);k.MatSlip(false);k.MatHouse(false);k.WetTrials(MatOut);
        var models=GameObject.Find("/"+MatName).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(MatOut+"/Inventory.txt",models.Select(f=>f.sharedMesh.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        MatRescue();MatViews(MatOut+"/After");
    }
 }
}
