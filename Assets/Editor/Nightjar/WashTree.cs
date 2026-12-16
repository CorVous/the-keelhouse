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
    void SrTideTree(int id,Vector3 o,float radius,float height,float phase){
        float seed=phase;
        void Stem(){
            int n=srFar?18:54;
            Vector3 Centre(float y){
                float t=y/height;
                return o+Y*y+P(.23f*Sin(7*t+seed)*t,0,.48f*t*t)*radius;
            }
            Vector3 Place(float angle,float h,float width,float ripple){
                float t=h/height;
                float rib=Sin(6*angle+phase-t*2.27f)+.57f*Cos(11*angle-5*t+seed)+.22f*Sin(19*angle+.51f*h);
                float flare=1+.125f*rib+.071f*Cos(4*angle+t*8);
                return Centre(h)+Rad(angle)*width*radius*flare+Y*ripple*(.57f*rib+.42f*Cos(3*angle+phase));
            }
            int prev=-1;
            foreach(var (h,w,l,r) in new (float,float,float,float)[]{
                (-4,1.37f,.46f,0),(-.65f,1.19f,.59f,.32f),(.38f,1.067f,.72f,.31f),(.61f,1.083f,.86f,.32f),
                (1.67f,.945f,.91f,.51f),(2.58f,.903f,.82f,.74f),(2.89f,.933f,.97f,.78f),(4.5f,.774f,.94f,1),
                (7,.657f,.91f,1.49f),(12,.54f,.98f,1.67f),(.29f*height,.424f,.97f,1.57f),(.49f*height,.39f,.92f,2.26f),
                (.63f*height,.48f,.98f,2.42f),(.76f*height,.62f,.79f,4.9f),(.86f*height,.93f,.97f,6.1f),(.97f*height,1.12f,.99f,7.4f),
                (height,1.03f,1,8.57f),(.99f*height,.81f,.95f,8.38f),(.90f*height,.56f,.75f,4.83f),(.79f*height,.016f,.42f,0)}){
                int start=verts.Count;
                for(int j=0;j<n;j++){
                    float a=2*PI*j/n;var p=Place(a,h,w,r);
                    BlPt(p,h*.39f+.174f*Sin(a*6+phase),3.57f,l+.029f*Sin(14*a),h>height*.91f?.54f:.106f,.37f);
                }
                if(prev>=0)BlBand(prev,start,n,-1);prev=start;
            }
            foreach(int k in Enumerable.Range(0,6)){
                float a=(PI*.5f-phase+k*2*PI)/6;
                int count=srFar?6:14,steps=srFar?5:12;int prior=-1;
                for(int j=0;j<=steps;j++){
                    float u=(float)j/steps,angle=a+.41f*u;
                    var p=Centre(-3+u*height*.38f)+Rad(angle)*radius*(.29f+1.12f*Pow(1-u,6));
                    int idx=verts.Count;
                    for(int i=0;i<count;i++){
                        float b=i*2*PI/count;
                        var q=p+(Rad(angle)*Sin(b)*.166f+Rad(angle+PI*.5f)*Cos(b)*.14f)*radius*(1-u*.81f);
                        BlPt(q,q.y*.43f+.16f*Sin(b),3.48f,.92f+.064f*Cos(b),.17f,.24f);
                    }
                    if(prior>=0)BlBand(prior,idx,count,-1);prior=idx;
                }
            }
            var mesh=WorksMesh("Wash "+(srFar?"far ":"")+"Pearly bole "+id);
            mesh.SetUVs(0,shellLines);mesh.RecalculateNormals();EditorUtility.SetDirty(mesh);shellLines.Clear();ringsBl.Clear();
            var mat=AssetDatabase.LoadAssetAtPath<Material>(LitDir+"/Tidal ivory.mat");
            if(!srFar)Mount(root,mesh,mat,Vector3.zero,true);
            else AddDistant(root.Find("Wash Pearly bole "+id).GetComponent<MeshFilter>(),mesh);
        }
        SrPair(Stem);
        SrPair(()=>{
            for(int j=0;j<46;j++){
                float a=phase+j*2.4f;var d=Rad(a);var side=Rad(a+PI*.5f);
                float w=.28f+.61f*Abs(Sin(j*7.31f));
                float y=.25f+2.69f*Pow(Abs(Cos(j*1.713f)),4);
                var p=PlaceBase(a);
                Vector3 PlaceBase(float b){
                    float t=y/height;
                    float rib=Sin(6*b+phase-t*2.27f)+.57f*Cos(11*b-5*t+seed)+.22f*Sin(19*b+.51f*y);
                    return o+Y*y+Rad(b)*radius*(1.07f-.069f*y)*(1+.125f*rib+.071f*Cos(4*b+t*8));
                }
                var rootPt=p-d*.75f;
                Drum(rootPt,p+d*.122f,w*.73f,w*.53f,H("587153"),srFar?6:10,false);
                if(!srFar)for(int i=0;i<5;i++){
                    var q=p+side*Sin(i*2.45f)*w*.51f+Y*.126f*Cos(j+i);
                    SrValve(q,side,d*.86f+Y*(.49f+.31f*Cos(j+i)),.27f+.23f*Abs(Sin(i+j))+.02f*Sin(a),i);
                }
            }
            SrPart("Shell foot "+id,2);
        });
    }
 }
}
