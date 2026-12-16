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
    // Tileable growth data in tangent coordinates. Two slopes, laminated height and crystalline variation.
    static Texture2D PearlRelief(){
        const int n=1024;
        float Value(int x,int y,int w,int h){
            unchecked{
                uint u=(uint)((x%w+w)%w)*0x6f257a23u+(uint)((y%h+h)%h)*0x53f9b25du+(uint)(w*h);
                u=(u^(u>>16))*0x7feb352du;u=(u^(u>>15))*0x846ca68bu;u^=u>>16;
                return (u&65535)/65535f-.5f;
            }
        }
        float N(float x,float y,int w,int h){
            x*=w;y*=h;int i=FloorToInt(x),j=FloorToInt(y);
            x-=i;y-=j;x=x*x*(3-2*x);y=y*y*(3-2*y);
            return Lerp(Lerp(Value(i,j,w,h),Value(i+1,j,w,h),x),Lerp(Value(i,j+1,w,h),Value(i+1,j+1,w,h),x),y);
        }
        var height=new float[n*n];var flecks=new float[n*n];var packed=new Color32[n*n];
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            int k=i+n*j;
            float x=(i+.5f)/n,y=(j+.5f)/n;
            float wave=N(x,y,4,7)+.41f*N(x,y,8,15)+.159f*N(x,y,19,32)+.077f*N(x,y,36,48);
            var t=x+.071f*wave;
            float patches=N(t,y,23,39)+.42f*N(t,y,56,92)+.19f*N(t,y,193,219);
            float edge=Repeat(t*13+.32f*patches,1);
            float flake=Repeat(t*64+N(t,y,54,41),1);
            float thin=N(t,y,294,82),crystal=N(t,y,121,197),chip=N(t,y,73,431);
            height[k]=.31f+.37f*SmoothStep(0,1,edge)-.37f*SmoothStep(0,1,InverseLerp(.938f,1,edge))
                +.31f*patches+.082f*thin+.12f*crystal+.078f*chip+.127f*Sin(flake*PI*2);
            flecks[k]=.5f+.37f*patches+.4f*crystal+.31f*chip+.32f*thin+.157f*wave;
        }
        float HeightAt(int x,int y)=>height[(x+n)%n+n*((y+n)%n)];
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            var dx=HeightAt(i+1,j)-HeightAt(i-1,j);
            var dy=HeightAt(i,j+1)-HeightAt(i,j-1);
            packed[j*n+i]=new Color(Clamp01(.5f+dx*1.98f),Clamp01(.5f+dy*2.57f),Clamp01(height[j*n+i]),Clamp01(flecks[j*n+i]));
        }
        var tex=new Texture2D(n,n,TextureFormat.RGBA32,true,true){name="Nacre relief",wrapMode=TextureWrapMode.Repeat,anisoLevel=4,filterMode=FilterMode.Trilinear};
        tex.SetPixels32(packed);tex.Apply();
        EditorUtility.CompressTexture(tex,TextureFormat.BC7,TextureCompressionQuality.Best);
        string path=SlingsDir+"/Growth layers.asset";
        var prev=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!prev){AssetDatabase.CreateAsset(tex,path);return tex;}
        EditorUtility.CopySerialized(tex,prev);Object.DestroyImmediate(tex);EditorUtility.SetDirty(prev);return prev;
    }
    [MenuItem("Tools/Nightjar/Film nacre")]
    static void FilmNacre(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=RidgeScene)throw new Exception("Open saved Ridge");
        var dir="Library/NightjarReview/Pearl";
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            for(int i=0;i<216;i++){
                float u=(i%72)/71f;
                if(i<72)shot(i.ToString("D4"),P(456,160.72f,-1477+7.4f*u),PinM(4+2*u,0),76);
                else if(i<144)shot(i.ToString("D4"),P(384+5*u,153.1f,-1509.4f),P(388,156.5f,-1502),65);
                else shot(i.ToString("D4"),Loom(-1+2.4f*u,1.91f,1.7f),RackM(-4+17*u,0,6),73);
            }
        });
    }
    [MenuItem("Tools/Nightjar/Compare nacre")]
    static void CompareNacre(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=RidgeScene)throw new Exception("Open saved Ridge");
        string dir=RidgeOut+"/Nacre";Directory.CreateDirectory(dir);
        var old=AssetDatabase.LoadAssetAtPath<Material>(SlingsDir+"/Lustre.mat");
        var young=AssetDatabase.LoadAssetAtPath<Material>(SlingsDir+"/Celadon.mat");
        if(ShaderUtil.ShaderHasError(old.shader)||!old.HasProperty("_Growth"))throw new Exception("Check nacre shader");
        var tex=PearlRelief();
        var surfaces=new[]{old,young};
        foreach(var m in surfaces){m.SetTexture("_Growth",tex);m.SetFloat("_Pearl",1);EditorUtility.SetDirty(m);}
        AssetDatabase.SaveAssets();
        CaptureDistrict(dir,shot=>{
            foreach(int i in new[]{0,1}){
                string name=i==0?"Before ":"After ";
                foreach(var m in surfaces)m.SetFloat("_Pearl",i);
                void Frame(string id,Vector3 p,Vector3 target,float angle)=>shot(name+id,p,target,angle);
                Frame("Pillow",Loom(1,1.91f,1.62f),RackM(1,0,6),73);
                Frame("Seam",P(456,160.72f,-1470),PinM(5,0),76);
                Frame("Stitch",RackM(-2,-5.71f,1.62f),PinM(9,0),74);
                Frame("Whole",P(163,362,-1208),P(560,133,-1240),69);
                Frame("Orchard",NurseryM(0,-15,1.62f),NurseryM(0,0,5),83);
                Frame("Bore",P(613,109.62f,-999),NurseryM(0,0,3),55);
                Frame("Rim",P(438,151.62f,-1385),P(481,134,-1316),71);
                Frame("Tunnel",P(382,152.23f,-1510),P(384,154,-1504),73);
                Frame("Window",P(384,152.62f,-1510),Loom(0,0,2),68);
                Frame("Heart",Loom(5,-7,1.62f),P(475,142,-1354),70);
                var mc=GameObject.Find("/The Menders Loft/Slings Mending shell").GetComponent<MeshCollider>();
                var p=P(387,152.8f,-1510);
                if(!mc.Raycast(new Ray(p,Z),out var hit,19))throw new Exception("Find shell");
                Frame("Close",hit.point-Z*.83f,hit.point,63);
                Frame("Raking",hit.point-Z*1.1f-X*1.83f,hit.point,60);
            }
        });
        File.WriteAllText(dir+"/Surface.txt",$"{tex.width} x {tex.height}, {tex.mipmapCount} mips, {tex.format}\n"+string.Join("\n",surfaces.Select(m=>m.name+" "+AssetDatabase.GetAssetPath(m.GetTexture("_Growth")))));
    }
 }
}
