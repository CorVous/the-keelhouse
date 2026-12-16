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
    const int flN=96;
    static readonly float[] flLevel={13.6f,11.34f,9.04f,6.62f,4.19f,1.63f,-.608f};
    static readonly float[] flRow={693,868,973,1073,1190,1294,1394};
    static readonly float[] flLeft={629,526,492,448,555,464,526};
    static readonly float[] flRight={875,875,822,867,802,840,747};
    static readonly int[][] flCut={null,new[]{69,70,71,76},new[]{42,45,46,49},new[]{16,17,20,22,23},new[]{59,60,61,68},new[]{38,39,43,44},new[]{18,19,21,47,48,51,78,79}};
    bool flNorth;
    Vector3 FlRim(int i,float u,float y){
        if(flNorth){
            float reach=new float[]{479,458,433,393,440,400,371}[i];
            float span=u*2-1;
            float wave=13*Sin(30*u+2*i)+5*Sin(55*u-i*.8f)+24*Sin(13*u-i*.82f);
            return P(530+reach*span,y,3330+79*i+52*(1-span*span)+wave*Sin(PI*u));
        }
        float x=Lerp(flLeft[i],flRight[i],u);
        float g=Sin(PI*u);
        float z=flRow[i]+g*(14*Sin(9*u+i*1.72f)+6*Cos(22*u-i)+3*Sin(41*u+i*3.28f)+1.5f*Cos(61*u-3*i)+9);
        if(i==6)z+=g*22;
        return P(x,y,z);
    }
    Vector3 FlP(int i,float u,float v){
        float y=flLevel[i];
        var p=Vector3.Lerp(FlRim(i,u,y),FlRim(i+1,u,y),v);
        float lobes=Sin(PI*v)*(11+5*Sin(12*v+i*2)+8*Cos(5*v-3*i));
        p.x+=lobes*(Pow(u,6)*(i==0&&!flNorth?0:1)-Pow(1-u,6));
        return p;
    }
    void FlLevee(Vector3 a,Vector3 b,bool open,bool outside){
        float h=outside?a.y+3:3.45f;
        Vector3 l=Y*(open?-.24f:.123f);
        var down=Y*h;
        var middle=(a+b)*.5f;
        Face(a+l,b+l,b-down,a-down,Shade(H("54483B"),R(.75f,1.13f)));
        Face(b+l,a+l,a-down,b-down,slate);
        Beam(a+l-Y*.09f,b+l-Y*.09f,.46f,.19f,Shade(open?slate:H("B29B74"),R(.69f,1.081f)));
        Beam(a-Y*.57f,b-Y*.57f,.34f,.27f,srDark);
        Beam(a-Y*1.57f,b-Y*1.57f,.41f,.24f,srDark);
        Bar(a-down,a+l,.22f,H("534233"),6);
        if(outside)Beam(a-Y*(h-.8f),b-Y*1.1f,.29f,.44f,srDark);
        if(!open&&R(0,1)<.9f){
            for(int j=0;j<5;j++){
                var p=Vector3.Lerp(a,b,R(.05f,.96f));
                var s=(b-a).normalized;
                var n=Vector3.Cross(s,Y);
                var c=Shade(H("67822C"),R(.7f,1.35f));
                var tip=p+n*.36f-Y*R(.41f,2.02f);
                var q=p+n*.35f+Y*.192f;
                Face(p-s*.19f+Y*.19f,p+s*.19f+Y*.19f,q+s*.25f,q-s*.18f,c);
                Face(q-s*.18f,q+s*.25f,tip+s*.05f,tip,c);
            }
        }
    }
    void FlField(int i){
        var y=flLevel[i];string tag=(flNorth?"Sea fan ":"Basin ")+(i+1);
        const int n=16;
        // The same boundary samples form the deck beneath the water, its coping and the next riser.
        for(int layer=0;layer<2;layer++){
            var d=Y*(layer==0?.39f:0);
            for(int j=0;j<flN;j++)for(int k=0;k<n;k+=2){
                float t=j/(float)flN,u=(j+1f)/flN,v=k/(float)n,w=(k+2f)/n;
                Face(FlP(i,t,v)-d,FlP(i,t,w)-d,FlP(i,u,w)-d,FlP(i,u,v)-d,
                    layer==1?tide:Shade(H("7E8260"),R(.84f,1.1f)));
            }
            if(layer==0)FlPart(tag+" shale","mossy_rock");else FlSurface(tag,-.013f,.069f);
        }
        for(int j=0;j<flN;j++){
            float u=j/(float)flN,v=(j+1f)/flN;
            var a=FlP(i,u,1);var b=FlP(i,v,1);
            bool flow=flNorth?(j%29==((7+i*7)%29)||j%29==(8+i*7)%29||j==47-i):flCut[i+1].Contains(j);
            FlLevee(a,b,flow,i==5);
            if(flow){
                flFalls.Add((b,a,Z,flLevel[i+1]));
                if(flNorth&&j%29==(7+i*7)%29||j==flCut[i+1][1]||j==flCut[i+1].Last())Loop(tag+" weir "+j,"Runoff",a-Y,3,33,.48f,.74f+.033f*j% .37f);
            }
            if(i==0)FlLevee(FlP(i,v,0),FlP(i,u,0),false,true);
        }
        for(int k=0;k<n;k+=2){
            float v=k/(float)n,w=(k+2f)/n;
            FlLevee(FlP(i,0,w),FlP(i,0,v),false,true);
            if(i!=0||flNorth)FlLevee(FlP(i,1,v),FlP(i,1,w),false,true);
        }
        if(i==0&&!flNorth){
            FlLevee(P(875,y,693),P(875,y,792),false,true);
            FlLevee(P(875,y,805),P(875,y,868),false,true);
        }
        FlPart(tag+" stockade","oak",false);
        // Smooth collision follows the sill separately from the rough piles and hanging growth.
        void Lip(Vector3 a,Vector3 b,float h){
            var r=Y*.105f;var d=Y*h;
            Face(a+r,b+r,b-d,a-d,slate);Face(b+r,a+r,a-d,b-d,slate);
        }
        for(int j=0;j<flN;j++){
            var a=FlP(i,j/(float)flN,1);var b=FlP(i,(j+1f)/flN,1);
            Lip(a,b,i==5?5:3.6f);
        }
        for(int k=0;k<n;k+=2){
            float v=k/(float)n,w=(k+2f)/n;
            Lip(FlP(i,0,w),FlP(i,0,v),y+3);
            if(i!=0||flNorth)Lip(FlP(i,1,v),FlP(i,1,w),y+3);
        }
        if(i==0){
            for(int j=0;j<flN;j++)Lip(FlP(i,j/(float)flN,0),FlP(i,(j+1f)/flN,0),y+3);
            if(!flNorth){
                Lip(P(875,y,693),P(875,y,792),y+3);
                Lip(P(875,y,805),P(875,y,868),y+3);
            }
        }
        // Separate renderless collision at drops prevents walking through an upstream wall.
        var o=new GameObject("Sill "+i);o.transform.SetParent(root,false);
        o.AddComponent<MeshCollider>().sharedMesh=WorksMesh("Rain barrier "+tag);
        FlPlant(i,tag);FlVerge(i,tag);
    }
    void FlPlant(int i,string tag){
        // Small eddies break loose from the islands and collect at the low lip.
        var isles=new List<(Vector3 p,float r)>();
        for(int j=0;j<(flNorth?93:52);j++){
            float u=R(.05f,.95f),v=R(.15f,.81f);
            var p=FlP(i,u,v);
            float r=flNorth?R(4,12.5f):R(2.5f,8.28f);
            if(FlNear(p,r+2))continue;
            isles.Add((p,r));
            RockBud(p-Y*.37f,r,.94f,H("707D41"));
            for(int k=0;k<3;k++)RockBud(p+Horiz(R(0,6.28f))*r*.65f-Y*.26f,r*.41f,R(.61f,2.7f),H("657658"));
        }
        FlPart(tag+" islands","mossy_rock",true);
        foreach(var isle in isles){
            var p=isle.p;float r=isle.r;
            for(int k=0;k<(flNorth?16:22);k++){
                var b=p+Horiz(R(0,6.28f))*r*R(.46f,1.42f)-Y*.35f;
                float h=R(.97f,3.47f);
                var d=Horiz(R(0,6.28f));var s=Vector3.Cross(Y,d);
                var c=Shade(flNorth?(k%3==0?H("D07938"):H("477767")):k%5==0?H("DA6F1D"):H("90912C"),R(.54f,1.29f));
                for(int j=-1;j<=1;j++){
                    var mid=b+(Y*.84f+j*.27f*d)*h;
                    var tip=mid+(Y*(.53f-.65f*Abs(j))+d*(j*.26f+.09f))*h;
                    var w=s*(j==0?.046f:.119f)*h;
                    Face(b-w*.26f,b+w*.26f,mid+w,mid-w,c);
                    Face(mid-w,mid+w,tip,tip,Shade(c,1.27f));
                    if(j==0&&k%3!=0){
                        var q=tip+Y*.32f+X*.15f;
                        Face(tip,q+s*.15f,q+Y*.4f+X*.17f,q-s*.15f,H("FFD08A"));
                    }
                }
            }
            for(int j=0;j<(flNorth?52:75);j++){
                var c=p+Horiz(R(0,6.28f))*R(r*.63f,r*2.18f)+Y*R(.019f,.063f);
                var u=Horiz(R(0,6.28f))*R(.14f,1.33f);var v=Vector3.Cross(Y,u)*.7f;
                Face(c-u,c-v,c+u,c+v,Shade(flNorth?(j%5==0?H("DFA049"):H("758B4D")):j%9==0?H("BE6331"):H("A8BA38"),R(.67f,1.24f)));
            }
        }
        FlPart(tag+" feather beds","fern",false);
    }
    void FlCanal(){
        var a=P(875,13.6f,798.5f);var b=P(999.6f,13.6f,798.5f);var r=Z*6.5f;
        Face(a-r,a+r,b+r,b-r,tide);FlSurface("Rill",-.26f);
        Block((a+b)*.5f-Y*.79f,124.62f,.76f,13.26f,slate);
        foreach(int j in sides){
            Beam(a+r*j-Y*.48f,b+r*j-Y*.48f,.84f,1.54f,stone);
            Beam(a+r*j+Y*.32f,b+r*j+Y*.32f,.95f,.2f,bone);
        }
        for(int j=0;j<9;j++){
            var p=a+X*(j*15.35f+.15f);
            foreach(int t in sides){
                var q=p+Z*t*4.76f;
                Drum(q-Y*26,q-Y,.84f,.66f,slate,8);
                Beam(q-Y*5.9f,p-Z*t*4.76f-Y*1.31f,.37f,.45f,gun);
            }
            Beam(p-r-Y*1.3f,p+r-Y*1.3f,1.31f,.69f,stone);
        }
        FlPart("Aqueduct");
    }
 }
}
