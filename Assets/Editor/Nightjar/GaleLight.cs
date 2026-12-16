using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    readonly Dictionary<int,Material> lidoMats=new Dictionary<int,Material>();
    Material LidoMat(int i){
        if(lidoMats.TryGetValue(i,out var m))return m;
        string file=GaleDir+"/"+new[]{"Enamel","Shell","Steel","Ceramic","Tide","Teak"}[i]+".mat";
        var sh=Shader.Find(i==4?"Nightjar/Floatline":"Nightjar/Lido");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Missing lido shader "+i);
        m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,file);}
        m.mainTexture=SurfaceMap(i==5?0:i==2?2:i==3?3:1);
        m.SetFloat("_Kind",i);
        m.SetVector("_Map",new Vector4(new[]{2f,5f,2f,2.77f,3f,2f}[i],
            new[]{2.4f,2.6f,6.8f,2.62f,2f,2.56f}[i],i==2||i==5?.81f:.47f,i==2?.46f:.14f));
        lidoMats[i]=m;return m;
    }
    void LidoPart(string label,int i,bool solid=true){
        var go=Mount(root,WorksMesh("Lido "+label),LidoMat(i),Vector3.zero,solid);
        if(i==4)go.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    void WindLight(){
        var c=Bath(0,0,0);var field=SunField(GaleDir+"/Day.asset",2048,1024,109-c.x,64-c.z,240,128,-7,97);
        foreach(var m in lidoMats.Values){m.SetTexture("_Field",field);EditorUtility.SetDirty(m);}
        var sea=GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshRenderer>();
        var original=AssetDatabase.LoadAssetAtPath<Material>(Dir+"/Inlet.mat");
        string path=GaleDir+"/Wind waves.mat";var surf=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!surf){surf=new Material(original);AssetDatabase.CreateAsset(surf,path);}
        var shader=Shader.Find("Nightjar/Windwater");if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("No sea");
        surf.shader=shader;EditorUtility.SetDirty(surf);sea.sharedMaterial=surf;
    }
 }
}
