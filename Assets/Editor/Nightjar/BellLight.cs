using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Color polish=H("EDB66E"),dullGold=H("935527"),kilnRed=H("923628"),vellum=H("EBCF9F");
    static readonly Color[] bellTones={H("B7804A"),H("AC7050"),H("8C7454"),H("97A480")};
    Dictionary<int,Material> castingMats=new Dictionary<int,Material>();
    Material FoundryMat(int n){
        if(castingMats.TryGetValue(n,out var m))return m;
        string path=BellDir+"/"+new[]{"Larch","Black steel","Firebrick","Bell metal","Canvas","Limewash","Hot iron","Pattern sand"}[n]+".mat";
        var sh=Shader.Find("Nightjar/Chandler");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Bell shader missing");
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,path);}
        var tex=new[]{"","blue_metal_plate","terracotta_floor_tiles","","rough_linen","white_plaster_02","","seaworn_sandstone_brick"}[n];
        m.mainTexture=n==0?SurfaceMap(0):tex==""?SurfaceMap(2):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tex+"_diff_2k.jpg");
        m.SetTexture("_Stain",AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/blue_metal_plate_diff_2k.jpg"));
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Map",new Vector4(new[]{1.99f,3.42f,4.8f,2.81f,.84f,4.43f,3.1f,4.61f}[n],
            new[]{2.72f,10.61f,3.73f,6.76f,3.26f,1.84f,6.76f,3.45f}[n],
            new[]{.81f,.66f,.74f,.76f,.71f,.66f,.35f,.65f}[n],new[]{.07f,.41f,.074f,.86f,.037f,.011f,.33f,.055f}[n]));
        m.SetFloat("_Finish",n);m.SetVector("_Dock",Found(0,0));castingMats[n]=m;return m;
    }
    GameObject BellPart(string label,int n,bool solid=true,Transform t=null){
        if(verts.Count==0)throw new Exception("Empty mesh "+label);
        var go=Mount(t?t:root,WorksMesh("Bell "+label),FoundryMat(n),Vector3.zero,solid);
        if(t)go.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }
    void BellSun(){
        var p=Found(0,0);
        var yard=SunField(BellDir+"/Foundry sun.asset",1024,2048,-p.x-.42f*p.y-6,89-p.z-.295f*p.y,152,304,p.y-17,85);
        var table=SunField(BellDir+"/Listening sun.asset",1024,768,-p.x-.42f*(p.y+16)-30,84-p.z-.295f*(p.y+16),40,30,p.y+12,21);
        var feet=FloorContact(Found(51,-68,16),.94f,BellDir,"Worn boards");
        foreach(var m in castingMats.Values){
            m.SetTexture("_Field",yard);m.SetTexture("_Bench",table);m.SetTexture("_Feet",feet);EditorUtility.SetDirty(m);
        }
    }
 }
}
