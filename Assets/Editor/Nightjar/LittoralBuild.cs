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
    [MenuItem("Tools/Nightjar/Build Littoral")]
    static void LitBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=MudScene&&s.path!=LitScene))
            throw new Exception("Saved Soil or Littoral required");
        if(!File.Exists(LitOut+"/Plan.tsv"))throw new Exception("Survey required");
        if(!AssetDatabase.IsValidFolder(LitDir))AssetDatabase.CreateFolder(Dir,"Littoral");
        var shader=Shader.Find("Nightjar/White Forest");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("White Forest shader");
        var path=LitDir+"/Tidal ivory.mat";var surface=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!surface){surface=new Material(shader);AssetDatabase.CreateAsset(surface,path);}
        surface.shader=shader;surface.enableInstancing=true;
        var src=AssetDatabase.LoadAssetAtPath<Material>(Dir+"/Bloom/Pale bank.mat");
        surface.SetTexture("_Growth",src.GetTexture("_Growth"));EditorUtility.SetDirty(surface);
        if(!File.Exists(LitScene)&&!AssetDatabase.CopyAsset(MudScene,LitScene))throw new Exception("Copy Soil");
        if(s.path!=LitScene)s=EditorSceneManager.OpenScene(LitScene,OpenSceneMode.Single);
        var old=GameObject.Find("/White Forest shores");if(old)Object.DestroyImmediate(old);
        ForkSurfaceMaps(s,MudDir,LitDir,32);
        var k=new Keelhouse{root=new GameObject("White Forest shores").transform,litSkin=surface};
        k.LitResize();k.LitPlant();k.LitRack();
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Littoral save");
        LitReview();
    }
    [MenuItem("Tools/Nightjar/Save Littoral")]
    static void LitSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LitScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(LitScene,"Library/NightjarReview/Littoral "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Littoral save");
    }
 }
}
