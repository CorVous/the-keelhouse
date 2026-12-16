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
    Material wetSurface;
    readonly List<Vector4> wetUv=new List<Vector4>();
    int wetBoard;
    static readonly Color wetWhite=H("FFF8DB"),wetOchre=H("D59141"),wetRope=H("C8A477"),wetPine=H("90674B"),wetBlue=H("244566"),wetGreen=H("2A6661"),wetRust=H("B44727"),wetIron=H("172C30");
    void WetFinish(){
        var shader=Shader.Find("Nightjar/Low Road");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Low Road shader");
        const string file=WetDir+"/Tide marks.mat";
        wetSurface=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!wetSurface){wetSurface=new Material(shader){name="Tide marks"};AssetDatabase.CreateAsset(wetSurface,file);}
        var m=wetSurface;m.shader=shader;m.mainTexture=SurfaceMap(0);
        foreach(string key in new[]{"Bronze","Enamel","Salt","Indigo","Coral"}){
            var t=AssetDatabase.LoadAssetAtPath<Texture2D>(SwiftDir+"/"+key+".jpg");
            if(!t)throw new Exception(key);m.SetTexture("_"+key,t);
        }
        EditorUtility.SetDirty(m);
    }
    void WetTag(int kind){
        while(wetUv.Count<verts.Count)wetUv.Add(new Vector4(0,0,0,kind));
    }
    GameObject WetPart(string name,int kind=0,bool solid=false){
        if(verts.Count==0)throw new Exception(name);
        WetTag(kind);
        var mesh=WorksMesh("Low road "+name);
        mesh.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(mesh);
        return Mount(root,mesh,wetSurface,Vector3.zero,solid);
    }
    void WetBoard(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color hue,float thickness=.09f){
        WetTag(0);var drop=Y*thickness;
        if(Vector3.Cross(b-a,d-a).y<0){var t=a;a=d;d=t;t=b;b=c;c=t;}
        var step=++wetBoard;
        void WoodFace(Vector3 p,Vector3 q,Vector3 r,Vector3 s,int k){
            float l=Vector3.Distance(p,q),m=Vector3.Distance(s,r);int start=verts.Count;
            Face(p,q,r,s,k==41?hue:Color.Lerp(hue,wetIron,.24f));
            if(verts.Count==start)return;
            wetUv.Add(new Vector4(0,step+.015f,l,k));wetUv.Add(new Vector4(l,step+.015f,l,k));
            wetUv.Add(new Vector4(m,step+.985f,m,k));wetUv.Add(new Vector4(0,step+.985f,m,k));
        }
        WoodFace(a,b,c,d,41);WoodFace(d-drop,c-drop,b-drop,a-drop,43);
        WoodFace(b,a,a-drop,b-drop,43);WoodFace(d,c,c-drop,d-drop,43);
        Face(a,d,d-drop,a-drop,wetPine);Face(c,b,b-drop,c-drop,wetPine);WetTag(0);
    }
    void WetCord(Vector3 a,Vector3 b,float sag,float radius,Color tint,int steps=10){
        Vector3 Pt(float u)=>Vector3.Lerp(a,b,u)-Y*sag*(4*u*(1-u));
        for(int j=0;j<steps;j++)Drum(Pt(j/(float)steps),Pt((j+1f)/steps),radius,radius,tint,7,false);
    }
    void WetLoop(Vector3 centre,Vector3 horizontal,float radius,float gauge,Color colour,int segments=28){
        var n=Vector3.Cross(horizontal,Y).normalized;
        Vector3 Pt(int j,int k){
            float u=2*PI*j/segments,v=2*PI*k/9;
            return centre+(horizontal*Cos(u)+Y*Sin(u))*(radius+gauge*Cos(v))+n*(gauge*Sin(v));
        }
        for(int j=0;j<segments;j++)for(int k=0;k<9;k++)
            Face(Pt(j,k),Pt(j+1,k),Pt(j+1,k+1),Pt(j,k+1),colour);
    }
 }
}
