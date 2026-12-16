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
    Material mudSkin;
    bool mudFar;
    static Vector3 Silt(float x,float z,float y=.62f)=>MW(x,z,y);
    static readonly Vector3 mudFork=Silt(-47,-24),mudHouse=Silt(-61,-14),mudBird=Silt(-85,27),mudBend=Silt(-88,-5),mudCrab=Silt(-78,-43);
    static readonly Color sootM=H("363131"),rushM=H("955733"),oldM=H("3A6E67"),rustM=H("CE5929"),tarM=H("282B29");
    void MudPiece(string name,int k=0,bool solid=false){
        if(verts.Count==0)throw new Exception(name);WetTag(k);
        if(wetUv.Count!=verts.Count)throw new Exception("UV drift "+name);
        var m=WorksMesh("Soil "+(mudFar?"far ":"")+name);m.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(m);
        if(!mudFar)Mount(root,m,mudSkin,Vector3.zero,solid);
        else{
            var f=root.Find("Soil "+name).GetComponent<MeshFilter>();
            if(ReachCount(m)>=ReachCount(f.sharedMesh))throw new Exception("Distance "+name);
            var group=AddDistant(f,m);var levels=group.GetLODs();
            levels[0].screenRelativeTransitionHeight=Clamp(group.size/(2.58f*(32+.54f*group.size)),.055f,.48f);group.SetLODs(levels);
        }
    }
    void MudPair(Action draw){draw();mudFar=true;draw();mudFar=false;}
    void QuayMouth(){
        var f=GameObject.Find("Wood Quays").GetComponent<MeshFilter>();
        var m=WorksMesh("Soil landing");
        f.sharedMesh=m;f.GetComponent<MeshCollider>().sharedMesh=m;
        var far=f.transform.Find(FarTag).GetComponent<MeshFilter>();
        var tmp=new OffshoreMesh(m,true).Finish(m);
        string path=MudDir+"/Low landing.asset";
        var copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!copy){copy=tmp;AssetDatabase.CreateAsset(copy,path);}
        else{EditorUtility.CopySerialized(tmp,copy);EditorUtility.SetDirty(copy);Object.DestroyImmediate(tmp);}
        far.sharedMesh=copy;EditorUtility.SetDirty(f);EditorUtility.SetDirty(far);
    }
    void SoilWalk(bool make){
        var start=GroveOrigin+SquareW(1);var a=mudFork;var b=mudHouse;var c=mudBird;var d=mudBend;var e=mudCrab;
        var all=new List<Vector3[]>();
        void Pad(Vector3 o,float w,float l,int[] gates){
            if(!make)return;
            Block(o-Y*.233f,w,.46f,l,ironW);
            int n=CeilToInt(w/2.8f);
            for(int i=0;i<=n;i++){
                var v=o+X*(w-.52f)*(i/(float)n-.5f);
                Beam(v-Z*l*.5f-Y*.453f,v+Z*l*.5f-Y*.453f,.179f,.34f,ironW);
                foreach(int s in sides)MudPile(v+Z*(l*.5f-.37f)*s,.132f,.19f);
            }
            for(int j=0;j<4;j++){
                bool x=j<2;var axis=x?Z:X;
                var o2=o+(x?X:Z)*((j%2==0?-1:1)*((x?w:l)*.5f-.074f));
                float span=(x?l:w)*.5f-.074f;
                foreach(int s in sides){
                    var p=o2+axis*(gates.Contains(j)?1.48f*s:0);
                    var q=o2+axis*span*s;
                    var h=o==b?.87f:.41f;
                    Beam(p+Y*.164f,q+Y*.164f,.091f,.107f,oldM);
                    if(o==b)Beam(p+Y*.795f,q+Y*.795f,.068f,.09f,rushM);
                    int post=CeilToInt(Vector3.Distance(p,q)/2.24f);
                    for(int i=0;i<=post;i++){
                        if((i==post&&j>1)||(i==0&&s==1&&!gates.Contains(j)))continue;
                        var v=Vector3.Lerp(p,q,i/(float)post);
                        Bar(v-Y*.17f,v+Y*h,.082f,sootM,7);
                        Bar(v+Y*(h-.08f),v+Y*h,.092f,bronze,8);
                    }
                }
            }
            WetTag(1);
            int count=CeilToInt(l/.264f);
            for(int i=0;i<count;i++)for(int j=0;j<n;j++){
                var p=o-X*(w*.5f-j*w/n)+Z*l*(i/(float)count-.5f)+Y*.016f;
                var u=X*(w/n-.008f);var v=Z*((l-.009f*count)/count);
                WetBoard(p,p+u,p+u+v,p+v,Shade(H("AE7C51"),.93f+.111f*Cos(i*21+j*2)));
            }
        }
        Pad(a,6,6,new[]{0,1,2,3});Pad(b,14,9,new[]{2,3});
        Pad(c,8,6,new[]{0,1,2});Pad(d,6,8,new[]{0,2,3});Pad(e,8,6,new[]{0,1,3});
        if(make)MudPiece("Junctions",0,true);
        void Walkway(string name,Vector3 from,Vector3 to,params Vector3[] keys){
            var p=EasedW(keys);var pts=new[]{from}.Concat(p).Append(to).ToArray();
            all.Add(pts);routes.Add((name,pts));
            Vector3 Width(int i)=>Vector3.Cross(Y,p[Min(i+1,p.Length-1)]-p[Max(i-1,0)]).normalized;
            foreach(int s in sides){
                var edge=p.Select((v,i)=>v+s*Width(i)*.76f).ToArray();
                routes.Add((name+" edge "+s,new[]{from}.Concat(edge).Append(to).ToArray()));
            }
            if(!make)return;
            float length=0;
            for(int i=1;i<p.Length;i++){
                var u=p[i-1];var v=p[i];var l=Width(i-1)*1.34f;var r=Width(i)*1.34f;
                var drop=Y*.272f;
                Face(u-l,v-r,v+r,u+l,sootM);Face(u+l-drop,v+r-drop,v-r-drop,u-l-drop,tarM);
                foreach(int s in sides){
                    var f=u+s*l;var g=v+s*r;
                    Beam(f-Y*.21f,g-Y*.21f,.136f,.31f,ironW);
                    if(i%2==1||i==p.Length-1){
                        var pos=f-s*l*.024f;
                        MudPile(pos,.099f,.224f+.11f*Sin(i*3.9f+s*4.2f));
                    }
                }
                Beam(u-l-Y*.329f,u+l-Y*.329f,.176f,.184f,ironW);
                WetTag(1);
                float segment=Vector3.Distance(u,v);
                int n=CeilToInt(segment/.26f);
                for(int j=0;j<n;j++){
                    float t=j/(float)n,h=(j+.968f)/n;
                    var g=Vector3.Lerp(u,v,t)+Y*.016f;var q=Vector3.Lerp(u,v,h)+Y*.016f;
                    float widen=.927f+.031f*Cos(j*3.83f+length);
                    var s0=Vector3.Lerp(l,r,t)*widen;var s1=Vector3.Lerp(l,r,h)*widen;
                    WetBoard(g-s0,g+s0,q+s1,q-s1,Shade(H("A57552"),.902f+.177f*Sin(i*5+j*3.88f)));
                }
                length+=segment;
            }
            MudPiece(name,0,true);
        }
        Walkway("Quay spur",start,a,start-X*2.95f,a+X*2.95f);
        Walkway("To the cores",a,b,a-X*2.95f,Silt(-55,-24),Silt(-61,-22),b-Z*4.45f);
        Walkway("Young bank",b,c,b+Z*4.45f,Silt(-61,-3),Silt(-58,5),Silt(-66,13),Silt(-73,26.99f),c+X*3.95f);
        Walkway("Western channel",c,d,c-X*3.95f,Silt(-96,27),Silt(-102,19),Silt(-101,12),Silt(-88,4),d+Z*3.95f);
        Walkway("Crab trail",d,e,d-Z*3.95f,Silt(-88,-14),Silt(-95,-24),Silt(-92,-36),Silt(-87,-43),e-X*3.95f);
        Walkway("Home past the roots",e,a,e+X*3.95f,Silt(-68,-43),Silt(-59,-36),Silt(-47,-33),a-Z*2.95f);
        routes.Add(("First Soil round",all.SelectMany(t=>t.Take(t.Length-1)).Concat(all.First().Reverse()).ToArray()));
        if(make)File.WriteAllLines(MudOut+"/Paths.tsv",all.Select(p=>string.Join(" ",p.Select(v=>$"{v.x:F3},{v.y:F3},{v.z:F3}"))));
    }
    void MudPile(Vector3 a,float r,float top){
        Bar(a-Y*4.7f,a+Y*top,r,sootM,8);Bar(a+Y*(top-.091f),a+Y*(top+.005f),r*1.062f,rushM,8);
        Bar(a+Y*(top-.151f),a+Y*(top-.087f),r*1.088f,oldM,8);
    }
 }
}
