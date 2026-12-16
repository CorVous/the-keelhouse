using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    readonly Dictionary<int,Material> rainMats=new Dictionary<int,Material>();
    Material RainMat(int id){
        if(rainMats.TryGetValue(id,out var m))return m;
        var name=new[]{"rock_face_03","mossy_rock","rocky_trail","concrete_moss","leafy_grass","oak","copper","fern","thread","runoff"}[id];
        var file=RainDir+"/"+name+".mat";
        var shader=Shader.Find("Nightjar/Catchment");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Missing catchment shader");
        m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,file);}
        if(id<5){
            string src=RainDir+"/"+name+"_diff_2k.jpg";
            var imp=AssetImporter.GetAtPath(src) as TextureImporter;
            if(!imp)throw new Exception(src);
            if(imp.maxTextureSize!=1024||imp.anisoLevel!=4||!imp.mipmapEnabled||imp.wrapMode!=TextureWrapMode.Repeat){
                imp.maxTextureSize=1024;imp.anisoLevel=4;imp.sRGBTexture=imp.mipmapEnabled=true;imp.wrapMode=TextureWrapMode.Repeat;
                imp.textureCompression=TextureImporterCompression.Compressed;imp.alphaSource=TextureImporterAlphaSource.None;imp.SaveAndReimport();
            }
            m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(src);
        }else m.mainTexture=SurfaceMap(id==5?0:id==6?2:1);
        m.SetFloat("_Kind",id);
        m.SetVector("_Map",new Vector4(new[]{13,5.6f,3.1f,4.6f,3.2f,1.55f,2,1,1,6}[id],new[]{5.9f,5,6,9,4,2.56f,6.8f,2,2,2}[id],
            id>=7?.28f:.84f,id==6?.47f:.06f));
        rainMats.Add(id,m);return m;
    }
    void RainPart(string name,int id,bool solid=true){
        if(verts.Count==0)throw new Exception("Empty "+name);
        Mount(root,WorksMesh("Rain "+name),RainMat(id),Vector3.zero,solid);
    }
    partial void RainLight(){
        var field=SunField(RainDir+"/Sun.asset",2048,1024,-884,-600,760,380,-8,190);
        var feet=FloorContact(P(1160,16.5f,765),3.5f,RainDir,"Washhouse footprints");
        foreach(var m in rainMats.Values){m.SetTexture("_Feet",feet);m.SetTexture("_Field",field);EditorUtility.SetDirty(m);}
    }
 }
}
