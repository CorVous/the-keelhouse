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
    const string SwiftScene="Assets/Scenes/Keelhouse Swifts.unity",SwiftOut=Out+"/Swifts",SwiftDir=Dir+"/Swifts",SwiftRoot="The Swifts";
    static Vector3 SW(float x,float z,float y=0)=>P(230+x,267+292*162f/581+y,-808+z);
    static Texture2D GroveReturn(int kind){
        string path=MangroveDir+(kind==1?"/Red mangrove.jpg":"/Orange sling.jpg");
        var t=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!t)throw new Exception(path);
        return t;
    }
    static void InstallBark(){
        foreach(int k in new[]{1,7}){
            var tex=GroveReturn(k);
            var i=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex));
            if(i.anisoLevel!=8||i.wrapModeV!=TextureWrapMode.Mirror||!i.mipmapEnabled||i.maxTextureSize!=2048){
                i.anisoLevel=8;i.mipmapEnabled=true;i.maxTextureSize=2048;i.sRGBTexture=true;
                i.wrapModeU=TextureWrapMode.Repeat;i.wrapModeV=TextureWrapMode.Mirror;i.filterMode=FilterMode.Trilinear;
                i.textureCompression=TextureImporterCompression.CompressedHQ;i.SaveAndReimport();
            }
            var m=AssetDatabase.LoadAssetAtPath<Material>(MangroveDir+(k==1?"/Wet bark.mat":"/Strops.mat"));
            m.mainTexture=GroveReturn(k);EditorUtility.SetDirty(m);
        }
        AssetDatabase.SaveAssets();
        var lines=File.ReadAllLines(MangroveOut+"/Materials.txt");
        for(int j=0;j<lines.Length;j++){
            if(lines[j].Contains("| Wet bark |")||lines[j].Contains("| Strops |"))
                lines[j]=lines[j].Substring(0,lines[j].LastIndexOf('|')+2)+AssetDatabase.GetAssetPath(GroveReturn(lines[j].Contains("| Wet bark |")?1:7));
        }
        File.WriteAllLines(MangroveOut+"/Materials.txt",lines);
    }
    static void SwiftPairs(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void A(string name,float x,float z,float y,float tx,float tz,float ty,float f=66)=>shot(name,SW(x,z,y),SW(tx,tz,ty),f);
            A("01 Climbing",21,-19,-3.68f,-2,2,2);
            A("02 The inn",4,-22,6,0,3,3.6f,54);
            A("03 Arrival",21,0,1.68f,2,1,2.13f);
            A("04 High crossing",22,13.61f,5.44f,-4,11,4.98f);
            A("05 Brackets",-18,-22,-9,2,6,-1.7f,65);
            A("06 Viaduct",62,-55,16,1,1,-1,48);
            A("07 From below",7,1,-11,19,0,-13,61);
            A("08 The walk",23,9,4.09f,26,20,6,70);
        });
    }
    static void SwiftInventory(string file){
        var s=SceneManager.GetActiveScene();
        var rows=new List<string>{"shader\tmaterial\ttexture\trenderer\tmesh\tcentre\tsize"};
        foreach(var r in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>())){
            var f=r.GetComponent<MeshFilter>();if(!f||!f.sharedMesh)continue;
            foreach(var m in r.sharedMaterials){
                if(m&&m.shader&&m.shader.name.StartsWith("Nightjar/"))
                    rows.Add($"{m.shader.name}\t{AssetDatabase.GetAssetPath(m)}\t{(m.HasProperty("_MainTex")?AssetDatabase.GetAssetPath(m.mainTexture):"")}\t{r.name}\t{f.sharedMesh.name}\t{r.bounds.center:F1}\t{r.bounds.size:F1}");
            }
        }
        File.WriteAllLines(file,rows);
    }
    [MenuItem("Tools/Nightjar/Survey Swifts")]
    static void SurveySwift(){
        var s=SceneManager.GetActiveScene();if(s.path!=MangroveScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory(SwiftOut);InstallBark();
        var log=new List<string>();
        foreach(float z in new[]{-1.45f,0,1.45f,12.15f,13.6f,15.05f}){
            for(int k=0;k<14;k++){
                var p=SW(18.35f+k*.161f,z,11);
                if(Physics.Raycast(p,-Y,out var hit,24))log.Add($"{z} {hit.collider.name} {hit.point-SW(0,0):F3}");
            }
        }
        foreach(var c in Physics.OverlapBox(SW(0,6,1),P(17.6f,25,18),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))log.Add("Overlap "+c.name);
        File.WriteAllLines(SwiftOut+"/Survey.txt",log);
        SwiftInventory(SwiftOut+"/Materials before.tsv");SwiftPairs(SwiftOut+"/Before");WoodPhotos();
    }

 }
}
