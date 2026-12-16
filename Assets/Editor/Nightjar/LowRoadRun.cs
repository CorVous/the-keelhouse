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
    readonly List<Vector3> wetInner=new List<Vector3>(),wetOutside=new List<Vector3>();
    void WetRows(){
        void Add(Vector3 a,Vector3 b){
            wetInner.Add(new Vector3(a.x,WetNet,a.z));wetOutside.Add(new Vector3(b.x,WetDeck,b.z));
        }
        void Straight(Vector3[] p,int j){var n=LeftWet(p,j);Add(p[j]+n*1.49f,p[j]+n*8.81f);}
        for(int j=13;j<=66;j++)Straight(northWet,j);
        Add(P(333.21f,0,-2925),P(340.68f,0,-2924.33f));
        Add(P(333.25f,0,-2929),P(341.2f,0,-2926.55f));
        Add(P(333.43f,0,-2933),P(342f,0,-2928.26f));
        Add(P(333.52f,0,-2936.07f),P(343.1f,0,-2929.62f));
        Add(P(336.88f,0,-2936.07f),P(344.24f,0,-2930.32f));
        Add(P(339.93f,0,-2936.07f),P(345.28f,0,-2931.08f));
        Add(P(339.93f,0,-2939.3f),P(346.29f,0,-2932.12f));
        Add(P(339.93f,0,-2942.56f),P(347.06f,0,-2933.48f));
        for(int j=5;j<=14;j++)Straight(southWet,j);
    }
    Vector3 WetSpan(int i,float v,float t=0){
        int k=Min(i+1,wetInner.Count-1);
        var a=Vector3.Lerp(wetInner[i],wetInner[k],t);
        var b=Vector3.Lerp(wetOutside[i],wetOutside[k],t);
        var p=Vector3.Lerp(a,b,v);
        p.y=Lerp(WetNet,WetDeck,InverseLerp(.41f,.694f,v));
        return p;
    }
    void WetBed(){
        int n=wetInner.Count;
        for(int i=0;i<n-1;i++){
            var lines=new[]{0f,.41f,.694f,1f};
            for(int j=0;j<3;j++){
                var a=WetSpan(i,lines[j]);var b=WetSpan(i,lines[j+1]);var c=WetSpan(i+1,lines[j+1]);var d=WetSpan(i+1,lines[j]);
                if(Vector3.Cross(b-a,c-a).y<0)throw new Exception("Fold at wet panel "+i+" strip "+j);
                Face(a,b,c,d,j==2?wetPine:wetGreen);
                if(j==2){
                    Face(a,a-Y*.24f,d-Y*.24f,d,wetIron);Face(b,c,c-Y*.24f,b-Y*.24f,wetGreen);
                    Face(a-Y*.23f,d-Y*.23f,c-Y*.23f,b-Y*.23f,wetIron);
                }
            }
        }
        var mesh=WetPart("Net bed",0,true);
        // Clip apertures in the weave. This surface is the actual collision deck of the net pen.
        var m=mesh.GetComponent<MeshFilter>().sharedMesh;var vtx=m.vertices;var uvs=new List<Vector4>();m.GetUVs(3,uvs);
        for(int i=0;i<n-1;i++)for(int j=0;j<8;j++)uvs[i*24+j]=new Vector4(0,0,0,7);
        m.SetUVs(3,uvs);EditorUtility.SetDirty(m);
        for(int i=0;i<n-1;i++){
            int parts=Max(2,CeilToInt(Vector3.Distance(WetSpan(i,.85f),WetSpan(i+1,.85f))/.295f));
            for(int j=0;j<parts;j++){
                float a=(j+.016f)/parts,b=(j+.982f)/parts;
                WetBoard(WetSpan(i,.694f,a)+Y*.019f,WetSpan(i,1,a)+Y*.019f,WetSpan(i,1,b)+Y*.019f,WetSpan(i,.694f,b)+Y*.019f,
                         Color.Lerp(H("816047"),H("DEAB6E"),.5f+.448f*Sin((i*13+j*7)*2.17f)),.067f);
            }
            if(i%2==0){
                var p=WetSpan(i,.85f);var q=WetSpan(i+1,.85f);
                Drum(p-Y*.532f,q-Y*.532f,.421f,.421f,wetGreen,9);
                foreach(float u in new[]{.18f,.82f}){
                    var b=Vector3.Lerp(p,q,u)-Y*.532f;
                    Drum(b,b+(q-p).normalized*.124f,.452f,.452f,wetOchre,9);
                }
            }
            if(i%4==0){
                var a=WetSpan(i,.18f);var b=WetSpan(i,.686f);
                Beam(a-Y*.086f,b-Y*.086f,.072f,.079f,wetBlue);
            }
        }
        WetPart("Walking boards");
        for(int i=0;i<n;i+=2){
            var a=WetSpan(i,.993f);var b=WetSpan(Min(n-1,i+2),.993f);
            if(i==42||i==44)continue;
            Bar(a-Y*.59f,a+Y*.997f,.101f,wetPine,9);
            Bar(a+Y*.81f,a+Y*.94f,.11f,wetWhite,9);
            Bar(a+Y*.94f,a+Y*1.06f,.11f,wetRust,9);
            if(i<n-1&&i!=40)WetCord(a+Y*.84f,b+Y*.84f,.188f,.036f,wetRope,9);
        }
        Bar(WetSpan(n-1,.993f)-Y*.53f,WetSpan(n-1,.993f)+Y*.972f,.101f,wetPine,9);
        foreach(int j in new[]{0,n-1}){
            var a=WetSpan(j,0);var b=WetSpan(j,.993f);
            var c=WetSpan(j,.69f);
            Bar(c-Y*.84f,c+Y*.916f,.107f,wetPine);
            Bar(a-Y*.53f,a+Y*1.58f,.122f,wetPine);
            WetCord(c+Y*.87f,b+Y*.87f,.118f,.04f,wetRope);
            WetCord(a+Y*1.42f,c+Y*.69f,.205f,.04f,wetRope);
        }
        WetPart("Edge rope",2,true);
        for(int i=0;i<n-1;i++){
            var a=WetSpan(i,.028f);var b=WetSpan(i+1,.028f);
            bool Inside(Vector3 p)=>wetGates.Any(g=>Abs(Vector3.Dot(p-g.p,g.along))<1.25f&&Vector3.Distance(p,g.Top())<4);
            if(Inside(a)||Inside(b)||Inside((a+b)*.5f))continue;
            var rise=Y*1.032f;
            WetCord(a+rise,b+rise,.162f,.041f,wetRope,7);
            if(i==0||wetGates.Any(g=>Abs(Vector3.Dot(a-g.p,g.along))<4.2f&&Vector3.Distance(a,g.Top())<5))
                Bar(a-Y*.12f,a+Y*1.16f,.055f,wetGreen);
            Bar(b-Y*.12f,b+Y*1.16f,.056f,wetGreen);
            if(i%2==0)Beam(b+Y*.92f,b+Y*1.12f+(wetInner[i+1]-wetOutside[i+1]).normalized*.56f,.08f,.096f,wetGreen);
            if(i%3==0)Drum(a+Y*.71f,a+Y*.96f,.135f,.113f,wetOchre,9);
        }
        WetPart("Low line",2);
    }
 }
}
