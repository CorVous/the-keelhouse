using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const int aroundReef=162,alongReef=128;
    const float daReef=2*PI/aroundReef,dtReef=2f/alongReef;
    static Vector3 Limestone(float t,float theta,float k){
        float a=theta-.21f;
        float r=155*k*(1-.32f*t*t)*(1+.078f*Cos(9*a+.7f*t)+.06f*Sin(3*a));
        return P(530+r*Cos(theta)+20.925f*t,31+r*Sin(theta)*.82f+13.95f*Cos(PI*t),-2856+221.65f*t);
    }
    class TideBore {
        public string name;public float t,a,dt,da;
        public int l,r,b,h;
        public TideBore(string title,float s,float angle,float ds,float radius){
            name=title;t=s;a=angle;dt=ds;da=radius;
            l=FloorToInt((s+1-1.206f*ds)/dtReef);r=CeilToInt((s+1+1.206f*ds)/dtReef);
            b=FloorToInt((a-1.206f*da)/daReef)+36;h=CeilToInt((a+1.206f*da)/daReef)+36;
        }
    }
    static readonly TideBore[] reefPorts={
            new TideBore("Outer west",-0.786f,3.28f,0.068f,0.31f),
            new TideBore("Stern light",-0.795f,1.36f,0.052f,0.207f),
            new TideBore("Grey eye",-0.432f,2.27f,0.108f,0.273f),
            new TideBore("Long pool",-0.398f,3.43f,0.127f,0.383f),
            new TideBore("Small pool",-0.31f,0.11f,0.058f,0.143f),
            new TideBore("Oculus",-0.006f,1.68f,0.124f,0.383f),
            new TideBore("Exit water",-0.033f,-0.282f,0.091f,0.38f),
            new TideBore("Last Fire",0.018f,3.495f,0.112f,0.37f),
            new TideBore("Service slot",0.411f,-0.082f,0.089f,0.205f),
            new TideBore("High west",0.434f,2.01f,0.099f,0.427f),
            new TideBore("Saddle",0.356f,3.266f,0.068f,0.228f),
            new TideBore("East sill",0.753f,-0.26f,0.065f,0.293f),
            new TideBore("Under the bridge",0.743f,1.23f,0.052f,0.224f),
            new TideBore("Periwinkle",.014f,.942f,.049f,.111f),
            new TideBore("Crab",-.385f,1.23f,.061f,.145f),
            new TideBore("Sun spot",-.385f,1.681f,.035f,.089f),
            new TideBore("Far tide",-.767f,-.18f,.054f,.279f),
            new TideBore("Upper scar",.007f,2.428f,.048f,.124f),
            new TideBore("Pilot light",.782f,3.31f,.048f,.17f),
            new TideBore("Limpet",.05f,4.208f,.045f,.088f),
            new TideBore("West inlet",.48f,3.878f,.04f,.139f),
            new TideBore("Drain",-.335f,-.55f,.045f,.136f)
    };
    static Vector2 GridUV(int j,int i)=>new Vector2(-1+dtReef*j,(i-36)*daReef);
    static Vector3 SkinPt(Vector2 uv,float k){
        float t=uv.x,a=uv.y;
        float ripple=.0041f*Sin(52*t+13*a+Sin(5*a))+.0022f*Sin(31*a-28*t)+.0038f*Cos(6*a-9*t);
        return Limestone(t,a,k+ripple);
    }
    static Color chalkWr=H("EED8B2"),shadowWr=H("CBB996");
    static void ReplaceReefMesh(MeshFilter f,Mesh m){
        if(!f||!m||!f.GetComponent<MeshCollider>())throw new Exception("Missing reef surface");
        f.sharedMesh=m;f.GetComponent<MeshCollider>().sharedMesh=m;
    }
    void RetainSlings(){
        const string title="10  Two reef slings and outbound caisson";
        var f=GameObject.Find(Root+"/"+title).GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+title+".asset");
        var p=source.vertices;var ns=source.normals;var cs=source.colors32;var ids=source.triangles;
        var map=new Dictionary<int,int>();
        for(int i=0;i<ids.Length;i+=3){
            if(p[ids[i]].z< -2300)continue;
            for(int j=0;j<3;j++){
                int k=ids[i+j];
                if(p[k].z< -2300)throw new Exception("Joined reef units");
                if(!map.TryGetValue(k,out var index)){
                    index=verts.Count;map[k]=index;
                    verts.Add(p[k]);normals.Add(ns[k]);colors.Add(cs[k]);
                }
                indices.Add(index);
            }
        }
        ReplaceReefMesh(f,WorksMesh("Both suspended cradles"));
    }
    void ReefShell(){
        RetainSlings();
        var cells=new bool[alongReef,aroundReef];
        foreach(var bore in reefPorts)for(int j=bore.l;j<bore.r;j++)for(int i=bore.b;i<bore.h;i++){
            if(cells[j,i])throw new Exception("Overlapping aperture "+bore.name);
            cells[j,i]=true;
        }
        Vector3 G(int j,int i,float k)=>SkinPt(GridUV(j,i==aroundReef?0:i),k);
        for(int j=0;j<alongReef;j++){
            for(int i=0;i<aroundReef;i++){
                if(cells[j,i])continue;
                Face(G(j,i,1),G(j,i+1,1),G(j+1,i+1,1),G(j+1,i,1),chalkWr);
                Face(G(j+1,i,.62f),G(j+1,i+1,.62f),G(j,i+1,.62f),G(j,i,.62f),H("E7D6B9"));
            }
        }
        foreach(int j in new[]{0,alongReef})for(int i=0;i<aroundReef;i++){
            var a=G(j,i,.62f);var b=G(j,i+1,.62f);var c=G(j,i+1,1);var d=G(j,i,1);
            if(j==0)Face(a,b,c,d,chalkWr);else Face(d,c,b,a,chalkWr);
        }
        foreach(var bore in reefPorts)BoreStone(bore);
        var shellObj=ReefPart("Tide stone",5,true);
        SmoothStone(shellObj.GetComponent<MeshFilter>().sharedMesh);
        // Two raised tow bands with their edges seated back against the shell.
        foreach(int side in sides){
            float t=side*.601f;
            Vector3[] Lip(int i){
                float a=(i-36)*daReef;
                return new[]{Limestone(t-.04f,a,.98f),Limestone(t-.04f,a,1.039f),Limestone(t-.034f,a,1.048f),
                    Limestone(t+.034f,a,1.048f),Limestone(t+.04f,a,1.039f),Limestone(t+.04f,a,.98f)};
            }
            for(int i=0;i<aroundReef;i++)Join(Lip(i),Lip(i+1),umber,new[]{bronze,gun,wood,gun,bronze,wood});
        }
        ReefPart("Tow bands",1);
    }
    void BoreStone(TideBore p){
        var ring=new List<Vector2>();
        for(int i=p.l;i<p.r;i++)ring.Add(GridUV(i,p.b));
        for(int i=p.b;i<p.h;i++)ring.Add(GridUV(p.r,i));
        for(int i=p.r;i>p.l;i--)ring.Add(GridUV(i,p.h));
        for(int i=p.h;i>p.b;i--)ring.Add(GridUV(p.l,i));
        // The two grids turn into each other at the mouth. Each radial row starts on
        // the inside face and returns to the outside. No decal or alpha cutouts.
        Vector3[] Arch(Vector2 edge){
            var centre=new Vector2(p.t,p.a);
            var d=edge-centre;
            float u=Atan2(d.y/p.da,d.x/p.dt);
            var unit=new Vector2(p.dt*Cos(u),p.da*Sin(u));
            var row=new Vector3[19];
            row[0]=SkinPt(edge,.62f);row[18]=SkinPt(edge,1);
            float seed=p.t*47+p.a;
            for(int k=1;k<18;k++){
                float s=(k-1)/16f;
                float r=1+.043f*Sin(3*u+seed+2*s)+.018f*Sin(9*u+5*s)+.016f*Sin(14*u+seed-5*s);
                float lip=Pow(Abs(s*2-1),7);
                float drift=s*2-1;
                var d1=centre+unit*(r+.116f*lip);
                d1+=new Vector2(p.dt*.028f*drift,p.da*.034f*Sin(seed+3*s));
                float kn=Lerp(.62f,1,s*s*(3-2*s));
                row[k]=SkinPt(d1,kn);
            }
            return row;
        }
        var a=Arch(ring[ring.Count-1]);
        foreach(var edge in ring){
            var b=Arch(edge);
            for(int j=0;j<18;j++)Face(b[j],b[j+1],a[j+1],a[j],j>4&&j<14?H("F0DDBB"):chalkWr);
            a=b;
        }
    }
    static void SmoothStone(Mesh m){
        var pos=m.vertices;var ns=m.normals;
        var byPoint=new Dictionary<Vector3,Vector3>();
        for(int i=0;i<pos.Length;i++){
            byPoint.TryGetValue(pos[i],out var n);byPoint[pos[i]]=n+ns[i];
        }
        for(int i=0;i<pos.Length;i++)ns[i]=(ns[i]*.16f+byPoint[pos[i]].normalized).normalized;
        m.normals=ns;EditorUtility.SetDirty(m);
    }
 }
}
