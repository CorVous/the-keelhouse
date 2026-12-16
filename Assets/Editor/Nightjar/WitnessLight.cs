using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    readonly Dictionary<int,Material> fireClay=new Dictionary<int,Material>();
    void FirePart(string label,int kind,bool solid=true){
        if(!fireClay.TryGetValue(kind,out var m)){
            string path=WitnessDir+"/"+new[]{"Pavers","Bottle brick","Walnut","Bonts","Slip","Dyed linen","Glaze","Limewash"}[kind]+".mat";
            var sh=Shader.Find("Nightjar/Witness");
            if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Witness shader missing");
            m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,path);}
            m.mainTexture=kind==0||kind==5?AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+(kind==0?"terracotta_floor_tiles":"rough_linen")+"_diff_2k.jpg"):
                SurfaceMap(kind==2?0:kind==3?2:kind==6?3:1);
            if(!m.mainTexture)throw new Exception(path);
            m.SetFloat("_Kind",kind);m.SetVector("_Origin",Wt(0,0));
            m.SetVector("_Finish",new Vector4(new[]{3.33f,2.66f,1.84f,1.87f,1.54f,1.5f,1.52f,2.51f}[kind],
                new[]{8.61f,2.61f,2.35f,6.71f,2.41f,3.2f,2.64f,2.5f}[kind],kind==4?.43f:kind==1?.69f:.81f,kind==3?.68f:kind==6?.86f:.063f));
            fireClay.Add(kind,m);
        }
        Mount(root,WorksMesh("Witness "+label),m,Vector3.zero,solid);
    }
    void FireLight(){
        var c=Wt(0,0);
        var shadow=SunField(WitnessDir+"/Late shift.asset",1536,1536,28-c.x-.42f*c.y,2-c.z-.295f*c.y,66,66,c.y-4,50);
        var feet=FloorContact(Wt(0,34),5.4f,WitnessDir,"Yard contact");
        foreach(var m in fireClay.Values){
            m.SetTexture("_Feet",feet);m.SetTexture("_Field",shadow);EditorUtility.SetDirty(m);
        }
    }
 }
}
