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

    Material moCoat;
    // Width, direction and lean are shared by both shells, from the buried hinge to the ragged lip.
    struct MoSpec {
        public Vector3 o;public float h,turn,age,lean;
        public MoSpec(float x,float z,float height,float angle,float hue,float wind){
            o=P(x,-.886f,z);h=height;turn=angle;age=hue;lean=wind;
        }
    }
    void MoBank(){
        var shader=Shader.Find("Nightjar/Pen Shell");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check pen shell material");
        string path=LcDir+"/Byssus.mat";
        moCoat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!moCoat){moCoat=new Material(shader);AssetDatabase.CreateAsset(moCoat,path);}
        moCoat.SetTexture("_Growth",shellCoat.GetTexture("_Growth"));
        var beds=new List<MoSpec>();
        var dice=new System.Random(236376);
        float Next(float a,float b)=>Lerp(a,b,(float)dice.NextDouble());
        void Place(float x,float z,float h,float a)=>beds.Add(new MoSpec(x,z,h,a,Next(.12f,.92f),Next(-.153f,.183f)));
        Place(130.8f,268.23f,10.42f,.23f);
        Place(116.7f,264.9f,5.81f,2.78f);
        Place(133.1f,285,8.94f,.24f);
        Place(115.86f,299.93f,4.63f,2.16f);
        Place(140.09f,319.01f,6.46f,1.37f);
        Place(151.78f,335.82f,10.3f,1.48f);
        Place(135,322.91f,11.5f,1.14f);
        Place(136.71f,331.05f,9.74f,2.64f);
        Place(141.16f,225,14.34f,2.1f);
        Place(132.12f,205.1f,12.63f,1.04f);
        Place(109.1f,207.65f,7.93f,2.8f);
        Place(110,185.5f,8.6f,2.38f);
        Place(147.8f,261.11f,12.91f,.68f);
        // Juveniles gather near spent shells. Leave channels open for the moored boat and bathers.
        bool RectClear(float x,float z,float r,float a,float b,float w,float d)=>Abs(x-a)>w+r||Abs(z-b)>d+r;
        var homes=Enumerable.Range(24,12).Select(LcHome).ToArray();
        for(int n=0;n<1100&&beds.Count<92;n++){
            float x=Next(100,164),z=Next(175,351);
            float h=Next(2.41f,z<238?11.3f:8.62f);
            if(n>500)h*=.74f;
            float r=h*.471f;
            if(x+r>Min(164,161-(z-305)*.216f)||!RectClear(x,z,r,121,217.5f,10,7.4f)
              ||!RectClear(x,z,r,121.6f,279.5f,8.8f,8.5f)||!RectClear(x,z,r,145,339,3,11)
              ||!RectClear(x,z,r,110,332,13,7))continue;
            if(homes.Any(v=>Vector2.Distance(new Vector2(x,z),new Vector2(v.x,v.z))<r+10.98f))continue;
            if(FlNear(P(x,0,z),r+2.56f)||flPads.Any(v=>!RectClear(x,z,r,v.x,v.z,5,5)))continue;
            if(beds.Any(t=>Vector2.Distance(new Vector2(x,z),new Vector2(t.o.x,t.o.z))<r+.365f*t.h+1.12f))continue;
            Place(x,z,h,Next(-PI,PI));
        }
        File.WriteAllLines(MoOut+"/Colonies.tsv",beds.Select(t=>$"{t.o.x:F2}\t{t.o.z:F2}\t{t.h:F2}\t{t.turn:F2}"));
        int group=0;
        foreach(var part in beds.GroupBy(q=>FloorToInt(q.o.x/28)*100+FloorToInt(q.o.z/27))){
            var shoots=new List<MoSpec>();
            foreach(var shell in part){
                shoots.Add(shell);
                if(shell.h<3.96f)continue;
                int n=shell.h>7?3:1;
                for(int j=0;j<n;j++){
                    var p=shell.o+Horiz(shell.turn+.91f+j*2.4f)*(.136f*shell.h);
                    shoots.Add(new MoSpec(p.x,p.z,shell.h*Next(.16f,.39f),shell.turn+Next(-1.61f,1.61f),
                        Next(.27f,.95f),.19f*Cos(j*2.4f+shell.turn)));
                }
            }
            Mesh Grow(bool low){
                foreach(var b in shoots)MoGrow(b,low);
                var mesh=WorksMesh("Lace Molt "+(low?"outline ":"fan ")+group);
                mesh.SetUVs(0,shellLines);shellLines.Clear();
                mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
                return mesh;
            }
            var full=Grow(false);var distant=Grow(true);
            var item=Mount(root,full,moCoat,Vector3.zero,true);
            var g=AddDistant(item.GetComponent<MeshFilter>(),distant);var l=g.GetLODs();
            l[0].screenRelativeTransitionHeight=g.size/(2.5f*(58+.68f*g.size));g.SetLODs(l);
            SrPair(()=>{
                foreach(var shell in part)MoThreads(shell);
                SrPart("Lace Molt silk "+group,1,true);
            });
            group++;
        }
    }
    void MoGrow(MoSpec b,bool low){
        Vector3 axis=Horiz(b.turn),deep=Vector3.Cross(Y,axis);
        float h=b.h,pat=b.age*17.65f;
        int width=low?8:(h>6?36:h>3?22:12);
        int height=low?3:(h>4?8:4);
        int ribs=h>6?10:h>3?7:5;
        void Patch(int a,int c,int d,int e){
            indices.Add(a);indices.Add(c);indices.Add(d);indices.Add(a);indices.Add(d);indices.Add(e);
        }
        int left=0,right=0;
        foreach(int sign in sides){
            int Point(int i,float t,float inset,float kind,float flare){
                float u=i*2f/width-1,angle=u*ribs*.5f+.18f*Sin(t*2.7f+u*3)+b.age;
                float lobe=Cos(angle*PI*2),swell=Sqrt(Max(.003f,1-u*u));
                float x=(.089f+.156f*b.age)*t*t*sign;
                float rise=t*(.934f+.098f*swell-.127f*u*u+u*.104f*Sin(pat)+.046f*Sin(6.05f*u+pat)+.014f*lobe+.04f*sign*Sin(pat));
                float span=.019f+(.237f+.069f*Sin(pat))*Pow(t,.726f)+.015f*Sin(8*t+pat)*t;
                float depth=.006f+t*(.055f+.049f*swell)+t*t*(.061f+.032f*Cos(pat));
                depth=Max(.012f,depth*swell+(.02f+.074f*b.age)*Pow(t,2.5f)+(.003f+.014f*t)*lobe);
                depth+=flare-Min(inset,depth*.65f);
                var p=b.o+h*(Y*rise+axis*(span*u+1.13f*b.lean*t*t+.033f*Sin(4*t+pat)*t)
                             +deep*(sign*depth+.17f*x+.038f*Sin(4*u+pat)*t));
                return BlPt(p,angle,t,kind,b.age,.81f+.135f*t+.048f*lobe);
            }
            int last=-1,start=verts.Count;
            void Skin(float t,float inset,float kind,float flare){
                int now=verts.Count;
                for(int i=0;i<=width;i++)Point(i,t,inset,kind,flare);
                if(last>=0)for(int i=0;i<width;i++){
                    if(sign>0)Patch(last+i,now+i,now+i+1,last+i+1);
                    else Patch(last+i,last+i+1,now+i+1,now+i);
                }
                last=now;
            }
            for(int i=0;i<=height;i++)Skin(.01f+.94f*i/height,0,0,0);
            if(!low)Skin(.983f,0,.08f,.007f);
            Skin(1,.001f,.56f,.012f);
            Skin(.997f,.016f,.62f,0);
            if(!low)Skin(.961f,.021f,.68f,0);
            for(int i=height;i>=0;i--)Skin(.01f+.918f*i/height,.008f+.012f*i/height,.72f,0);
            if(sign<0)left=last;else right=last;
            for(int i=0;i<width;i++){
                if(sign>0)Patch(last+i+1,last+i,start+i,start+i+1);
                else Patch(last+i,last+i+1,start+i+1,start+i);
            }
            // Close the two fluted margins with an ivory reveal.
            int rings=(last-start)/(width+1)+1;
            foreach(int edge in new[]{0,width}){
                int rootIndex=start+edge;
                for(int j=0;j<rings/2-1;j++){
                    int a=rootIndex+j*(width+1),q=rootIndex+(rings-1-j)*(width+1);
                    if((sign>0)==(edge==0))Patch(a,q,q-width-1,a+width+1);else Patch(a,a+width+1,q-width-1,q);
                }
            }
        }
        // The two ranks of inner vertices give a common coordinate system for the living fold.
        // Following the actual triangle diagonal keeps the fold behind the lips at either resolution.
        Vector3 Inner(int start,int i,float y){
            int ix=Clamp(FloorToInt(y),0,height-1);
            int index=start+i-ix*(width+1);
            return Vector3.Lerp(verts[index],verts[index-width-1],y-ix);
        }
        int arcs=low?4:10;
        for(int j=0;j<=arcs;j++)for(int i=0;i<=width;i++){
            float u=i*2f/width-1,v=j*2f/arcs-1;
            float crown=.805f+.072f*Cos(u*2.02f)+.019f*Cos(u*33+pat)-.273f*v*v;
            int sample=Clamp(i,1,width-1);
            var p=Vector3.Lerp(Inner(left,sample,crown*height),Inner(right,sample,crown*height),.5f+.43f*v);
            // The outermost columns follow the inner curve without collapsed triangles.
            if(i==0||i==width)p=Vector3.Lerp(p,Vector3.Lerp(Inner(left,i,crown*height),Inner(right,i,crown*height),.5f+.24f*v),.62f);
            int a=BlPt(p,u*ribs,crown,1,b.age,.91f+.087f*Sin(u*33));
            if(j>0&&i>0)Patch(a,a-1,a-width-2,a-width-1);
        }
    }
    void MoThreads(MoSpec b){
        float r=.18f*b.h;
        int roots=b.h>6?10:5;
        float baseY=-.62f;
        var centre=P(b.o.x,baseY,b.o.z);
        Drum(centre-Y*6,centre+Y*.074f,1.23f*r,1.01f*r,srBlack,9);
        Drum(centre+Y*.072f,centre+Y*(.137f+.159f*r),1.02f*r,.58f*r,H("60534A"),9);
        for(int i=0;i<roots;i++){
            float a=i*2.39996f+b.turn;
            var n=Horiz(a);var l=Vector3.Cross(n,Y);
            var q=centre+n*r*(1.14f+.73f*Pow(Sin(i*23+b.h),2));
            float m=r*(.244f+.087f*Sin(i*3.59f));
            Color hue=i%4==0?H("625941"):i%3==0?H("7F7567"):H("454A3D");
            Drum(q-Y*3.31f,q+Y*.044f,m*.76f,m,hue,6);
            Drum(q+Y*.044f,q+Y*(.118f+m*.49f)+n*.065f*m,m,m*.54f,Shade(hue,1.25f),6);
            if(!srFar&&b.h>5){
                for(int j=0;j<3;j++){
                    var g=q-n*(.85f*m)+l*(m*.56f*(j-1));
                    Drum(g-Y*.277f,g+Y*(.07f+.11f*j*m),m*.51f,m*.34f,j==0?srBlack:Shade(hue,.77f),5);
                }
                for(int j=0;j<6;j++){
                    float f=m*(.45f+.114f*Cos(j*3.3f));
                    var g=q+n*(.15f*m)+l*m*(j-2.5f)*.19f+Y*(m*.447f+.108f);
                    Drum(g-Y*.075f,g+n*f*.14f+Y*f*.26f,.055f,.033f,j%2==0?srCloth:srSalt,5);
                }
            }
        }
        WetTag(2);
        var tendon=centre+Y*(r*1.53f-.089f);
        Drum(centre-Y*.2f,tendon,.226f*r,.081f*r,H("8D602A"),9);
        Drum(tendon,tendon+Y*(r*.26f),.081f*r,.018f*r,H("CE8B3E"),8);
        for(int i=0;i<roots;i++){
            float a=i*2.39996f+b.turn;
            var n=Horiz(a);var l=Vector3.Cross(n,Y);
            var q=centre+n*r*(1.14f+.73f*Pow(Sin(i*23+b.h),2));
            float m=r*(.244f+.087f*Sin(i*3.59f));
            int count=srFar?1:b.h>6?5:2;
            for(int j=0;j<count;j++){
                // One foot of silk divides into fibres embedded in the same foundation stone.
                var p=centre+Y*(r*(1.17f+.31f*Sin(a*3.2f))-.13f)+n*r*.037f;
                var end=q+Y*(.082f+m*.401f)+l*(m*(j-2)*.146f);
                float gauge=(j==0?.022f:.009f)*Clamp(r,.6f,1.65f);
                var hue=j==0?H("D99638"):j%2==1?H("F0CF79"):srGold;
                int steps=srFar?1:4;
                var prev=p;
                for(int k=1;k<=steps;k++){
                    float t=k/(float)steps;
                    var bight=Vector3.Lerp(p,end,t)+t*(1-t)*r*(l*.23f*Sin(j*2.2f+i)-Y*(.96f+.069f*j));
                    Drum(prev,bight,gauge*(1-.53f*(k-1)/steps),gauge*(1-.53f*t),hue,4,false);prev=bight;
                }
            }
        }
        WetTag(1);
    }
 }
}
