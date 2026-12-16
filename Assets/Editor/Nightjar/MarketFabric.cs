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
    static readonly Color jGreen=H("16857C"),jLight=H("68BAA9"),jDark=H("102F37"),jRed=H("D95423"),jGold=H("F5B353"),jBrass=H("C7723F"),jWhite=H("FFECC6"),jInk=H("1E416A"),jLamp=new Color(1,.65f,.255f,0);
    readonly Dictionary<int,Material> gillMats=new Dictionary<int,Material>();
    Material GillFinish(int i){
        if(gillMats.TryGetValue(i,out var m))return m;
        var shader=Shader.Find("Nightjar/Low market");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Low market shader");
        string path=GillDir+"/"+new[]{"Paintwork","Boardwalk","Brightwork","Fans","Rubbings","Ribbon","Limestone","Aprons"}[i]+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        bool cloth=i==4||i==5||i==7;
        m.mainTexture=i==1?SurfaceMap(0):AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/"+(cloth?"rough_linen":i==3||i==6?"white_plaster_02":"blue_metal_plate")+"_diff_2k.jpg");
        if(!m.mainTexture)throw new Exception(path);
        m.SetVector("_Grade",new Vector4(new[]{1.1f,2.14f,.38f,1.82f,.46f,.38f,3.47f,.56f}[i],
            new[]{10.6f,2.76f,10.6f,1.84f,3.26f,3.26f,1.84f,3.26f}[i],
            new[]{.29f,.052f,.65f,.12f,.014f,.027f,.065f,.011f}[i],i));
        m.SetFloat("_Advance",0);gillMats[i]=m;return m;
    }
    GameObject GillPart(string n,int m,bool solid=false,Transform parent=null,List<Vector2> uv=null){
        if(verts.Count==0)throw new Exception("Empty "+n);
        var mesh=WorksMesh("Market "+n);
        if(uv!=null){
            if(uv.Count!=mesh.vertexCount)throw new Exception(n+" UV count "+uv.Count+" "+mesh.vertexCount);
            mesh.SetUVs(0,uv);EditorUtility.SetDirty(mesh);uv.Clear();
        }
        return Mount(parent?parent:root,mesh,GillFinish(m),Vector3.zero,solid);
    }
    void GillBlock(string name,Vector3 p,float w,float h,float d){
        var t=ChildAt(root,"Market "+name,p);t.gameObject.AddComponent<BoxCollider>().size=P(w,h,d);
    }
    void GillLamp(Vector3 p,float r=.121f){
        Drum(p-Y*r*.91f,p-Y*r*.51f,r*.72f,r,jLamp,10);
        Drum(p-Y*r*.51f,p+Y*r*.54f,r,r,jLamp,10);
        Drum(p+Y*r*.54f,p+Y*r*.88f,r,r*.74f,jLamp,10);
        Drum(p+Y*r*.86f,p+Y*r*1.28f,r*1.37f,r*.46f,jBrass,12);
        Drum(p-Y*r*1.1f,p-Y*r*.87f,r*.56f,r,jDark,10);
        foreach(float h in new[]{-.78f,.29f,.79f})Drum(p+Y*h*r,p+Y*(h+.078f)*r,r*1.06f,r*1.06f,jDark,10,false);
        for(int j=0;j<6;j++){
            var v=p+Rad(j*PI/3)*r;
            Beam(v-Y*r*.92f,v+Y*.89f*r,.009f,.009f,jDark);
        }
    }
    void GillSign(Vector3 p,Vector3 right,string text,float size,Color paint){
        var back=Vector3.Cross(right,Y);float width=(text.Length*.72f+1.27f)*size;
        var d=right*width*.5f;
        Beam(p-d,p+d,.157f,1.89f*size,paint);
        foreach(int s in sides){
            Beam(p-d+Y*s*size*.91f,p+d+Y*s*size*.91f,.18f,.036f,jGold);
            Lettering(text,p-back*s*.089f,right*s,size,jWhite);
        }
    }
    void GillFan(Vector3 basePoint,float yaw,float length,float spread,float rise,float seed,int steps=56){
        var uv=new List<Vector2>();var f=Rad(yaw);var side=Rad(yaw+PI*.5f);
        Vector3 Pt(float k,float r,float v){
            float a=k*1.11f;
            float outline=1+.053f*Sin(k*16+seed)+.048f*Cos(k*9-seed)+.016f*Sin(k*39+seed*7);
            float wave=.083f*Cos(k*12+seed*4)+.045f*Sin(k*21+seed)+.112f*Sin(k*4-seed);
            float h=rise*r+(wave*length*.18f)*r*r+v*Min(7,length);
            return basePoint+r*outline*(length*Cos(a)*f+spread*Sin(a)*side)+Y*h;
        }
        // Two shallow valves close along a crisp calcified lip. Fine pleats radiate from the hinge.
        var rings=new (float r,float z,float uv)[]{
            (.024f,.047f,.024f),(.31f,.116f,.31f),(.68f,.115f,.68f),(.86f,.084f,.86f),(.976f,.031f,.976f),
            (1,.004f,1),(.984f,-.022f,.973f),(.944f,-.031f,-.944f),(.71f,-.047f,-.71f),
            (.397f,-.089f,-.397f),(.123f,-.16f,-.123f),(.024f,-.18f,-.024f)};
        float A(int j)=>-1f+2f*j/steps;
        Vector3 At(int j,int r){
            var q=rings[r];float frill=r>6&&j%2==0?.009f:0;
            return Pt(A(j),q.r,q.z-frill);
        }
        for(int j=0;j<steps;j++){
            for(int r=0;r<rings.Length-1;r++){
                int start=verts.Count;
                Face(At(j,r),At(j+1,r),At(j+1,r+1),At(j,r+1),jWhite);
                if(start==verts.Count)continue;
                float lo=r==6?-.973f:rings[r].uv,hi=rings[r+1].uv;
                uv.Add(new Vector2(A(j),lo));uv.Add(new Vector2(A(j+1),lo));
                uv.Add(new Vector2(A(j+1),hi));uv.Add(new Vector2(A(j),hi));
            }
        }
        foreach(int j in new[]{0,steps})for(int r=0;r<6;r++){
            int start=verts.Count;
            Face(At(j,r),At(j,r+1),At(j,10-r),At(j,11-r),bone);
            for(int t=start;t<verts.Count;t++)uv.Add(new Vector2(A(j),.98f));
        }
        // Accumulate per batch before the shared mesh is written.
        gillUV.AddRange(uv);
    }
    readonly List<Vector2> gillUV=new List<Vector2>();
    void GillGrove(){
        // Choose the hinge with a physical ray into the original root.
        var stone=GameObject.Find("07  Calcified bearing trees").GetComponent<MeshCollider>();
        var log=new List<string>();int batch=0;
        Vector3 Hinge(float z,float h){
            var o=GM(0,z,h);
            if(!stone.Raycast(new Ray(o,-X),out var hit,185))throw new Exception("Missing surface "+o);
            log.Add($"Root {z} at {hit.point}");
            return hit.point-X*.82f;
        }
        foreach(var pair in new[]{(-6f,5.48f, .12f),(.7f,6.71f,-.05f),(8.3f,5.33f,-.08f),(-12.7f,7.12f,.23f),(13.5f,7.84f,-.17f)}){
            var b=Hinge(pair.Item1,pair.Item2);
            float length=(-42.23f-b.x);
            GillFan(b,pair.Item3,length,6.34f,.44f,batch+1,112);
            GillPart("Over the quay "+batch++,3,false,null,gillUV);
        }
        for(int i=0;i<16;i++){
            float z=14*Sin(i*2.4f);var b=Hinge(z,10+i*2.31f);
            GillFan(b,Sin(i*1.81f)*.24f,12+8*Cos(i*1.34f),6+2*Sin(i),.8f,i,48);
        }
        GillPart("Colonies",3,false,null,gillUV);
        for(int i=0;i<21;i++){
            float at=Sin(i*1.8f)*12;
            if(i<6&&Abs(at)<3.64f)at=4.28f*(i%2==0?1:-1);
            var b=Hinge(at,1.37f+i*.52f);
            GillFan(b,.23f*Sin(i*2),2.12f+.5f*Cos(i),1.9f,.45f,i,20);
        }
        GillPart("Spat",3,false,null,gillUV);
        for(int i=0;i<7;i++){
            var b=Hinge(9*Cos(2.2f*i),-15+2.01f*i);
            GillFan(b,.2f*Sin(i),4.5f,4.12f,.48f,i,32);
        }
        GillPart("Tide line",3,false,null,gillUV);
        // A thin ridged limestone coat over the polygonal toe. Keep the original solid underneath.
        var raw=stone.sharedMesh.vertices;var idx=stone.sharedMesh.triangles;
        for(int i=0;i<idx.Length;i+=3){
            var a=raw[idx[i]];var b=raw[idx[i+1]];var c=raw[idx[i+2]];
            if(a.x< -170||Abs(a.z+685)>65||a.y>152)continue;
            var n=Vector3.Cross(b-a,c-a).normalized;
            Vector3 W(int j,int k){
                var v=a+((b-a)*j+(c-a)*k)/8;
                float relief=.145f+.075f*Sin(v.z*3+v.x*.55f+v.y*.9f)+.021f*Sin(v.z*17+v.y);
                var flat=Vector3.ProjectOnPlane(v-GM(-83,0),Y).normalized;
                if(v.x< -88-.72f*(v.y-46))
                    flat=Vector3.ProjectOnPlane(GM(-111-.86f*(v.y-46),0)-v,Y).normalized;
                return v+flat*relief;
            }
            for(int j=0;j<8;j++)for(int k=0;k<8-j;k++){
                var u=W(j,k);var v=W(j+1,k);var w=W(j,k+1);
                Face(u,v,j+k==7?w:W(j+1,k+1),w,Color.Lerp(H("B2AE92"),shell,.45f+.4f*Sin(u.z*1.414f+u.y*.53f)));
            }
        }
        if(verts.Count!=0)GillPart("Calcite",6);
        File.WriteAllLines(GillOut+"/Anchors.txt",log);
    }
 }
}
