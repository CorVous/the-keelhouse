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
    static readonly Color limewash=H("F9DA9D"),peelS=H("FDB312"),caneS=H("925532"),huskS=H("433224"),inkS=H("144549"),tealS=H("128378"),clayS=H("AA4328"),turmeric=H("DB8F2D"),milkS=H("FFF4CB");
    readonly Dictionary<int,Material> citrusMats=new Dictionary<int,Material>();
    readonly List<Vector2> sunCoord=new List<Vector2>();
    readonly List<Mesh> castsSun=new List<Mesh>();
    Material CitrusMat(int k){
        if(citrusMats.TryGetValue(k,out var m))return m;
        var sh=Shader.Find("Nightjar/Borrowed daylight");if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Sun shader");
        string file=CitrusDir+"/"+new[]{"Stucco","Oak","Iron","Floor","Leaves","Lemon","Pearl","Delft","Earth","Brick","Shutter"}[k]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(sh);AssetDatabase.CreateAsset(m,file);}
        m.shader=sh;
        var tile=new[]{"white_plaster_02","","blue_metal_plate","seaworn_sandstone_brick","white_plaster_02","white_plaster_02","white_plaster_02","white_plaster_02","seaworn_sandstone_brick","terracotta_floor_tiles","blue_painted_planks"}[k];
        m.mainTexture=k==1?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+tile+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(file);
        m.SetVector("_Lime",new Vector4(new[]{1.72f,1.3f,1,.99f,.285f,.154f,1.9f,.46f,.64f,1.6f,1.16f}[k],
            new[]{1.75f,2.86f,10.4f,4.66f,1.62f,1.78f,1.67f,1.78f,3.41f,4.2f,7.04f}[k],
            new[]{.016f,.032f,.46f,.022f,.21f,.116f,.39f,.24f,.013f,.095f,.075f}[k],k));
        citrusMats.Add(k,m);EditorUtility.SetDirty(m);return m;
    }
    void SunPart(string title,int kind,bool solid=false,bool shade=true){
        if(verts.Count==0)throw new Exception(title);
        var mesh=WorksMesh("Sun "+title);
        if(sunCoord.Count!=0){
            if(sunCoord.Count!=mesh.vertexCount)throw new Exception(title+" UV "+sunCoord.Count+" vs "+mesh.vertexCount);
            mesh.SetUVs(0,sunCoord);sunCoord.Clear();EditorUtility.SetDirty(mesh);
        }
        Mount(root,mesh,CitrusMat(kind),Vector3.zero,solid);
        if(shade)castsSun.Add(mesh);
    }
    // Orthographic depth in the direction of the borrowed beam. Includes both sides of leaves.
    void Canopy(){
        const int w=1536,h=2048;var heights=new ushort[w*h];int stamped=0;
        foreach(var mesh in castsSun){
            var points=mesh.vertices;var tris=mesh.triangles;
            for(int i=0;i<points.Length;i++){
                var p=points[i]-LCit(0,0);
                points[i]=P((p.x-.72f*p.y+15)*w/54-.5f,(p.z-.21f*p.y+39)*h/78-.5f,p.y);
            }
            for(int i=0;i<tris.Length;i+=3){
                var a=points[tris[i]];var b=points[tris[i+1]];var c=points[tris[i+2]];
                float det=(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);
                if(Abs(det)<.00001f||Min(a.z,Min(b.z,c.z))>11||Max(a.z,Max(b.z,c.z))< -11)continue;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(w-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(h-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                var u=b-a;var v=c-a;
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                    float r=((x-a.x)*v.y-(y-a.y)*v.x)/det;
                    float s=((y-a.y)*u.x-(x-a.x)*u.y)/det;
                    if(r<0||s<0||s+r>1)continue;
                    int t=y*w+x;
                    var depth=(ushort)RoundToInt(65535*Clamp01((a.z+r*u.z+s*v.z+12)/24));
                    if(depth>heights[t])heights[t]=depth;
                }
                stamped++;
            }
        }
        string path=CitrusDir+"/Dapple.asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!tex){
            tex=new Texture2D(w,h,TextureFormat.R16,false,true){name="Dapple",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
            AssetDatabase.CreateAsset(tex,path);
        }
        tex.SetPixelData(heights,0);tex.Apply(false);EditorUtility.SetDirty(tex);
        foreach(var mat in citrusMats.Values){mat.SetTexture("_Boughs",tex);EditorUtility.SetDirty(mat);}
        File.WriteAllText(CitrusOut+"/Dapple.txt",$"{w} x {h} R16. {stamped} non-degenerate triangles. {heights.Count(a=>a>0)} occupied samples.");
    }
 }
}
