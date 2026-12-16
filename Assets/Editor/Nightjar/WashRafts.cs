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
    // Each grid has a head rope led to a driven post. A few strings
    // have been raised for the next thinning and still hang above water.
    void SrRaft(int row,int bay){
        Vector3 o=P(1030-22*row+.9f*Sin(bay),-.04f,-1443+21*bay+row*2.33f);
        float a=(.04f+.053f*row)*Sin(bay+row*3.2f);
        Vector3 right=Rad(a),fwd=Vector3.Cross(right,Y);
        Vector3 Q(float x,float y,float z)=>o+right*x+Y*y+fwd*z;
        for(int i=0;i<7;i++){
            float d=(i-3)*2.24f;
            Beam(Q(-7.12f,0,d),Q(7.12f,0,d),.24f,.194f,srDark);
            Beam(Q(d,.177f,-7.12f),Q(d,.177f,7.12f),.174f,.18f,srPine);
            if(srFar)continue;
            foreach(int s in sides){
                for(int j=0;j<3;j++){
                    float offset=d+.052f*(j-1);
                    Bar(Q(offset,-.139f,s*6.76f-.15f),Q(offset,.321f,s*6.76f-.13f),.023f,salt,5);
                    Bar(Q(offset,.301f,s*6.76f-.13f),Q(offset,.301f,s*6.76f+.15f),.023f,salt,5);
                }
            }
        }
        WetTag(0);
        for(int j=-1;j<=1;j++)for(int i=-2;i<=2;i++){
            var q=Q(6.55f*j,-.45f,3.01f*i);
            var e=fwd*.96f;
            Drum(q-e,q+e,.417f,.417f,srRed,srFar?7:11);
            if(srFar)continue;
            foreach(float h in new[]{-.92f,-.57f,.57f,.92f})Bar(q+e*h,q+e*(h+.065f),.435f,srBlack,10);
        }
        WetTag(7);
        for(int i=-1;i<=1;i+=2){
            var anchor=Q(7.68f*i,0,7.21f);
            Bar(anchor-Y*7,anchor+Y*1.12f,.16f,srDark,8);
            WetCord(anchor+Y*.481f,Q(i*6.71f,.288f,6.717f),.12f,.057f,bone,4);
            if(!srFar)for(int j=0;j<3;j++)Bar(anchor+Y*(.41f+.064f*j),anchor+Y*(.482f+.064f*j),.205f,srGold,10);
        }
        if(!srFar)for(int i=-2;i<=2;i++)for(int k=-3;k<=3;k++){
            var p=Q(i*2.24f,.098f,k*2.24f);
            Bar(p,p-Y*3.11f,.043f,srDark,6);
            Drum(p-Y*2.72f,p-Y*.36f,.174f,.138f,srBlack,7);
            for(int n=0;n<7;n++){
                var q=p-Y*(.39f+n*.165f)+Rad(n*2.4f)*.122f;
                Drum(q-Y*.116f,q+Y*.097f,.126f,.05f,n%2==1?gun:srTeal,6,false);
            }
        }
        SrPart("Batea "+row+" "+bay,0,!srFar);
    }
    void SrFarm(){
        for(int row=0;row<2;row++)for(int j=0;j<3+(row==1?1:0);j++){
            if(row==0&&j==2)continue;
            SrPair(()=>SrRaft(row,j));
        }
        // A narrow spine and crossboards tied into the protected side of
        // the timber grids. The lower bridge doubles as a working pontoon.

        var a=P(1046.51f,.012f,-1411);
        // This catwalk crosses the low basin between the working lines.
        var points=new[]{a,P(1046.51f,.052f,-1415.4f),P(1039,.14f,-1416),P(1039,.14f,-1422),P(1039,.14f,-1443),P(1039,.14f,-1450),P(1046.51f,.052f,-1450.6f),P(1046.51f,.012f,-1455)};
        var p=EasedW(points);
        for(int j=1;j<p.Length;j++){
            Vector3 W(int i)=>Vector3.Cross(Y,p[Min(i+1,p.Length-1)]-p[Max(i-1,0)]).normalized*1.15f;
            var u=p[j-1];var v=p[j];var w=W(j-1);var t=W(j);
            Face(u-w,v-t,v+t,u+w,srDark);Face(u+w-Y*.154f,v+t-Y*.154f,v-t-Y*.154f,u-w-Y*.154f,srDark);
            foreach(int s in sides)Beam(u+s*w-Y*.17f,v+s*t-Y*.17f,.131f,.252f,srDark);
            int n=CeilToInt(Vector3.Distance(u,v)/.29f);
            for(int i=0;i<n;i++){
                float f=i/(float)n,h=(i+.95f)/n;
                var g=Vector3.Lerp(u,v,f)+Y*.021f;var q=Vector3.Lerp(u,v,h)+Y*.021f;
                var m=Vector3.Lerp(w,t,f);var b=Vector3.Lerp(w,t,h);
                WetBoard(g-m,g+m,q+b,q-b,Shade(srPine,1+.107f*Cos(i+2.2f*j)));
            }
            if(j%2==0&&Abs(u.z+1443)>3.7f&&j>2&&j<p.Length-3){
                Bar(u-w-Y*.47f,u+w-Y*.47f,.312f,srRed,10);
                Bar(u+w-Y*4,u+w+Y*.47f,.08f,srDark,7);
            }
        }
        SrPart("Pontoon",0,true);
        // Boards lead to a sorting stool on the outermost raft.
        for(int i=0;i<119;i++){
            float x=1038.11f-i*.304f;
            float h=Min(.329f,.146f+(1038.11f-x)*.19f);
            var u=P(x,h,-1444.21f);var q=P(x-.296f,Min(.329f,h+.057f),u.z);
            WetBoard(u,u+Z*2.36f,q+Z*2.36f,q,Shade(srPine,1+.11f*Sin(i*1.763f)),.126f);
        }
        foreach(int side in sides)Beam(P(1002,.111f,-1443+side),P(1038,.111f,-1443+side),.143f,.251f,srDark);
        SrPart("Thinning boards",0,true);
    }
 }
}
