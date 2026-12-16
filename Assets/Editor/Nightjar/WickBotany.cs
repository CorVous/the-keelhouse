using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    // A tuft in local metres. Generate both meshes from the same stems, with the same lean.
    readonly Dictionary<int,Mesh[]> wickClumps=new Dictionary<int,Mesh[]>();
    Material wickLeaf;
    Mesh WkTuft(int type,bool far){
        var rng=new System.Random(6120+type);
        float F(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        var green=H("718635");var dark=H("364B28");var gold=H("F9C372");
        // Pale cut rushes, copper fern, tall umbrella sedge, reclining flags, floating rosettes.
        if(type==4){
            for(int j=0;j<74;j++){
                var u=Horiz(F(0,6.28f));float r=F(.08f,.58f);
                var p=P(F(-3.67f,3.67f),F(.018f,.056f),F(-1.72f,1.72f));
                var col=Shade(j%5==0?H("688637"):H("B1C547"),F(.68f,1.12f));
                if(far){if(j%3==0)Face(p-u*r*2,p-Vector3.Cross(Y,u)*r*1.6f,p+u*r*2,p+Vector3.Cross(Y,u)*r*1.6f,col);continue;}
                for(int k=0;k<7;k++){
                    var d=Horiz(2*PI*k/7+.7f*j);var s=Vector3.Cross(Y,d);
                    var a=p+d*r*.08f;var b=p+d*r*.88f+Y*r*.085f;
                    Face(a,b-r*(d*.29f+s*.321f),b,b-r*(d*.16f-s*.247f),Shade(col,k%2==0?.84f:1.04f));
                }
            }
        }
        for(int k=0;k<(type==0?23:type==1?10:type==2?5:type==3?16:0);k++){
            float ang=2.39996f*k;
            var d=Horiz(ang);var side=Vector3.Cross(Y,d);
            var a=d*F(.12f,1.97f)-Y*.38f;float h=F(1.82f,3.85f);
            var c=Shade(type==0?green:type==1?H("DC6D1D"):type==2?H("4D753D"):H("949C2F"),F(.7f,1.13f));
            float bend=F(.11f,.38f);
            if(type==1){
                // The pinnae shorten toward the hooked end of the rachis.
                Vector3 Rib(float t)=>a+h*((1.92f*t-1.28f*t*t)*Y+(.82f*t*t+.12f*t)*d);
                int count=far?4:14;
                for(int j=0;j<count;j++){
                    float t=j/(float)count;var p=Rib(t);var q=Rib((j+1f)/count);
                    float w=h*(.043f+.146f*Sin(PI*Pow(t,.79f)));
                    if(far){
                        Face(p-side*w,p+side*w,q+side*w*.66f,q-side*w*.66f,Shade(c,.62f+t*.62f));continue;
                    }
                    Face(p-side*.038f,p+side*.038f,q+side*.028f,q-side*.028f,gold);
                    foreach(int sign in sides){
                        var tip=q+side*sign*w+d*w*.44f-Y*w*.31f;
                        var centre=Vector3.Lerp(p,tip,.52f)+Y*.084f;
                        var col=Color.Lerp(H("713B21"),c,Clamp01(t*2+.26f));
                        Face(p,centre,tip,q,Shade(col,1.23f));
                        Face(p,centre-Y*.069f-d*.081f,tip,centre,col);
                    }
                }
            }else if(type==2){
                float rise=h*3.97f;
                var top=a+rise*(Y+d*bend*.43f);
                if(far)Face(a-side*.19f,a+side*.19f,top+side*.084f,top-side*.084f,dark);
                else{
                    Drum(a,top,.163f,.072f,Shade(c,.76f),7,false);
                    for(int j=1;j<=4;j++){
                        var joint=Vector3.Lerp(a,top,.196f*j);
                        Drum(joint,joint+Y*.094f,.17f-.015f*j,.15f-.015f*j,gold,7,false);
                    }
                }
                int ribs=far?8:23;
                for(int j=0;j<ribs;j++){
                    var n=Horiz(j*PI*2/ribs+ang);var r=Vector3.Cross(Y,n);
                    float length=h*(.95f+.28f*Cos(47f*j));
                    var shoulder=top+(n*.51f+Y*.39f)*length;
                    var tip=top+(n+Y*(.19f+.37f*Sin(j*1.43f)))*length;
                    var width=r*length*(far?.23f:.093f);
                    var tint=Shade(c,.95f+.26f*Cos(j*21));
                    Face(top,shoulder-width,tip,shoulder+width,tint);
                    if(far)continue;
                    Face(top,shoulder+width*.21f,tip,shoulder+Y*.11f,Shade(tint,1.47f));
                    for(int l=-1;l<=1;l++){
                        var w=shoulder+l*width;
                        Face(w,w+width*.21f,tip+r*l*.24f-Y*(.39f+.11f*l),tip+r*l*.21f-Y*.35f,Shade(tint,1.37f));
                    }
                }
                if(!far)Drum(top-Y*.23f,top+Y*.85f,.46f,.15f,H("D89939"),9);
            }else{
                int blades=far?1:4;
                for(int j=0;j<blades;j++){
                    var u=Horiz(ang+j*1.29f);var v=Vector3.Cross(Y,u);
                    float reach=h*(j==0?.94f:.56f+.23f*Sin(ang+j));
                    // Fold the blade along its midrib and droop the unsupported outer leaves.
                    int seg=far?2:5;
                    float lift=j==0?1.07f:.59f+.13f*Sin(j+ang);
                    float reachOut=j==0?.42f:.81f+.22f*Cos(ang+j);
                    float span=far?.135f:type==3?.084f:.032f;
                    Vector3 Blade(float t,float s){
                        float width=reach*span*(.026f+Pow(Max(0,Sin(t*PI)),.7f))*(1-.44f*t);
                        float arc=lift*t+.29f*Sin(t*PI);
                        return a+reach*(Y*arc+u*(reachOut*t*t)+v*.082f*Sin(PI*t))
                            +width*(s*(v*Cos(1.17f*t)+u*Sin(1.17f*t))+Abs(s)*Y*.46f);
                    }
                    for(int b=0;b<seg;b++){
                        float t=b/(float)seg,q=(b+1f)/seg;
                        var color=Color.Lerp(H("2F4523"),c,Clamp01(.24f+t*1.33f));
                        color=Shade(color,.84f+.16f*Cos(ang+4*j)+.16f*q);
                        if(far)Face(Blade(t,-1),Blade(q,-1),Blade(q,1),Blade(t,1),color);
                        else{
                            Face(Blade(t,-1),Blade(q,-1),Blade(q,0),Blade(t,0),color);
                            Face(Blade(t,0),Blade(q,0),Blade(q,1),Blade(t,1),Shade(color,1.21f));
                        }
                    }
                }
                if(type!=0)continue;
                var p=a+h*(Y+d*bend);var e=p+h*(Y*.27f+X*.25f);
                Face(a-side*.037f,a+side*.037f,p+side*.024f,p-side*.024f,H("A59749"));
                var middle=Vector3.Lerp(p,e,.57f)+Y*.22f;
                var creamTip=Shade(H("FFE3A1"),.91f+.1f*Sin(ang));
                Face(p,middle-Z*.21f,e,middle+Z*.21f,creamTip);
                if(!far){
                    Face(p,middle-X*.142f,e,middle+X*.14f,gold);
                    for(int j=0;j<12;j++){
                        float t=j/12f;var from=Vector3.Lerp(p,e,t)+Y*.15f*Sin(t*PI);
                        var u=Horiz(j*2.4f);var end=from+u*(.21f-.09f*t)+Y*(.42f-.21f*t);
                        Face(from,from+X*.059f,end,end-u*.036f,Shade(creamTip,1.07f-.21f*t));
                    }
                }
            }
        }
        return WorksMesh("Wick "+type+(far?" silhouette":" stem"));
    }
    void WkPlant(Vector3 p,int kind,float width,float height,float angle){
        if(!wickClumps.TryGetValue(kind,out var m)){
            m=new[]{WkTuft(kind,false),WkTuft(kind,true)};wickClumps.Add(kind,m);
        }
        var a=Mount(root,m[0],wickLeaf,p);var b=Mount(a.transform,m[1],wickLeaf,Vector3.zero);
        var t=a.transform;t.localScale=P(width,height,width);t.localRotation=Quaternion.Euler(0,angle,0);
        var group=a.AddComponent<LODGroup>();
        var r=a.GetComponent<MeshRenderer>();var s=b.GetComponent<MeshRenderer>();
        foreach(var renderer in new[]{r,s}){
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
        }
        group.SetLODs(new[]{new LOD(kind==2?.17f:.105f,new Renderer[]{r}),new LOD(0,new Renderer[]{s})});group.RecalculateBounds();
        wickPlants.Add($"{kind}\t{p:F3}\t{width:F3}\t{height:F3}\t{angle:F2}");
    }
    readonly List<string> wickPlants=new List<string>();

 }
}
