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
    void TidalMound(Vector3 centre,float rx,float rz,float rise,int n,bool load=false){
        var rings=new List<Vector3[]>();
        for(int i=0;i<=6;i++){
            float t=1-i/6.6f;var ring=new Vector3[n];
            for(int j=0;j<n;j++){
                float a=j*PI*2/n;
                float ripple=1+(load?.021f:.12f)*Cos(a*5+centre.z)+.028f*Sin(3*a+t*2);
                ring[j]=centre+P(rx*Cos(a)*ripple*t,rise*(1-t*t*t)+.071f*Sin(13*a)*t,rz*Sin(a)*ripple*t);
            }
            rings.Add(ring);
            if(i>0)Join(ring,rings[i-1],i==1?H("453729"):H("66462D"));
        }
        Cap(rings.Last(),H("76502F"),false);Cap(rings[0],ironW,true);
    }
    void ShoreBanks(){
        TidalMound(P(-.33f,-.19f,0),3.83f,8.75f,.79f,54,true);
        foreach(var d in new[]{(-15,-14,6,20),(-18,20,8,15),(-17,-29,6,8),(15,-13,5,21),(16,6,6,12),(17,32,6,5),(-24,6,4,17),(21,4,5,8)})
            TidalMound(P(d.Item1,-3.42f,d.Item2),d.Item3,d.Item4,2.68f,26);
        MangrovePart("Tidal beds",0,true,false);
        foreach(int s in sides){
            foreach(int j in new[]{-1,1}){
                // The empty set beyond the carrier retains all four shoulders for the outgoing load.
                var a=P(5.15f*s,0,22.6f+7.1f*j);
                Drum(a-Y*7.7f,a+Y*1.33f,.45f,.338f,kelpW,12);
                foreach(float h in new[]{-.34f,.43f,.99f})Drum(a+Y*h,a+Y*(h+.197f),.402f,.404f,goldW,12);
                var b=a+Y*.52f-X*1.081f*s;
                Beam(a,b,.51f,.44f,ironW);
                Beam(a-Y*1.38f,b,.255f,.28f,bronze);
                Drum(b-Z*.64f,b+Z*.64f,.343f,.343f,slipW,14);
            }
            // Broken shell on the inbound skid. The timbers keep the shard clear of the water.
            foreach(float z in new[]{-32f,-24f}){
                var p=P(3.62f*s,0,z);
                Drum(p-Y*6,p,.37f,.29f,gun,10);
                if(s<0)Beam(p,-X*3.72f*s+Z*z,.377f,.362f,bronze);
            }
        }
        for(int k=-3;k<=3;k++)Block(P(k*.94f,.238f,-28),.63f,.199f,11.69f,H("80532F"));
        foreach(float z in new[]{-32f,-28.16f,-24.32f})foreach(int s in sides)
            Block(P(1.88f*s,.731f+(z+32)*.044f,z),.35f,.87f+(z+32)*.088f,.49f,bronze);
        MangrovePart("Empty rollers",4,true);
        for(int j=0;j<3;j++){
            float z=-32+j*3.84f;
            for(int k=0;k<16;k++){
                Vector3 V(int n,float end,float rim){
                    float a=(n/16f-.5f)*1.95f;
                    float chip=.095f*Sin(n*17+j*2+end*5);
                    return P((3.51f+rim)*Sin(a),4.1f+chip-(3.51f+rim)*Cos(a)+j*.169f,z+end*1.79f+chip);
                }
                foreach(int s in sides){
                    if(s<0)Face(V(k,-1,.192f),V(k+1,-1,.192f),V(k+1,1,.192f),V(k,1,.192f),pearlW);
                    Face(V(k,s,0),V(k+1,s,0),V(k+1,s,.192f),V(k,s,.192f),limewash);
                    if(s>0)Face(V(k,-1,0),V(k+1,-1,0),V(k+1,1,0),V(k,1,0),pearlW);
                }
                if(k==0||k==15){
                    int x=k==0?0:16;
                    Face(V(x,-1,0),V(x,1,0),V(x,1,.192f),V(x,-1,.192f),pearlW);
                }
            }
        }
        MangrovePart("Spare sections",3,true);
    }
    void ClaspW(){
        var centre=P(2.07f,1.59f,1.318f);
        Block(centre-Y*.128f,1.154f,.182f,.464f,ironW);
        foreach(int s in sides){
            var p=centre+X*.378f*s;
            Block(p,.303f,.091f,.366f,bronze);
            Drum(p-Z*.109f,p-Z*.109f+Y*.082f,.031f,.032f,goldB,6);
        }
        MangrovePart("Cleat sole",4,true);
        Vector3 Arch(float a)=>centre+P(.384f*Cos(a),.052f+.419f*Sin(a),0);
        for(int j=0;j<22;j++)Drum(Arch(j*PI/22),Arch((j+1)*PI/22),.091f,.091f,pearlW,12);
        MangrovePart("Porcelain arch",3,true);
        for(int j=0;j<6;j++){
            Vector3 Twist(float t)=>centre+P(t,.244f+.067f*Cos(t*21+j*PI/3),-.042f+.067f*Sin(t*21+j*PI/3));
            var a=Twist(-.525f);
            for(int i=1;i<=38;i++){
                var b=Twist(-.525f+1.05f*i/38);
                Drum(a,b,.039f,.039f,j%2==0?H("A46529"):H("C59345"),6);
                a=b;
            }
        }
        var thread=new[]{H("CA291D"),H("194197"),H("FFBC17")};
        for(int j=0;j<3;j++){
            var q=centre+P((j-1)*.185f,.247f,-.038f);var col=thread[j];
            Vector3 Cord(float t)=>q+P(.046f*(t-.5f)+.032f*Sin(6*PI*t),.112f*Cos(4*PI*t),.112f*Sin(4*PI*t));
            for(int k=0;k<44;k++)Drum(Cord(k/44f),Cord((k+1)/44f),.016f,.016f,col,6);
            var knot=q-Z*.152f-Y*.032f;
            for(int m=0;m<3;m++)Drum(knot+X*.034f*(m-1)-Y*.04f,knot+X*.034f*(m-1)+Y*.042f,.023f,.023f,col,8);
            foreach(int s in sides){
                var toe=knot+P(.049f*s,-.15f-j*.031f,-.086f);
                Drum(knot+X*s*.021f,toe,.015f,.013f,col,6);
                Drum(toe,toe-Y*.028f,.019f,.023f,col,7);
            }
        }
        MangrovePart("Family cords",6);
    }
 }
}
