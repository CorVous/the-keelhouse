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
    // A flared, pleated screen sits on a copper knuckle. Its low point feeds an open chain.
    void EarDw(int index,float t,float sign,float span,float reach,float height,float twist){
        var p=Dew(t,sign*2.76f,-.63f);
        var v=Z*sign;
        var pivot=p+v*3.53f+Y*4.63f;
        int ribs=index==0?14:index==2?10:12;
        int steps=farDw?6:16;int folds=farDw?2:6;
        Vector3 Edge(float s,float u){
            float a=2*s-1;
            float pleat=Sin(PI*Repeat(s*ribs,1));
            float dist=reach*(1-.44f*a*a)+.44f*pleat;
            float tilt=height*(1-.37f*a*a+twist*a);
            float kick=height*.22f*Sin(PI*u);
            float fold=pleat*(.68f+.16f*Sin(6*s))*Pow(u,.71f);
            float lift=tilt*u+kick-fold;
            return pivot+v*((.23f+dist)*(.45f*u+.55f*u*u))+Y*lift+X*((span*a+twist*dist)*(.55f*u+.45f*Sin(u*1.53f)));
        }
        for(int j=0;j<ribs*folds;j++){
            float a=j/(float)(ribs*folds),b=(j+1f)/(ribs*folds);
            for(int k=0;k<steps;k++){
                float c=.023f+.977f*k/steps,d=.023f+.977f*(k+1)/steps;
                var tint=Color.Lerp(H("4E785B"),H("BC9A52"),.16f+.33f*c+.18f*Sin(19*a+index*.61f));
                int n=verts.Count;
                Face(Edge(a,c),Edge(b,c),Edge(b,d),Edge(a,d),tint);
                if(n==verts.Count)continue;
                foreach(var pt in new[]{new Vector2(a,c),new Vector2(b,c),new Vector2(b,d),new Vector2(a,d)})
                    wetUv.Add(new Vector4(pt.x*ribs*1.4f,pt.y*reach,0,2));
            }
            Drum(Edge(a,1),Edge(b,1),.074f,.074f,rimDw,farDw?4:7,false);
            WetTag(1);
        }
        for(int j=0;j<=ribs;j++){
            float s=j/(float)ribs;
            bool spine=j%2==0;
            if(farDw&&!spine)continue;
            float Radius(float u)=>Lerp(spine?.144f:.084f,.048f,u);
            for(int k=0;k<steps;k++){
                float a=k/(float)steps,b=(k+1f)/steps;
                Drum(Edge(s,a),Edge(s,b),Radius(a),Radius(b),spine?bronze:rimDw,farDw?4:7,false);
            }
        }
        var ankle=p+Y*.71f;
        var low=p+Y*2.88f;
        var high=pivot-v*1.71f;
        for(int j=0;j<steps;j++){
            float a=j/(float)steps,b=(j+1f)/steps;
            Drum(CurveW(ankle,low,high,pivot,a),CurveW(ankle,low,high,pivot,b),.257f-.073f*a,.257f-.073f*b,bronze,farDw?5:12,false);
        }
        Bar(p,ankle,.378f,enamelDw,12);
        Bar(ankle-.26f*Y,ankle+.016f*Y,.411f,rimDw,12);
        foreach(int s in sides){
            var anchor=p+s*X*2.72f;
            Beam(anchor-v*1.23f,anchor+v*.71f,.38f,.41f,enamelDw);
            Bar(anchor,low,.125f,darkDw);
            var target=Edge(.5f+s*.35714286f,.61f);
            var joint=CurveW(ankle,low,high,pivot,.48f);
            var elbow=Vector3.Lerp(joint,target,.58f)+Y*1.22f-v*1.78f;
            Bar(joint,elbow,.106f,rimDw);
            Bar(elbow,target,.079f,rimDw);
        }
        Drum(pivot-Y*.5f,pivot+Y*.59f,.237f,1.18f,rimDw,farDw?10:24,false);
        Bar(pivot-Y*.58f,pivot-Y*.361f,.28f,enamelDw,12);
        Bar(pivot+Y*.53f,pivot+Y*.62f,1.2f,enamelDw,farDw?10:24);
        WetTag(1);
        // A narrow collection path and a riveted lip on the two shoulders.
        if(!farDw)foreach(int s in sides){
            var a=p+X*s*.29f;
            for(int k=0;k<6;k++){
                var pt=a+v*.234f+Y*(.13f+.079f*k);
                Bar(pt,pt+v*.055f,.031f,gilt,6);
            }
            WetTag(1);
        }
        PartDw("Comb "+index);
    }
    void StructureDw(){
        foreach(var (a,d,k) in stripsDw){
            var t=a.x-bellowsDw.a.x;
            float nearest=23+29*Mathf.Round((t-23)/29f);
            var pier=Dew(nearest);
            var b=P(pier.x,Min(pier.y-3,a.y-1.84f)-Abs(a.z-pier.z)*.52f,pier.z);
            var head=a-Y*.65f;
            var toe=P(b.x,b.y-1.84f,b.z);
            var bend=Vector3.Lerp(toe,head,.7f)-Y*2.7f;
            Beam(head-d*1.87f,head+d*1.87f,.325f,.52f,enamelDw);
            Beam(toe,bend,.439f,.56f,enamelDw);
            Beam(bend,head,.384f,.46f,bronze);
            Beam(b,head,.235f,.368f,gun);
            Bar(toe-Y*.21f,toe+Y*.29f,1.144f,bronze,12);
            foreach(int s in sides)Bar(bend,head+d*s*1.56f,.111f,gun);
        }
        foreach(var o in new[]{poolDw,nookDw,nurseryDw,loftDw}){
            float t=o.x-bellowsDw.a.x;
            float w=o==nurseryDw?8.4f:o==nookDw?3.51f:6.5f;
            foreach(int s in sides){
                float next=23+29*(s==-1?Floor((t-23)/29):Ceil((t-23)/29));
                var p=Dew(next);
                var tip=o+X*s*w-Y*.82f;
                var heel=P(p.x,Min(o.y,p.y)-14.6f,p.z);
                Bar(heel-Y*.31f,heel+Y*.28f,1.23f,bronze,12);
                Beam(heel,tip,.72f,.79f,gun);
                Beam(heel+Y*3,tip,.49f,.54f,enamelDw);
                Beam(tip-Z*3.58f,tip+Z*3.58f,.66f,.55f,gun);
                Bar(tip-Y*.46f,tip+Y*.48f,.42f,bronze);
                for(int j=1;j<6;j++){
                    float u=j/7f;
                    Beam(Vector3.Lerp(heel,tip,u),Vector3.Lerp(heel+Y*3,tip,u+.071f),.18f,.21f,rimDw);
                }
            }
        }
        WetTag(1);PartDw("Knees and brackets",true);
    }
    void WindDw(){
        StructureDw();
        PairDw(()=>{
            EarDw(0,151,1,11,15.8f,11.5f,-.072f);
            EarDw(1,174,1,9.8f,13.2f,8.9f,.186f);
            EarDw(2,197,1,7.7f,11.87f,7.31f,-.21f);
            EarDw(3,310,-1,10,12.74f,8,.08f);
        });
    }
 }
}
