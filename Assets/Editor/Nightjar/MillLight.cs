using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    readonly Dictionary<int,Material> millMats=new Dictionary<int,Material>();
    Renderer millFloor;
    Material MillMat(int i){
        if(millMats.TryGetValue(i,out var m))return m;
        string path=MillDir+"/"+new[]{"Amber oak","Hinge bronze","Paper silk","Tile","Meadow","Linen","Water","Footboards","Canopy"}[i]+".mat";
        var shader=Shader.Find("Nightjar/Mulberry");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Mulberry shader unavailable");
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        Texture2D Fabric(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+name+"_diff_2k.jpg");
        m.mainTexture=i==0||i==7?SurfaceMap(0):i==1?SurfaceMap(2):i==2||i==5?Fabric("rough_linen"):i==3?Fabric("terracotta_floor_tiles"):
            i==4?AssetDatabase.LoadAssetAtPath<Texture2D>(RainDir+"/leafy_grass_diff_2k.jpg"):SurfaceMap(1);
        if(!m.mainTexture)throw new Exception("No surface for "+path);
        m.SetFloat("_Kind",i);m.SetFloat("_Pitch",62f);
        m.SetVector("_Map",new Vector4(new[]{2.21f,1.91f,1.68f,3.67f,3.21f,1.21f,4,2.4f,2.3f}[i],
            new[]{2.56f,6.8f,3.1f,8.91f,4,3.2f,2,2.56f,2}[i],i==8?.23f:.81f,i==1?.58f:i==7?.235f:.055f));
        millMats.Add(i,m);return m;
    }
    GameObject MillPart(string name,int id,bool solid=true,Transform parent=null){
        if(verts.Count==0)throw new Exception("No vertices "+name);
        return Mount(parent?parent:root,WorksMesh("Mill "+name),MillMat(id),Vector3.zero,solid);
    }
    partial void MillLight(){
        var c=Mill(0,0,0);
        var field=SunField(MillDir+"/Trusses.asset",1536,1536,63-c.x-.42f*c.y,63-c.z-.295f*c.y,126,126,c.y-6,52);
        var feet=FloorContact(Mill(-4,0,0),6.2f,MillDir,"Workshop contact");
        foreach(var m in millMats.Values){m.SetTexture("_Feet",feet);m.SetTexture("_Field",field);EditorUtility.SetDirty(m);}
    }
 }
}
