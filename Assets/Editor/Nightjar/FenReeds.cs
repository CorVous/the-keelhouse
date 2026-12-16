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
    void GrowFn(){
        // Leave a clear cross section at the walking boards, including the slant at the new junctions.
        var open=new HashSet<Vector2Int>();
        void Cut(Vector3 p,float width){
            int w=CeilToInt(width);
            for(int i=-w;i<=w;i++)for(int j=-w;j<=w;j++){
                var cell=new Vector2Int(RoundToInt(p.x)+i,RoundToInt(p.z)+j);
                if((P(cell.x,p.y,cell.y)-p).sqrMagnitude<width*width)open.Add(cell);
            }
        }
        foreach(var line in File.ReadAllLines(BlOut+"/Bearings.tsv")){
            foreach(var t in line.Split('\t')[1].Split(' ')){
                var a=t.Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                if(a[0]<-34&&a[0]>-282&&Abs(a[2])<85&&a[1]<4)Cut(P(a[0],0,a[2]),2.56f);
            }
        }
        foreach(var leg in tideWalks)foreach(var p in leg.Item2)Cut(p,2.54f);
        var red=H("AB382C");var rust=H("D96A30");var rose=H("DFB78D");var sage=H("868238");
        for(int i=0;i<5;i++)for(int j=0;j<4;j++){
            var stand=new List<Vector3>();
            var dice=new System.Random(5245+i*63+j);
            float R()=>(float)dice.NextDouble();
            for(int u=0;u<48;u++)for(int v=0;v<40;v++){
                float x=-277+48*i+u+.95f*R(),z=-81+40*j+v+.95f*R();
                if(open.Contains(new Vector2Int(RoundToInt(x),RoundToInt(z))))continue;
                if(Abs(x-reedYard.x)<6.06f&&Abs(z-reedYard.z)<5.05f)continue;
                if(Abs(x-fenHide.x)<3.49f&&z>-2.18f&&z<5.34f)continue;
                float y=ShelfFn(x,z);
                if(y<WetSea-.23f+.34f*R())continue;
                stand.Add(P(x,y-.205f,z));
            }
            if(stand.Count==0)continue;
            foreach(bool far in new[]{false,true}){
                sparseFn=far;
                int id=201+31*i+7*j;
                foreach(var p in stand){
                    dice=new System.Random(++id*3877);
                    float field=Clamp01(.47f+.2f*Sin(.48f*p.x-.29f*p.z)+.245f*Sin(.6f*p.z+.15f*p.x)+.31f*R());
                    bool crop=p.z>22&&p.z<32&&p.x<-154&&p.x>-159+.4f*Sin(p.z);
                    float h=crop?.51f+.115f*R():.57f+.86f*R()+1.58f*field;
                    float pocket=SmoothStep(.32f,1,InverseLerp(2,10,Vector3.ProjectOnPlane(p-fenHide-Z*4,Y).magnitude));
                    h*=pocket;
                    var leaf=Shade(Color.Lerp(sage,Color.Lerp(red,rust,R()),SmoothStep(.08f,1,field)),.73f+R()*.43f);
                    float theta=R()*6.28f;
                    var tip=Color.Lerp(rose,Shade(leaf,1.13f),.08f+.72f*R());
                    float lean=.32f*R();
                    void Ribbon(Vector3 a,Vector3 b,Vector3 w,float taper,Color tint,bool plume=false){
                        int start=verts.Count;Face(a-w,a+w,b+w*taper,b-w*taper,tint);
                        for(int m=start;m<verts.Count;m++){
                            float f=Clamp01((verts[m].y-p.y)/h);
                            float cross=m==start||m==start+3?-1:1;
                            wetUv.Add(new Vector4(f*f*(crop?.12f:1f),theta,plume?cross+4:cross,2));
                            colors[m]=Shade(tint,.53f+.47f*f);
                        }
                    }
                    for(int k=0;k<(far?3:5);k++){
                        var dir=Horiz(theta+2.4f*k);
                        var side=Vector3.Cross(Y,dir);
                        var a=p+dir*(.16f+.19f*R());
                        var b=a+Y*(h*(1-.108f*k))+X*lean*h*.51f+dir*(crop?.018f:.082f+.118f*k);
                        a.y=Min(a.y,ShelfFn(a.x,a.z)-.26f);
                        var w=side*(far?.169f:k==0?.022f:.053f);
                        if(far)Ribbon(a,b,w,.24f,leaf);
                        else{
                            var mid=Vector3.Lerp(a,b,.59f)-dir*(crop?0:k==0?.033f:.135f)+Y*(k*.061f*(crop?0:1));
                            Ribbon(a,mid,w,1,leaf);Ribbon(mid,b,w,crop?.75f:k==0?.55f:.016f,leaf);
                        }
                        if(k==0&&!crop){
                            var head=(b-a)*(.12f+.05f*field)+X*(.053f+.08f*field);
                            var c=b-head*.39f;
                            Ribbon(c,b+head,side*(far?.089f:.043f),.095f,tip,true);
                            if(!far){
                                Ribbon(c,b+head,dir*.049f,.14f,tip,true);
                                for(int l=1;l<5;l++)Ribbon(c+head*(l*.14f),b+head*(.1f+.175f*l)+Horiz(theta+l*2.4f)*.097f,side*.021f,.012f,tip,true);
                            }
                        }
                    }
                }
                MarkFn("Marsh "+i+" "+j,false,true);
            }
            sparseFn=false;
        }
    }
 }
}
