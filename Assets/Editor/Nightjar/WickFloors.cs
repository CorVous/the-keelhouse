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

    Vector3 WkPoint(int i,float x,float y,float z)=>wkDock[i]+P((x+4.5f)*wkSide[i],y+.042f,(z+2)*wkTurn[i]);
    void WkFloor(int i){
        Vector3 V(float x,float y,float z)=>WkPoint(i,x,y,z);
        float w=wkLen[i],d=wkDepth[i];int n=CeilToInt(w/3.7f);
        var basePoint=V(w*.5f,-.197f,d*.5f);string name="Wick "+wkNames[i];
        Block(basePoint,w,.37f,d,srDark);SrPart(name+" oak foot",0,true);
        for(int j=0;j<=n;j++){
            float x=.235f+(w-.47f)*j/n;
            foreach(float z in new[]{.21f,d-.21f}){
                var p=V(x,0,z);
                Bar(p-Y*1.85f,p+Y*.13f,.154f,srDark,9);
                Bar(p+Y*.05f,p+Y*.16f,.181f,srTeal,9);
                Beam(p-Y*1.39f,V(x,-.26f,d*.5f),.136f,.19f,srDark);
            }
            Beam(V(x,-.38f,-.11f),V(x,-.38f,d+.11f),.27f,.29f,srDark);
        }
        int boards=CeilToInt(w/.294f);
        for(int j=0;j<boards;j++){
            float x=w*j/boards,q=w*(j+.982f)/boards;
            WetBoard(V(x,0,0),V(x,0,d),V(q,0,d),V(q,0,0),Shade(srPine,R(.76f,1.14f)));
        }
        for(int k=0;k<2;k++){
            float z=k==0?.075f:d-.075f;
            for(int j=0;j<=n;j++){
                float x=.235f+(w-.47f)*j/n;var a=V(x,0,z);
                Bar(a,a+Y*1.07f,.061f,srDark,7);
                Bar(a+Y*.91f,a+Y*1.074f,.078f,k==0?srTeal:srGold,7);
                if(j>0)WetCord(V(x-(w-.47f)/n,.918f,z),a+Y*.918f,.15f,.027f,wetRope,5);
            }
        }
        // The high side is open at the entrance. The end is the viewing rail.
        foreach(float h in new[]{.45f,.96f})Beam(V(w-.22f,h,.08f),V(w-.22f,h,d-.08f),.085f,.091f,wood);
        Bar(V(w-.22f,0,d*.5f),V(w-.22f,1.035f,d*.5f),.066f,srTeal);
        SrPart(name+" planks");
        // First three stages use open racks. The hot work and finishing lofts need cover.
        if(i>=3)WkRoof(i);
        WkTrade(i);
        var center=wkDock[i];var enter=V(-1.64f,0,1.18f);
        routes.Add((name+" entry",new[]{center,enter,V(1.2f,0,1.18f),V(w-1.34f,0,1.18f)}));
        routes.Add((name+" window",new[]{V(w-1.34f,0,1.18f),V(w-1.34f,0,d-1.18f)}));
    }
    void WkRoof(int i){
        Vector3 V(float x,float y,float z)=>WkPoint(i,x,y,z);
        float w=wkLen[i],d=wkDepth[i];int bays=i==5?5:i==4?2:3;
        float ridge=i==5?7.88f:i==4?5.72f:4.95f;
        Color canvas=i==5?H("26525F"):i==4?H("B94621"):H("DDA04C");
        // Offset roof ridges throw the drip line beyond the piles. A lantern vent over the dip.
        Vector3 Roof(float x,float u){
            float z=Lerp(-.61f,d+.68f,u);
            float fold=x/w*bays;
            float h=3.02f+(ridge-3.02f)*Sin(PI*Pow(u,i==5?1.42f:.87f))-.27f*Pow(Sin(fold*PI),2);
            if(i==5)h+=.94f*Cos(2*PI*x/w);
            return V(x,h,z);
        }
        for(int j=0;j<=bays;j++){
            float x=w*j/bays;
            foreach(float z in new[]{.16f,d-.16f}){
                var p=V(x,0,z);var top=Roof(x,z<1?.061f:.94f);
                Drum(p,top,.142f,.109f,srDark,8);Bar(p,p+Y*.42f,.155f,srTeal);
                Beam(p+Y*2.23f,Roof(x,z<1?.28f:.74f),.133f,.154f,wood);
            }
            for(int k=0;k<18;k++){
                float u=k/18f,v=(k+1)/18f;
                Beam(Roof(x,u)-Y*.08f,Roof(x,v)-Y*.08f,.18f,.17f,srDark);
                if(j==bays)continue;
                if(i==4&&k>=7&&k<=9)continue;
                WetTag(0);
                for(int m=0;m<6;m++){
                    float a=x+w*m/(6*bays),b=x+w*(m+1)/(6*bays);
                    var c=m==0||k==0||k==17?srCloth:Shade(canvas,.93f+.12f*Cos(3*j+m));
                    var p=Roof(a,u);var q=Roof(b,u);var l=Roof(b,v);var t=Roof(a,v);
                    Face(p,q,l,t,c);WetTag(4);
                }
            }
            if(j==bays)continue;
            foreach(float u in new[]{0,.5f,1})Beam(Roof(x,u)-Y*.15f,Roof(x+w/bays,u)-Y*.15f,.143f,.16f,wood);
            if(i==5){
                var point=Roof(x+w/(2*bays),.5f);
                var end=point-Y*(2.3f+.66f*Sin(j*1.64f));
                Bar(point,end,.024f,brass,6);WkLamp(end-Y*.54f,.93f,j);
            }
        }
        SrPart("Wick roof "+i,0,true);
    }

 }
}
