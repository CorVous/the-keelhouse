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
    readonly Dictionary<int,Material> panMats=new Dictionary<int,Material>();
    Material PanMat(int n){
        if(panMats.TryGetValue(n,out var m))return m;
        var shader=Shader.Find("Nightjar/Saltern");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check saltern shader");
        string path=PansDir+"/"+new[]{"Salted oak","Winch","Jute","Crystals","Enamel","Brine","Beds","Mist nets"}[n]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var tex=new[]{"","blue_metal_plate","rough_linen","white_plaster_02","blue_metal_plate","white_plaster_02","white_plaster_02","rough_linen"}[n];
        m.mainTexture=n==0?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Map",new Vector4(new[]{2.06f,3.34f,.46f,.72f,1.64f,1.74f,4.87f,1.91f}[n],
            new[]{2.72f,10.61f,3.26f,1.84f,10.61f,1.84f,1.84f,3.26f}[n],
            new[]{.79f,.69f,.78f,.46f,.27f,.34f,.77f,.74f}[n],new[]{.049f,.29f,.035f,.61f,.46f,.82f,.04f,.054f}[n]));
        m.SetFloat("_Finish",n);m.SetInt("_Depth",n==5?0:1);
        m.SetInt("_Src",n==5?5:1);m.SetInt("_Dst",n==5?10:0);
        m.renderQueue=n==5?3000:2000;m.SetOverrideTag("RenderType",n==5?"Transparent":"Opaque");
        panMats[n]=m;return m;
    }
    GameObject PanPart(string label,int n,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception(label+" empty");
        var go=Mount(t?t:root,WorksMesh("Pans "+label),PanMat(n),Vector3.zero,solid);
        if(t||n==5)go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        return go;
    }
    void SaltLight(){
        var p=SB(0,0);
        var hut=SunField(PansDir+"/Shutter light.asset",1536,1536,17-p.x-.42f*p.y,19-p.z-.295f*p.y,36,36,p.y-5,16);
        var feet=FloorContact(p,.92f,PansDir,"Floor wear");
        var sails=AssetDatabase.LoadAssetAtPath<Texture2D>(WorksDir+"/Sail shadows.asset");
        foreach(var m in panMats.Values){
            m.SetTexture("_Field",sails);m.SetTexture("_Bench",hut);m.SetTexture("_Feet",feet);EditorUtility.SetDirty(m);
        }
    }
 }
}
