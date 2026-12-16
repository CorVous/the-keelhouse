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
    void Halite(Vector3 p,float r){
        float u=Flake(.55f,1);
        var axis=Rad(Flake(-PI,PI))*u+Y*Sqrt(1-u*u);
        Beam(p-axis*r*.5f,p+axis*r*.5f,r,r,Color.Lerp(H("F2C7B5"),whiteSalt,Flake(.29f,1)));
    }
    Transform CaneChair(){
        var g=ChildAt(root,"Salt chair",BathCentre+Y*.48f);
        Vector3 Leg(int j,float h)=>Rad(PI*(.25f+.5f*j))*(.365f-.068f*Sin(PI*h/.81f))+Y*h;
        for(int j=0;j<4;j++){
            for(int i=0;i<6;i++)Bar(Leg(j,.081f*i),Leg(j,.081f*(i+1)),.025f,brass);
            Bar(Leg(j,.456f),Leg(j,.494f),.036f,gilt);
        }
        RingAt(Y*.226f,.319f,.026f,brass,28);
        RingAt(Y*.488f,.355f,.055f,copper,36);
        RingAt(Y*.52f,.36f,.021f,gilt,36);
        // Steam-bent back with a second, thinner bow. The uncoated rail sits above the high-water mark.
        foreach(int j in new[]{0,1}){
            float r=.227f-.062f*j;
            Vector3 Arc(float a)=>P(r*Cos(a),.94f-.082f*j+Sin(a)*r,.314f+.035f*Sin(a));
            for(int i=0;i<22;i++)Bar(Arc(PI*i/22),Arc(PI*(i+1)/22),.024f-j*.009f,dryOak);
            foreach(int s in sides){
                var foot=j==0?Leg(s>0?0:1,.475f):P(r*s,.487f,.31f);
                Bar(foot,Arc(s>0?0:PI),.024f-j*.009f,dryOak);
                Bar(foot,foot+Y*.046f,.027f,bronze);
            }
        }
        PanPart("Bent cane",0,false,g);
        for(int j=-15;j<=15;j++){
            float x=j*.021f,d=Sqrt(.341f*.341f-x*x);
            Beam(P(x,.51f,-d),P(x,.51f,d),.012f,.007f,rope);
            Beam(P(-d,.515f,x),P(d,.515f,x),.013f,.006f,ochre);
        }
        var eye=Y*1.81f;
        for(int j=0;j<4;j++){
            var r=Rad(PI*(.25f+.5f*j));var p=Y*.483f+r*.409f;
            Bar(p,eye,.011f,rope);Bar(p,r*.324f+Y*.451f,.013f,rope);
            Bar(r*.324f+Y*.451f,r*.267f+Y*.498f,.013f,rope);
            var q=Vector3.Lerp(p,eye,.051f);
            Bar(q,q+(eye-p)*.036f,.016f,cream);
        }
        Bar(eye,eye-Y*.085f,.029f,rope);
        PanPart("Rush seat and slings",2,false,g);
        Vector3 Eye(float u)=>eye+P(.053f*Cos(u),.046f+.056f*Sin(u),0);
        for(int j=0;j<16;j++)Bar(Eye(PI*j/8),Eye(PI*(j+1)/8),.014f,bronze);
        Bar(eye+Y*.101f,eye+Y*.211f,.019f,gun);Bar(eye+Y*.12f,eye+Y*.174f,.027f,brass);
        PanPart("Lifting eye",1,false,g);
        for(int j=0;j<4;j++){
            for(int i=0;i<87;i++){
                float h=Flake(.012f,.472f);
                Halite(Leg(j,h)+Rad(Flake(-PI,PI))*Flake(.023f,.038f),Flake(.013f,.046f));
            }
        }
        for(int j=0;j<273;j++){
            float h=j%3==0?.226f:.485f;
            Halite(Rad(Flake(-PI,PI))*((h<.4f?.318f:.359f)+Flake(.005f,.035f))+Y*(h+Flake(-.026f,.026f)),Flake(.013f,.047f));
        }
        PanPart("One season",3,false,g);
        return g;
    }
    void DippingChair(){
        var chair=CaneChair();
        var guide=SB(1.513f,1.75f,3.49f);var head=SB(2.984f,1.75f,3.49f);
        var tip=head+X*.116f;
        Block(SB(1.23f,2.127f,1.946f),.33f,3.91f,.3f,wood);
        Beam(SB(1.23f,.83f,3.89f),SB(1.23f,4,3.89f),.244f,.225f,tarSalt);
        Beam(SB(4.78f,.83f,3.89f),SB(4.78f,4,3.89f),.244f,.225f,tarSalt);
        PanPart("Crab post",0,true);
        foreach(float y in new[]{.12f,.57f,.91f,1.48f,3.52f}){
            Block(SB(1.23f,2.127f,y),.364f,.113f,.335f,bronze);
            foreach(int s in sides)Bar(SB(1.23f+s*.119f,1.97f,y),SB(1.23f+s*.119f,1.93f,y),.023f,gun);
        }
        var c=CrankPost;
        Block(c+Z*.19f,.46f,.491f,.078f,gun);
        Bar(c+Z*.22f,c-Z*.213f,.049f,bronze,12);
        foreach(float h in new[]{3.704f,3.832f})Block(SB(2.93f,1.75f,h),4.04f,.035f,.256f,bronze);
        Block(SB(2.93f,1.75f,3.76f),4,.124f,.048f,gun);
        foreach(var p in new[]{guide,head})foreach(int s in sides){
            var q=p+Z*(.089f*s);
            Bar(q,q-Z*(.178f*s),.026f,brass);
            Beam(q,q+Z*s*.066f+Y*.275f,.077f,.035f,bronze);
            Bar(q+Y*.272f+Z*s*.017f,q+Y*.272f+Z*s*.098f,.052f,gun,12);
        }
        PanPart("Runway and brake",1,true);
        var winch=ChildAt(root,"Crab",c);
        foreach(int s in sides){
            var p=Z*(s*.123f);
            Bar(p,p+Z*.023f*s,.201f,gun,24);
            for(int i=0;i<6;i++){
                var a=P(Cos(i*PI/3),Sin(i*PI/3),0)*.162f+p+Z*.027f*s;
                Bar(a,a+Z*.014f*s,.018f,bronze);
            }
        }
        Bar(-Z*.124f,Z*.124f,.144f,bronze,24);
        for(int j=-5;j<=5;j++)Bar(Z*(j*.022f-.009f),Z*(j*.022f+.009f),.165f,rope,32);
        Beam(-Z*.197f,P(.205f,-.237f,-.197f),.049f,.035f,brass);
        Bar(P(.205f,-.237f,-.197f),P(.205f,-.237f,-.399f),.034f,gilt,12);
        PanPart("Hand crank",1,false,winch);
        Transform Pulley(string title,Vector3 p){
            var wheel=ChildAt(root,title,p);
            Bar(-Z*.044f,Z*.044f,.101f,gun,24);
            foreach(int s in sides){
                var z=Z*s*.039f;
                Bar(z,z+Z*s*.015f,.129f,bronze,20);
                for(int i=0;i<6;i++){
                    var q=z+Z*s*.018f;
                    Beam(q,q+P(Cos(PI*i/3),Sin(PI*i/3),0)*.108f,.015f,.014f,gun);
                }
            }
            PanPart(title,1,false,wheel);return wheel;
        }
        var left=Pulley("Lead sheave",guide);var right=Pulley("Fall sheave",head);
        Bar(c+X*.167f,guide-X*.116f,.012f,rope);
        Bar(guide+Y*.116f,head+Y*.116f,.012f,rope);
        for(int i=0;i<16;i++){
            Vector3 Rim(int j)=>(i<8?head:guide)+P(Cos(PI*j/16),Sin(PI*j/16),0)*.116f;
            Bar(Rim(i),Rim(i+1),.012f,rope);
        }
        PanPart("Return line",2);
        var line=ChildAt(root,"Fall",tip);
        Bar(Vector3.zero,-Y,.012f,rope);PanPart("Pay out",2,false,line);line.localScale=P(1,.99f,1);
        var waves=ChildAt(root,"Crossing",BathCentre-Y*.149f);
        foreach(float r in new[]{.832f,1f})RingAt(Vector3.zero,r,.009f,whiteSalt,42);
        PanPart("Ripples",3,false,waves);waves.gameObject.SetActive(false);
        AudioSource Sound(string title,string path,Vector3 q,bool loop){
            var a=ChildAt(root,title,q).gameObject.AddComponent<AudioSource>();
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path+".wav");if(!a.clip)throw new Exception(path);
            a.loop=loop;a.playOnAwake=false;a.spatialBlend=1;a.volume=.35f;a.minDistance=1.38f;a.maxDistance=12;a.rolloffMode=AudioRolloffMode.Linear;
            return a;
        }
        var key=ChildAt(root,"Dip the chair",c-Z*.19f).gameObject;
        var box=key.AddComponent<BoxCollider>();box.isTrigger=true;box.size=P(.72f,.77f,.48f);
        var act=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelDip>(key);
        act.sling=chair;act.rope=line;act.drum=winch;act.guide=left;act.head=right;act.rings=waves;
        act.running=Sound("Ratchet",Assets+"/Cable strain",c,true);
        act.water=Sound("Brine",PansDir+"/Immersion",BathCentre,false);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(act);
        var u=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(act);
        u.proximity=2.45f;u.interactText="Lower or raise the chair";EditorUtility.SetDirty(u);
    }
 }
}
