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
    [Serializable] sealed class CutShell {
        public float[] xyz=null,holes=null;public int[] indices=null;public int surface=0;
        public Vector3 Pt(int i)=>P(xyz[i*3],xyz[i*3+1],xyz[i*3+2]);
    }
    [Serializable] sealed class CutStock {public CutShell[] shells=null;}
    static CutShell[] ReadCuts()=>JsonUtility.FromJson<CutStock>(File.ReadAllText(ButtonOut+"/Offcuts.json")).shells;
    void SetPearl(CutShell a,Vector3 p,Vector3 u,Vector3 v,Vector3 w){
        int n=a.xyz.Length/3,start=verts.Count;
        for(int i=0;i<n;i++){
            var q=a.Pt(i);
            verts.Add(p+u*q.x+v*q.y+w*q.z);
            var normal=(w-u*(q.x*3.35f)-v*(q.y*1.66f)).normalized;
            normals.Add(i<n/2?normal:-normal);colors.Add(H("FFF2DF"));cutUV.Add(new Vector2(q.x,q.y));
        }
        for(int i=0;i<a.surface*2;i++)indices.Add(start+a.indices[i]);
        for(int i=a.surface*2;i<a.indices.Length;i+=3){
            var b=verts[start+a.indices[i]];var c=verts[start+a.indices[i+1]];var d=verts[start+a.indices[i+2]];
            var side=Vector3.Cross(c-b,d-b).normalized;
            foreach(var q in new[]{b,c,d}){indices.Add(verts.Count);verts.Add(q);normals.Add(side);colors.Add(H("C39472"));cutUV.Add(Vector2.zero);}
        }
    }
    void ButtonWindow(){
        var stock=ReadCuts();if(stock.Length!=12)throw new Exception("Offcuts");
        int count=0;
        // Wires pass through the two small suspension holes by each hinge.
        for(int row=0;row<4;row++)for(int j=0;j<9;j++){
            var shell=stock[(j+row*5)%12];float z=5.76f+j*.534f;
            float angle=.31f*Sin(j*7.2f+row*.87f);
            var u=Z*Cos(angle)+X*Sin(angle);var w=X*Cos(angle)-Z*Sin(angle);
            var p=P(5.088f,2.615f-row*.467f,z);
            SetPearl(shell,p,u*1.45f,-Y*1.37f,w*1.38f);
            count+=shell.holes.Length/3;
        }
        CutPart("Spent pearl",3);
        for(int j=0;j<9;j++){
            float z=5.76f+j*.534f;
            var bar=P(5.088f,.868f,z);
            foreach(int s in sides){
                Vector3 last=bar+Z*s*.0261f+Y*2.159f;
                for(int row=0;row<4;row++){
                    var shell=stock[(j+row*5)%12];float angle=.31f*Sin(j*7.2f+row*.87f);
                    var u=Z*Cos(angle)+X*Sin(angle);var w=X*Cos(angle)-Z*Sin(angle);
                    var q=P(5.088f,2.615f-row*.467f,z)+u*s*.0261f-Y*shell.holes[s<0?1:4]*1.37f;
                    // Hairpin returns to the running wire on the water side.
                    var r=q-w*.031f;
                    Beam(last,r,.006f,.006f,bronze);
                    Drum(r,q+w*.068f,.0036f,.0036f,goldB,6);
                    Drum(q-w*.022f,q-w*.008f,.012f,.012f,gilt,7);
                    last=r;
                }
                Beam(last,bar+Z*s*.0261f,.006f,.006f,bronze);
            }
        }
        foreach(float y in new[]{.864f,3.019f})Block(P(5.088f,y,7.9f),.104f,.084f,5.042f,bronze);
        foreach(float z in new[]{5.38f,10.42f})Block(P(5.088f,1.562f,z),.12f,3.124f,.136f,navyB);
        CutPart("Wire frame",2,true);
        File.WriteAllText(ButtonOut+"/Screen.txt",$"{stock.Length} patterns, 36 shells, {count-72} blanks, 72 suspension holes.");
    }
    // Four eyelets in the actual circular cross-section. Build a quarter at a time.
    void FourHoles(Vector3 p,Vector3 u,Vector3 v,float r,Color c){
        var n=Vector3.Cross(u,v).normalized;float depth=r*.178f;
        foreach(int i in sides)foreach(int j in sides){
            Vector3 k=u*i,vv=v*j;
            Vector3 Hub(float a)=>.284f*(k+vv)+.105f*(k*Cos(a)+vv*Sin(a));
            Vector3 Edge(float t){
                if(t<.25f)return k*t*4;
                if(t>.75f)return vv*(1-t)*4;
                float a=(t-.25f)*PI;return k*Cos(a)+vv*Sin(a);
            }
            for(int m=0;m<12;m++){
                float t=m/12f,s=(m+1)/12f;
                var a=p+Edge(t)*r;var b=p+Edge(s)*r;
                var d=p+Hub(PI*(t*2- .75f))*r;var e=p+Hub(PI*(s*2-.75f))*r;
                var l=n*depth;
                Face(a,b,e,d,c);Face(a-l,d-l,e-l,b-l,c);
                Face(d,e,e-l,d-l,toastB);
                if(m>=3&&m<9)Face(a,b,b-l,a-l,limewash);
            }
        }
    }
 }
}
