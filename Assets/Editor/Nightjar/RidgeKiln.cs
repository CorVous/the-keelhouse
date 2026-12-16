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
    [MenuItem("Tools/Nightjar/Apply bottle brick")]
    static void ApplyBottleBrick(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=RidgeScene)throw new Exception("Open Ridge in Edit mode");
        string file=WitnessDir+"/Kiln brick.jpg";
        var imp=AssetImporter.GetAtPath(file) as TextureImporter;
        if(!imp)throw new Exception("Brick image missing");
        imp.textureType=TextureImporterType.Default;imp.sRGBTexture=true;imp.alphaSource=TextureImporterAlphaSource.None;
        imp.npotScale=TextureImporterNPOTScale.None;imp.maxTextureSize=2048;imp.mipmapEnabled=true;imp.anisoLevel=4;
        imp.wrapMode=TextureWrapMode.Repeat;imp.filterMode=FilterMode.Trilinear;
        imp.textureCompression=TextureImporterCompression.CompressedHQ;CompressPost(imp);imp.SaveAndReimport();
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        var m=AssetDatabase.LoadAssetAtPath<Material>(WitnessDir+"/Bottle brick.mat");
        if(!m||!tex||ShaderUtil.ShaderHasError(m.shader)||!m.HasProperty("_Laid")||tex.width!=tex.height*2)throw new Exception("Kiln import");
        var targets=GameObject.Find("/"+WitnessName).GetComponentsInChildren<MeshRenderer>().Where(o=>o.sharedMaterial==m).ToArray();
        if(targets.Length!=2)throw new Exception("Two kiln meshes expected: "+targets.Length);
        void Check(Action<string,Vector3,Vector3,float> shot){
            foreach(bool laid in new[]{false,true}){
                m.SetFloat("_Laid",laid?1:0);
                string key=laid?"New ":"Old ";
                var q=Firing;
                shot(key+"entry",Wt(-1.41f,17.9f,1.63f),q+Y*1.53f,69);
                shot(key+"courses",q+Rad(-2.84f)*7.71f+Y*1.64f,q+Rad(-2.69f)*5.91f+Y*1.69f,60);
                shot(key+"annulus",q+Rad(-2.6f)*4.47f+Y*1.64f,q+Rad(-2.33f)*5.51f+Y*1.67f,69);
                shot(key+"join",q-X*7.83f+Y*1.62f,q+Y*1.63f,72);
                shot(key+"bottle",Wt(-18.21f,26,1.63f),Wt(-12.84f,19,3.87f),73);
                shot(key+"second",Wt(-2.26f,44.63f,1.63f),Wt(-8,45,1.58f),69);
            }
        }
        string outDir=RidgeOut+"/Clay";Directory.CreateDirectory(outDir);
        var prev=m.GetTexture("_Kiln");var value=m.GetFloat("_Laid");
        try{
            m.SetTexture("_Kiln",tex);
            CaptureDistrict(outDir,Check);
            EditorUtility.SetDirty(m);AssetDatabase.SaveAssets();
        }catch{m.SetFloat("_Laid",value);m.SetTexture("_Kiln",prev);throw;}
        File.WriteAllLines(outDir+"/Import.txt",new[]{file,$"{tex.width} x {tex.height}, {tex.mipmapCount} mips, {tex.format}, {tex.wrapMode}, {tex.filterMode}"}.Concat(targets.Select(o=>o.name)));
    }
 }
}
