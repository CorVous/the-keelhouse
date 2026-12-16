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
    readonly List<(Vector3 pos,Vector3 dir,float scale,int seed)> fernSites=new List<(Vector3,Vector3,float,int)>();
    void SeedDw(Vector3 p,Vector3 axis,float size)=>fernSites.Add((p,axis.normalized,size,1937+fernSites.Count*5681));
    void FernDw(Vector3 p,Vector3 front,float size,int seed){
        var gen=new System.Random(seed);
        float R(float a,float b)=>Lerp(a,b,(float)gen.NextDouble());
        var side=Vector3.Cross(front,Y).normalized;
        var lift=Vector3.Cross(side,front);
        var tint=Color.Lerp(H("509644"),H("AEC953"),R(.09f,.94f));
        var deepLeaf=Color.Lerp(H("205432"),H("4D7B47"),R(0,1));
        float phase=R(0,6.28f);
        void Patch(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float s,float t,float l,float r,Color lower,Color upper){
            int j=verts.Count;Face(a,b,c,d,lower);
            if(verts.Count==j)return;
            colors[j+2]=upper;colors[j+3]=upper;
            wetUv.Add(new Vector4(l,s,phase,4));wetUv.Add(new Vector4(r,s,phase,4));
            wetUv.Add(new Vector4(r,t,phase,4));wetUv.Add(new Vector4(l,t,phase,4));
        }
        // Rounded russet shields overlap at the rhizome, then curl back in a fluted lip.
        int m=farDw?7:15;
        for(int s=-1;s<=1;s+=2){
            Vector3 RoundPt(float u,float v){
                float t=s*(u*2.12f-.32f)+phase;
                float r=(.348f+.052f*Cos(5*t))*v;
                return p+size*(side*(s*(.169f+r*Cos(u*3.5f-1.62f)))+
                    lift*(r*Sin(u*3.5f-1.62f)*1.341f+.046f)+
                    front*(.131f+.12f*s+.112f*Sin(PI*v)-.068f*v));
            }
            for(int j=0;j<m;j++)for(int k=0;k<(farDw?1:3);k++){
                float a=j/(float)m,b=(j+1f)/m,c=farDw?0:k/3f,d=farDw?1:(k+1)/3f;
                Patch(RoundPt(a,c),RoundPt(b,c),RoundPt(b,d),RoundPt(a,d),c*.32f,d*.32f,-1,1,H("694928"),Color.Lerp(H("C59756"),H("9A9D47"),.47f+.4f*Cos(j*1.36f)));
            }
        }
        int count=farDw?5:9;
        for(int j=0;j<count;j++){
            float a=j*2.4f+phase;
            var ray=side*Cos(a)+lift*Sin(a);
            var lateral=Vector3.Cross(front,ray).normalized;
            float len=size*R(.76f,1.31f);
            float curve=R(.27f,.63f);
            var start=p+front*.143f*size;
            var tip=start+len*(front*R(.53f,1.05f)+ray*R(.58f,1.04f)-Y*curve);
            var elbow=start+len*(front*.747f+ray*.31f+Y*.19f);
            var end=Color.Lerp(tint,deepLeaf,R(0,.72f));
            Vector3 Pt(float u,float cross,float fork){
                float forkFactor=Max(u-.47f,0);
                float width=(.065f+.114f*Sin(u*2.56f))*(1-.95f*SmoothStep(0,1,InverseLerp(.76f,1,u)));
                return CurveW(start,start+len*front*.348f,elbow,tip,u)+len*(
                    lateral*(width*cross+fork*forkFactor*forkFactor*1.21f)+
                    ray*(.038f*cross*cross+.019f*Sin(u*7+a)*cross)*Sin(PI*u));
            }
            int steps=farDw?3:6;
            for(int k=0;k<steps;k++){
                float s=k/(float)steps,t=(k+1f)/steps;
                int blades=k>=steps/2&&!farDw?2:1;
                for(int q=0;q<blades;q++){
                    float f=blades==1?0:q*2-1;
                    float l=blades==2&&q==1?0:-1,r=blades==2&&q==0?0:1;
                    float g=k==steps/2?0:f;
                    Color Hue(float u)=>Color.Lerp(deepLeaf,end,Clamp01(u*1.37f));
                    Patch(Pt(s,l,g),Pt(s,r,g),Pt(t,r,f),Pt(t,l,f),s,t,-1,1,Hue(s),Hue(t));
                }
            }
        }
        if(farDw||size<.82f)return;
        for(int j=0;j<6;j++){
            var a=p+side*size*R(-.34f,.34f);
            float len=R(.55f,2.23f)*size;
            for(int i=0;i<4;i++){
                var b=a-Y*.25f*len+size*.067f*Horiz(phase+j+i);
                var w=side*size*.016f;
                Face(a-w,a+w,b+w*.72f,b-w*.72f,H("715737"));
                if(i<3){
                    var d=b+front*size*.073f+side*size*(i%2==0?.11f:-.11f)-Y*.142f*size;
                    Face(b-w,b+w*3,d+w,d-w,deepLeaf);
                }
                a=b;
            }
        }
        WetTag(7);
    }
    void PlantDw(){
        // Colonies spread beyond the troughs down the shaded side of each run.
        foreach(var (a,d,k) in stripsDw){
            int s=a.z>1745?-1:1;
            var c=a-Y*.37f+d*s*1.81f;
            if(Abs(c.z-1745)<5)continue;
            for(int j=0;j<4;j++){
                var point=c+Vector3.Cross(Y,d)*(.61f*(j-1.5f));
                SeedDw(point,d*s+Y*.27f,.73f+.27f*Sin(j*7+k));
            }
            SeedDw(a-Y*.29f-d*s*1.79f,-s*d+Y*.484f,.854f);
        }
        var gen=new System.Random(236);
        float R()=>(float)gen.NextDouble();
        foreach(int t in new[]{139,168,197,226,284,313,342,429,458}){
            int count=t<235?46:t<400?29:15;
            for(int j=0;j<count;j++){
                float angle=j*2.4f+.23f*R();
                var dir=Horiz(angle);
                float depth=3.55f+j*.489f;
                var p=Dew(t,0,-depth)+dir*(.78f+depth*.0091f);
                SeedDw(p,dir+Y*.41f,1.48f+R()*1.92f);
            }
        }
        foreach(int t in new[]{147,154,162,168,177,193,202,210,232,287,297,314,325,330,427,450}){
            float s=t>=280&&t<400?-1:1;
            for(int j=0;j<8;j++)SeedDw(Dew(t+R()*3,s*2.391f,-.68f-R()*.193f),Z*s+Y*.24f,.87f+R()*1.26f);
        }
        var groups=fernSites.GroupBy(site=>FloorToInt((site.pos.x+220)/34)).ToArray();
        foreach(var g in groups)PairDw(()=>{
            foreach(var plant in g)FernDw(plant.pos,plant.dir,plant.scale,plant.seed);
            PartDw("Colony "+g.Key);
        });
        File.WriteAllText(DwOut+"/Planting.txt",fernSites.Count+" staghorns, "+groups.Length+" colonies");
    }
    void PotDw(Vector3 c,float r,bool living){
        float h=r*1.314f;
        Drum(c,c+Y*h,r*.62f,r,potDw,farDw?8:16,false);
        Bar(c,c+Y*h*.123f,r*.704f,rimDw,farDw?8:16);
        Bar(c+Y*h*.883f,c+Y*h,r*1.077f,H("DC875B"),farDw?8:16);
        Bar(c+Y*h,c+Y*h*1.01f,r*.893f,H("372F20"),farDw?8:16);
        WetTag(5);
        if(!farDw)for(int j=0;j<9;j++){
            var d=Horiz(2*PI*j/9);
            var a=c+Y*(h*.64f)+d*r*.875f;
            Bar(a-d*.04f*r,a+d*.021f*r,.096f*r,darkDw,6);
        }
        WetTag(1);
        if(living&&!farDw)SeedDw(c+Y*h,P(.17f,1,-.33f),r*1.84f);
    }
 }
}
