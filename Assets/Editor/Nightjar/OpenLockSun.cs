using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class OpenLock
    {
        // Project the actual fixed geometry along the scene light, beyond the
        // short real-time shadow range. A texel covers two metres of water.
        // The cap is 508 m, above the bearing. No runtime camera or extra pass.
        static void BakeSun(GameObject structure, GameObject harbour, Material material)
        {
            const int width=1792, height=1280;
            const string path=Store+"/Sun study.asset";
            var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            bool create=!mask;
            if(create)
                mask=new Texture2D(width,height,TextureFormat.R8,false,true)
                    { name="Sun study",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp };
            var light=RenderSettings.sun.transform.forward;
            var tilt=new Vector4(-light.x/light.y,-light.z/light.y,1024,490);
            var pixels=new byte[width*height];
            foreach(var group in new[]{structure,harbour})
            foreach(var f in group.GetComponentsInChildren<MeshFilter>())
            {
                if(!f.sharedMesh||!f.sharedMesh.isReadable||!f.TryGetComponent<MeshRenderer>(out var renderer)
                   ||renderer.shadowCastingMode==ShadowCastingMode.Off||!renderer.enabled) continue;
                var verts=f.sharedMesh.vertices;
                var triangles=f.sharedMesh.triangles;
                var m=f.transform.localToWorldMatrix;
                for(int i=0;i<verts.Length;i++)
                {
                    var p=m.MultiplyPoint3x4(verts[i]);
                    verts[i]=V((p.x+tilt.x*p.y)*.5f+tilt.z-.5f,(p.z+tilt.y*p.y)*.5f+tilt.w-.5f,p.y);
                }
                for(int j=0;j<triangles.Length;j+=3)
                {
                    var a=verts[triangles[j]];var b=verts[triangles[j+1]];var c=verts[triangles[j+2]];
                    var ab=b-a;var ac=c-a;
                    float det=ab.x*ac.y-ac.x*ab.y;
                    if(Abs(det)<.00001f)continue;
                    int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x))));
                    int x1=Min(width-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                    int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y))));
                    int y1=Min(height-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                    for(int y=y0;y<=y1;y++)
                    for(int x=x0;x<=x1;x++)
                    {
                        float u=((x-a.x)*ac.y-(y-a.y)*ac.x)/det;
                        float v=((y-a.y)*ab.x-(x-a.x)*ab.y)/det;
                        if(u<0||v<0||u+v>1)continue;
                        int h=RoundToInt((a.z+u*ab.z+v*ac.z)*.5f);
                        int k=y*width+x;
                        if(h>pixels[k])pixels[k]=(byte)Min(h,255);
                    }
                }
            }
            mask.SetPixelData(pixels,0);
            mask.Apply(false);
            if(create) AssetDatabase.CreateAsset(mask,path);
            else EditorUtility.SetDirty(mask);
            material.SetTexture("_SunHeights",mask);
            material.SetVector("_Projection",tilt);
            EditorUtility.SetDirty(material);
        }
    }
}
