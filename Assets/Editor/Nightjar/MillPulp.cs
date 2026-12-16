using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Silkmoth(Vector3 p,float r,float spin,bool mark=false){
        var u=Horiz(spin);var v=Vector3.Cross(u,Y);
        var body=mark?wood:umber;
        Bar(p-v*r*.41f,p+v*r*.42f,r*.079f,body,6);
        foreach(int s in sides){
            Bar(p+v*r*.39f,p+(v*.72f+u*s*.22f)*r,r*.017f,body,4);
            for(int j=0;j<2;j++){
                var a=p+v*r*(j==0?.25f:-.19f);
                var tip=a+r*(u*s*(j==0?.79f:.57f)+Y*(mark?.002f:.6f)+v*(j==0?.24f:-.47f));
                var b=a+v*r*.12f;var d=tip-v*r*.37f;
                Face(b,tip,d,a-v*r*.17f,mark?wood:j==0?salt:shell);
                if(mark)continue;
                Bar(b,tip,.006f,cream,4);Bar(a,d,.004f,rope,4);
                var e=Vector3.Lerp(a,tip,.64f)+Y*.004f-v*r*.077f;
                Bar(e,e+Y*.005f,.054f*r,ox,6);
            }
        }
    }
    void Deckle(Vector3 p,float w,float d,bool loaded){
        foreach(int s in sides){
            Block(p+Z*s*d*.5f,w,.074f,.052f,gilt);
            Block(p+X*s*w*.5f,.051f,.074f,d,gilt);
            for(int i=-3;i<=3;i++)
                Block(p+P(w*i*.144f,0,s*d*.5f),.025f,.082f,.063f,wood);
            Block(p+Z*s*(d*.5f+.016f),.29f,.106f,.041f,wood);
        }
        for(int j=-12;j<=12;j++)Block(p+P(j*.038f*w,-.026f,0),.014f,.014f,d,rope);
        if(loaded)Block(p,w-.052f,.022f,d-.043f,cream);
    }
    partial void MillPulp(){
        var vat=Mill(-2.26f,.08f,-17.84f);
        foreach(int s in sides){
            var a=vat+Z*s*1.86f;
            Block(a+Y*.48f,2.52f,.96f,.12f,wood);
            Block(a+Y*.96f,2.67f,.093f,.21f,plank);
            var b=vat+X*s*1.21f;
            Block(b+Y*.48f,.13f,.96f,3.68f,wood);
            Block(b+Y*.96f,.206f,.093f,3.76f,plank);
            for(int j=-4;j<=4;j++){
                var e=b+Z*j*.41f+X*.06f*s;
                Block(e+Y*.44f,.074f,.89f,.043f,umber);
            }
            foreach(float h in new[]{.26f,.79f}){
                Block(b+Y*h,.31f,.064f,3.96f,iron);
                Block(a+Y*h,2.71f,.064f,.21f,iron);
            }
        }
        Block(vat+Y*.11f,2.5f,.22f,3.73f,deep);
        Deckle(vat+P(-.43f,1.056f,-.39f),1.99f,.91f,true);
        Deckle(vat+P(.37f,1.056f,.97f),1.91f,.71f,false);
        foreach(int s in sides){
            var p=vat+P(.28f+s*.81f,0,.97f);
            Bar(p+Y*1.06f,p+Y*6.06f,.016f,rope);
            Beam(p+Y*6.08f,Mill(-3.5f,15.75f,-17.21f),.089f,.075f,wood);
        }
        var low=vat+P(-1.98f,0,1.28f);
        Drum(low,low+Y*.58f,.318f,.26f,plank,13);
        foreach(float h in new[]{.072f,.37f,.5f})RingAt(low+Y*h,.316f-.083f*h,.032f,iron);
        MillPart("Soaking vat and bamboo screens",0);
        Block(vat+Y*.81f,2.29f,.058f,3.66f,deep);
        MillPart("Suspension",6,false);
        var m=Mill(-8.56f,.08f,-19.27f);
        WorkTable(m,2.77f,1.45f,.93f,wood);
        var roll=m+P(.51f,.93f,.15f);
        Bar(roll,roll+Y*.228f,.282f,redCord,28);
        for(int i=1;i<8;i++)RingAt(roll+Y*.23f,.041f+i*.031f,.006f,i%2==1?ox:redCord);
        Bar(roll+Y*.224f,roll+Y*.239f,.066f,wood);
        Block(roll+P(.16f,.026f,-.419f),.14f,.03f,.83f,redCord);
        Block(roll+P(.16f,-.17f,-.893f),.14f,.41f,.029f,redCord);
        Stoneware(m+P(-.65f,.943f,.06f),.41f,shell,false);
        for(int i=0;i<21;i++){
            var p=m+P(R(-.81f,-.53f),R(1.04f,1.21f),R(-.1f,.19f));
            Beam(p,p+Horiz(R(0,6.28f))*.186f,.044f,.065f,Shade(ox,R(.62f,1.13f)));
        }
        for(int i=0;i<4;i++){
            var p=m+P(-.82f+i*.34f,.96f,-.492f);
            foreach(int s in sides)Beam(p+X*s*.061f-Z*.15f,p+Z*.15f+X*s*.02f,.045f,.06f,plank);
            Bar(p+X*.12f,p-X*.12f,.019f,brass);
        }
        Silkmoth(roll+Y*.245f+Z*.1f,.12f,1.19f);
        Silkmoth(m+P(-1.11f,.96f,-.34f),.16f,.22f);
        Silkmoth(vat+P(-1.21f,1.02f,1.36f),.103f,1.3f);
        VisitMill("Deckle and spool",Mill(-6,.08f,-20.81f),Mill(-8,.08f,-20.81f),Mill(-5,.08f,-20.81f),Mill(-4.62f,.08f,-17.85f));
        MillPart("Clamps bark and red binding",0);
        Loop("Vat drip","Runoff",vat+Y,1,7,.19f,1.3f);
        Loop("Gill drafts","Lower air",Mill(-13,7,-12),5,28,.13f,1.13f);
        // Four steps of drying. Completed sheets face the light on their carrier boards.
        foreach(int j in new[]{0,1,2,3}){
            var p=Mill(11.76f,6.2f,new[]{-20f,-12f,.47f,8.47f}[j]);
            for(int k=0;k<4;k++){
                var a=p+Z*k*1.93f;
                var b=a+P(.59f,2.39f,0);
                Beam(a,b,1.69f,.095f,plank);
                var t=-X*.061f;
                Face(a+Y*.18f-Z*.76f+t,a+Y*.18f+Z*.76f+t,b+Z*.76f+t-Y*.15f,b-Z*.76f+t-Y*.15f,
                    Shade(j==0?rope:j==1?bone:salt,R(.79f,1.04f)));
                Beam(b-Y*.45f,a+X*1.25f,.092f,.109f,wood);
            }
        }
        MillPart("Seasoning boards",5);
        for(int s=0;s<4;s++){
            var q=Mill(8.15f,.08f,8+s*3.68f);
            WorkTable(q,3.24f,1.75f,.87f,wood);
            for(int k=0;k<4;k++)for(int i=0;i<5+s*2;i++)
                Block(q+P(.73f*(k-1.5f)+R(-.027f,.027f),.89f+i*.041f,R(-.04f,.04f)),.656f,.041f,1.17f,Shade(i%4==0?rope:shell,R(.88f,1.11f)));
            Block(q+P(-.62f,1.12f+s*.082f,0),.119f,.03f,1.23f,redCord);
        }
        var table=Mill(-12.03f,.08f,16.1f);
        WorkTable(table,2.44f,5.06f,.78f,plank);
        foreach(int s in sides){
            WorkTable(table+X*s*1.68f,.57f,4.76f,.41f,wood);
            for(int i=0;i<3;i++){
                var p=table+P(s*.81f,.804f,(i-1)*1.61f);
                Stoneware(p,.235f,i%2==0?indigo:glaze);
                Stoneware(p+Z*.49f,.125f,cream,false);
            }
        }
        Lantern(table+Y*.962f,false);
        for(int j=0;j<3;j++){
            var p=Mill(-2,.08f,13+j*3.74f);
            Drum(p,p+Y*1.31f,1.02f,1.18f,wood,16,false);
            Drum(p+Y*1.32f,p+Y*1.381f,1.19f,1.05f,umber,16,false);
            Drum(p+Y*1.18f,p+Y*1.21f,1.06f,1.06f,j==0?glaze:j==1?ox:ochre);
            foreach(float h in new[]{.16f,.48f,1.14f})RingAt(p+Y*h,1.03f+h*.12f,.048f,iron);
            Bar(p+P(-.67f,.93f,.18f),p+P(.65f,2.05f,.33f),.052f,wood);
        }
        VisitMill("Six places set",Mill(-6,.08f,11.2f),Mill(-15.6f,.08f,11.2f),Mill(-15.6f,.08f,19),Mill(-6,.08f,23.8f));
        VisitMill("Sorting room",Mill(3,.08f,10),Mill(11.3f,.08f,10),Mill(11.3f,.08f,21.9f));
        MillPart("Dyes dinner and the fresh reams",0);
    }
 }
}
