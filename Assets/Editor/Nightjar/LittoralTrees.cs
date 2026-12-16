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
    // All ages use the same nacre fold. A split lip sheds water in exposed
    // stands. The broadest shelves grow on the still, leeward side.
    Mesh LitTree(int zone,int family,int lod){
        int N=lod==0?36:lod==1?18:10;
        int folds=new[]{5,7,4,6}[zone];float seed=family*2.13f+zone;
        float bend=new[]{.87f,.22f,.48f,.37f}[zone];
        Vector3 Ax(float t)=>P(bend*t*t+.072f*Sin(8*t+seed)*t,10*t,.23f*t*t*Cos(seed));
        float crest=new[]{.97f,.81f,1.38f,1.05f}[zone]*(.93f+.055f*family);
        float Wave(float a,float t)=>Sin(a*folds+seed-2.3f*t)+.39f*Cos(3*a+seed+.8f*t);
        void Row(ref int prev, float t,float rad,float inside,float wave,float light){
            int start=verts.Count;
            for(int i=0;i<N;i++){
                float a=i*2*PI/N;
                float flute=Wave(a,t);
                float f=1+(.107f+.087f*Pow(Clamp01(1-t*3),2))*flute+.043f*Cos(11*a+3*t+seed);
                float lip=.46f*flute+.18f*Sin(2*a+.5f)+.18f*Cos(a);
                float bowl=zone==2?.56f:zone==1?1.42f:zone==3?1.23f:1;
                float lean=zone==0?.38f*Cos(a):zone==3?.28f*Sin(a*2):0;
                var q=Ax(t)+Horiz(a)*(rad*f)+Y*((lip*bowl+lean)*wave);
                BlPt(q,q.y*3.6f+flute*.24f,3.4f,light-.033f*flute,inside,.17f+.18f*zone);
            }
            if(prev>=0)BlBand(prev,start,N,-1);prev=start;
        }
        int last=-1;
        Row(ref last,-.09f,1.29f,0,0,.5f);Row(ref last,.01f,1.02f,0,.06f,.84f);
        if(lod==0){
            Row(ref last,.048f,.82f,.03f,.19f,.9f);Row(ref last,.06f,.87f,.38f,.19f,.82f);
            Row(ref last,.069f,.8f,.12f,.19f,1);
        }
        Row(ref last,.15f,.55f,.03f,.23f,.87f);Row(ref last,.33f,.387f,.02f,.22f,.94f);
        if(lod==3){
            Row(ref last,.56f,.36f,0,0,1);Row(ref last,.89f,.54f,0,0,1);Row(ref last,1,.04f,0,0,1);
        }else{
            if(lod<2)Row(ref last,.46f,.365f,.12f,.32f,.95f);
            Row(ref last,.64f,.41f,.07f,.41f,.9f);
            if(lod<2)Row(ref last,.75f,.54f,.1f,.62f,.83f);
            Row(ref last,.86f,crest*.78f,.28f,.81f,.87f);
            if(lod<2)Row(ref last,.92f,crest*.96f,.08f,.98f,.98f);
            Row(ref last,1,crest,.12f,1.26f,1);
            Row(ref last,.994f,crest*.88f,.61f,1.26f,.96f);
            Row(ref last,.89f,crest*.61f,.86f,.71f,.82f);
            Row(ref last,.78f,.016f,.97f,0,.53f);
        }
        // The flanges pinch into the shaft at both ends. Lower ones are
        // water-stained buttresses and the high whorls collect spray.
        void Flange(float a,float t0,float t1,float breadth,float reach,float lift,bool foot){
            int m=lod==0?10:6, steps=lod==0?8:4;
            int before=-1;
            for(int j=0;j<=steps;j++){
                float u=j/(float)steps,t=Lerp(t0,t1,u);
                var dir=Horiz(a+.36f*u);var side=Vector3.Cross(Y,dir);
                float bulge=Max(0,Sin(PI*u));
                var pivot=Ax(t)+dir*(foot?.24f+reach*Pow(1-u,2):.235f+reach*Pow(bulge,.84f));
                int first=verts.Count;
                for(int i=0;i<m;i++){
                    float p=2*PI*i/m,c=Cos(p),s=Sin(p);
                    float w=foot?.11f+.11f*(1-u):.035f+breadth*bulge;
                    var q=pivot+side*(w*c)+dir*(s*w*.46f)+Y*(lift*bulge*(c*c+.36f*s)+.036f*Sin(3*p+a));
                    BlPt(q,q.y*3.6f+.2f*c,3.4f,.92f-.085f*s,foot?.16f:.44f+.34f*s,.17f+.18f*zone);
                }
                if(before>=0)BlBand(before,first,m,1);before=first;
            }
        }
        if(lod==0){
            for(int i=0;i<folds;i++)Flange((1.57f-seed+2*PI*i)/folds,-.064f,.32f+.05f*Sin(i),.2f,1.45f,.06f,true);
        }
        if(lod<=1){
            int count=new[]{3,5,4,6}[zone];
            for(int j=0;j<count;j++){
                float k=j/(float)count,a=seed+2*PI*k;
                float t=(zone==2?.55f:zone==1?.36f:.44f)+.112f*Sin(a+seed);
                Flange(a,t,t+(zone==1?.45f:.27f)+.07f*Cos(2*a),zone==2?.82f:.47f,crest*(1.19f+.19f*Sin(a)),zone==2?.26f:.57f,false);
                if(zone==2&&lod==0)Flange(a+.44f,t-.26f,t-.15f,.61f,1.17f,.135f,false);
                if(zone==3&&lod==0)Flange(a+.21f,t-.24f,t-.05f,.26f,.59f,.29f,false);
            }
        }
        if(verts.Any(v=>float.IsNaN(v.sqrMagnitude)||float.IsInfinity(v.sqrMagnitude)))throw new Exception("Invalid tree geometry");
        var mesh=new Mesh();mesh.SetVertices(verts);mesh.SetColors(colors);mesh.SetUVs(0,shellLines);
        mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        verts.Clear();indices.Clear();colors.Clear();normals.Clear();ringsBl.Clear();shellLines.Clear();
        return mesh;
    }
 }
}
