using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Color peel=H("CF4619"),ivy=H("106450"),dory=H("EDAD27"),cork=H("D78444"),marine=H("193343"),eel=H("113C38"),canvasWhite=H("FAE6BD");
    Dictionary<int,Material> boatMats=new Dictionary<int,Material>();
    Material BoatMat(int k){
        if(boatMats.TryGetValue(k,out var mat))return mat;
        var sh=Shader.Find("Nightjar/Shipwright");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Shipwright shader missing");
        string path=CapeDir+"/"+new[]{"Pitch pine","Red iron","Cement","Oilcloth","Gunmetal"}[k]+".mat";
        mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(sh);AssetDatabase.CreateAsset(mat,path);}
        var name=new[]{"","blue_metal_plate","seaworn_sandstone_brick","rough_linen",""}[k];
        mat.mainTexture=k==0?SurfaceMap(0):k==4?SurfaceMap(2):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+name+"_diff_2k.jpg");
        if(!mat.mainTexture)throw new Exception(path);
        mat.SetVector("_Map",new Vector4(new[]{1.76f,3.25f,4.2f,.89f,1.72f}[k],
          new[]{2.75f,10.62f,3.45f,3.15f,6.64f}[k],k==1?.86f:.69f,new[]{.13f,.52f,.03f,.051f,.69f}[k]));
        mat.SetFloat("_Type",k);mat.SetVector("_Pier",CP(0,0));boatMats[k]=mat;return mat;
    }
    GameObject CapePart(string label,int k,bool solid=true,Transform target=null){
        if(verts.Count==0)throw new Exception("Empty Cape part "+label);
        var go=Mount(target?target:root,WorksMesh("Cape "+label),BoatMat(k),Vector3.zero,solid);
        if(target)go.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }
    void CapeSun(){
        var p=CP(0,0);
        var room=SunField(CapeDir+"/Cradle sun.asset",1536,1536,35-p.x-.42f*p.y,62-p.z-.295f*p.y,70,70,p.y-25,54);
        var field=SunField(CapeDir+"/Ramp sun.asset",512,1536,66-p.x-.42f*p.y,271-p.z-.295f*p.y,96,288,p.y-67,100);
        var feet=FloorContact(CP(0,17),.85f,CapeDir,"Boot rack");
        foreach(var m in boatMats.Values){
            m.SetTexture("_Near",room);m.SetTexture("_Far",field);m.SetTexture("_Feet",feet);EditorUtility.SetDirty(m);
        }
    }
 }
}
