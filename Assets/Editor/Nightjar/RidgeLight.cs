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
    readonly Dictionary<int,Material> postMats=new Dictionary<int,Material>();
    Material PostMat(int n){
        if(postMats.TryGetValue(n,out var m))return m;
        var shader=Shader.Find("Nightjar/Pigeon post");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check post shader");
        string path=RidgeDir+"/"+new[]{"Cedar","Worn gear","Kiln","Tissue","Beach pebble","Plumage"}[n]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var tex=new[]{"","blue_metal_plate","terracotta_floor_tiles","rough_linen","white_plaster_02","rough_linen"}[n];
        m.mainTexture=n==0?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Map",new Vector4(new[]{1.9f,2.47f,4.04f,.204f,.35f,.32f}[n],
            new[]{2.72f,10.61f,3.73f,3.26f,1.84f,3.26f}[n],
            new[]{.79f,.52f,.82f,.45f,.66f,.36f}[n],new[]{.072f,.38f,.129f,.057f,.08f,.102f}[n]));
        m.SetFloat("_Finish",n);postMats[n]=m;return m;
    }
    GameObject PostPart(string label,int n,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception(label+" empty");
        var go=Mount(t?t:root,WorksMesh("Ridge "+label),PostMat(n),Vector3.zero,solid);
        if(t)go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        return go;
    }
    void PostLight(){
        var p=PostPt(0,0);
        var sky=SunField(RidgeDir+"/Cupola.asset",2048,2048,25-p.x-.42f*p.y,25-p.z-.295f*p.y,50,50,p.y-12,35);
        var floor=FloorContact(p,.911f,RidgeDir,"Clerk","Desk contacts");
        var cellar=FloorContact(p-Y*8,8+postTop,RidgeDir,"Archive");
        if(floor==cellar)throw new Exception("Duplicate contact texture");
        // Slings was saved with one texture used for both the nursery and the drafting floor.
        var sling=new Keelhouse{root=GameObject.Find("/The Menders Loft").transform};
        var board=sling.FloorContact(Loom(0,0),.88f,SlingsDir,"Drafting","Drafting contacts");
        foreach(var m in sling.root.GetComponentsInChildren<MeshRenderer>().Select(r=>r.sharedMaterial).Distinct()){
            if(!m||m.shader.name!="Nightjar/Shellworks"||m.GetTexture("_Feet")==board)continue;
            m.SetTexture("_Feet",board);EditorUtility.SetDirty(m);
        }
        foreach(var m in postMats.Values){
            m.SetTexture("_Bench",sky);m.SetTexture("_Feet",floor);m.SetTexture("_Cellar",cellar);
            EditorUtility.SetDirty(m);
        }
    }
 }
}
