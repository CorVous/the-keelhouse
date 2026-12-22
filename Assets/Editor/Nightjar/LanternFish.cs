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
    // Run from batch mode without loading the full scene. KeelPageant seeks into
    // an eight-bar song and pitches an independent mallet on each stroke.
    public static void ValidateLanternAudio(){
        foreach(var part in new[]{("Tow song",14.48f),("Hide",1f)}){
            var path=LanternDir+"/"+part.Item1+" FL.wav";
            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if(!clip || clip.channels!=1 || Abs(clip.length-part.Item2)>.002f)
                throw new InvalidDataException("Unexpected theatre audio at "+path);
            Debug.Log($"Lantern audio OK {clip.name} {clip.samples} samples at {clip.frequency} Hz");
        }
    }
    // All the fretwork, including the openings through the shell, is shared by the lit face and its shadow pass.
    void CutIsland(int i){
        var edge=H("692F21");
        Vector3 Q(float x,float y)=>P(-x,y,0);
        void Strip(float x,float y,float u,float v,float w,Color c)=>Beam(Q(x,y),Q(u,v),w,.013f,c);
        void Pin(float x,float y,float r,Color c)=>Bar(Q(x,y)-Z*.012f,Q(x,y)+Z*.012f,r,c,12);
        void Rib(float x,float y,float r,float k,float a,float b,int n,float thick,Color col){
            Vector3 Pt(float t)=>Q(x+r*Cos(t),y+k*Sin(t));
            for(int j=0;j<n;j++)Beam(Pt(Lerp(a,b,j/(float)n)),Pt(Lerp(a,b,(j+1f)/n)),thick,.014f,col);
        }
        void Frond(float x,float y,float radius){
            for(int j=0;j<5;j++){
                float u=j*PI*.4f;
                Pin(x+Cos(u)*radius*.63f,y+Sin(u)*radius*.63f,radius*.39f,ox);
            }
            Pin(x,y,radius*.32f,gilt);
        }
        if(i==0){
            // Split jaw, lamp eye and four gill slits.
            // Pierced pupil in the folded face; its opening shines through the cloth.
            var center=Q(.17f,.042f);
            var outline=new[]{Q(-.021f,0),Q(.21f,.217f),Q(.25f,-.173f),Q(.064f,-.049f)};
            for(int j=0;j<4;j++){
                var a=outline[j];var b=outline[(j+1)%4];
                Face(a,b,center+(b-center).normalized*.063f,center+(a-center).normalized*.063f,tileL);
            }
            Rib(.17f,.042f,.041f,.041f,0,2*PI,15,.012f,edge);
            Strip(-.025f,-.076f,.255f,-.193f,.026f,bronze);
            Strip(.245f,-.185f,.49f,-.25f,.063f,edge);
            Strip(.186f,.189f,.49f,.28f,.068f,tileL);
            for(int j=0;j<4;j++)Rib(.297f+.066f*j,.018f,.064f,.194f+j*.019f,PI*.51f,PI*1.49f,10,.022f,bronze);
        }else if(i==6){
            for(int s=-1;s<=1;s+=2){
                Strip(0,0,.519f,s*.507f,.029f,copper);
                for(int j=1;j<7;j++){
                    float y=s*(.49f-j*.062f);
                    Strip(.036f,0,.528f-.183f*Sin(j*PI/12),y,.018f,bronze);
                    Strip(.528f-.183f*Sin(j*PI/12),y,.528f-.183f*Sin((j-1)*PI/12),y+s*.062f,.018f,edge);
                }
                Strip(.35f,s*.12f,.27f,0,.032f,tileL);
            }
        }else{
            float h=new[]{0,.302f,.351f,.39f,.318f,.209f}[i];
            float k=h*.89f;
            Strip(0,h,.49f,h,.06f,tileL);Strip(0,-k,.49f,-k,.052f,edge);
            foreach(float x in new[]{.018f,.472f})Strip(x,-k,x,h,.042f,copper);
            Rib(.244f,-k*.88f,.172f,h*1.4f,0,PI,19,.041f,bronze);
            Strip(.063f,-k*.85f,.244f,-k*.43f,.018f,copper);
            Strip(.244f,-k*.43f,.411f,-k*.85f,.018f,copper);
            for(int m=0;m<4;m++)Frond(.087f+m*.105f,h*.79f,.039f);
            if(i==3){
                Strip(.229f,h,.264f,h+.329f,.048f,edge);
                for(int j=-2;j<=2;j++){
                    float x=.247f+j*.079f,y=h+.38f-.046f*j*j;
                    Strip(.236f,h+.121f,x,y,.028f,edge);
                    Frond(x,y,.084f);
                }
            }else{
                float x=i%2==0?.19f:.305f;
                float y=h+.13f+.049f*(i%3);
                foreach(int s in sides){
                    Strip(x+s*.104f,h,x+s*.104f,y,.026f,edge);
                    Strip(x+s*.156f,y,x,y+.109f,.046f,tileL);
                }
                Strip(x,h,x,y+.08f,.02f,copper);
                Strip(x-.119f,y,x+.119f,y,.029f,bronze);
                if(i!=5){
                    Strip(x-.127f,h,x-.127f,y+.212f,.012f,edge);
                    Face(Q(x-.127f,y+.207f),Q(x-.127f,y+.113f),Q(x-.236f,y+.121f),Q(x-.284f,y+.19f),ox);
                }
            }
            if(i%2==1){
                for(int j=0;j<5;j++)Strip(.108f+j*.057f,-k,.411f,-k-.216f,.021f,bronze);
            }
        }
        Pin(0,0,.053f,bronze);
        if(i<6)Pin(.49f,0,.048f,edge);
        Bar(-Z*.079f,Z*.082f,.019f,gilt,8);
    }
    void PlayhouseShow(){
        Transform group=ChildAt(root,"Shadow engine",LC(0,0));
        var pieces=new Transform[7];var rods=new Transform[7];
        for(int i=0;i<7;i++){
            float x=1.396f-i*.49f;
            pieces[i]=ChildAt(group,"Reef link "+i,P(x,1.68f,-.72f));
            CutIsland(i);StagePart("Pierced "+i,5,false,pieces[i]);
            var rod=rods[i]=ChildAt(group,"Slide "+i,P(x,.164f,-.658f));
            Bar(Vector3.zero,Y,.008f,gun,6);
            Block(Y*.038f,.15f,.055f,.184f,bronze);
            StagePart("Pushrod "+i,5,false,rod);
            rod.localScale=P(1,1.516f,1);
        }
        var tug=ChildAt(group,"Lark in tow",P(1.396f,1.68f,-.72f));
        Line(Vector3.zero,P(.413f,-.063f,0),.094f,.009f,edgeL);
        Face(P(.387f,-.029f,0),P(.48f,-.19f,0),P(.91f,-.19f,0),P(1.063f,.014f,0),tileL);
        foreach(float x in new[]{.561f,.696f,.824f})Block(P(x,.081f,0),.023f,.247f,.033f,tarSalt);
        Block(P(.686f,.198f,0),.379f,.043f,.08f,bronze);
        Block(P(.662f,.261f,0),.074f,.141f,.057f,gun);
        Block(P(.662f,.338f,0),.106f,.038f,.068f,ox);
        Bar(P(.731f,-1.51f,0),P(.731f,-.167f,0),.011f,wood);
        StagePart("Tug and hawser",5,false,tug);
        var winch=ChildAt(root,"Hurdy wheel",LC(-3.85f,-1.385f,.23f));
        for(int i=0;i<18;i++){
            Vector3 R(int j)=>P(Cos(j*PI/9),Sin(j*PI/9),0)*.118f;
            Beam(R(i),R(i+1),.022f,.058f,bronze);
            if(i%3==0)Beam(Vector3.zero,R(i),.018f,.018f,gun);
        }
        Bar(-Z*.12f,Z*.044f,.036f,gilt);Bar(-X*.118f,-X*.118f-Z*.126f,.021f,bronze);
        StagePart("Winder",1,false,winch);
        var p=BeatCentre;
        Drum(p-Y*.879f,p-Y*.689f,.226f,.407f,dryOak,16);
        Drum(p-Y*.69f,p-Y*.061f,.409f,.345f,ox,20);
        Bar(p-Y*.063f,p,.361f,cream,24);
        for(int j=0;j<18;j++){
            var u=Rad(j*PI/9);
            var v=Rad((j+1)*PI/9);
            foreach(var d in new[]{u,v})Bar(p+d*.36f-Y*.042f,p+(u+v)*.214f-Y*.659f,.011f,rope,5);
            Bar(p+u*.353f-Y*.021f,p+v*.353f-Y*.021f,.023f,gun);
        }
        Block(p+P(.468f,-.341f,0),.089f,.841f,.112f,bronze);
        Bar(p+P(.468f,.05f,-.114f),p+P(.468f,.05f,.118f),.042f,gun);
        StagePart("Drum",0,true);
        var beater=ChildAt(root,"Beater",p+P(.468f,.05f,0));
        Bar(Vector3.zero,-X*.461f,.016f,dryOak);
        Bar(-X*.528f,-X*.433f,.05f,bone,12);
        StagePart("Felt tip",0,false,beater);
        beater.localRotation=Quaternion.AngleAxis(-32,Z);
        AudioSource Sound(Transform t,string name,Vector3 at,float volume){
            var a=ChildAt(t,name,at).gameObject.AddComponent<AudioSource>();
            // Keep the theatre's FL parts separate from the Hide sample used by machinery.
            var clipPath=LanternDir+"/"+name+" FL.wav";
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);if(!a.clip)throw new Exception(clipPath);
            a.playOnAwake=false;a.spatialBlend=1;a.minDistance=4;a.maxDistance=31;a.rolloffMode=AudioRolloffMode.Linear;a.volume=volume;return a;
        }
        var key=ChildAt(root,"Call the fish",p).gameObject;
        var trigger=key.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=P(.91f,.63f,.96f);
        var k=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelPageant>(key);
        k.tug=tug;k.winch=winch;k.mallet=beater;k.pieces=pieces;k.rods=rods;
        k.song=Sound(root,"Tow song",LC(0,-1.25f,1.34f),.44f);
        k.skin=Sound(root,"Hide",p,.48f);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(k);
        var u1=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(k);
        u1.proximity=2.24f;u1.interactText="Play The Long Fish";EditorUtility.SetDirty(u1);
        routes.Add(("Drum",new[]{LC(-6,1.42f),LC(-5.98f,2.38f),LC(-5.88f,3.19f),LC(-4.88f,3.21f)}));
    }
    static readonly Color edgeL=H("572D29");
 }
}
