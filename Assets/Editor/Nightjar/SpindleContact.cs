using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Capture the footprints of two floors before generating the cylinder around them.
    // The narrow pass catches feet, the broad pass captures the shadow under furniture.
        Texture2D BakedFeet()=>FloorContact(Sp(36),4.2f,TownDir,"Spindle footprints");
        Texture2D FloorContact(Vector3 center,float height,string directory,string title,string asset="Contact shadows"){
        const int n=768;
        var pixels=new byte[n*n*2];

        for(int layer=0;layer<2;layer++){
            var mask=new float[n*n];var blur=new float[n*n];
            foreach(var mf in root.GetComponentsInChildren<MeshFilter>()){
                var mesh=mf.sharedMesh;if(mesh==null||!mesh.isReadable)continue;
                var pts=mesh.vertices;var ids=mesh.triangles;
                for(int i=0;i<pts.Length;i++){
                    var v=mf.transform.TransformPoint(pts[i])-center;
                    pts[i]=P(v.x*16+383.5f,v.z*16+383.5f,v.y-height*layer);
                }
                for(int j=0;j<ids.Length;j+=3){
                    var a=pts[ids[j]];var b=pts[ids[j+1]];var c=pts[ids[j+2]];
                    if(Min(a.z,Min(b.z,c.z))>1.56f||Max(a.z,Max(b.z,c.z))<.061f)continue;
                    var e=b-a;var f=c-a;
                    float det=e.x*f.y-e.y*f.x;
                    if(Abs(det)<.001f)continue;
                    int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x))));
                    int x1=Min(n-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                    int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y))));
                    int y1=Min(n-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                        float s=((x-a.x)*f.y-(y-a.y)*f.x)/det;
                        float t=((y-a.y)*e.x-(x-a.x)*e.y)/det;
                        if(s<0||t<0||s+t>1)continue;
                        float h=a.z+s*e.z+t*f.z;
                        if(h<.061f||h>1.56f)continue;
                        mask[y*n+x]=Max(mask[y*n+x],1-.47f*h);
                    }
                }
            }
            void BoxFilter(float[] src,float[] dst,int radius){
                for(int row=0;row<n;row++){
                    float sum=0;
                    for(int i=-radius;i<n;i++){
                        if(i+radius<n)sum+=src[row*n+i+radius];
                        if(i>radius)sum-=src[row*n+i-radius-1];
                        if(i>=0)dst[i*n+row]=sum/(2*radius+1);
                    }
                }
            }
            void Smooth(int r){BoxFilter(mask,blur,r);BoxFilter(blur,mask,r);}
            Smooth(1);var near=(float[])mask.Clone();Smooth(4);Smooth(6);
            for(int i=0;i<mask.Length;i++){
                byte value=(byte)RoundToInt(255*Clamp01(near[i]*.69f+mask[i]*.72f));
                pixels[i*2+layer]=value;
            }
        }
        var path=directory+"/"+asset+".asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);bool fresh=!tex;
        if(fresh)tex=new Texture2D(n,n,TextureFormat.RG16,false,true){name=title,wrapMode=TextureWrapMode.Clamp};
        tex.SetPixelData(pixels,0);tex.Apply();
        if(fresh)AssetDatabase.CreateAsset(tex,path);else EditorUtility.SetDirty(tex);
        return tex;
    }
 }
}
