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
    static readonly Color umberM=H("925135"),goldM=H("F3AB48"),milkM=H("FFF0D5"),navyM=H("203D55"),kelpM=H("327760");
    const float sizeM=117,shortM=75;
    static Vector3 Nacre(bool east,float t,float theta,float k){
        float a=theta-(east?.53f:.22f),size=east?shortM:sizeM;
        var centre=east?P(632,121,-952):P(475,156,-1485);
        float ripple=.0024f*Sin(t*66+17*a)+.0037f*Cos(9*a-24*t)+.0018f*Sin(47*a-5*t);
        float r=(k+ripple)*(1-.32f*t*t)*(1+.078f*Cos(9*a+.7f*t)+.06f*Sin(3*a));
        return centre+size*P(r*Cos(theta)+.135f*t,r*Sin(theta)*.82f+.09f*Cos(PI*t),t*1.43f);
    }
    class Piercing {
        public string name;public float t,a,dt,da;
        public Piercing(string title,float z,float angle,float width,float h,bool east=false){
            float scale=(east?shortM:sizeM)*1.43f;
            name=title;t=(z+(east?952:1485))/scale;a=angle;dt=width/scale;da=h;
        }
    }
    static Piercing[] largeM={
        new Piercing("Downstage",-1510,3.296f,7.91f,.119f),
        new Piercing("High road",-1450,3.104f,8.13f,.141f),
        new Piercing("The split",-1479,2.792f,4.79f,.564f),
        new Piercing("West light",-1544,2.14f,16.7f,.256f),
        new Piercing("Needle eye",-1505,1.38f,8.3f,.242f),
        new Piercing("Cross beam",-1443,1.69f,18.13f,.367f),
        new Piercing("Ladder light",-1490,.11f,17,.234f),
        new Piercing("Tow hole",-1361,2.36f,10.11f,.281f),
        new Piercing("Sounding",-1430,4.45f,11.23f,.236f),
        new Piercing("Drip",-1617,.58f,12.83f,.24f),
    };
    static Piercing[] smallM={
        new Piercing("Canopy",-945,1.43f,26,.708f,true),
        new Piercing("West lens",-990,2.856f,8.61f,.281f,true),
        new Piercing("High pool",-964,-.106f,8.42f,.369f,true),
        new Piercing("Mouth",-925,3.51f,9.6f,.29f,true),
        new Piercing("Forelight",-867,1.967f,8.2f,.381f,true),
        new Piercing("Low pool",-950,4.64f,11.12f,.229f,true),
    };
    void Cradles(){
        // Preserve the existing four transverse beams, eight verticals, tie rods, shoes and diagonal stays.
        var f=GameObject.Find(Root+"/"+Slung).GetComponent<MeshFilter>();
        var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Both suspended cradles.asset");
        var p=src.vertices;var ns=src.normals;var cs=src.colors32;var ids=src.triangles;
        if(ids.Length!=8352*3||f.transform.childCount>0)throw new Exception("Recheck original cradle order");
        var map=new Dictionary<int,int>();
        for(int j=0;j<ids.Length;j++){
            int t=j/3%4176;
            if(t<3456||(t-3456)%360<216)continue;
            int i=ids[j];
            if(!map.TryGetValue(i,out int k)){
                k=verts.Count;map.Add(i,k);
                verts.Add(p[i]);normals.Add(ns[i]);colors.Add(cs[i]);
            }
            indices.Add(k);
        }
        ReplaceReefMesh(f,WorksMesh("Slings retained iron"));
        GrowReef(false);GrowReef(true);Physics.SyncTransforms();
    }
    void GrowReef(bool east){
        int rows=east?60:88,cols=east?90:126;
        float du=2f/rows,dv=2*PI/cols;
        Vector2 UV(int j,int i)=>new Vector2(-1+du*j,(i==cols?0:i)*dv-1.03f);
        Vector3 Skin(Vector2 uv,float k)=>Nacre(east,uv.x,uv.y,k);
        Vector3 V(int j,int i,float k)=>Skin(UV(j,i),k);
        var skip=new bool[rows,cols];
        foreach(var hole in east?smallM:largeM){
            int l=FloorToInt((hole.t+1-hole.dt*1.22f)/du),r=CeilToInt((hole.t+1+hole.dt*1.22f)/du);
            int b=FloorToInt((hole.a+1.03f-hole.da*1.22f)/dv),h=CeilToInt((hole.a+1.03f+hole.da*1.22f)/dv);
            if(l<=0||r>=rows||b<=0||h>=cols)throw new Exception("Ring limits "+hole.name);
            for(int j=l;j<r;j++)for(int i=b;i<h;i++){
                if(skip[j,i])throw new Exception("Overlap "+hole.name);
                skip[j,i]=true;
            }
            var ring=new List<Vector2>();
            for(int j=l;j<r;j++)ring.Add(UV(j,b));for(int i=b;i<h;i++)ring.Add(UV(r,i));
            for(int j=r;j>l;j--)ring.Add(UV(j,h));for(int i=h;i>b;i--)ring.Add(UV(l,i));
            Vector3[] Rim(Vector2 uv){
                var c=new Vector2(hole.t,hole.a);var d=uv-c;
                float a=Atan2(d.y/hole.da,d.x/hole.dt);
                var rim=new Vector3[15];rim[0]=Skin(uv,.62f);rim[14]=Skin(uv,1);
                for(int i=1;i<=13;i++){
                    float u=(i-1)/12f;
                    float r0=1+.059f*Sin(5*a+u*3+hole.t*61)+.032f*Sin(9*a-u*5)+.081f*Pow(Abs(u*2-1),5);
                    var offset=new Vector2(Cos(a)*hole.dt,Sin(a)*hole.da)*r0;
                    if(hole.name=="The split")offset.x+=.0019f*Sin(offset.y*32+u);
                    rim[i]=Skin(c+offset,Lerp(.62f,1,u*u*(3-2*u)));
                }
                return rim;
            }
            var prev=Rim(ring.Last());
            foreach(var uv in ring){
                var next=Rim(uv);
                for(int j=0;j<14;j++)Face(next[j],next[j+1],prev[j+1],prev[j],hole.name=="The split"?H("A78884"):j%4==2?H("DFAF89"):H("F4D9B5"));
                prev=next;
            }
        }
        for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){
            if(skip[j,i])continue;
            Face(V(j,i,1),V(j,i+1,1),V(j+1,i+1,1),V(j+1,i,1),east?H("DBDBC1"):H("E5CDB1"));
            Face(V(j+1,i,.62f),V(j+1,i+1,.62f),V(j,i+1,.62f),V(j,i,.62f),east?H("ADC9AE"):H("C8BCB5"));
        }
        foreach(int j in new[]{0,rows})for(int i=0;i<cols;i++){
            var a=V(j,i,.62f);var b=V(j,i+1,.62f);var c=V(j,i+1,1);var d=V(j,i,1);
            if(j==0)Face(a,b,c,d,cream);else Face(d,c,b,a,cream);
        }
        var o=MendPart(east?"Seed case":"Mending shell",east?6:5,true);
        SmoothStone(o.GetComponent<MeshFilter>().sharedMesh);
        foreach(int s in sides){
            float t=s*.601f;
            Vector3[] Lip(int i){
                float a=UV(0,i).y;
                Vector3 U(float z,float k)=>Nacre(east,t+z,a,k);
                return new[]{U(-.04f,.985f),U(-.04f,1.043f),U(-.033f,1.048f),U(.033f,1.048f),U(.04f,1.043f),U(.04f,.985f)};
            }
            for(int i=0;i<cols;i++)Join(Lip(i),Lip(i+1),gun,new[]{bronze,gun,umberM,gun,bronze,wood});
        }
        MendPart(east?"Short collar":"Long collar",1,true);
    }
 }
}
