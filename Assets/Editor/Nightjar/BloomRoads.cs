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
    readonly List<(string,Vector3[],float)> tideWalks=new List<(string,Vector3[],float)>();
    readonly List<(Vector3,float,float)> tideCorners=new List<(Vector3,float,float)>();
    void JettyBl(string name,params Vector3[] keys){
        var path=Curve(keys);
        foreach(var end in new[]{0,path.Length-1}){
            var origin=path[end];
            if(!tideCorners.Any(v=>Vector3.Distance(v.Item1,origin)<.25f))continue;
            for(int j=0;j<path.Length;j++){
                float dist=Vector3.ProjectOnPlane(path[j]-origin,Y).magnitude;
                if(dist<14)path[j].y=Lerp(origin.y,path[j].y,SmoothStep(0,1,InverseLerp(5.8f,14,dist)));
            }
        }
        tideWalks.Add((name,path,2.94f));routes.Add((name,path));
    }
    void LandingBl(Vector3 p,float w=6,float l=6)=>tideCorners.Add((p,w,l));
    string roadPrefixBl="Bloom ";
    void MarkBl(string title,bool solid=false){
        Mount(root,WorksMesh(roadPrefixBl+title),shellSteps,Vector3.zero,solid);
    }
    void BurnBl(string title,bool solid=false){
        WetTag(0);
        var m=WorksMesh(roadPrefixBl+title);m.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(m);
        Mount(root,m,wetSurface,Vector3.zero,solid);
    }
    void SeatBl(Vector3 o,Vector3 a,Color top){
        Beam(o-a*1.57f+Y*.438f,o+a*1.57f+Y*.438f,.59f,.112f,top);
        foreach(int s in sides)Block(o+a*s*1.17f+Y*.19f,.333f,.39f,.316f,gun);
    }
    void BuildRoadsBl(){
        int hub=0;
        foreach(var o in tideCorners){
            var p=o.Item1;
            Block(p-Y*.207f,o.Item2,.392f,o.Item3,wood);
            foreach(int s in sides)foreach(int t in sides){
                var a=p+P(s*(o.Item2*.5f-.26f),0,t*(o.Item3*.5f-.26f));
                Bar(a,a-Y*(a.y+3.8f),.172f,wood);
                Bar(a-Y*.46f,a-Y*.19f,.197f,metalT);
            }
            if(++hub%16==0)MarkBl("Piers "+hub,true);
        }
        if(verts.Count>0)MarkBl("Piers end",true);
        for(int k=0;k<tideCorners.Count;k++){
            var o=tideCorners[k];var p=o.Item1+Y*.018f;var a=X*(o.Item2*.5f);var z=Z*(o.Item3*.5f);
            int m=CeilToInt(o.Item3/.324f);
            for(int j=0;j<m;j++){
                var u=p+z*(2f*j/m-1);var v=p+z*(2f*(j+.978f)/m-1);
                WetBoard(u-a,u+a,v+a,v-a,Shade(plank,.84f+.11f*Sin(j*12.5f+k*3)));
            }
            if(k%12==11||k==tideCorners.Count-1)BurnBl("Landing oak "+k);
        }
        int no=0;
        foreach(var leg in tideWalks){
            if(leg.Item1=="New quay"||leg.Item1=="North terrace")continue;
            var p=leg.Item2;int last=p.Length-1;
            var a=new Vector3[p.Length];for(int j=0;j<=last;j++)a[j]=Vector3.Cross(Y,p[Min(last,j+1)]-p[Max(0,j-1)]).normalized*leg.Item3*.5f;
            string id=(++no).ToString("D2")+" "+leg.Item1;
            for(int j=0;j<last;j++){
                var u=p[j];var v=p[j+1];
                Face(u-a[j],v-a[j+1],v+a[j+1],u+a[j],wood);
                foreach(int sign in sides){
                    var q=u+a[j]*sign*.958f;var t=v+a[j+1]*sign*.958f;
                    Beam(q-Y*.18f,t-Y*.18f,.209f,.354f,wood);
                    bool gap=tideCorners.Any(h=>Abs(q.x-h.Item1.x)<h.Item2*.5f+.34f&&Abs(q.z-h.Item1.z)<h.Item3*.5f+.34f);
                    if(j%3==0){
                        Bar(P(q.x,-3.52f,q.z),q,.13f,wetPine,7);
                        var s=q-Y*.99f;
                        Beam(s,q-a[j]*sign*.62f-Y*.19f,.119f,.128f,wetPine);
                        if(q.y>3)Beam(s-Y*2.42f,t-1.9f*sign*a[j+1]-Y*.51f,.151f,.189f,gun);
                    }
                    if(gap||j<3||j>last-4)continue;
                    bool tall=u.y>1.5f;
                    Beam(q+Y*.104f,t+Y*.104f,.103f,.206f,wetOchre);
                    if(tall||j%4==0){
                        Bar(q,q+Y*1.067f,.065f,wetGreen,7);
                        Bar(q+Y*1.036f,q+Y*1.131f,.076f,wetWhite,7);
                    }
                    if(tall){
                        Beam(q+Y*1.02f,t+Y*1.02f,.12f,.09f,wetPine);
                        Beam(q+Y*.57f,t+Y*.57f,.045f,.04f,bronze);
                    }
                }
            }
            MarkBl(id,true);
            if(leg.Item1=="Under the sill"){
                for(int j=0;j<last;j++){
                    int m=CeilToInt(Vector3.Distance(p[j],p[j+1])/.736f);
                    for(int k=0;k<m;k++){
                        float left=-1;
                        for(int t=0;t<4;t++){
                            float right=t==3?1: .5f*(t-1)+.158f*Sin(4*k+2*t+j);
                            Vector3 Cut(float f,float u)=>Vector3.Lerp(p[j],p[j+1],f)+Y*.033f+Vector3.Lerp(a[j],a[j+1],f)*u;
                            float u=(k+.013f)/m,v=(k+.99f)/m;
                            Face(Cut(u,left),Cut(v,left),Cut(v,right-.007f),Cut(u,right-.007f),Shade(stone,.94f+.159f*Sin(k*77+t*3)));
                            left=right;
                        }
                    }
                }
                MarkBl("Well paving");continue;
            }
            for(int j=0;j<last;j++){
                var u=p[j]+Y*.022f;var v=p[j+1]+Y*.022f;
                int m=CeilToInt(Vector3.Distance(u,v)/.334f);
                for(int b=0;b<m;b++){
                    float t=(b+.012f)/m,h=(b+.977f)/m;
                    var c=Vector3.Lerp(u,v,t);var d=Vector3.Lerp(u,v,h);
                    var e=Vector3.Lerp(a[j],a[j+1],t);var f=Vector3.Lerp(a[j],a[j+1],h);
                    WetBoard(c-e,c+e,d+f,d-f,Shade(H("CD9E71"),.84f+.15f*Sin((b*4+j*7)*2.174f)));
                }
            }
            BurnBl("Planks "+no);
        }
    }
 }
}
