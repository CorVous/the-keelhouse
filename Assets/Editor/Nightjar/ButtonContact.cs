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
    // Two receivers share one R8 contact map. Store occlusion, with a soft
    // falloff set in metres separately for the boards and the bench top.
    void BenchLight(){
        const int w=1024;
        var pixels=new byte[w*w];
        void Layer(float width,float z0,float length,float level,int first,int rows,float range){
            var mask=new float[w*rows];
            foreach(var mesh in buttonShade){
                if(mesh.name=="Buttons Cutter bench"&&level>.8f)continue;
                var points=mesh.vertices;var tri=mesh.triangles;
                for(int i=0;i<points.Length;i++){
                    var p=points[i];
                    points[i]=P((p.x/width+.5f)*w-.5f,(p.z-z0)/length*rows-.5f,p.y-level);
                }
                for(int i=0;i<tri.Length;i+=3){
                    var a=points[tri[i]];var b=points[tri[i+1]];var c=points[tri[i+2]];
                    var u=b-a;var v=c-a;float det=u.x*v.y-u.y*v.x;
                    if(Abs(det)<.00001f||Min(a.z,Min(b.z,c.z))>range||Max(a.z,Max(b.z,c.z))<-.01f)continue;
                    int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(w-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                    int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(rows-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                        float r=((x-a.x)*v.y-(y-a.y)*v.x)/det,s=((y-a.y)*u.x-(x-a.x)*u.y)/det;
                        if(r<0||s<0||r+s>1)continue;
                        float h=a.z+u.z*r+v.z*s;
                        if(h<-.01f)continue;
                        int n=y*w+x;mask[n]=Max(mask[n],1-Clamp01(h/range));
                    }
                }
            }
            var work=new float[mask.Length];var sum=new float[mask.Length];
            void Blur(float[] input,float[] output,int n,int step,int widthInPixels){
                int reach=widthInPixels;
                for(int i=0;i<mask.Length/n;i++){
                    int start=step==1?i*n:i;
                    float total=0;
                    for(int j=0;j<reach;j++)total+=input[start+step*j];
                    for(int j=0;j<n;j++){
                        if(j+reach<n)total+=input[start+step*(j+reach)];
                        if(j>reach)total-=input[start+step*(j-reach-1)];
                        output[start+step*j]=total/(2*reach+1);
                    }
                }
            }
            foreach(int r in new[]{2,5,10,17}){
                Blur(mask,work,w,1,r);Blur(work,mask,rows,w,r);
                for(int j=0;j<sum.Length;j++)sum[j]+=mask[j];
            }
            for(int j=0;j<mask.Length;j++)pixels[first*w+j]=(byte)RoundToInt(255*Clamp01(sum[j]*.34f));
        }
        Layer(11,4.32f,7.45f,0,0,704,.76f);
        Layer(4,5.01f,1.24f,.936f,704,320,.24f);
        string path=ButtonDir+"/On the oak.asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!tex){tex=new Texture2D(w,w,TextureFormat.R8,true,true){name="On the oak",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};AssetDatabase.CreateAsset(tex,path);}
        tex.SetPixelData(pixels,0);tex.Apply(true);EditorUtility.SetDirty(tex);
        buttonMats[1].SetTexture("_Contact",tex);EditorUtility.SetDirty(buttonMats[1]);
        File.WriteAllText(ButtonOut+"/Oak.txt",$"Floor {pixels.Take(704*w).Count(x=>x>0)}, bench {pixels.Skip(704*w).Count(x=>x>0)} occluded texels.");
    }
 }
}
