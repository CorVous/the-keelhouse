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
    // X across the disc, +Z aft. The terminal mouth is an open, recessed loop.
    static Vector3 RayPos(float x,float h,float z)=>Atoll(.26f+.93675f*x+.35f*z,10.09f-.35f*x+.93675f*z,-5.87f+h+.095f*x+.018f*z);
    static readonly Vector2[] spotChart={new Vector2(-.183f,.53f),new Vector2(.316f,.71f),new Vector2(-.083f,.735f),
        new Vector2(.045f,.409f),new Vector2(-.334f,.416f),new Vector2(.42f,.452f),new Vector2(.514f,.51f),new Vector2(.378f,.271f),new Vector2(.196f,.659f)};
    static float DiscFront(float u)=>-.874f+.123f*u+.98f*u*u;
    static float DiscBack(float u)=>1.13f-.36f*u-.672f*u*u;
    static float RayEdge(float x,float z,int sign){
        float u=Abs(x)/2.42f;
        float k=Clamp01((z-DiscFront(u))/Max(.001f,DiscBack(u)-DiscFront(u)));
        return .76f*u*u*u+.047f*Sin(4*k)+sign*(.042f+.243f*Exp(-13*u*u)+.11f*(1-u))*Pow(Max(0,Sin(k*PI)),.64f);
    }
    void Mobula(){
        var blue=H("182538");var milk=H("F5EBDD");var spot=H("213147");
        Vector3 D(float x,float z,int s)=>RayPos(x,RayEdge(x,z,s),z);
        Vector3 Skin(float x,int j,int side){
            float t=Abs(x)/2.42f;
            float z=Lerp(DiscFront(t),DiscBack(t),.5f-.5f*Cos(j*PI/24));
            return D(x,z,side);
        }
        foreach(int side in sides){
            for(int i=-40;i<40;i++)for(int j=0;j<24;j++){
                var x=i*2.42f/40;float a=x+2.42f/40;
                float u=Abs(x+.03f)/2.42f;
                var col=side>0?blue:milk;
                if(side<0&&(j>20-u*3||u>.94f||j<1&&u>.33f))col=spot;
                if(side>0&&u>.108f&&u<.57f&&j>=2+u*8&&j<10-u*4)col=H("AAB6B8");
                if(side>0)Face(Skin(x,j,side),Skin(x,j+1,side),Skin(a,j+1,side),Skin(a,j,side),col);
                else Face(Skin(x,j,side),Skin(a,j,side),Skin(a,j+1,side),Skin(x,j+1,side),col);
            }
        }
        var skin=ShorePart("Ray mantle",4);SmoothStone(skin.GetComponent<MeshFilter>().sharedMesh);
        // The openings are swept with separate throat, upper lip and chin tissue.
        Vector3[] Mouth(float z,float w,float h,float y){
            return Enumerable.Range(0,36).Select(i=>{
                float a=2*PI*i/36;
                return RayPos(w*Cos(a),y+h*Sin(a)+.034f*Cos(2*a),z+.044f*Cos(2*a));
            }).ToArray();
        }
        var m=Mouth(-1.028f,.413f,.164f,-.017f);var l=Mouth(-1.063f,.384f,.124f,-.016f);
        var b=Mouth(-.886f,.315f,.062f,-.015f);
        var face=Mouth(-.626f,.58f,.248f,.011f);
        Join(m,face,milk,Enumerable.Range(0,36).Select(i=>i<18?blue:milk).ToArray());
        Join(l,m,seaIvory);Join(l,b,H("472F3C"));Cap(b,inkSea,false);
        foreach(int s in sides){
            for(int j=0;j<5;j++){
                var prev=D(s*.14f,-.41f+.139f*j,-1)-Y*.008f;
                for(int h=1;h<=9;h++){
                    float u=h/9f;
                    var q=D(s*(.17f+u*(.43f-j*.046f)),-.41f+.139f*j-.133f*u*u,-1)-Y*.009f;
                    Bar(prev,q,.009f+.005f*Sin(PI*u),spot,6);prev=q;
                }
            }
            var eye=RayPos(s*.558f,.028f,-.817f);
            Drum(eye-X*s*.156f,eye,.126f,.081f,blue,12);
            var sight=P(s*.64f,.12f,-.76f);
            Drum(eye,eye+sight*.066f,.067f,.044f,H("776459"),16);
            Bar(eye+sight*.066f,eye+sight*.072f,.035f,black,16);
            Bar(eye+sight*.074f+Y*.015f,eye+sight*.079f+Y*.015f,.008f,salt,8);
            Vector3[] Horn(int k){
                float t=k/16f;
                var q=RayPos(s*(.45f+.162f*Sin(t*4.18f)),-.021f-.178f*t+.078f*Sin(t*6.2f),-.676f-.714f*t);
                return Enumerable.Range(0,14).Select(i=>{
                    float a=i*PI/7;float r=.164f*(1-.59f*t)*Sqrt(1-t*t);
                    return q+P(Cos(a)*r*(1-.56f*t),Sin(a)*r*.61f+Cos(a)*r*s*.66f*t,-.033f*Sin(a)*t);
                }).ToArray();
            }
            for(int k=0;k<16;k++)Join(Horn(k+1),Horn(k),blue,Enumerable.Range(0,14).Select(i=>i<6?blue:milk).ToArray());
        }
        for(int j=0;j<spotChart.Length;j++){
            var xy=spotChart[j];
            for(int i=0;i<4;i++){
                float x=xy.x+.048f*Cos(i*2.6f+j),z=xy.y+.065f*Sin(i*2.6f+j);
                var c=D(x,z,-1)-Y*.009f;var a=D(x+.033f,z,-1)-D(x-.033f,z,-1);var d=D(x,z+.033f,-1)-D(x,z-.033f,-1);
                var n=Vector3.Cross(a,d).normalized;
                Bar(c,c+n*.007f,i==0?.053f:.017f+.009f*Cos(j),spot,9);
            }
        }
        var tail=RayPos(0,.031f,.95f);
        for(int i=1;i<=32;i++){
            float t=i/32f;var q=RayPos(.28f*Sin(4*t)*t,.05f-.26f*t+.048f*Sin(5*t),.95f+2.51f*t);
            Drum(tail,q,.049f*(1-t)+.012f,.047f*(1-t)+.009f,blue,8);tail=q;
        }
        foreach(int s in sides)
            Face(RayPos(.047f*s,.06f,.733f),RayPos(.006f*s,.342f,1.047f),RayPos(.008f*s,.226f,1.05f),RayPos(.047f*s,.004f,1.154f),blue);
        ShorePart("Ray features",4);
        var rnd=new System.Random(80121);
        float R()=> (float)rnd.NextDouble();
        void Fish(Vector3 c,float len,float angle,bool wrasse){
            var f=Rad(angle);var w=Rad(angle+PI/2);
            Vector3 B(float x,float h,float z)=>c+len*(f*x+Y*h+w*z);
            int start=verts.Count;
            foreach(int s in sides){
                var a=B(-.31f,0,0);var b1=B(.49f,.024f,0);var m1=B(.092f,.147f,0);var m2=B(.091f,-.136f,0);var p=B(.137f,0,s*.088f);
                Face(a,m1,b1,p,wrasse?H("349EF4"):H("FC8533"));Face(a,p,b1,m2,wrasse?H("E3EEDD"):H("FFD66F"));
                Face(B(-.323f,0,0),B(-.51f,.135f,.006f*s),B(-.46f,0,.006f*s),B(-.51f,-.135f,.006f*s),sunSea);
                if(wrasse){
                    Bar(B(-.32f,0,s*.007f),B(.14f,.017f,s*.082f),len*.037f,inkSea,5);
                    Bar(B(.14f,.017f,s*.082f),B(.459f,.029f,s*.012f),len*.027f,inkSea,5);
                }
            }
            for(int k=start;k<verts.Count;k++)fishUV.Add(new Vector4(c.x,c.y,c.z,angle));
        }
        void FinishFish(string name,int mode){
            var go=ShorePart(name,mode);
            var mesh=go.GetComponent<MeshFilter>().sharedMesh;
            mesh.SetUVs(0,fishUV);fishUV.Clear();EditorUtility.SetDirty(mesh);
        }
        for(int i=0;i<9;i++)Fish(RayPos(-.92f+1.84f*R(),-.47f-.18f*R(),-.46f+1.12f*R()),.157f+.049f*R(),R()*6.28f,true);
        FinishFish("Nine cleaners",5);
        for(int j=0;j<3;j++)for(int i=0;i<96;i++){
            float t=R();Fish(Atoll(-10+j*7+6*t,13.5f+R()*2.43f+j*2.8f,-7.6f+R()*1.42f+1.42f*Sin(j*4+t*3.74f)),.1f+R()*.17f,.3f+R()*.28f,false);
        }
        FinishFish("Copper sweepers",10);
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            var mat=f.GetComponent<Renderer>().sharedMaterial;
            if(mat!=littoral[4]&&mat!=littoral[5]&&mat!=littoral[10])continue;
            var box=f.sharedMesh.bounds;box.Expand(4f);f.sharedMesh.bounds=box;EditorUtility.SetDirty(f.sharedMesh);
        }
    }
    readonly List<Vector4> fishUV=new List<Vector4>();
 }
}
