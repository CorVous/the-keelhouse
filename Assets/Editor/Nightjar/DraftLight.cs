using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Color seaCopper=H("397F7A"),bellMetal=H("C77941"),redLead=H("DA5023"),seaBlack=H("103746"),wetTeal=H("20595C"),waveWhite=H("FFEFD3");
    readonly Dictionary<int,Material> brassMats=new Dictionary<int,Material>();
    Material DraftMat(int i){
        if(brassMats.TryGetValue(i,out var mat))return mat;
        string path=DraftDir+"/"+new[]{"Green copper","Black iron","Oak","Saltstone","Glass cloth","Oilskin","Canvas","Water"}[i]+".mat";
        var sh=Shader.Find("Nightjar/Wind scoop");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Check Draft shader");
        mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(sh);AssetDatabase.CreateAsset(mat,path);}
        Texture2D Map(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+name+"_diff_2k.jpg");
        mat.mainTexture=i==0?Map("blue_metal_plate"):i==2?SurfaceMap(0):i==3?Map("seaworn_sandstone_brick"):i==4||i==6?Map("rough_linen"):SurfaceMap(2);
        if(!mat.mainTexture)throw new Exception("Missing map "+path);
        mat.SetVector("_Finish",new Vector4(new[]{5f,1.84f,2.53f,4.94f,1.5f,2.61f,1.82f,1.37f}[i],
            new[]{10.75f,6.71f,2.64f,3.5f,3.32f,6.71f,3.1f,6.71f}[i],i==0?.82f:.66f,i==0?.56f:i==1?.72f:i==5?.34f:.063f));
        mat.SetVector("_Origin",Air(0,0));mat.SetFloat("_Kind",i);brassMats.Add(i,mat);
        return mat;
    }
    GameObject DraftPart(string id,int k,bool solid=true,Transform holder=null){
        if(verts.Count==0)throw new Exception("Empty part "+id);
        return Mount(holder?holder:root,WorksMesh("Draft "+id),DraftMat(k),Vector3.zero,solid);
    }
    void DraftLight(){
        var p=Air(0,0);
        var shade=SunField(DraftDir+"/Apron shade.asset",1536,1536,-p.x-.42f*p.y-106,46-p.z-.295f*p.y,196,196,p.y-6,129);
        var lib=SunField(DraftDir+"/Library sun.asset",768,768,229-p.x-.42f*(p.y+insideH),15-p.z-.295f*(p.y+insideH),30,30,p.y+insideH-4,16);
        var feet=FloorContact(Loggia(0,0),.97f,DraftDir,"Reading table");
        foreach(var m in brassMats.Values){
            m.SetTexture("_Shade",shade);
            m.SetTexture("_Library",lib);
            m.SetTexture("_Feet",feet);
            EditorUtility.SetDirty(m);
        }
    }
 }
}
