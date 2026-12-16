using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const int rakeCount=36;
    const float drumR=2.32f;
    static Vector3 RakeFoot=>Wr(110,-38,-9);
    static Vector3 RakeHead=>Wr(110,-50,18);
    static Vector3 ScreenControl=>Wr(102,-27,-3.91f);
    static void SlatPose(float t,out Vector3 pos,out Quaternion rot){
        var d=RakeHead-RakeFoot;
        float length=d.magnitude,arc=PI*drumR,a=Atan2(d.z,d.y)*Rad2Deg;
        float s=Repeat(t,1)*2*(length+arc);
        bool back=s>=length+arc;
        if(back)s-=length+arc;
        float u=Max(0,(s-length)/drumR),sign=back?-1:1;
        float y=Min(s,length)+Sin(u)*drumR;
        var local=P(0,back?length-y:y,sign*Cos(u)*drumR);
        pos=RakeFoot+Quaternion.AngleAxis(a,X)*local;
        rot=Quaternion.AngleAxis(a-(back?180:0)-u*Rad2Deg,X);
    }
    void WrackRack(){
        var delta=RakeHead-RakeFoot;
        foreach(int s in sides){
            var a=RakeFoot+X*s*11.29f;
            var b=a+delta;
            Beam(a-Y*7,a,1.11f,1.21f,marine);
            Beam(a,b,.81f,.98f,bronze);
            Beam(b,P(b.x,-21,b.z-7),1.38f,1.37f,gun);
            for(int j=0;j<7;j++){
                var c=a+delta*j/7;
                var e=Vector3.Lerp(P(b.x,-21,b.z-7),b,j*.12f+.13f);
                Beam(c,e,.46f,.49f,marine);
                Bar(c-X*.71f,c+X*.71f,.53f,brass,12);
            }
            foreach(var p in new[]{a,b})Bar(p-X*1.11f,p+X*1.11f,1.16f,copper,16);
            var flange=b+X*s*1.64f;
            Bar(b,flange,.48f,bronze,12);
            Block(flange+Y*1.42f,1.04f,3.31f,2.24f,marine);
        }
        // The rake tips over into a recovery trough. One side returns directly to the sea.
        var fall=Wr(121,-54.06f,14);
        var chute=new[]{Wr(99,-54.06f,14.91f),fall,Wr(132,-46,11.18f),Wr(136,-21,6.2f),Wr(136,12,1.4f),Wr(134,24,-1.3f)};
        for(int i=1;i<chute.Length;i++){
            var a=chute[i-1];var b=chute[i];var u=Vector3.Cross(Y,(b-a)).normalized;
            Beam(a,b,3.15f,.47f,marine);
            foreach(int s in sides)Beam(a+u*s*1.5f+Y*.49f,b+u*s*1.5f+Y*.49f,.21f,1.37f,glaze);
            if(i>=2)Bar(P(a.x,-20,a.z),a,.66f,marine,10);
            Beam(a+Y*.37f,b+Y*.37f,2.87f,.13f,H("549D9C"));
        }
        WrackPart("Return flume",1,false);
        Transform Wheel(string label,Vector3 at){
            var axle=ChildAt(root,label,at);
            Bar(-X*11.91f,X*11.91f,.52f,gun,16);
            foreach(float x in new[]{-9.93f,-4.9f,0,4.9f,9.93f}){
                Eyelet(X*x,drumR-.11f,.29f,.41f,bronze,26);
                for(int j=0;j<10;j++){
                    float a=PI*j/5;
                    var tip=(Y*Cos(a)+Z*Sin(a))*(drumR-.18f);
                    Beam(X*x,X*x+tip,.28f,.28f,marine);
                }
            }
            if(label=="Crown drive"){
                // The great wheel projects above the inspection floor, clear of its west edge.
                var center=-X*24;
                Bar(-X*11.46f,center-X*2.63f,.69f,bronze,20);
                Bar(center-X*1.71f,center+X*1.71f,1.61f,glaze,16);
                foreach(int s in sides){
                    var rim=center+X*s*.72f;
                    Eyelet(rim,7.82f,.54f,.69f,marine,56);
                    Eyelet(rim,7.32f,.12f,.77f,brass,56);
                    Eyelet(rim,5.64f,.25f,.43f,bronze,48);
                    for(int k=0;k<12;k++){
                        float a=k*PI/6;
                        var d=Y*Cos(a)+Z*Sin(a);
                        Beam(rim+d*1.28f,rim+d*7.57f,.41f,.47f,bronze);
                        Bar(rim+d*6.92f-X*.36f,rim+d*6.92f+X*.36f,.255f,gun,9);
                    }
                }
                for(int k=0;k<60;k++){
                    float a=k*PI/30;
                    var d=Y*Cos(a)+Z*Sin(a);
                    Beam(center+d*7.61f,center+d*8.11f,1.74f,.37f,k%5==0?brass:iron);
                }
            }
            WrackPart(label,1,false,axle);return axle;
        }
        RackServices();
        var high=Wheel("Crown drive",RakeHead);var low=Wheel("Intake roller",RakeFoot);
        for(int j=0;j<=68;j++){
            var a=X*(j-34)*.299f;
            Beam(a-Y*.94f,a+Y*.94f,.058f,.105f,j%7==0?brass:gun);
        }
        Beam(-X*10.38f,X*10.38f,.183f,.198f,marine);
        foreach(int s in sides){
            var end=X*10.27f*s;
            Beam(end-Y*.97f,end+Y*.97f,.26f,.22f,bronze);
            Bar(end-X*.237f,end+X*.237f,.226f,gun,8);
            for(int j=0;j<5;j++){
                var pt=Y*(j-2)*.374f+end;
                Bar(pt-X*.148f,pt+X*.148f,.098f,brass,6);
            }
        }
        // Angled lip on each slat. Its edges follow the tangent of the chain around the wheels.
        Beam(P(-10,-.65f,0),P(10,-.65f,0),.24f,.15f,copper);
        Block(P(0,-.54f,.234f),20.2f,.093f,.51f,glaze);
        Block(P(0,-.41f,.461f),20.2f,.271f,.068f,marine);
        var slat=WorksMesh("North slatted bucket");
        var links=new Transform[rakeCount];
        for(int i=0;i<rakeCount;i++){
            SlatPose(i/(float)rakeCount,out var p,out var r);
            var g=Mount(root,slat,WrackMat(1),p);
            g.name="Rake "+i.ToString("00");
            g.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            links[i]=g.transform;links[i].rotation=r;
        }
        var control=ScreenControl;
        Block(control-Y*.61f,.81f,1.24f,1.08f,marine);
        Block(control-Y*.974f,1.04f,.273f,1.29f,bronze);
        Block(control-Y*.233f+Z*.55f,.77f,.31f,.057f,brass);
        Lettering("RAKE",control-Y*.236f+Z*.587f,-X,.143f,gun);
        Bar(control-X*.41f,control+X*.41f,.142f,gun,10);
        Beam(control-Y*.73f-Z*.49f,control-Y*.73f-Z*4.9f,.114f,.13f,gun);
        WrackPart("Clutch",1);
        var lever=ChildAt(root,"Rake lever",control);
        Bar(Vector3.zero,Y*.43f,.043f,brass,10);
        Bar(Y*.36f-X*.152f,Y*.36f+X*.152f,.089f,ox,12);
        WrackPart("Release bar",0,false,lever);
        var key=ChildAt(root,"Run rake",control+Y*.155f).gameObject;
        var box=key.AddComponent<BoxCollider>();box.isTrigger=true;box.size=P(.81f,.83f,.97f);
        var snd=ChildAt(root,"Chain",RakeHead-Y*15).gameObject.AddComponent<AudioSource>();
        snd.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Cable strain.wav");
        snd.loop=true;snd.playOnAwake=false;snd.rolloffMode=AudioRolloffMode.Linear;snd.spatialBlend=1;snd.minDistance=14;snd.maxDistance=73;
        var drive=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelRake>(key);
        drive.head=high;drive.foot=low;drive.slats=links;drive.handle=lever;drive.radius=drumR;drive.chain=snd;
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(drive);
        var udon=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(drive);udon.proximity=2.42f;udon.interactText="Cycle the screen";EditorUtility.SetDirty(udon);
        routes.Add(("Clutch release",new[]{Wr(105,-22),Wr(102,-25.7f),Wr(100,-26),Wr(100,-30)}));
        Loop("Fish flume","Runoff",Wr(135,19,2),4,46,.39f,.82f);
    }
 }
}
