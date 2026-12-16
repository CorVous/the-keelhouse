using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    readonly Dictionary<int,Material> fireMats=new Dictionary<int,Material>();
    Material FireMat(int n){
        if(fireMats.TryGetValue(n,out var m))return m;
        var shader=Shader.Find("Nightjar/Last Fire");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Missing reef shader");
        string path=ReefDir+"/"+new[]{"Sanded oak","Hull","Soot","Net float","Cotton","Shell limestone","Coals","Rib","Tea steam","Flame"}[n]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var tex=new[]{"","blue_metal_plate","blue_metal_plate","","rough_linen","seaworn_sandstone_brick","","white_plaster_02","rough_linen",""}[n];
        m.mainTexture=n==0?SurfaceMap(0):tex==""?SurfaceMap(2):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        m.SetTexture("_Stain",AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/terracotta_floor_tiles_diff_2k.jpg"));
        if(!m.mainTexture||!m.GetTexture("_Stain"))throw new Exception(path);
        m.SetVector("_Map",new Vector4(new[]{2.06f,3.34f,1.17f,.85f,.47f,6.2f,.56f,4.5f,1f,1f}[n],
            new[]{2.72f,10.61f,10.61f,6.76f,3.26f,3.45f,6.76f,1.84f,1f,1f}[n],
            new[]{.82f,.67f,.73f,.47f,.61f,.76f,.4f,.64f,0,0}[n],new[]{.053f,.29f,.141f,.93f,.028f,.048f,.28f,.072f,0,0}[n]));
        m.SetFloat("_Finish",n);fireMats[n]=m;return m;
    }
    GameObject ReefPart(string label,int n,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception(label+" empty");
        var go=Mount(t?t:root,WorksMesh("Fire "+label),FireMat(n),Vector3.zero,solid);
        if(t||n>=8)go.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }
    void ReefSun(){
        var main=SunField(ReefDir+"/Grotto light.asset",2048,2048,-302,3116,480,552,-48,247);
        var hut=SunField(ReefDir+"/Rafter light.asset",1024,1024,-402,2862,30,26,1,14);
        var feet=FloorContact(FP(0,0),.51f,ReefDir,"Hearth contacts");
        foreach(var m in fireMats.Values){
            m.SetTexture("_Field",main);m.SetTexture("_Bench",hut);m.SetTexture("_Feet",feet);EditorUtility.SetDirty(m);
        }
        var water=GameObject.Find(Root+"/13  Tidal datum").GetComponent<Renderer>();
        var source=AssetDatabase.LoadAssetAtPath<Material>(GaleDir+"/Wind waves.mat");
        var path=ReefDir+"/Shallows.mat";
        var sea=AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader=Shader.Find("Nightjar/Keelwater");if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Keelwater");
        if(!sea){sea=new Material(shader);AssetDatabase.CreateAsset(sea,path);}
        sea.shader=shader;sea.SetFloat("_Water",1);
        sea.SetTexture("_SunHeights",source.GetTexture("_SunHeights"));sea.SetVector("_Projection",source.GetVector("_Projection"));
        sea.SetTexture("_Field",main);water.sharedMaterial=sea;EditorUtility.SetDirty(sea);
    }
 }
}
