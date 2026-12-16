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
    readonly Dictionary<int,Material> mendMats=new Dictionary<int,Material>();
    Material MendMat(int n){
        if(mendMats.TryGetValue(n,out var m))return m;
        var shader=Shader.Find("Nightjar/Shellworks");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check shell shader");
        string path=SlingsDir+"/"+new[]{"Elm","Hardware","Flax","Chalk","Enamel","Lustre","Celadon","Leaves"}[n]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var tex=new[]{"","blue_metal_plate","rough_linen","white_plaster_02","blue_metal_plate","white_plaster_02","white_plaster_02","rough_linen"}[n];
        m.mainTexture=n==0?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Map",new Vector4(new[]{1.94f,3.24f,.36f,.81f,1.16f,4.86f,4.33f,1.77f}[n],
              new[]{2.72f,10.61f,3.26f,1.84f,10.61f,1.84f,1.84f,3.26f}[n],
              new[]{.76f,.53f,.76f,.37f,.41f,.48f,.48f,.53f}[n],new[]{.072f,.328f,.061f,.036f,.41f,.37f,.39f,.16f}[n]));
        m.SetFloat("_Finish",n);
        mendMats[n]=m;return m;
    }
    GameObject MendPart(string label,int n,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception(label+" empty");
        var go=Mount(t?t:root,WorksMesh("Slings "+label),MendMat(n),Vector3.zero,solid);
        if(t)go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        return go;
    }
    void LoftLight(){
        var west=SunField(SlingsDir+"/Split.asset",1536,2048,-366,1647,344,416,35,246);
        var east=SunField(SlingsDir+"/Leaf.asset",1280,1536,-549,1075,256,316,40,164);
        var floor=FloorContact(Loom(0,0),.88f,SlingsDir,"Drafting","Drafting contacts");
        var roots=FloorContact(NurseryM(0,0),.805f,SlingsDir,"Pots");
        foreach(var m in mendMats.Values){
            m.SetTexture("_Bench",west);m.SetTexture("_Leaf",east);m.SetTexture("_Feet",floor);m.SetTexture("_Roots",roots);
            EditorUtility.SetDirty(m);
        }
    }
 }
}
