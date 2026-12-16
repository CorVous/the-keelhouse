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
    static void CompressPost(TextureImporter imp){
        var win=imp.GetPlatformTextureSettings("Standalone");
        win.name="Standalone";win.maxTextureSize=2048;win.overridden=true;
        win.format=TextureImporterFormat.BC7;win.compressionQuality=90;
        imp.SetPlatformTextureSettings(win);
    }
    [MenuItem("Tools/Nightjar/Apply pigeon paint")]
    static void PaintPigeons(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=RidgeScene)throw new Exception("Open Ridge in Edit mode");
        string file=RidgeDir+"/Return paint.jpg";
        var imp=AssetImporter.GetAtPath(file) as TextureImporter;
        if(!imp)throw new Exception("Missing paint");
        imp.textureType=TextureImporterType.Default;imp.sRGBTexture=true;imp.alphaSource=TextureImporterAlphaSource.None;
        imp.npotScale=TextureImporterNPOTScale.None;imp.maxTextureSize=2048;imp.mipmapEnabled=true;imp.anisoLevel=4;
        imp.wrapMode=TextureWrapMode.Clamp;imp.filterMode=FilterMode.Trilinear;
        imp.textureCompression=TextureImporterCompression.CompressedHQ;CompressPost(imp);imp.SaveAndReimport();
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        var m=AssetDatabase.LoadAssetAtPath<Material>(RidgeDir+"/Plumage.mat");
        if(!m||!tex||ShaderUtil.ShaderHasError(m.shader)||!m.HasProperty("_Painted")||tex.width!=tex.height)throw new Exception("Paint import");
        var k=new Keelhouse{root=GameObject.Find("/The Return Post").transform};
        k.PostBirds(false,true);
        m.SetTexture("_PostPaint",tex);m.SetFloat("_Painted",1);
        EditorUtility.SetDirty(m);AssetDatabase.SaveAssets();
        string outDir=RidgeOut+"/Clay";Directory.CreateDirectory(outDir);
        File.WriteAllLines(outDir+"/Flock.txt",new[]{file,$"{tex.width} x {tex.height}, {tex.mipmapCount} mips, {tex.format}, {tex.wrapMode}, {tex.filterMode}",
            $"{k.loftBirds.Count} birds, {k.flightUV.Count} projected vertices"});
        CaptureDistrict(outDir,shot=>{
            var q=Paper(1.236f,-.123f,.204f);
            foreach(int a in new[]{0,55,108,168,209,290}){
                shot($"Bird {a}",q+OutD(a)*.76f+Y*.057f,q,33);
            }
            shot("Bird top",q+Y*.91f+X*.108f,q,38);
        });
    }
 }
}
