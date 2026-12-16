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
    readonly List<Mesh> buttonShade=new List<Mesh>();
    readonly Dictionary<int,Material> buttonMats=new Dictionary<int, Material>();
    readonly List<Vector2> cutUV=new List<Vector2>();
    static readonly Color nightB=H("213B52"),navyB=H("245474"),rustB=H("AB3725"),redB=H("CE4327"),goldB=H("E8A557"),oakB=H("B57241"),toastB=H("74402A");
    Material CutMat(int kind){
        if(buttonMats.TryGetValue(kind,out var m))return m;
        var sh=Shader.Find("Nightjar/Button House");
        if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Button shader");
        string file=ButtonDir+"/"+new[]{"Enamel","Oiled oak","Gunmetal","River pearl","Sailcloth"}[kind]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,file);}
        m.shader=sh;
        var tile=new[]{"white_plaster_02","","blue_metal_plate","white_plaster_02","rough_linen"}[kind];
        m.mainTexture=kind==1?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tile+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(file);
        m.SetVector("_Origin",pearlPier);
        m.SetVector("_Craft",new Vector4(new[]{.72f,1,.74f,.29f,.78f}[kind],new[]{1.74f,2.95f,10.1f,1.75f,2.25f}[kind],new[]{.09f,.035f,.34f,.48f,.03f}[kind],kind));
        buttonMats.Add(kind,m);EditorUtility.SetDirty(m);return m;
    }
    void CutPart(string label,int kind,bool solid=false,bool shade=true){
        var mesh=WorksMesh("Buttons "+label);
        if(cutUV.Count>0){
            if(mesh.vertexCount!=cutUV.Count)throw new Exception("Button UV "+label);
            mesh.SetUVs(0,cutUV);cutUV.Clear();EditorUtility.SetDirty(mesh);
        }
        Mount(root,mesh,CutMat(kind),pearlPier,solid);
        if(shade)buttonShade.Add(mesh);
    }
    // Each timber carries its own axis and offset in the shared oak texture.
    int oakNumber;
    void PlankB(Vector3 p,float w,float h,float d,Color c){
        int start=verts.Count;Block(p,w,h,d,c);
        Vector3 u=w>=h&&w>=d?X:h>d?Y:Z;
        var offset=new Vector2(Repeat(.38463f*oakNumber,1),Repeat(.62134f*oakNumber,1));oakNumber++;
        for(int i=start;i<verts.Count;i++){
            var n=normals[i];var v=Vector3.Cross(n,u);
            var a=v.sqrMagnitude<.1f?(u==X?Y:X):u;
            cutUV.Add(offset+new Vector2(Vector3.Dot(verts[i]-p,a)*.44f,Vector3.Dot(verts[i]-p,Vector3.Cross(n,a))*.95f));
        }
    }
    void ButtonLight(){
        const int w=2048,h=1536;
        var depths=new ushort[w*h];
        int edges=0;
        foreach(var m in buttonShade){
            var points=m.vertices;var tris=m.triangles;
            for(int i=0;i<points.Length;i++){
                var p=points[i];
                points[i]=P((p.x-1.48f*p.y+8)*w/15-.5f,(p.z-.41f*p.y-1.5f)*h/11-.5f,p.y);
            }
            for(int i=0;i<tris.Length;i+=3){
                var a=points[tris[i]];var b=points[tris[i+1]];var c=points[tris[i+2]];
                var u=b-a;var v=c-a;float det=u.x*v.y-u.y*v.x;
                if(Abs(det)<.00001f)continue;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(w-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(h-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                    float r=((x-a.x)*v.y-(y-a.y)*v.x)/det,s=((y-a.y)*u.x-(x-a.x)*u.y)/det;
                    if(r<0||s<0||r+s>1)continue;
                    int t=y*w+x;var z=(ushort)RoundToInt(65535*Clamp01((a.z+u.z*r+v.z*s+2)/8));
                    if(z>depths[t])depths[t]=z;
                }
                edges++;
            }
        }
        string path=ButtonDir+"/Eyelets.asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!tex){tex=new Texture2D(w,h,TextureFormat.R16,false,true){name="Eyelets",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};AssetDatabase.CreateAsset(tex,path);}
        tex.SetPixelData(depths,0);tex.Apply(false);EditorUtility.SetDirty(tex);
        foreach(var m in buttonMats.Values){m.SetTexture("_ScreenMap",tex);EditorUtility.SetDirty(m);}
        File.WriteAllText(ButtonOut+"/Light.txt",$"{w} x {h}, {edges} triangles projected, {depths.Count(v=>v>0)} samples.");
    }
 }
}
