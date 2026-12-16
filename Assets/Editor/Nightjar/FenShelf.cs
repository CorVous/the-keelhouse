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
    // Rebuild a connected mud shelf from the actual 86 original seed circles.
    readonly List<Vector3> fenBeds=new List<Vector3>();
    Material fenSurface;
    bool sparseFn;
    void ReadFn(){
        foreach(string s in new[]{"15","30","45","60","75","end"}){
            var t=GameObject.Find("/"+BlRoot).transform.Find("Bloom Red fen "+s);
            var p=t.GetComponent<MeshFilter>().sharedMesh.vertices;
            if(p.Length%1372!=0||t.position.sqrMagnitude>.001f)throw new Exception("Fen changed "+s);
            for(int i=0;i<p.Length;i+=1372){
                var c=p[i+44];
                float r=Vector3.ProjectOnPlane(p[i]-c,Y).magnitude/1.3f;
                fenBeds.Add(P(c.x,r,c.z));
            }
            t.gameObject.SetActive(false);
        }
        if(fenBeds.Count!=86)throw new Exception("Wrong number of reed beds");
    }
    float ShelfFn(float x,float z){
        float dx=1.18f*Sin(.48f*z+.091f*x)+.58f*Sin(.8f*x-.54f*z)+.257f*Sin(3*x+z);
        float dz=.92f*Cos(.35f*x+.197f*z)+.66f*Sin(.821f*z+.67f*x)+.36f*Sin(2.17f*z-x);
        float a=x+dx,b=z+dz,d=-18;
        foreach(var p in fenBeds){
            if(Abs(a-p.x)>p.y+6||Abs(b-p.z)>p.y+6)continue;
            float edge=p.y*1.07f-Sqrt((a-p.x)*(a-p.x)+(b-p.z)*(b-p.z));
            float shared=Max(2-Abs(d-edge),0);
            d=Max(d,edge)+shared*shared*.121f;
        }
        float r=.162f*Sin(.91f*x-.31f*z)+.113f*Cos(.89f*z+.267f*x)+.105f*Cos(.75f*x+1.31f*z);
        return WetSea+Clamp(.158f*d,-2.31f,.53f)+r*SmoothStep(.39f,1,InverseLerp(-1,4,d));
    }
    void MarkFn(string name,bool solid=false,bool pair=false){
        if(verts.Count==0)throw new Exception("No geometry "+name);
        WetTag(0);
        var m=WorksMesh("Fen "+(sparseFn?"far ":"")+name);
        m.SetUVs(3,wetUv);wetUv.Clear();
        var bounds=m.bounds;bounds.Expand(new Vector3(1.1f,.61f,.83f));m.bounds=bounds;
        EditorUtility.SetDirty(m);
        if(!sparseFn)Mount(root,m,fenSurface,Vector3.zero,solid);
        else if(pair){
            var f=root.Find("Fen "+name).GetComponent<MeshFilter>();
            if(!f||ReachCount(f.sharedMesh)<=ReachCount(m))throw new Exception("Missing near model "+name);
            var g=AddDistant(f,m);
            var l=g.GetLODs();
            l[0].screenRelativeTransitionHeight=Clamp(g.size/(2.55f*(57+g.size*.64f)),.055f,.58f);
            g.SetLODs(l);
        }
    }
    void ForeshoreFn(){
        // Shared vertices keep the tidal edge smooth. The shelf slopes continuously into the channel.
        const int nx=296,nz=200;
        for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++){
            float x=-279+.81f*i,z=-82+.81f*j;
            float h=ShelfFn(x,z);
            h=Lerp(-4.5f,h,Clamp01(Min(Min(i,nx-i),Min(j,nz-j))*.26f));
            float line=Clamp01(.53f+.22f*Sin(.37f*x+z*.12f)+.31f*Sin(z*.58f-x*.27f));
            var color=Color.Lerp(H("50352C"),H("986747"),line);
            color=Color.Lerp(color,H("717134"),SmoothStep(0,.86f,InverseLerp(-.55f,-.19f,h)));
            colors.Add(color);verts.Add(P(x,h,z));normals.Add(Y);
            if(i==0||j==0)continue;
            int b=verts.Count-1,a=b-1,c=b-nz-1,d=c-1;
            indices.Add(d);indices.Add(c);indices.Add(a);indices.Add(a);indices.Add(c);indices.Add(b);
        }
        WetTag(1);
        var m=WorksMesh("Fen Intertidal shelf");m.RecalculateNormals();
        m.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(m);
        Mount(root,m,fenSurface,Vector3.zero,true);
    }
 }
}
