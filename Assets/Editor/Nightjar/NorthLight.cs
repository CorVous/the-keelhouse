using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    Dictionary<int,Material> wrackMats=new Dictionary<int,Material>();
    Material WrackMat(int n){
        if(wrackMats.TryGetValue(n,out var m))return m;
        string path=NorthDir+"/"+new[]{"Larch","Black steel","Firebrick","North metal","Canvas","Limewash","Hot iron","Granite","Inlet","Glass","Leaves","Wash"}[n]+".mat";
        var sh=Shader.Find(n==8||n==9||n==11?"Nightjar/Pressure glass":"Nightjar/Rookery");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("North shader missing");
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,path);}
        m.shader=sh;
        if(n==8){
            var water=GameObject.Find(Root+"/13  Tidal datum").GetComponent<Renderer>().sharedMaterial;
            m.SetTexture("_SunHeights",water.GetTexture("_SunHeights"));m.SetVector("_Projection",water.GetVector("_Projection"));
        }
        if(n==8||n==9||n==11){m.SetFloat("_Water",n==8?1:n==11?2:0);m.SetVector("_Dock",Wr(0,0,0));m.renderQueue=n==8?2990:n==11?3000:3010;m.mainTexture=SurfaceMap(2);wrackMats[n]=m;return m;}
        int idx=n==10?4:n;
        var tex=new[]{"","blue_metal_plate","terracotta_floor_tiles","","rough_linen","white_plaster_02","","seaworn_sandstone_brick"}[idx];
        m.mainTexture=n==0?SurfaceMap(0):tex==""?SurfaceMap(2):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        m.SetTexture("_Stain",AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/blue_metal_plate_diff_2k.jpg"));
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Map",new Vector4(new[]{1.99f,3.42f,4.8f,2.81f,.84f,4.43f,3.1f,4.61f}[idx],
            new[]{2.72f,10.61f,3.73f,6.76f,3.26f,1.84f,6.76f,3.45f}[idx],
            new[]{.81f,.66f,.74f,.76f,.71f,.66f,.35f,.65f}[idx],new[]{.07f,.41f,.074f,.86f,.037f,.011f,.33f,.055f}[idx]));
        m.SetFloat("_Finish",n);m.SetVector("_Dock",Wr(0,0,0));wrackMats[n]=m;return m;
    }
    GameObject WrackPart(string label,int n,bool solid=true,Transform t=null){
        if(verts.Count==0)throw new Exception("Empty mesh "+label);
        var go=Mount(t?t:root,WorksMesh("North "+label),WrackMat(n),Vector3.zero,solid);
        if(t||n==8||n==9||n==11)go.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }
    void NorthSun(){
        var p=Wr(0,0,0);
        var all=SunField(NorthDir+"/Sun.asset",1536,1536,-p.x-16,96-p.z,192,192,-24,100);
        var shed=SunField(NorthDir+"/Shelter.asset",1024,1024,-p.x-68,32-p.z,48,48,-7,24);
        var feet=FloorContact(Wr(96,-8),.92f,NorthDir,"Wet tracks");
        foreach(var pair in wrackMats){
            var m=pair.Value;
            if(pair.Key!=8&&pair.Key!=9&&pair.Key!=11){m.SetTexture("_Field",all);m.SetTexture("_Bench",shed);m.SetTexture("_Feet",feet);}
            EditorUtility.SetDirty(m);
        }
    }
 }
}
