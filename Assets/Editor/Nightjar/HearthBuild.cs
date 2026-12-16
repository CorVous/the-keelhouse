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
    void GalleryHh(bool make){
        var street=P(26.73f,5,104);var bend=P(26.73f,5,86.57f);var end=P(46,5,86.57f);
        LandingBl(bend,4.01f,3.81f);LandingBl(end,4.09f,3.82f);
        JettyBl("Operator approach",street,bend);
        JettyBl("Operator gallery",bend,end);
        if(!make)return;
        roadPrefixBl="Hearth ";BuildRoadsBl();
    }
    static Material MaterialHh(){
        var shader=Shader.Find("Nightjar/Cloth district");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Hearth shader");
        string path=HhDir+"/Window light.mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;m.mainTexture=SurfaceMap(0);
        void Layer(string key,string rel){
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+rel+".jpg");
            if(!tex)throw new Exception(rel);
            m.SetTexture(key,tex);
        }
        Layer("_Linen","Spindle/rough_linen_diff_2k");Layer("_Plaster","Spindle/white_plaster_02_diff_2k");
        Layer("_Bronze","Swifts/Bronze");Layer("_Salt","Swifts/Salt");
        EditorUtility.SetDirty(m);return m;
    }
    [MenuItem("Tools/Nightjar/Build Hearth")]
    static void BuildHh(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=BlScene&&s.path!=HhScene))
            throw new Exception("Saved Bloom or Hearth required");
        if(!File.Exists(HhOut+"/Before/08 Forks.jpg"))throw new Exception("Capture the survey first");
        if(!AssetDatabase.IsValidFolder(HhDir))AssetDatabase.CreateFolder(Dir,"Hearth");
        var surface=MaterialHh();
        if(!File.Exists(HhScene)&&!AssetDatabase.CopyAsset(BlScene,HhScene))throw new Exception("Copy Bloom");
        if(s.path!=HhScene)s=EditorSceneManager.OpenScene(HhScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+HhRoot);if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,BlDir,HhDir,32);
        var k=new Keelhouse{root=new GameObject(HhRoot).transform,homeCoat=surface,shellSteps=surface,wetSurface=surface};
        var src=GameObject.Find("/"+BlRoot).transform;
        foreach(Transform c in src){
            if(c.name.StartsWith("Bloom House ")||c.name.StartsWith("Bloom Counter "))c.gameObject.SetActive(false);
            if(c.name.StartsWith("Bloom Landing oak ")||c.name.StartsWith("Bloom Planks ")){
                var f=c.GetComponent<MeshFilter>();
                if(f.sharedMesh.bounds.min.z>55&&f.sharedMesh.bounds.max.x<100)f.GetComponent<MeshRenderer>().sharedMaterial=surface;
            }
        }
        foreach(bool far in new[]{false,true}){
        k.farHh=far;
        for(int i=0;i<10;i++)new HearthBay(k,HhBase(i),HhSign(i),P(.46f,2.492f,8.19f)).Home(i);
        for(int i=0;i<8;i++)new HearthBay(k,HhCounter(i),i<4?1:-1,P(0,2.57f,7.03f)).Hall(i);
        new HearthBay(k,P(36,5,83.65f),1,P(0,2.938f,.9f)).Shaft();
        }
        k.farHh=false;k.GalleryHh(true);
        var sun=k.SunField(HhDir+"/Daylight.asset",2048,1536,55,-75,139,92,3,13);
        surface.SetTexture("_Field",sun);EditorUtility.SetDirty(surface);
        SouthHh(s,surface);CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Hearth save");
        ReviewHh();
    }
    [MenuItem("Tools/Nightjar/Save Hearth")]
    static void SaveHh(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HhScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Directory.CreateDirectory("Backups/Hearth");
        File.Copy(HhScene,"Backups/Hearth/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Hearth save");
    }
    [MenuItem("Tools/Nightjar/Review Hearth")]
    static void ReviewHh(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HhScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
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
        k.WetTrials(HhOut);
        var models=GameObject.Find("/"+HhRoot).GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(HhOut+"/Inventory.txt",models.Select(f=>f.name+" | "+ReachCount(f.sharedMesh)+" | "+f.GetComponent<MeshRenderer>().sharedMaterial.name+" | "+(f.GetComponent<MeshCollider>()?"solid":"detail")));
        HhPhotos(HhOut+"/After");
    }
 }
}
