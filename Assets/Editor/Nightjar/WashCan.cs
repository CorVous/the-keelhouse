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
    // The canvas is a series of repaired gores with different tensions
    // on a curved frame. Only the light end of a pennant moves.
    static Vector3 SrSail(int bay,float u,float v){
        float z=-1465+bay*24;
        float bow=Sin(PI*u),windward=Pow(1-u,2);
        float peak=new[]{7.92f,4.4f,5.6f}[bay];
        var x=1057.8f+13.64f*u-.92f*windward*Cos(v*PI);
        float y=6.13f+windward*Lerp(peak,1.21f,v)+u*u*(1.43f+1.24f*v)-1.05f*bow;
        y-=(.612f+.44f*bow)*Sin(PI*v);
        y-=.155f*Abs(Sin(PI*v*8))*(.53f+.47f*bow);
        return P(x,y,z+22*v);
    }
    void SrClothQuad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col,float u,float v,float w,float h,int k=4){
        WetTag(1);int start=verts.Count;Face(a,b,c,d,col);
        if(verts.Count==start)return;
        wetUv.Add(new Vector4(u,v,0,k));wetUv.Add(new Vector4(w,v,0,k));
        wetUv.Add(new Vector4(w,h,0,k));wetUv.Add(new Vector4(u,h,0,k));
    }
    void SrRoof(int bay){
        Vector3 At(float u,float v)=>SrSail(bay,u,v);
        int n=srFar?7:22,m=srFar?2:6;
        for(int j=0;j<8;j++){
            Color tint=(j+bay)%2==0?srRed:srCloth;
            for(int k=0;k<m;k++){
                float v=(j+k/(float)m)/8,h=(j+(k+1f)/m)/8;
                for(int i=0;i<n;i++){
                    float u=i/(float)n,w=(i+1f)/n;
                    bool patch=!srFar&&i>=6+j&&i<9+j&&k<=2&&(j+2*bay)%3==1;
                    var c=patch?Color.Lerp(tint,srDark,.21f):Shade(tint,.956f+.04f*Sin(11*j+bay));
                    SrClothQuad(At(u,v),At(w,v),At(w,h),At(u,h),c,u*14,v*22,w*14,h*22);
                }
            }
        }
        for(int j=0;j<=8;j++){
            float v=j/8f;
            for(int i=0;i<n;i++){
                var a=At(i/(float)n,v);var b=At((i+1f)/n,v);
                float r=j%4==0?.128f:.028f;
                if(j%4==0||!srFar)Bar(a-Y*r,b-Y*r,r,j%4==0?srTeal:srDark,7);
                if(srFar||j==0||j==8)continue;
                for(int t=0;t<3;t++){
                    var p=Vector3.Lerp(a,b,t/3f)-Y*.052f;
                    var diag=Z*.091f+X*.046f;
                    Bar(p-diag,p+diag,.011f,srGold,5);
                }
            }
        }
        for(int s=0;s<=1;s++){
            for(int k=0;k<16;k++){
                var a=At(s,k/16f);var b=At(s,(k+1)/16f);
                Bar(a+Y*.045f,b+Y*.045f,.092f,srTeal,8);
                if(!srFar)Bar(a,a+Y*.201f,.113f,bronze,8);
            }
            for(int k=0;k<=2;k++){
                var a=At(s,k*.5f);var p=P(a.x,1.96f,a.z);
                var top=a+Y*(s==0&&k==0?2.21f:.37f);
                Bar(a-Y*.29f,top,.177f,srTeal,12);
                foreach(float l in new[]{.41f,.61f,1.12f,1.29f})Bar(p+Y*l,p+Y*(l+.073f),l<.69f?.38f:.249f,bronze,11);
                var tip=At(s==0?.229f:.771f,k*.5f);
                Beam(a-Y*Min(3.47f,(a.y-p.y)*.55f),tip-Y*.12f,.19f,.178f,srTeal);
                Bar(a-Y*.24f,a+Y*.169f,.206f,bronze,9);
                if(!srFar){
                    for(int i=0;i<8;i++){
                        var q=p+Rad(i*PI/4)*.399f;
                        Bar(q+Y*.388f,q+Y*.452f,.042f,bronze,6);
                    }
                }
                if(s==0&&k==0){
                    var dir=P(1,0,.44f);var h=top-Y*.12f;
                    Vector3 Flag(float t)=>h+dir*(t*2.65f)+Y*(.18f*Sin(t*5+bay)-.44f*t)+Z*.186f*Sin(t*7);
                    for(int j=0;j<12;j++){
                        float t=j/12f,u=(j+1)/12f;
                        SrClothQuad(Flag(t),Flag(u),Flag(u)-Y*(1.01f-.96f*u),Flag(t)-Y*(1.01f-.96f*t),
                            j==3||j==4?srRed:srCloth,t,0,u,1,9);
                    }
                }
            }
        }
        SrPart("Patched canopy "+bay,1);
    }
    void SrPosts(){
        for(int b=0;b<3;b++)for(int s=0;s<=1;s++)for(int k=0;k<=2;k++){
            var a=SrSail(b,s,k*.5f);var p=P(a.x,1.94f,a.z);
            Drum(p,p+Y*.41f,.49f,.465f,srSalt,10);
            Drum(p+Y*.41f,p+Y*1.12f,.374f,.24f,srTeal,10);
            Bar(p+Y*1.12f,a-Y*.28f,.172f,srTeal,10);
        }
        SrPart("Copper stanchions",1,true);
    }
 }
}
