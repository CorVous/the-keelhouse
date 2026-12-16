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
    [Serializable] sealed class RaftForm{
        public string name=null;public float[] xyz=null;public int[] indices=null;
        public Vector3 Read(int k)=>P(xyz[k*3],xyz[k*3+1],xyz[k*3+2]);
    }
    [Serializable] sealed class RaftData {public RaftForm[] parts=null;}
    static readonly Vector3 floatLine=P(0,-.598f,0);
    void WalkingHull(){
        var parts=JsonUtility.FromJson<RaftData>(File.ReadAllText(MangroveOut+"/Carrier.json")).parts;
        if(parts.Length!=5)throw new Exception("Loading cradle");
        var eyes=new List<Vector3>();
        for(int j=0;j<5;j++){
            var part=parts[j];int n=part.xyz.Length/3;int start=verts.Count;
            var pos=Enumerable.Range(0,n).Select(t=>floatLine+part.Read(t)).ToArray();
            var ns=new Vector3[n];
            for(int i=0;i<part.indices.Length;i+=3){
                int a=part.indices[i],b=part.indices[i+1],c=part.indices[i+2];
                var normal=Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]);
                ns[a]+=normal;ns[b]+=normal;ns[c]+=normal;
                indices.Add(start+a);indices.Add(start+b);indices.Add(start+c);
            }
            for(int i=0;i<n;i++){
                verts.Add(pos[i]);normals.Add(ns[i].normalized);
                colors.Add(j==0?pearlW:dyeW);
            }
            if(j==0){MangrovePart("Living carrier",3,true);continue;}
            // Each set of four vertices forms one section of the sling. Follow the centreline around the keel.
            float length=0;Vector3 last=Vector3.zero;
            for(int i=0;i<n;i+=4){
                var centre=(pos[i]+pos[i+1]+pos[i+2]+pos[i+3])*.25f;
                if(i>0)length+=Vector3.Distance(last,centre);
                last=centre;
                for(int k=0;k<4;k++)sunCoord.Add(new Vector2(k==0||k==3?0:.98f,length/.6f));
            }
            foreach(int s in sides){
                int first=s<0?0:n-4;
                var q=(pos[first]+pos[first+1]+pos[first+2]+pos[first+3])*.25f;
                eyes.Add(q);
            }
        }
        MangrovePart("Four strops",7,true);
        // All eight pins share the heights and centres of the webbing end loops.
        var report=new List<string>();
        for(int j=0;j<eyes.Count;j+=2){
            var a=eyes[j];var b=eyes[j+1];
            Beam(P(-6,13.62f,a.z),P(6,13.62f,b.z),.53f,.61f,goldW);
            foreach(var p in new[]{a,b}){
                report.Add($"Strop {j/2+1} {p+GroveOrigin:F3}");
                var q=p-Y*.13f;
                Drum(q-Z*.527f,q+Z*.527f,.131f,.131f,ironW,12);
                foreach(int s in sides){
                    Eyelet(q+Z*s*.394f,.19f,.077f,.09f,bronze,12);
                    Beam(q+Z*s*.381f,p+Y*.92f+Z*s*.199f,.154f,.218f,nightB);
                    Drum(q+Z*.505f*s,q+Z*.557f*s,.173f,.154f,goldB,8);
                }
                Block(p-Y*.359f,.13f,.092f,.656f,limewash);
            }
        }
        File.WriteAllLines(MangroveOut+"/Pins.txt",report);
        foreach(int s in sides){
            var q=P(s*5.67f,14.12f,0);
            Beam(q-Z*7.55f,q+Z*7.55f,.433f,.58f,dyeW);
            foreach(int d in sides){
                var k=q+Z*d*6.2f;
                Block(k,.706f,.716f,.822f,gun);
                foreach(int e in sides){
                    var a=k+Z*.232f*e;
                    Drum(a,a+Y*3.75f,.055f,.055f,nightB,7);
                    Drum(a+Y*.3f,a+Y*.736f,.088f,.088f,bronze,8);
                }
                var r=k+Y*3.79f;
                Drum(r-X*.74f,r+X*.74f,.362f,.362f,ironW,16);
                foreach(int e in sides)Eyelet(r+X*.571f*e,.475f,.144f,.093f,goldW,20);
                Block(r+Y*.48f,1.56f,.41f,1.21f,nightB);
            }
        }
        MangrovePart("Eight pins",4,true);
        for(int i=-2;i<=2;i++){
            float z=17.8f*i;
            foreach(int s in sides){
                float x=s*13.43f;
                var p=P(x,0,z);
                Drum(p-Y*8.7f,p+Y*2.26f,.99f,.76f,gun,12);
                foreach(float k in new[]{.36f,1.5f,1.94f})Drum(p+Y*k,p+Y*(k+.155f),.838f,.834f,k==1.5f?pearlW:slipW,12);
                for(int j=0;j<2;j++){
                    var a=p+X*(j-.5f)*.76f;
                    Beam(a+Y*1.76f,a+Y*17.74f,.261f,.397f,kelpW);
                }
                for(int j=0;j<6;j++){
                    float k=j%2==0?1:-1;
                    Beam(p+X*.36f*k+Y*(2.2f+j*2.51f),p-X*.36f*k+Y*(4.71f+j*2.51f),.109f,.116f,bronze);
                }
                Block(p+Y*17.03f,1.72f,.96f,1.51f,ironW);
                foreach(int e in sides){
                    if(Abs(i+e)>2)continue;
                    Beam(p+Y*11.55f,p+Y*17.57f+Z*5.94f*e,.361f,.45f,kelpW);
                }
            }
        }
        foreach(int s in sides){
            var p=P(s*13.43f,17.99f,0);
            Beam(p-Z*36.48f,p+Z*36.48f,.69f,1.04f,ironW);
            Beam(p-Z*36.48f+Y*.54f,p+Z*36.48f+Y*.54f,.981f,.167f,bronze);
            Beam(p-Z*36.48f+Y*.682f,p+Z*36.48f+Y*.682f,.169f,.154f,gun);
            float z=6.2f*s;
            Block(P(0,19.94f,z),29.46f,1.711f,1.27f,goldW);
            Block(P(0,19.196f,z),29.55f,.218f,1.458f,H("CE6824"));
            for(int j=-13;j<=13;j+=2)Block(P(j,19.9f,z),.111f,1.85f,1.345f,nightB);
            foreach(int side in sides){
                var f=P(13.43f*side,19.085f,z);
                foreach(float k in new[]{-.73f,.73f}){
                    var t=f+Z*k;
                    Drum(t-X*.28f,t+X*.28f,.334f,.334f,nightB,12);
                }
                Block(f+Y*.43f,1.32f,.403f,2.43f,ironW);
            }
        }
        foreach(float x in new[]{-11.3f,-5.67f,5.67f,11.3f})Block(P(x,19.62f,0),.612f,1.064f,12.4f,goldW);
        MangrovePart("Travelling beam",4,true);
        foreach(float z in new[]{-59,54}){
            SunBoard(GP(RoadW(z)-10,z,20),Z,"WALKING WOOD",.34f,1.41f);
        }
        SunBoard(GP(18,44,20),X,"HIGH WALK",.345f,1.42f);
        SunBoard(GP(-8,5),X,"ROOT WALK",.298f,1.41f);
        MangrovePart("Wood signs",4,true);
    }
 }
}
