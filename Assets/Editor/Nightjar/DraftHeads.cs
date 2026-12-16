using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    Transform bowl,shaftDraft,driveDraft;
    Renderer flagsDraft;
    // One cylindrical bore per cowl. Two sides of the sheet, returned lips,
    // independent exterior bands, and a rectangular service port in the first.
    void Casing(int n){
        var b=ScoopHub(n);float r=radii[n];
        int seg=64;
        float[] xs={-147,-113,-36,42,105,139,144,153,158,162,167};
        Vector3 Wall(float x,int k,float pad=0)=>b+X*(x-170)+DialDir(k*PI/32)*(r+pad);
        for(int i=1;i<xs.Length;i++){
            float x=xs[i-1],u=xs[i];
            for(int k=0;k<seg;k++){
                if(n==0&&i==7&&k>=43&&k<51)continue;
                var a=Wall(x,k);var c=Wall(u,k);var d=Wall(u,k+1);var f=Wall(x,k+1);
                Face(a,c,d,f,k%4==0?wetTeal:seaCopper);
                Face(Wall(x,k,.57f),Wall(x,k+1,.57f),Wall(u,k+1,.57f),Wall(u,k,.57f),k%5==0?glaze:seaCopper);
                if(k%8==0&&!(n==0&&i==7))Beam(c,a,.29f,.29f,bronze);
            }
        }
        for(int x=-140;x<164;x+=28){
            Eyelet(b+X*(x-170),r+.83f,1.07f,.48f,gun,64);
            Eyelet(b+X*(x-169.54f),r+.73f,.88f,.18f,brass,64);
        }
        foreach(float x in new[]{-147,143,154,165})
            Eyelet(b+X*(x-170),r+1.13f,1.19f,.76f,bronze,64);
        if(n==0){
            foreach(int k in new[]{43,51})Beam(Wall(144,k),Wall(153,k),.71f,.72f,bronze);
        }
        DraftPart("Sleeve "+n,0);
    }
    // Circular pitch is shared at each contact. Phase is chosen so a tooth
    // meets the opposing gap at the start and after a full 44 degree sweep.
    void GearX(Vector3 pivot,float pitch,int count,float width,float start,Color c){
        float step=PI*2/count,depth=2*pitch/count;
        Eyelet(pivot,pitch-depth*.75f,Min(pitch*.27f,1.28f),width,c,Max(36,count));
        for(int k=0;k<count;k++){
            Vector3 Point(float a,int side,float rad)=>pivot+DialDir(start+(k+a)*step)*rad+side*X*width*.5f;
            Vector3[] Rack(int side)=>new[]{
                Point(-.32f,side,pitch-depth*.81f),Point(-.124f,side,pitch+depth*.69f),
                Point(.124f,side,pitch+depth*.69f),Point(.32f,side,pitch-depth*.81f)};
            var m=Rack(-1);var p=Rack(1);
            Join(m,p,c);Cap(m,c,false);Cap(p,c,true);
        }
    }
    void WindHeads(){
        for(int n=0;n<3;n++){
            Casing(n);
            float r=radii[n];var hub=ScoopHub(n);
            var housing=ChildAt(root,new[]{"Turning mouth","Storm exhaust","High intake"}[n],hub);
            housing.localRotation=Quaternion.AngleAxis(new[]{-22,105,-58}[n],X);
            if(n==0)bowl=housing;
            const int nr=72,ns=24;
            // Loft from a circular bearing to an oblique, bell-shaped mouth.
            float length=new[]{73,57,80}[n];
            float flare=new[]{22.4f,16.6f,25.8f}[n];
            Vector3 Skin(int i,int j,float pad=0){
                float t=i/(float)ns;float a=j*2*PI/nr;
                float expand=t*t*(.3f+.7f*t);
                float rad=r+expand*flare+pad;
                float forward=length*t+1.17f-18.4f*expand*Cos(a);
                return X*forward+Y*expand*(n==1?8:12)+DialDir(a)*rad;
            }
            for(int i=0;i<ns;i++)for(int j=0;j<nr;j++){
                var p=Skin(i,j);var q=Skin(i+1,j);
                var e=Skin(i+1,j+1);var f=Skin(i,j+1);
                Face(p,q,e,f,Color.Lerp(H("862D20"),redLead,(i+.34f)/ns));
                var tone=Color.Lerp(wetTeal,seaCopper,.41f+.29f*Sin(j*.79f+i*.33f)+.24f*Cos(j*.3f));
                Face(Skin(i,j,.52f),Skin(i,j+1,.52f),Skin(i+1,j+1,.52f),Skin(i+1,j,.52f),tone);
                if(j%6==0){
                    Beam(Skin(i,j,.55f),Skin(i+1,j,.55f),.29f,.31f,gun);
                    Beam(p,q,.117f,.162f,H("B14325"));
                }
                if(i%5==3){
                    Beam(Skin(i,j,.51f),Skin(i,j+1,.51f),.343f,.26f,bronze);
                    if(j%3==1)Bar(Skin(i,j,.48f),Skin(i,j,.82f),.162f,brass,6);
                }
                if(i==ns-1){
                    Face(q,Skin(ns,j,.52f),Skin(ns,j+1,.52f),e,bronze);
                    Bar(Skin(ns,j,.27f),Skin(ns,j+1,.27f),.536f,bellMetal,10);
                    Beam(Skin(ns-1,j,.39f),Skin(ns-1,j+1,.39f),.81f,.81f,seaCopper);
                }
            }
            Eyelet(Vector3.zero,r+.68f,.68f,6.15f,seaCopper,72);
            var g=DraftPart("Riveted scoop "+n,0,false,housing);
            // No mechanical surface enters the occupied walking volume. The
            // static inspection truss and railings carry all player collision.
            g.GetComponent<Renderer>().shadowCastingMode=n==0?UnityEngine.Rendering.ShadowCastingMode.Off:UnityEngine.Rendering.ShadowCastingMode.On;
            if(n==0){
                GearX(Vector3.zero,16.5f,96,2.46f,PI+22*Deg2Rad,bronze);
                Eyelet(Vector3.zero,13.53f,.88f,3.12f,gun,64);
                for(int j=0;j<24;j++){
                    var d=DialDir(j*PI/12);
                    Beam(d*13,d*15.83f,1.41f,.69f,seaBlack);
                    Bar(d*13.21f-X*1.79f,d*13.21f+X*1.72f,.18f,brass,8);
                }
                var wheel=DraftPart("Ninety six teeth",1,false,housing);
                wheel.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            foreach(float offset in new[]{-10f,-5.2f}){
                var a=hub+X*offset;
                Eyelet(a,r+2.04f,1.68f,2.51f,gun,64);
                Eyelet(a+X*1.29f,r+1.71f,1.18f,.271f,bronze,64);
                for(int k=0;k<16;k++){
                    var t=a+DialDir(k*PI/8)*(r+1.11f);
                    Bar(t-X*1.71f,t+X*1.65f,.234f,brass,6);
                }
            }
            for(int k=0;k<8;k++){
                var d=DialDir(k*PI/4);
                var a=hub-X*9+d*(r+1.18f);var b=hub-X*88+d*(r+16);
                // South service doorway occupies this sector of the first casing.
                if(n==0&&(k==5||k==6))continue;
                Beam(a,b,1.57f,1.18f,wetTeal);
                Beam(a-X*12+d*4,b,1.11f,.91f,bronze);
                Beam(a,a-X*12+d*4,1.02f,1.22f,gun);
            }
            DraftPart("Thrust block "+n,1);
        }
    }
 }
}
