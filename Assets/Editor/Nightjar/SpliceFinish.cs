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
    static readonly Color spruceL=H("1B5455"),inkLay=H("132F33"),honeyL=H("D79738"),hempL=H("E2B97D"),madderL=H("C23F27"),blueL=H("376499"),clothLay=H("FBB649");
    readonly Dictionary<int,Material> layMats=new Dictionary<int,Material>();
    Material LayFinish(int i){
        if(layMats.TryGetValue(i,out var m))return m;
        var shader=Shader.Find("Nightjar/Ropewalk");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check ropewalk shader");
        string path=LayDir+"/"+new[]{"Iron","Boards","Enamel","Sail","Flax","Sample","Jib"}[i]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        m.mainTexture=i==1?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+((i>=3&&i<=5)?"/rough_linen_diff_2k.jpg":"/blue_metal_plate_diff_2k.jpg"));
        if(!m.mainTexture)throw new Exception("Texture "+i);
        m.SetVector("_Grade",new Vector4(new[]{3.7f,2.23f,.72f,1.4f,.32f,.28f,33}[i],new[]{10.6f,2.94f,10.6f,3.38f,3.44f,3.52f,10.6f}[i],
          new[]{.21f,.024f,.462f,.025f,.045f,.071f,.17f}[i],i==6?0:i));
        m.SetFloat("_Arc",0);layMats[i]=m;return m;
    }
    GameObject LayPart(string label,int i,bool solid=false,Transform t=null){
        if(verts.Count==0)throw new Exception(label);
        var g=Mount(t?t:root,WorksMesh("Splice "+label),LayFinish(i),Vector3.zero,solid);
        if(t)g.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        return g;
    }
    Texture2D LayField(string label,int w,int h,float minX,float minZ,float span,float depth,float low){
        var pixels=new ushort[w*h];
        string path=LayDir+"/"+label+".asset";
        var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(path);bool fresh=!mask;
        if(fresh)mask=new Texture2D(w,h,TextureFormat.R16,false,true){name=label,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            if(!f.name.StartsWith("Splice ")||f.GetComponent<MeshRenderer>().shadowCastingMode==ShadowCastingMode.Off)continue;
            var v=f.sharedMesh.vertices;var tris=f.sharedMesh.triangles;
            for(int j=0;j<v.Length;j++){
                var p=f.transform.TransformPoint(v[j])-LS(530,0,0);
                v[j]=P((p.x-.59f*p.y-minX)*w/span-.5f,(p.z+.83f*p.y-minZ)*w/span-.5f,p.y-low);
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

    void LayLight(){
        var outside=LayField("Gantry",8192,512,-640,-25,1280,40,-8);
        var inside=LayField("Bench",2048,1024,235,-6,32,16,-4);
        foreach(var m in layMats.Values){m.SetTexture("_Field",outside);m.SetTexture("_Detail",inside);EditorUtility.SetDirty(m);}
    }
 }
}
