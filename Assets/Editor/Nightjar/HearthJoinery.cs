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
    bool farHh;
    Material homeCoat;
    // A common local frame keeps tools, timber grain and hangings aligned when a bay faces the water.
    sealed partial class HearthBay{
        readonly Keelhouse w;
        readonly int side;
        readonly Vector3 p;
        readonly Vector3 F;
        readonly Vector3 source;
        int plankID;
        public HearthBay(Keelhouse parent,Vector3 basePoint,int sign,Vector3 lantern){
            w=parent;p=basePoint;side=sign;F=Z*side;source=A(lantern.x,lantern.y,lantern.z);
        }
        Vector3 A(float x,float y,float z)=>p+P(x,y,z*side);
        const int Plaster=0,Brass=1,Fabric=2,Glaze=3,Net=4,Print=5,Glow=6,Plain=7,Oak=43;
        void Finish(string name,bool solid=true){
            if(w.verts.Count==0)return;
            if(w.verts.Count!=w.wetUv.Count)throw new Exception(name+" incomplete surface");
            var m=w.WorksMesh((w.farHh?"Hearth far ":"Hearth ")+name);
            m.SetUVs(3,w.wetUv);w.wetUv.Clear();
            m.SetUVs(2,Enumerable.Repeat(new Vector4(source.x,source.y,source.z,2.41f),m.vertexCount).ToArray());
            EditorUtility.SetDirty(m);
            if(w.farHh){
                var f=w.root.Find("Hearth "+name).GetComponent<MeshFilter>();
                if(ReachCount(m)>=ReachCount(f.sharedMesh))throw new Exception("Far version "+name);
                PairBl(f,m);
            }else Mount(w.root,m,w.homeCoat,Vector3.zero,solid);
        }
        void Stock(Vector3 a,Vector3 b,float width,float height,Color tint,int kind=Oak){
            if(w.farHh){
                var dir=(b-a).normalized;
                var dx=(Abs(dir.y)>.999f?X:Vector3.Cross(Y,dir).normalized)*width*.5f;
                var dy=Vector3.Cross(dir,dx.normalized)*height*.5f;
                var u=Rect(a,dx,dy);var v=Rect(b,dx,dy);
                w.Join(u,v,tint);
                w.Face(u[0],u[3],u[2],u[1],tint);w.Face(v[0],v[1],v[2],v[3],tint);
            }else w.Beam(a,b,width,height,tint);
            if(kind!=Oak){w.WetTag(kind);return;}
            var along=(b-a).normalized;
            float len=Vector3.Distance(a,b);
            int id=++plankID;
            for(int j=w.wetUv.Count;j<w.verts.Count;j+=4){
                var other=Vector3.Cross(w.normals[j],along).normalized;
                for(int k=0;k<4;k++){
                    var v=w.verts[j+k]-a;
                    float t=Vector3.Dot(v,along),s=Vector3.Dot(v,other);
                    w.wetUv.Add(new Vector4(t,id+.5f+Clamp(s*1.42f,-.485f,.485f),len,43));
                }
            }
        }
        void BoxH(float x,float y,float z,float dx,float dy,float dz,Color tint,int kind=Oak){
            var c=A(x,y,z);
            if(dx>=dy&&dx>dz)Stock(c-X*dx*.5f,c+X*dx*.5f,dz,dy,tint,kind);
            else if(dy>=dx&&dy>=dz)Stock(c-Y*dy*.5f,c+Y*dy*.5f,dx,dz,tint,kind);
            else Stock(c-Z*dz*.5f,c+Z*dz*.5f,dx,dy,tint,kind);
        }
        void Round(Vector3 a,Vector3 b,float r,float end,Color col,int kind=Brass,int n=12,bool cap=true){
            w.Drum(a,b,r,end,col,w.farHh?Max(3,n/3):n,cap);w.WetTag(kind);
        }
        void Rod(Vector3 a,Vector3 b,float r,Color c,int kind=Brass,int n=8)=>Round(a,b,r,r,c,kind,n);
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col,int kind=Fabric){
            w.Face(a,b,c,d,col);w.WetTag(kind);
        }
        void Sag(Vector3 a,Vector3 b,float drop,Color tint,float r=.017f){
            Vector3 At(float t)=>Vector3.Lerp(a,b,t)-Y*(4*t*(1-t)*drop);
            for(int j=0;j<8;j++)Rod(At(j/8f),At((j+1)/8f),r,tint,Fabric,5);
        }
        void Ruffle(Vector3 centre,Vector3 axis,float width,float length,Color dye,int kind=Fabric,float curl=.054f){
            var outwards=Vector3.Cross(Y,axis);
            Vector3 Fold(int i,float t){
                float u=i/24f;
                float f=Sin(32.1f*u+.23f*t)+.47f*Sin(57*u-1.63f*t);
                return centre+axis*((u-.5f)*width*(1+.028f*t))+outwards*(curl*f*(1+.5f*t))-Y*t*(length+.025f*f);
            }
            for(int j=0;j<24;j++){
                for(int m=0;m<3;m++){
                    float t=m==0?0:m==1?.83f:.89f;
                    float u=m==0?.83f:m==1?.89f:1;
                    Quad(Fold(j,t),Fold(j+1,t),Fold(j+1,u),Fold(j,u),m==1?cream:Shade(dye,.885f+.08f*Sin(j*1.3375f)),kind);
                }
            }
        }
        void LampH(Vector3 c,float top,float scale=1){
            float s=scale;
            Rod(c+Y*(.22f*s),c+Y*top,.013f,wetIron);
            Round(c+Y*(.195f*s),c+Y*(.34f*s),.306f*s,.078f*s,wetGreen,Brass,16);
            Round(c-Y*(.18f*s),c+Y*(.195f*s),.124f*s,.171f*s,H("FFD47F"),Glow,12);
            Round(c-Y*(.215f*s),c-Y*(.179f*s),.163f*s,.178f*s,bronze);
            for(int j=0;j<4;j++){
                var v=P(Cos(j*PI/2),0,Sin(j*PI/2))*s;
                Rod(c+v*.15f-Y*.2f*s,c+v*.184f+Y*.202f*s,.012f,gun);
            }
        }
        void Jar(Vector3 b,float size,Color glaze,bool neck=false){
            float r=size*.46f;var h=Y*size;
            Round(b,b+h*.16f,r*.69f,r,glaze,Glaze);
            Round(b+h*.16f,b+h*.64f,r,r*1.07f,glaze,Glaze);
            Round(b+h*.64f,b+h*.716f,r*1.078f,r*1.078f,cream,Glaze);
            float lip=neck?.415f:.87f;
            Round(b+h*.716f,b+h*.91f,r*1.07f,r*lip,glaze,Glaze);
            Round(b+h*.91f,b+h,r*lip,r*(lip+.073f),glaze,Glaze);
            Rod(b+h,b+h*1.006f,r*lip*.9f,wetIron,Plain);
        }
        void PotPlant(Vector3 b,float scale,int id){
            Jar(b,.283f*scale,((id&1)==0?wetRust:wetBlue));
            var o=b+Y*.26f*scale;
            for(int j=0;j<13;j++){
                float a=j*2.4f+.32f*id;
                var d=P(Sin(a),0,Cos(a))*scale;
                float l=.75f+.26f*Sin(a+3*j);
                var axis=Vector3.Cross(Y,d)*.046f*l;
                var q=o+d*(l*.188f)+Y*(l*scale*.242f);
                var end=q+d*.146f+Y*(scale*.24f*Cos(3*a));
                var tint=j%3==0?H("B0BA54"):j%3==1?H("518065"):H("598942");
                Quad(o,q-axis,end,q+Y*.028f,tint,Plain);Quad(o,q+Y*.028f,end,q+axis,Shade(tint,.71f),Plain);
            }
        }
        void Stool(Vector3 c,float h=.51f){
            Round(c+Y*(h-.073f),c+Y*h,.29f,.304f,wood,Plain);
            for(int j=0;j<3;j++){
                var e=w.Horiz(2*PI*j/3);
                Stock(c+e*.23f,c+e*.17f+Y*(h-.054f),.058f,.058f,wetPine);
            }
        }
        void Tray(Vector3 c,float w0,float h,float d,Color hue){
            Stock(c-X*(w0/2),c+X*(w0/2),d,h,hue);
            foreach(int s in sides)foreach(int t in sides){
                var v=c+X*(w0*.433f*s)+F*(d*.427f*t);
                Stock(P(v.x,p.y,v.z),v,.097f,.097f,wetPine);
            }
        }
    }
 }
}
