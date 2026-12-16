using System;
using System.Collections.Generic;
using UnityEditor;
using UdonSharpEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 Feather(float u,float v){
        // Paper stretched between a straight spar and a scalloped trailing edge.
        float d=14.38f*(1-.265f*Pow(Abs(v),4))-.51f*Pow(Sin(v*6*PI),2);
        return P(-d*u,-.32f*Sin(u*PI)-.21f*Sin((v+1)*6*PI)*Sin(u*PI),v*(13.38f-1.77f*u)+.82f*Sin(u*PI));
    }
    void MakeWing(Transform pivot){
        const int steps=40,spokes=72;
        Vector3 W(int i,int j)=>Feather(i/(float)steps,j/36f-1);
        for(int i=0;i<steps;i++)for(int j=0;j<spokes;j++){
            if(i>34&&j>=42&&j<=46&&i>35+Abs(j-44))continue;
            bool patch=(i>=27&&i<34&&j>13&&j<23)||(i>=6&&i<10&&j>37&&j<45);
            var col=Shade(patch?H("E09C71"):H("FFD396"),R(.93f,1.05f));
            Face(W(i,j),W(i+1,j),W(i+1,j+1),W(i,j+1),col);
        }
        MillPart("Bast paper",2,false,pivot);
        var cane=H("683225");
        for(int i=0;i<steps;i++){
            foreach(int j in new[]{0,36,72})Bar(W(i,j),W(i+1,j),j==36?.105f:.055f,cane,6);
            if(i%4==0)Bar(W(i,36),W(i+1,36),.131f,ox,6);
        }
        for(int j=0;j<72;j++)if(j<42||j>=47)Bar(W(40,j),W(40,j+1),.053f,wood,6);
        for(int i=0;i<7;i++)foreach(int s in sides){
            Vector3 V(float t)=>Feather(.006f+i*.12f+(.98f-i*.12f)*(.28f*t+.18f*t*t),s*(t*.947f+.046f*Sin(t*PI)));
            var prev=V(0);
            for(int k=1;k<=22;k++){
                var b=V(k/22f);
                Bar(prev,b,Lerp(.076f,.024f,k/22f),cane,6);prev=b;
                if(k%3==1&&k<20){
                    var a=b;
                    for(int l=1;l<=4;l++){
                        var c=V((k+l*.6f)/22f)-X*l*.29f;
                        Bar(a,c,.017f,wood,4);a=c;
                    }
                }
            }
        }
        for(int j=0;j<72;j+=6)for(int i=0;i<40;i++){
            Bar(W(i,j),W(i+1,j),.034f,wood,5);
            if(i%6==1)Bar(W(i,j),Vector3.Lerp(W(i,j),W(i+1,j),.4f),.052f,ox,6);
        }
        for(int j=0;j<10;j++){
            foreach(int side in new[]{27,34}){
                var p=W(side,13+j)-Y*.044f;
                Bar(p-X*.112f,p+X*.112f-Z*.078f,.023f,redCord,5);
            }
            var q=W(35+j%5,42+5*(j/5))-Y*.017f;
            Bar(q,q+P(-.37f,-.14f,.18f),.017f,rope,4);
        }
        Bar(-Z*13.98f,Z*13.98f,.335f,wood,16);
        for(int i=0;i<=9;i++){
            var pos=Z*(i-4.5f)*2.96f;
            Bar(pos-Z*.15f,pos+Z*.15f,.419f,bronze,18);
        }
        // A short arm on the far side keeps the centre of mass near the bearings.
        foreach(int s in sides){
            var h=Z*s*11.92f;
            Beam(h-X*3.7f,h+X*2.19f,.23f,.28f,wood);
            Bar(h+X*2.13f-Z*.53f,h+X*2.13f+Z*.53f,.81f,gun,14);
        }
        MillPart("Split bamboo veins",1,false,pivot);
        foreach(var r in pivot.GetComponentsInChildren<Renderer>())r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    static readonly Color redCord=H("BD3221");
    partial void MillDrive(){
        var c=Mill(-3.5f,15.62f,-6);var shaft=ChildAt(root,"Sun trunnion",c);
        MakeWing(shaft);shaft.localRotation=Quaternion.Euler(0,0,62);
        var p=Mill(-1,1.32f,-9.78f);var switchBox=ChildAt(root,"Blind handle",p);
        var wheel=ChildAt(switchBox,"Capstan",Vector3.zero);
        Vector3 Circle(int i,float r)=>P(r*Cos(i*PI/24),r*Sin(i*PI/24),0);
        for(int i=0;i<48;i++){
            Bar(Circle(i,.643f),Circle(i+1,.643f),.048f,brass,7);
            if(i%6==0)Bar(Vector3.zero,Circle(i,.64f),.033f,wood,6);
        }
        Bar(-Z*.19f,Z*.49f,.108f,bronze,14);
        Bar(Y*.64f,Y*.64f-Z*.25f,.044f,brass);
        Bar(Y*.64f-Z*.22f,Y*.64f-Z*.36f,.082f,redCord,12);
        Bar(Z*.17f,Z*.6f,.43f,gun,18);
        MillPart("Brake wheel",1,false,wheel);
        var hook=ChildAt(root,"Balance guides",Mill(-1,0,-8.11f));
        var bob=ChildAt(hook,"Stone",Y*7.4f);
        Bar(Vector3.zero,Y*1.46f,.411f,stone,16);
        foreach(float h in new[]{.08f,.36f,1.08f,1.39f})Bar(Y*(h-.05f),Y*(h+.05f),.453f,bronze,16);
        MillPart("Counterstone",1,false,bob);
        Block(Mill(-1,1.11f,-8.56f),1.84f,2.05f,1.33f,wood);
        foreach(int s in sides){
            float x=-1+.62f*s;
            Bar(Mill(x,.07f,-8.11f),Mill(x,16.45f,-8.11f),.078f,gun);
            Bar(p+X*.43f*s+Z*.38f,Mill(-1+s*.43f,13.12f,-9.4f),.031f,rope);
            for(int k=0;k<10;k++)Block(Mill(x,2.35f+.6f*k,-8.245f),.16f,.051f,.21f,cream);
        }
        Block(Mill(-1,16.23f,-8.78f),2.16f,.44f,2.42f,wood);
        Beam(Mill(-3.5f,16.42f,-8.75f),Mill(.06f,16.42f,-8.75f),.56f,.36f,wood);
        MillPart("Guide posts",1);
        var driver=ChildAt(root,"First pinion",Mill(-1,13.12f,-9.78f));
        var idler=ChildAt(root,"Idler",Mill(-1,15.62f,-9.78f));
        void Gear(Transform part,float depth,float r,int teeth,float delta){
            var center=Z*depth;
            Drum(center,center+Z*.22f,.18f,r*.32f,bronze,16);
            for(int i=0;i<teeth;i++){
                Vector3 V(float j)=>P(Cos((j+delta)*2*PI/teeth),Sin((j+delta)*2*PI/teeth),0);
                var a=center+Z*.11f;
                Beam(a+V(i)*r*.899f,a+V(i+1)*r*.899f,.21f,.114f*r+.068f,gun);
                Beam(a+V(i)*r*.88f,a+V(i)*(r+.064f),.19f,.111f,bronze);
                if(i%(teeth/6)==0)Beam(a,a+V(i)*(.91f*r),.14f,.093f,bronze);
            }
        }
        Bar(-Z*.21f,Z*1.84f,.137f,iron,16);
        Bar(Z*.24f,Z*.61f,.43f,bronze,16);Bar(Z*1.41f,Z*1.81f,.43f,bronze,16);
        Gear(driver,0,.5f,12,0);
        MillPart("Lifting pinion",1,false,driver);
        Bar(-Z*.86f,Z*.37f,.128f,iron,12);
        Gear(idler,0,2,48,.5f);Gear(idler,-.74f,.5f,12,0);
        MillPart("Reduction wheel",1,false,idler);
        // Local coordinates share the main pivot's Z axis.
        Gear(shaft,-4.52f,2,48,.5f-62f*48/360f);
        MillPart("Sector wheel",1,false,shaft);
        Bar(Mill(-1,1.91f,-8.11f),Mill(-1,13.12f,-8.11f),.037f,rope);
        foreach(float z in new[]{-8.37f,-10.79f}){
            Block(Mill(-1,14.85f,z),.26f,3.58f,.143f,wood);
            Block(Mill(-1,16.43f,z+.39f),.37f,.41f,1.44f,wood);
        }
        Block(Mill(-1,2.36f,-9.29f),1.72f,.39f,.135f,redCord);
        Lettering("DAYLIGHT",Mill(-1,2.36f,-9.367f),X,.257f,cream);
        MillPart("Blind brake case",1);
        var hit=switchBox.gameObject.AddComponent<BoxCollider>();hit.isTrigger=true;hit.size=P(1.47f,1.47f,.53f);
        var sound=switchBox.gameObject.AddComponent<AudioSource>();
        sound.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Cable strain.wav");
        if(!sound.clip)throw new Exception("Missing sound");
        sound.loop=true;sound.playOnAwake=false;sound.spatialBlend=1;sound.pitch=.81f;
        sound.minDistance=2;sound.maxDistance=21;sound.rolloffMode=AudioRolloffMode.Linear;
        var drive=UdonSharpUndo.AddComponent<KeelShade>(switchBox.gameObject);
        drive.pinion=driver;drive.idler=idler;drive.sail=shaft;drive.weight=bob;drive.wheel=wheel;drive.boards=millFloor;drive.tension=sound;
        UdonSharpEditorUtility.CopyProxyToUdon(drive);
        var udon=UdonSharpEditorUtility.GetBackingUdonBehaviour(drive);
        udon.proximity=2.67f;udon.interactText="Turn the daylight wheel";EditorUtility.SetDirty(udon);
        VisitMill("At the wheel",Mill(-6,.08f,-11.22f),Mill(-1,.08f,-11.22f),Mill(3,.08f,-11.22f));
    }
 }
}
