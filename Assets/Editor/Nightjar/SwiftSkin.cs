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
    static readonly string[] skinKeys={"Vault","Enamel","Bronze","Salt","Coral","Copper","Indigo","Quilt"};
    static Texture2D SwiftMap(int k){
        foreach(string ext in new[]{".jpg",".png",".jpeg"}){
            var tx=AssetDatabase.LoadAssetAtPath<Texture2D>(SwiftDir+"/"+skinKeys[k]+ext);
            if(tx)return tx;
        }
        var path=new[]{Dir+"/Voices/Shell lime.jpg",TownDir+"/blue_metal_plate_diff_2k.jpg",Dir+"/Voices/Foundry bronze.jpg",RainDir+"/concrete_moss_diff_2k.jpg",TownDir+"/seaworn_sandstone_brick_diff_2k.jpg",TownDir+"/blue_metal_plate_diff_2k.jpg",TownDir+"/rough_linen_diff_2k.jpg",TownDir+"/rough_linen_diff_2k.jpg"}[k];
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static void SkinInstall(Scene s){
        var results=new List<string>();
        string dir=SwiftDir+"/Structure/";
        if(!AssetDatabase.IsValidFolder(SwiftDir+"/Structure"))AssetDatabase.CreateFolder(SwiftDir,"Structure");
        var plates=Enumerable.Range(0,4).Select(SwiftMap).ToArray();
        int fresh=0;
        for(int k=0;k<4;k++)if(AssetDatabase.GetAssetPath(plates[k]).StartsWith(SwiftDir+"/"))fresh+=1<<k;
        var copies=new Dictionary<string,Material>();
        foreach(var r in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true))){
            var arr=r.sharedMaterials;bool changed=false;
            for(int i=0;i<arr.Length;i++){
                var m=arr[i];if(!m||!m.HasProperty("_FinishKind"))continue;
                float kind=0;
                switch(m.shader.name){
                    case "Nightjar/Keelhouse Clay":if(m.GetFloat("_Water")==0)kind=1;break;
                    case "Nightjar/Outer Works":
                        if(m.name.StartsWith("Foundry bronze")||m.name=="Car enamel")kind=2;
                        if(m.name.StartsWith("Shell lime"))kind=1.25f;break;
                    case "Nightjar/Walking Wood":if(m.name=="Gantry")kind=2;break;
                    case "Nightjar/Causeways":kind=1;break;
                }
                if(kind==0)continue;
                string path=dir+m.name+".mat";
                if(!copies.TryGetValue(path,out var copy)){
                    copy=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(!copy){copy=new Material(m){name=m.name};AssetDatabase.CreateAsset(copy,path);}
                    if(copy!=m)copy.CopyPropertiesFromMaterial(m);
                    for(int j=0;j<4;j++)copy.SetTexture(new[]{"_VaultSkin","_PaintSkin","_GripSkin","_SaltSkin"}[j],plates[j]);
                    copy.SetFloat("_FinishKind",kind);copy.SetFloat("_NewSkins",fresh);copies[path]=copy;
                    EditorUtility.SetDirty(copy);
                }
                if(copy!=m){arr[i]=copy;changed=true;}
                results.Add(r.name+"\t"+m.name+"\t"+kind);
            }
            if(changed)r.sharedMaterials=arr;
        }
        File.WriteAllLines(SwiftOut+"/Structure.tsv",results);
    }
    static void SkinViews(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            shot("09 Abutment",SW(16.58f,-4.47f,2.88f),SW(17,-3.29f,2.84f),50);
            shot("10 Girders",SW(12.5f,-11,-17),SW(20,-10,-16),54);
            shot("11 In the car",P(207.64f,37.24f,-3298),P(208.96f,36.6f,-3297),63);
            shot("12 Beneath the landing",MW(-4.6f,-10,.31f),MW(-7.5f,-9.4f,.08f),58);
            shot("13 Railing",MW(7.86f,4.16f,1.81f),MW(6.32f,2.8f,1.61f),53);
            shot("14 At the edge",SW(19.83f,-9.5f,-1.65f),SW(17,-13,-4),61);
            shot("15 Shelter",MW(-20.92f,19.62f,2.4f),MW(-19.64f,25.41f,1.96f),47);
        });
    }
    void SwiftPart(Transform owner,string name,int cat,bool solid=false){
        if(verts.Count==0)throw new Exception("Empty "+name);
        var m=WorksMesh("Swifts "+name);
        var sh=Shader.Find("Nightjar/Swifts");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Swifts shader");
        string file=SwiftDir+"/"+skinKeys[cat]+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!mat){mat=new Material(sh);AssetDatabase.CreateAsset(mat,file);}
        var tex=SwiftMap(cat);
        if(!tex)throw new Exception("Missing texture for "+cat);
        mat.mainTexture=tex;mat.SetTexture("_Oak",SurfaceMap(0));
        mat.SetFloat("_Material",cat);
        mat.SetFloat("_Dyed",AssetDatabase.GetAssetPath(tex).StartsWith(SwiftDir+"/")?1:0);
        EditorUtility.SetDirty(mat);Mount(owner,m,mat,SW(0,0),solid);
    }
 }
}
