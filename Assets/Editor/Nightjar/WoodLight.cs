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
    static readonly Color kelpW=H("17645F"),marlW=H("C3B587"),ironW=H("253F47"),dyeW=H("E45429"),goldW=H("EFB639"),slipW=H("97442E"),pearlW=H("FFF2D9");
    readonly Dictionary<int,Material> woodMats=new Dictionary<int, Material>();
    readonly List<Mesh> woodShade=new List<Mesh>();
    Material GroveMat(int k){
        if(woodMats.TryGetValue(k,out var m))return m;
        var sh=Shader.Find("Nightjar/Walking Wood");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Walking Wood shader");
        string path=MangroveDir+"/"+new[]{"Silt","Wet bark","Leaf","Oyster","Gantry","Board","Webbing","Strops"}[k]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,path);}
        m.shader=sh;
        string tile=new[]{"seaworn_sandstone_brick","","white_plaster_02","white_plaster_02","blue_metal_plate","","rough_linen","rough_linen"}[k];
        m.mainTexture=k==1||k==7?GroveReturn(k):k==5?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tile+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Wood",new Vector4(new[]{2.12f,1,.21f,2.62f,1.41f,1,.795f,.6f}[k],new[]{3.4f,2.72f,1.74f,1.74f,10.1f,2.64f,2.4f,2.4f}[k],new[]{.031f,.124f,.193f,.29f,.39f,.059f,.08f,.08f}[k],k));
        woodMats.Add(k,m);EditorUtility.SetDirty(m);return m;
    }
    void MangrovePart(string title,int kind,bool solid=false,bool casts=true){
        if(verts.Count==0)throw new Exception(title+" empty");
        var m=WorksMesh("Wood "+title);
        if(sunCoord.Count>0){
            if(sunCoord.Count!=m.vertexCount)throw new Exception(title+" UVs");
            m.SetUVs(0,sunCoord);sunCoord.Clear();EditorUtility.SetDirty(m);
        }
        Mount(root,m,GroveMat(kind),GroveOrigin,solid);
        if(casts)woodShade.Add(m);
    }
    void MangroveSky(){
        const int w=2048,h=3072;var heights=new ushort[w*h];int stamped=0;
        foreach(var mesh in woodShade){
            var points=mesh.vertices;var tris=mesh.triangles;
            for(int i=0;i<points.Length;i++){
                var p=points[i];
                points[i]=P((p.x+.67f*p.y+32)*w/72-.5f,(p.z-.39f*p.y+55)*h/104-.5f,p.y);
            }
            for(int i=0;i<tris.Length;i+=3){
                var a=points[tris[i]];var b=points[tris[i+1]];var c=points[tris[i+2]];
                float det=(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);
                if(Abs(det)<.00001f||Min(a.z,Min(b.z,c.z))>27||Max(a.z,Max(b.z,c.z))< -3)continue;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(w-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(h-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                var u=b-a;var v=c-a;
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                    float r=((x-a.x)*v.y-(y-a.y)*v.x)/det;
                    float s=((y-a.y)*u.x-(x-a.x)*u.y)/det;
                    if(r<0||s<0||s+r>1)continue;
                    int t=y*w+x;
                    var depth=(ushort)RoundToInt(65535*Clamp01((a.z+r*u.z+s*v.z+4)/32));
                    if(depth>heights[t])heights[t]=depth;
                }
                stamped++;
            }
        }
        string path=MangroveDir+"/Dapple.asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!tex){
            tex=new Texture2D(w,h,TextureFormat.R16,false,true){name="Dapple",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
            AssetDatabase.CreateAsset(tex,path);
        }
        tex.SetPixelData(heights,0);tex.Apply(false);EditorUtility.SetDirty(tex);
        foreach(var mat in woodMats.Values){mat.SetTexture("_Boughs",tex);EditorUtility.SetDirty(mat);}
        File.WriteAllText(MangroveOut+"/Dapple.txt",$"{w} x {h} R16. {stamped} non-degenerate triangles. {heights.Count(a=>a>0)} occupied samples.");
    }
 }
}
