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
    static Vector3 TW(float x,float h,float z)=>P(530+x,150+h,3112+z);
    static readonly Color enamelT=H("13494D"),metalT=H("337574"),redT=H("B13E25"),coalT=H("182E33"),ochreT=H("F3BC6A"),ivoryT=H("F5E7C7");
    readonly Dictionary<int,Material> tidalFinish=new Dictionary<int,Material>();
    Material DialFinish(int i){
        if(tidalFinish.TryGetValue(i,out var m))return m;
        string file=AlmanacDir+"/"+new[]{"Rib","Dial","Lime","Keel","Enamel","Cupola","Paper","Fender"}[i]+".mat";
        var shader=Shader.Find("Nightjar/Almanac");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Almanac shader");
        m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,file);}
        m.shader=shader;
        var name=new[]{"blue_metal_plate","blue_metal_plate","white_plaster_02","","white_plaster_02","terracotta_floor_tiles","rough_linen","seaworn_sandstone_brick"}[i];
        m.mainTexture=i==3?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+name+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(name);
        m.SetVector("_Grain",new Vector4(new[]{2.91f,37,56,1.96f,3.4f,3.65f,.24f,23}[i],
            new[]{10.61f,10.61f,1.84f,2.72f,1.84f,3.73f,3.26f,4.42f}[i],
            new[]{.65f,.78f,.91f,.84f,.64f,.82f,.49f,.85f}[i],new[]{.41f,.21f,.05f,.066f,.12f,.16f,.026f,.06f}[i]));
        m.SetFloat("_Finish",i);tidalFinish[i]=m;return m;
    }
    GameObject DialPart(string label,int i,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception("Empty "+label);
        var g=Mount(t?t:root,WorksMesh("Dial "+label),DialFinish(i),Vector3.zero,solid);
        if(t)g.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        return g;
    }
    Texture2D DialField(string label,int w,float minX,float minY,float span,float depth,float low){
        int h=w/2;var pixels=new ushort[w*h];
        string path=AlmanacDir+"/"+label+".asset";
        var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(path);bool fresh=!mask;
        if(fresh)mask=new Texture2D(w,h,TextureFormat.R16,false,true){name=label,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            if(f.GetComponent<MeshRenderer>().shadowCastingMode==ShadowCastingMode.Off)continue;
            var v=f.sharedMesh.vertices;var tris=f.sharedMesh.triangles;
            for(int j=0;j<v.Length;j++){
                var p=f.transform.TransformPoint(v[j])-TW(0,0,0);
                v[j]=P((p.x-.56f*p.z-minX)*w/span-.5f,(p.y-.81f*p.z-minY)*w/span-.5f,p.z-low);
            }
            for(int j=0;j<tris.Length;j+=3){
                var a=v[tris[j]];var b=v[tris[j+1]];var c=v[tris[j+2]];
                if(Max(a.z,Max(b.z,c.z))<0||Min(a.z,Min(b.z,c.z))>depth)continue;
                var ab=b-a;var ac=c-a;float det=ab.x*ac.y-ac.x*ab.y;
                if(Abs(det)<.00001f)continue;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(w-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(h-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                    float u=((x-a.x)*ac.y-(y-a.y)*ac.x)/det,t=((y-a.y)*ab.x-(x-a.x)*ab.y)/det;
                    if(u<0||t<0||t+u>1)continue;
                    int n=RoundToInt((a.z+u*ab.z+t*ac.z)*65535/depth),idx=y*w+x;
                    if(n>pixels[idx]&&n<=65535)pixels[idx]=(ushort)n;
                }
            }
        }
        mask.SetPixelData(pixels,0);mask.Apply(false);if(fresh)AssetDatabase.CreateAsset(mask,path);else EditorUtility.SetDirty(mask);
        return mask;
    }
    void DialLight(){
        var outside=DialField("Morning",2048,-675,-207,1350,305,-173);
        var inside=DialField("Office",1024,-32,-22,48,46,-18);
        foreach(var m in tidalFinish.Values){m.SetTexture("_Weather",outside);m.SetTexture("_Room",inside);EditorUtility.SetDirty(m);}
    }
    static Vector3 SweepT(float a)=>P(-Sin(a*Deg2Rad),Cos(a*Deg2Rad),0);
    void SectorT(Vector3 p,float r,float w,float length,Color c,float from=-90,float to=90,int n=80){
        Vector3[] Shape(float a)=>Rect(p+SweepT(a)*(r-w*.5f),SweepT(a)*w*.5f,Z*length*.5f);
        var last=Shape(from);
        for(int j=1;j<=n;j++){var next=Shape(Lerp(from,to,(float)j/n));Join(last,next,c);last=next;}
        if(to-from<359){Cap(Shape(from),c,true);Cap(last,c,false);}
    }
 }
}
