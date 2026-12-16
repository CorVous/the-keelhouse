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
    readonly List<Vector2> shellLines=new List<Vector2>();
    Material shellCoat;
    int BlPt(Vector3 p,float u,float v,float light,float inside,float variety){
        int k=verts.Count;verts.Add(p);normals.Add(Y);
        colors.Add(new Color(light,inside,variety,1));shellLines.Add(new Vector2(u,v));
        return k;
    }
    void BlBand(int a,int b,int n,int dir,bool loop=true){
        ringsBl.Add((a,b,n,dir));
        for(int i=0;i<(loop?n:n-1);i++){
            int j=(i+1)%n;
            int p=a+i,q=a+j,r=b+j,s=b+i;
            indices.Add(p);indices.Add(dir>0?q:s);indices.Add(r);
            indices.Add(p);indices.Add(r);indices.Add(dir>0?s:q);
        }
    }
    Mesh BlMesh(string name,bool put=false,bool solid=true){
        if(shellLines.Count!=verts.Count)throw new Exception("Shell UV "+name);
        var m=WorksMesh("Bloom "+name);m.SetUVs(0,shellLines);shellLines.Clear();
        m.RecalculateNormals();m.RecalculateBounds();EditorUtility.SetDirty(m);
        if(name!="Sounding chamber")shellDistanceBl.Add(m,LowBl(m));
        ringsBl.Clear();
        if(put){
            var item=Mount(root,m,shellCoat,Vector3.zero,solid);
            if(shellDistanceBl.TryGetValue(m,out var far))PairBl(item.GetComponent<MeshFilter>(),far);
        }
        return m;
    }
    static Vector3 BedV(int i)=>P(71+i*15,0,-7+16*(i%3));
    // Largest arch faces the principal approach. The remaining eyes admit light and water.
    static float DoorV(int i,float a){
        float high=-1.31f;
        void Eye(float b,float span,float h){
            float d=Abs(DeltaAngle(a*Rad2Deg,b*Rad2Deg))*Deg2Rad/span;
            if(d<1)high=Max(high,Lerp(-1.31f,h,Pow(Max(0,1-d*d),.32f)));
        }
        switch(i){
        case 0:Eye(0,.54f,4.02f);Eye(-1.6f,.33f,2.48f);Eye(2.9f,.23f,1.62f);break;
        case 1:Eye(-1.57f,.54f,3.91f);Eye(1.47f,.48f,3.78f);Eye(-.21f,.61f,4.6f);Eye(3.1f,.29f,1.82f);break;
        case 2:Eye(PI,.55f,4.65f);Eye(-1.57f,.49f,3.78f);Eye(.62f,.269f,2.87f);Eye(1.97f,.18f,1.37f);break;
        case 3:Eye(1.57f,.58f,4.24f);Eye(-.36f,.32f,2.08f);Eye(-2.49f,.24f,2.09f);break;
        default:Eye(PI+.355f,.56f,4.05f);Eye(-1.57f,.482f,4.03f);Eye(1.27f,.37f,2.25f);Eye(.04f,.22f,1.25f);break;
        }
        return high;
    }
    static float CrestV(int i,float a){
        float h=new[]{6.82f,7.58f,6.5f,8.72f,7.1f}[i];
        float low=new[]{.12f,-1.79f,3.94f,1.42f,2.94f}[i];
        return Max(DoorV(i,a)+.79f,h-2.19f*Cos(a-low)+.69f*Sin(3*a+i)+.32f*Cos(6*a+1.3f*i)+.16f*Sin(9*a));
    }
    static Vector3 BowlV(int i,float a,float u,float inset){
        float lo=DoorV(i,a),hi=CrestV(i,a);
        float y=Lerp(lo,hi,u),v=Clamp01((y+1.31f)/(hi+1.31f));
        float phase=a*(7+i)-v*(2.5f+i*.62f)+i*2+.28f*Sin(a*3+v*4);
        float flute=.342f*Sin(phase)+.095f*Sin(2*phase-1)+.051f*Cos(5*a+v*9);
        float foot=Pow(1-v,6)*(.52f+.54f*Cos(11*a+i));
        float crown=Pow(v,2.28f);
        float rim=Pow(Abs(u*2-1),13);
        float r=5.48f+.37f*Sin(v*PI)+foot+flute+.383f*rim-inset;
        float curl=(i==3?3.53f:i==1?1.83f:2.3f)+.45f*Cos(3*a+.82f*i);
        r-=curl*crown;
        float asym=.37f*Sin(3*a+1.43f*i)+.135f*Cos(9*a);
        float twist=.11f*crown*Sin(a*2+i);
        return P((r+asym)*1.045f*Cos(a+twist)+.53f*crown*Sin(i+1),y,
                 (r+asym)*.953f*Sin(a+twist)+.58f*crown*Cos(1.95f*i));
    }
    Mesh OrchardV(int i){
        const int n=192;
        int prev=-1,first=verts.Count;
        void Row(float u,float inset,float l,float inner){
            int start=verts.Count;
            for(int j=0;j<n;j++){
                float a=j*2*PI/n;
                var p=BowlV(i,a,u,inset);
                float w=.5f+.5f*Sin(a*(7+i)-u*2.6f+i);
                float band=.24f*Sin(3*a+u*5+i)+.14f*w;
                BlPt(p,u*7+band+Sin(a*5+i)*.111f,1,l*(.91f+.09f*w),inner,.08f+.19f*i);
            }
            if(prev>=0)BlBand(prev,start,n,-1);
            prev=start;
        }
        Row(0,.19f,.97f,.65f);Row(.005f,.066f,1,.17f);Row(.014f,.006f,.97f,0);
        Row(.026f,-.029f,1,0);Row(.041f,.034f,.78f,0);Row(.055f,0,.96f,0);
        for(int j=0;j<=28;j++)Row(.072f+.856f*j/28,0,.99f,0);
        Row(.946f,.032f,.78f,0);Row(.965f,-.057f,1,0);Row(.985f,.012f,.98f,0);
        Row(.998f,.137f,.99f,.38f);Row(1,.319f,1,.84f);Row(.983f,.448f,.98f,1);
        for(int j=0;j<=26;j++)Row(.953f-.906f*j/26,.493f,.94f,1);
        Row(.017f,.461f,.98f,1);Row(.003f,.39f,.96f,1);
        BlBand(prev,first,n,-1);
        return BlMesh("Bed "+(i+1));
    }
    Mesh SpatV(int k){
        const int n=30;
        int start=0,prev=0;
        // Unequal cupped valves grow around the cord. The open centre clears the actual hanger.
        foreach(int side in new[]{1,-1}){
            for(int j=0;j<=8;j++){
                int row=verts.Count;float t=(side>0?j:8-j)/8f;
                for(int h=0;h<n;h++){
                    float a=h*2*PI/n;
                    float r=.046f+t*(.414f+.042f*Sin(3*a+k)+.04f*Cos(a*5+k)+.017f*Sin(a*13+3*t+k));
                    float y=side*(.29f+(side>0?1.04f:.62f)*Pow(1-t*t,.7f))+.45f*Sin(4*a+k)*t+.24f*t*Cos(9*a-2*t);
                    BlPt(P(r*Cos(a),y,r*.867f*Sin(a)),.5f*t,.18f,j==0&&side<0?.39f:1,side>0?.45f:.18f,k*.12f);
                }
                if(row>0)BlBand(prev,row,n,1);prev=row;
            }
        }
        BlBand(prev,start,n,1);
        return BlMesh("Spat "+k);
    }
    void BedsV(){
        for(int i=0;i<5;i++){
            var o=GameObject.Find("Mature shell "+(i+1));if(!o||Vector3.Distance(o.transform.position,BedV(i))>.005f)throw new Exception("Bed placement "+i+" "+(o?o.transform.position:Vector3.zero));
            var m=OrchardV(i);
            o.GetComponent<MeshFilter>().sharedMesh=m;o.GetComponent<MeshCollider>().sharedMesh=m;
            o.GetComponent<MeshRenderer>().sharedMaterials=new[]{shellCoat};
            PairBl(o.GetComponent<MeshFilter>(),shellDistanceBl[m]);
        }
        var shapes=Enumerable.Range(0,8).Select(SpatV).ToArray();
        var all=Object.FindObjectsOfType<MeshFilter>().Where(f=>f.name=="Starter shell").ToArray();
        if(all.Length!=144)throw new Exception("Starter count "+all.Length);
        foreach(var f in all){
            var p=f.transform.position;
            f.sharedMesh=shapes[Abs(RoundToInt(p.z*19+p.x*5+p.y*14))%8];
            f.GetComponent<MeshRenderer>().sharedMaterial=shellCoat;
            PairBl(f,shellDistanceBl[f.sharedMesh]);
        }
    }
 }
}
