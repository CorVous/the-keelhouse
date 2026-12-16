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
    static readonly Color hpSalt=H("FFF3D8"),hpReed=H("B46137"),hpCopper=H("BA6D45");
    static bool HpFull(int i)=>i>=4&&i<43&&i!=17&&(i<19||i>=24)&&i!=32&&i!=8&&i!=14&&i!=28&&i!=38;
    static Vector3 HpGutter(int i,int side){
        var p=HpWay(i,true);
        p.y=HpWay(i,false).y+.34f;
        return p+X*side*5.7f;
    }
    static Vector3 HpMain(int i,int side)=>HpWay(i,true)+X*side*2.73f-Y*.04f;
    void HpStructure(){
        for(int start=0;start<hpN;start+=5){
            SrPair(()=>{
                for(int i=start;i<Min(start+5,hpN);i++){
                    var a=HpWay(i,true);var b=HpWay(i+1,true);
                    var l=HpWay(i,false);var r=HpWay(i+1,false);
                    Beam(a-Y*.64f-X*3.35f,a-Y*.64f+X*3.35f,.56f,.62f,srDark);
                    if(i>=20&&i<=23)Beam(a-Y*.78f-X*6.65f,a-Y*.78f+X*6.65f,1.16f,.84f,srPine);
                    if(i>1&&i<46){
                        Beam(l-X*3.13f-Y*.68f,l+X*2.03f-Y*.68f,.49f,.49f,srPine);
                        Beam(P(l.x+1.43f,-4,l.z),l+X*1.43f-Y*.36f,.36f,.35f,srDark);
                        Beam(l-X*2.94f-Y*3.55f,l+X*.67f-Y*.52f,.27f,.31f,srDark);
                    }
                    foreach(int side in sides){
                        var g=HpGutter(i,side);var h=HpGutter(i+1,side);
                        var shoulder=HpMain(i,side);var next=HpMain(i+1,side);
                        var foot=g+X*.96f*side;
                        if(i<2||i>45)foot=a+X*side*1.45f;
                        var apex=shoulder-Y*.54f;
                        if(i>=20&&i<=23)apex+=X*side*2.83f;
                        float w=i>=20&&i<=23?1.17f:.78f;
                        var toe=P(foot.x,-5,foot.z);
                        Beam(toe,foot,w,w,srDark);
                        if(!srFar&&i>=45){
                            WetTag(0);
                            foreach(float y in new[]{.63f,1.23f})Block(foot-Y*y,w+.12f,.24f,w+.12f,srTeal);
                            WetTag(1);
                        }
                        if(i>1&&i<46){
                            Beam(foot-Y*.63f,apex,w,w,srPine);
                            Beam(foot-Y*.76f,foot-X*side*2.26f-Y*.76f,.51f,.5f,srDark);
                            Beam(foot-Y*4,foot-X*side*2.09f-Y*.74f,.26f,.29f,srPine);
                            if(side>0)Beam(foot-Y*1.01f,foot-2*side*6.66f*X-Y*1.01f,.52f,.52f,srDark);
                            if(i>=4&&i<=43){
                                var joint=Vector3.Lerp(foot-Y*.63f,apex,.54f);
                                if(side>0)Beam(joint,joint-X*side*(i>=20&&i<=23?12.22f:9.39f),.41f,.5f,srDark);
                                Beam(joint,a-Y*.72f,.32f,.39f,srDark);
                                if(!srFar){
                                    WetTag(0);
                                    foreach(float v in new[]{.04f,.54f,.96f}){
                                        var p=Vector3.Lerp(foot-Y*.63f,apex,v);
                                        Beam(p-Y*.28f,p+Y*.28f,w+.11f,w+.11f,srTeal);
                                        Bar(p+X*side*(w*.5f),p+X*side*(w*.5f+.18f),.115f,hpCopper,6);
                                    }
                                    WetTag(1);
                                }
                            }
                        }else Beam(foot-Y*1.81f,apex,.38f,.39f,srDark);
                        if(i<2||i>=45)continue;
                        if(!HpFull(i)){
                            if(i>=4&&i<43){
                                var knee=Vector3.Lerp(foot,apex,.34f);
                                var finish=Vector3.Lerp(h+X*side*.96f,next-Y*.54f,.34f);
                                if(i+1>=20&&i+1<=23)finish+=X*side*.96f;
                                Beam(knee,b+X*side*2.77f-Y*.54f,.33f,.39f,srTeal);
                                Beam(finish,shoulder-Y*.54f,.33f,.39f,srTeal);
                            }
                        }else{
                            // Each open stone channel has a return downpipe on the downhill end.
                            WetTag(0);Beam(g-Y*.42f,h-Y*.42f,1.52f,.25f,H("AC9374"));
                            foreach(int j in sides)Beam(g+X*j*.68f-Y*.19f,h+X*j*.68f-Y*.19f,.19f,.61f,hpSalt);
                            WetTag(2);
                            var drain=(i<20?g:h)-Y*.51f;
                            Bar(drain,P(drain.x,-.3f,drain.z),.239f,srTeal,srFar?5:9);
                            if(!srFar)Drum(drain,drain-Y*.43f,.48f,.25f,hpCopper,10);
                            WetTag(1);
                        }
                        if(i<20||i>=23){
                            WetTag(0);
                            Bar(shoulder,next,.317f,srTeal,srFar?6:12);
                            Bar(shoulder-Z*.18f,shoulder+Z*.18f,.399f,hpCopper,srFar?6:12);
                            if(!srFar&&i%3==0){
                                var p=Vector3.Lerp(shoulder,next,.43f);
                                Bar(p,p+Y*.93f,.082f,hpCopper,9);
                                RingAt(p+Y*.95f,.32f,.04f,srRed,14);
                                foreach(int t in sides)Beam(p+Y*.94f,p+Y*.94f+X*t*.31f,.051f,.052f,srRed);
                            }
                            WetTag(1);
                        }
                    }
                }
                SrPart("Harp batter "+start);
            });
            if(Enumerable.Range(start,Min(hpN-start,5)).Any(HpFull))SrPair(()=>{
                for(int i=start;i<Min(hpN,start+5);i++)if(HpFull(i))foreach(int side in sides)HpRack(i,side);
                SrPart("Harp blossoms "+start,10);
            });
        }
        // Water clings to the tips before falling vertically. Use the same desktop overflow as the weirs.
        for(int i=4;i<43;i++)if(HpFull(i))foreach(int side in sides){
            var a=HpGutter(i,side);var b=HpGutter(i+1,side);
            Face(a-X*.61f,b-X*.61f,b+X*.61f,a+X*.61f,tide);
            for(int j=1;j<17;j+=3){
                float u=j/18f;
                var tip=HpLace(i,side,u,1);var end=tip;end.y=Lerp(a.y,b.y,u);
                var w=Z*.039f;
                Face(tip-w,tip+w,end+w*.49f,end-w*.49f,tide);
                Face(tip-X*.047f,end-X*.021f,end+X*.021f,tip+X*.047f,tide);
            }
        }
        FlSurface("Harp returns",0,0,true);
    }
    static Vector3 HpLace(int i,int side,float u,float t){
        var hi=Vector3.Lerp(HpMain(i,side),HpMain(i+1,side),u);
        var lo=Vector3.Lerp(HpGutter(i,side),HpGutter(i+1,side),u);
        float phase=i*8.73f+side;
        float f=.59f+.48f*Cos(12.566f*u+phase)+.13f*Sin(43*u+i*2)+.058f*Cos(87*u);
        float age=Pow(.5f+.5f*Cos(i*1.267f+side*.884f),3);
        float shortfall=(hi.y-lo.y)*age*(.24f+.11f*Sin(PI*u));
        float depth=.51f*Cos(18*PI*u+.64f*Sin(13*t+phase))+.17f*Sin(25*u+8*t);
        return Vector3.Lerp(hi,lo+Y*(1.2f+shortfall+f*Min(2.57f,.17f*(hi.y-lo.y))),t)
            +X*side*depth*Sin(2.78f*t)+Z*.082f*Sin(42*u+t*8);
    }
    void HpRack(int i,int side){
        int n=srFar?9:36,m=srFar?4:11;
        Vector3 V(float u,float t)=>HpLace(i,side,u,t);
        WetTag(10);
        for(int j=0;j<n;j++){
            float u=j/(float)n,v=(j+1f)/n;
            for(int k=0;k<m;k++){
                float t=k/(float)m,x=(k+1f)/m;
                float streak=.103f*Sin(i*1.71f)+.078f*Sin(31*u+i*5)+.057f*Sin(72*u+x*7);
                var rust=Color.Lerp(H("733C2D"),hpReed,x+.27f*Sin(i));
                var c=Color.Lerp(rust,hpSalt,SmoothStep(0,1,(x-.51f+streak)*2.78f));
                if(j%6==0&&k>0&&k<m-1&&Sin(j*4.73f+i*7)>.33f)continue;
                Face(V(u,t),V(v,t),V(v,x),V(u,x),Shade(c,.97f+.15f*Sin(3*j+i*5)));
                if(srFar||j%2!=0)continue;
                var o=X*side*.114f;
                var p=V(u,t)+o;var q=V(u,x)+o;
                var d=Z*(.047f+x*x*.091f);
                Face(p-d,p+d,q+d,q-d,Shade(c,1.22f));
                var start=Vector3.Lerp(p,q,.42f);
                var tip=V(v,x)+o*1.5f;
                Face(start-d*.67f,start+d*.67f,tip+d*.25f,tip-d*.25f,Shade(c,1.24f));
            }
            var end=V(u,1);var e=V(v,1);
            var top=V(u,.91f);var crown=V(v,.91f);
            var bulb=Vector3.Lerp(end,e,.59f)+X*side*.19f-Y*(.19f+.27f*Abs(Sin(14*j+i)));
            Face(end,e,bulb,bulb,hpSalt);
            if(!srFar){
                var a=Vector3.Lerp(top,end,.69f)+X*side*.33f;
                Face(top,a,bulb,end,Shade(hpSalt,.85f));Face(a,crown,e,bulb,hpSalt);
                if(j%3==0)Drum(bulb+Y*.18f,bulb-Y*.36f,.142f,.017f,hpSalt,5);
            }
        }
        WetTag(5);
        // Salt buttons grow around the exposed branch ends. Older racks have more tiers.
        for(int k=0;k<(srFar?1:3);k++)for(int j=0;j<9;j++){
            float u=(j+.49f)/9;
            float t=.986f-k*.093f+.012f*Cos(13*j+3*i);
            var a=V(u,t);
            var d=X*side;
            var b=a+d*(.32f+.16f*Sin(i+j*6.71f));
            float r=.2f+.19f*Abs(Sin(j*4.61f+i*3+k));
            var shade=Color.Lerp(hpSalt,H("D5A57C"),k*.24f);
            var tip=b-Y*r*1.3f;
            if(srFar){
                Face(a-Z*r,b+Y*r,a+Z*r,tip,shade);
                continue;
            }
            Face(a+Y*.41f-Z*r,a+Y*.41f+Z*r,b+Z*r,b-Z*r,shade);
            Face(a-Z*r,b-Z*r,tip,tip,Shade(shade,.77f));
            Face(a+Z*r,tip,b+Z*r,b+Z*r,shade);
            Drum(b+Y*r*.5f,tip,r*.87f,r*.17f,shade,5,false);
            if(k==0){
                var tooth=b+Z*r*.72f;
                Drum(tooth,tooth-Y*r*1.74f,r*.44f,.021f,hpSalt,4,false);
            }
        }
        WetTag(10);
    }
 }
}
