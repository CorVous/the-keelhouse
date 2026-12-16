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
    readonly Dictionary<int,Material> playMats=new Dictionary<int,Material>();
    Material PlayMat(int n){
        if(playMats.TryGetValue(n,out var m))return m;
        var shader=Shader.Find(n==6?"Nightjar/Cast silk":"Nightjar/Pageant");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check theatre shaders");
        string path=LanternDir+"/"+new[]{"Ash boards","Rivets","Cushions","Clay","Storm silk","Pierced copper","Silhouette"}[n]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var tex=new[]{"","blue_metal_plate","rough_linen","terracotta_floor_tiles","rough_linen","blue_metal_plate","rough_linen"}[n];
        m.mainTexture=n==0?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(path);
        if(n!=6){
            m.SetVector("_Map",new Vector4(new[]{1.82f,2.94f,.47f,2.3f,1.09f,.51f}[n],
                new[]{2.72f,10.61f,3.26f,4.67f,3.26f,10.61f}[n],
                new[]{.77f,.7f,.86f,.69f,.42f,.51f}[n],new[]{.076f,.33f,.054f,.13f,.035f,.42f}[n]));
            m.SetFloat("_Finish",n);
        }
        playMats[n]=m;return m;
    }
    GameObject StagePart(string label,int n,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception(label+" empty");
        var mesh=WorksMesh("Lantern "+label);
        var go=Mount(t?t:root,mesh,PlayMat(n),Vector3.zero,solid);
        if(t||n==4)go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        if(n==5){
            // Expand to include the cone from the horn lantern through this moving object to the screen.
            var bounds=mesh.bounds;bounds.Expand(P(1.51f,1.65f,2.24f));mesh.bounds=bounds;
            var cast=Mount(t,mesh,PlayMat(6),Vector3.zero);
            cast.name+=" cast";
            cast.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
        return go;
    }
    void PlayhouseLight(){
        var p=LC(0,0);
        var light=SunField(LanternDir+"/Afternoon.asset",1536,1536,18-p.x-.42f*p.y,17-p.z-.295f*p.y,36,36,p.y-4,15);
        var feet=FloorContact(p,.396f,LanternDir,"Step contact");
        foreach(var kv in playMats){
            if(kv.Key!=6){kv.Value.SetTexture("_Bench",light);kv.Value.SetTexture("_Feet",feet);}
            EditorUtility.SetDirty(kv.Value);
        }
    }
 }
}
