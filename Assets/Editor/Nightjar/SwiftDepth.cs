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
    void SwiftDepth(){
        const int w=2048,h=1280;var heights=new ushort[w*h];int stamped=0;
        foreach(var mesh in root.GetComponentsInChildren<MeshFilter>().Select(f=>f.sharedMesh)){
            var points=mesh.vertices;var tris=mesh.triangles;
            for(int i=0;i<points.Length;i++){
                var p=points[i];
                points[i]=P((p.x+.54f*p.y+21)*w/45-.5f,(p.z+.68f*p.y+4)*h/28-.5f,p.y);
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
        string path=SwiftDir+"/Dapple.asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!tex){
            tex=new Texture2D(w,h,TextureFormat.R16,false,true){name="Dapple",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
            AssetDatabase.CreateAsset(tex,path);
        }
        tex.SetPixelData(heights,0);tex.Apply(false);EditorUtility.SetDirty(tex);
        foreach(var mat in root.GetComponentsInChildren<MeshRenderer>().Select(r=>r.sharedMaterial).Distinct()){mat.SetTexture("_Boughs",tex);EditorUtility.SetDirty(mat);}
        File.WriteAllText(SwiftOut+"/Dapple.txt",$"{w} x {h} R16. {stamped} non-degenerate triangles. {heights.Count(a=>a>0)} occupied samples.");
    }
 }
}
