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

    static readonly Color wsRust=H("AB3D24"),wsSilk=H("F0D7A0"),wsBlack=H("1B3036"),wsNavy=H("25446A"),wsGold=H("CD8B3A"),wsRed=H("CD5529"),wsLine=H("55423B"),wsPlank=H("AD8761");
    static readonly string[] wsStops={"Lofting floor","Wire house","The recording room"};
    Mesh WsMesh(string label){
        ByTag(2);var mesh=WorksMesh("Weather "+label);
        mesh.SetUVs(0,byUv);byUv.Clear();EditorUtility.SetDirty(mesh);return mesh;
    }
    GameObject WsLayer(string label,Action<bool> draw,bool solid=false,float range=100){
        draw(false);var high=WsMesh(label);
        draw(true);var low=WsMesh(label+" far");
        if(ReachCount(low)>=ReachCount(high)||ReachCount(low)==0)throw new Exception(label+" mesh detail");
        var obj=Mount(root,high,byCoat,Vector3.zero,solid);
        var group=AddDistant(obj.GetComponent<MeshFilter>(),low);
        group.RecalculateBounds();var levels=group.GetLODs();
        levels[0].screenRelativeTransitionHeight=Min(.85f,group.size/(1.7f*(range+high.bounds.extents.magnitude)));
        group.SetLODs(levels);return obj;
    }
    static Material WsSilk(){
        var shader=Shader.Find("Nightjar/Weather");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Weather shader");
        string path=WsDir+"/Sun through silk.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        mat.shader=shader;var src=AssetDatabase.LoadAssetAtPath<Material>(ByDir+"/Chart brass.mat");
        foreach(var id in new[]{"_MainTex","_Bronze","_Stone","_Salt"})mat.SetTexture(id,src.GetTexture(id));
        EditorUtility.SetDirty(mat);return mat;
    }
    void WsRim(Vector3 centre,Vector3 axis,Vector3 up,float r,float w,float deep,Color col,int count){
        var x=Vector3.Cross(axis,up).normalized;
        Vector3 At(int i)=>centre+r*(up*Cos(PI*2*i/count)+x*Sin(PI*2*i/count));
        for(int i=0;i<count;i++){
            var a=At(i);var b=At(i+1);var dir=(b-a).normalized;
            var front=axis*deep*.5f;var radial=Vector3.Cross(dir,axis).normalized*w*.5f;
            Join(Rect(a,front,radial),Rect(b,front,radial),col);
        }
    }


    // Span, chord and up form a local frame. Both cells remain open along the chord.
    void WsRay(Vector3 p,Vector3 span,Vector3 chord,float r,int id,bool far,bool frame=false){
        var up=Vector3.Cross(chord,span).normalized;
        int panels=far?12:24,depth=far?3:8;
        var accent=id%3==0?wsRed:id%3==1?wsNavy:H("207679");
        var trim=id%3==1?wsRust:wsNavy;
        Vector3 V(float x,float t,float level){
            float a=Abs(x),u=Clamp01((a-.25f)/.75f);
            float hem=Abs(Sin(x*PI*12));
            float sweep=.398f*u+.064f*Sin(u*2*PI);
            float length=(.63f-.1f*a)*(1-.964f*Pow(u,1.54f));
            float tail=.052f*hem*t*t*t*(1-u);
            float y=.062f*Cos(x*PI*1.74f)+.146f*u*u+
                .041f*Sin(t*PI)+level*.248f+.018f*hem*Sin(PI*t)*(1-u);
            return p+r*(span*x+chord*(sweep+(t-.4f)*length-tail)+up*y);
        }
        void Spar(Vector3 a,Vector3 b,float size,Color col){
            if((a-b).sqrMagnitude>.000001f)Bar(a,b,size*r,col,far?4:6);
        }
        foreach(int row in new[]{0,1,-1}){
            int extent=row==0?panels:panels/4;
            int steps=far?1:2;
            for(int j=-extent;j<extent;j++){
                float a=(float)j/panels,b=(j+1f)/panels;
                int band=FloorToInt(Abs((a+b)*.5f)*12);
                for(int k=0;k<depth;k++){
                    float t=(float)k/depth,u=(k+1f)/depth;
                    if(!frame||j<0||row==1){
                        Color col=band==3||band==4?accent:band==5||band==9?trim:wsSilk;
                        if(row==0&&k==0)col=band<2?wsSilk:accent;
                        if(row==0&&k==depth-2&&band>=3)col=band==5?wsSilk:trim;
                        if(row!=0&&k==depth-1)col=accent;
                        Face(V(a,t,row),V(b,t,row),V(b,u,row),V(a,u,row),Shade(col,1-.045f*(j&1)));
                        ByTag(7);
                        if(!far&&!frame){
                            float W(float x,float y)=>.009f*r*Abs(Sin(12*PI*x))*Sin(PI*y);
                            int n=byUv.Count;
                            byUv[n-4]=new Vector2(W(a,t),t);byUv[n-3]=new Vector2(W(b,t),t);
                            byUv[n-2]=new Vector2(W(b,u),u);byUv[n-1]=new Vector2(W(a,u),u);
                        }
                    }
                }
            }
            ByTag(7);
            for(int j=-extent;j<extent;j++){
                float a=(float)j/panels,b=(j+1f)/panels;
                Spar(V(a,0,row),V(b,0,row),far?.008f:.0047f,wsRust);
                if(far)continue;
                Spar(V(a,1,row),V(b,1,row),.0029f,wsLine);
                if(j%steps!=0)continue;
                for(int k=0;k<4;k++)Spar(V(a,k*.25f,row),V(a,(k+1)*.25f,row),.0038f,wsGold);
            }
            ByTag(2);
        }
        foreach(int side in sides){
            float a=side*.25f;
            for(int k=0;k<depth;k++){
                float t=k/(float)depth,u=(k+1f)/depth;
                if(!frame||side<0)
                    Face(V(a,t,-1),V(a,u,-1),V(a,u,1),V(a,t,1),k<depth/2?accent:trim);
            }
            ByTag(7);
            foreach(int t in new[]{0,1}){
                Spar(V(a,t,-1),V(a,t,1),.0065f,wsLine);
                Spar(V(a,t,1),V(side*.667f,t,0),.0029f,wsGold);
                if(far)continue;
                Spar(V(a,t,-1),V(side*.75f,t,0),.0023f,wsGold);
                Spar(V(a,t,-1),V(-a,t,0),.0019f,wsLine);
                Spar(V(a,t,0),V(-a,t,1),.0019f,wsLine);
            }
            Spar(V(a,0,-1),V(a,1,-1),.004f,wsLine);
            Spar(V(a,0,1),V(a,1,1),.004f,wsLine);
        }
    }


    static readonly int[] wsZ={-323,-184,-41};
    static float WsOuter(int j)=>j==0?34:j==1?42:28;
    static float WsHalf(int j)=>j==0?12:j==1?16:9;
    static Vector3 WsP(int j,float x,float z=0,float h=0){
        var a=WsBed(wsZ[j]+z,-9.48f,.045f);
        var b=WsBed(wsZ[j],-9.48f,.045f)+Z*z;
        return Vector3.Lerp(a,b,Clamp01(x/9))+Y*h-X*x;
    }
    void WsWalk(int j,bool far){
        float d=WsOuter(j),w=WsHalf(j);
        Vector3 A(float x,float z,float h=0)=>WsP(j,x,z,h);
        void Deck(float a,float b,float width){
            int m=far?4:CeilToInt((b-a)/.338f);
            for(int k=0;k<m;k++){
                float u=Lerp(a,b,k/(float)m),v=Lerp(a,b,(k+1f)/m);
                var p=A(u,-width,.024f);var q=A(u,width,.024f);
                var r=A(v,width,.024f);var s=A(v,-width,.024f);
                ByTag(2);
                Face(p,s,r,q,Shade(wsPlank,.887f+.082f*Sin(k*3.88f)));
                ByTag(1,p,Z,-X);
                if(!far){
                    Face(p-Y*.087f,p,q,q-Y*.087f,byDark);
                    Face(p,p-X*.006f,q-X*.006f,q,byDark);
                }
            }
            foreach(int side in sides){
                Beam(A(a,width*side,-.265f),A(b,width*side,-.265f),.17f,.52f,wsRust);
                Beam(A(a,width*side,-.065f),A(b,width*side,-.065f),.25f,.084f,wsGold);
            }
        }
        Deck(0,9,2.26f);Deck(9,d,w);
        foreach(int s in sides){
            Beam(A(9,w*s,-.304f),A(9,2.26f*s,-.304f),.28f,.62f,wsRust);
            if(j==1)Beam(A(d,w*s,-.304f),A(d,3.05f*s,-.304f),.28f,.62f,wsRust);
        }
        Beam(A(d,-w,-.302f),A(d,w,-.302f),.38f,.62f,wsRust);
        for(int t=-1;t<=1;t++){
            float z=(w-1)*t;
            var a=A(d,z,-.89f);var b=WsBed(wsZ[j]+z,-8,-21);var c=WsBed(wsZ[j]+z,-8,-1);
            var mid=Vector3.Lerp(a,b,.63f);
            Beam(a,A(9,z,-.89f),.976f,1.31f,wsRust);
            Beam(a,b,.72f,.976f,wsRust);
            Beam(b,c,.852f,1.11f,wsBlack);
            Beam(A(9,z,-.89f),mid,.52f,.63f,wsRust);
            if((A(9,z,-.89f)-c).y>-.4f)Beam(A(9,z,-.89f),c,.73f,.95f,wsRust);else Beam(A(9,z,-.89f),b,.73f,.95f,wsRust);
            Beam(mid,A(d-9,z,-.89f),.53f,.51f,wsGold);
            if(!far){
                Beam(a+Y*.509f,A(9,z,-.386f),1.06f,.159f,wsRed);
                Beam(mid,c,.45f,.53f,wsRust);
                for(int k=0;k<8;k++){
                    var x=Lerp(9,d,(k+.5f)/8);
                    Beam(A(x,z,-.308f),A(x,z,-1.54f),1.026f,.117f,wsBlack);
                }
            }
        }
        for(int k=0;k<=8;k++){
            var x=Lerp(9,d,k/8f);
            Beam(A(x,-w,-.284f),A(x,w,-.284f),.21f,.461f,byInk);
        }
        if(j==1){
            for(int i=0;i<20;i++){
                Vector3 B(int k)=>A(d+3.1f*Sin(k*PI/20),3.1f*Cos(k*PI/20));
                Face(A(d,0),B(i),B(i+1),A(d,0),wsPlank);ByTag(5);
                Beam(B(i)-Y*.214f,B(i+1)-Y*.214f,.208f,.47f,wsGold);
                if(i%4==0)Beam(B(i)-Y*.25f,A(d-2,0,-1.48f),.184f,.23f,wsBlack);
            }
        }
    }
    void WsFloor(int j){
        float d=WsOuter(j),w=WsHalf(j);
        Vector3 A(float x,float z)=>WsP(j,x,z);
        for(int k=0;k<12;k++){
            float u=.75f*k,v=u+.75f;
            Face(A(u,-2.26f),A(v,-2.26f),A(v,2.26f),A(u,2.26f),byDark);
        }
        Face(A(9,-w),A(d,-w),A(d,w),A(9,w),byDark);
        if(j==1)for(int k=0;k<20;k++){
            Vector3 B(int i)=>A(d+3.1f*Sin(i*PI/20),3.1f*Cos(i*PI/20));
            Face(A(d,0),B(k+1),B(k),A(d,0),wsPlank);
        }
        var go=Mount(root,WsMesh(wsStops[j]+" ground"),byCoat,Vector3.zero,true);
        go.GetComponent<MeshRenderer>().enabled=false;
    }


    void WsGuard(Vector3 a,Vector3 b,bool far,bool stripe=false,bool end=true){
        int count=Max(1,CeilToInt(Vector3.Distance(a,b)/2.316f));
        for(int j=0;j<=(end?count:count-1);j++){
            var p=Vector3.Lerp(a,b,j/(float)count);
            if(far){
                if(j%2==0||j==count)Bar(p,p+Y*1.052f,.062f,wsBlack,4);
                continue;
            }
            Bar(p-Y*.148f,p+Y*1.105f,.056f,stripe?wsRust:wsBlack,8);
            if(stripe)for(int k=0;k<3;k++)Bar(p+Y*(.225f+.268f*k),p+Y*(.346f+.268f*k),.059f,wsSilk,8);
            Bar(p-Y*.09f,p+Y*.175f,.091f,byInk,8);
            Bar(p+Y*1.023f,p+Y*1.124f,.091f,wsGold,8);
            Drum(p+Y*1.124f,p+Y*1.164f,.086f,.032f,wsGold,8);
        }
        Beam(a+Y*1.064f,b+Y*1.064f,.085f,.083f,wsGold);
        Beam(a+Y*.497f,b+Y*.497f,.043f,.048f,wsBlack);
        if(!far)Beam(a+Y*.215f,b+Y*.215f,.036f,.037f,bronze);
    }
    void WsGuards(int j,bool far){
        float w=WsHalf(j)-.089f,d=WsOuter(j)-.083f;
        Vector3 A(float x,float z)=>WsP(j,x,z);
        foreach(int sign in sides){
            WsGuard(A(1.34f,2.174f*sign),A(9.08f,2.174f*sign),far,true,false);
            WsGuard(A(9.08f,2.174f*sign),A(9.08f,w*sign),far,false,false);
            WsGuard(A(9.08f,w*sign),A(d,w*sign),far,true,false);
            WsGuard(A(d,w*sign),A(d,(j==1?3.061f:0)*sign),far,false,j!=1&&sign>0);
        }
        if(j==1)for(int k=0;k<10;k++){
            Vector3 End(int m)=>A(d+3.07f*Sin(PI*m/10),3.061f*Cos(PI*m/10));
            WsGuard(End(k),End(k+1),far,true);
        }
    }
    void WsRails(){
        int[] edge={-404,-326,-320,-187,-181,-44,-38,18};
        for(int i=0;i<edge.Length;i+=2){
            int a=edge[i],b=edge[i+1];
            WsLayer("Rail "+i,far=>{
                for(int k=a;k<b;k+=12){
                    var l=WsBed(k,-10.77f,.022f);var r=WsBed(Min(k+12,b),-10.77f,.022f);
                    WsGuard(l,r,far,k==a||k+12>=b,k+12>=b);
                }
            },true,65);
        }
    }


    void WsReel(Vector3 o,float scale,bool far,bool wound){
        Vector3 A(float x,float y,float z)=>o+P(-x,y,z)*scale;
        var c=A(0,1.77f,0);float r=scale*1.21f;
        int n=far?12:32;
        Bar(c-Z*scale*.729f,c+Z*scale*.729f,scale*.783f,wound?wsBlack:wsRust,n);
        if(!far&&wound)for(int k=0;k<27;k++){
            var f=c+Z*scale*(k-13)*.051f;
            Drum(f-Z*.023f*scale,f+Z*.024f*scale,scale*.831f,scale*.801f,k%4==0?bronze:gun,n,false);
        }
        foreach(int sign in sides){
            var a=c+Z*sign*scale*.784f;
            WsRim(a,Z,Y,r,.144f*scale,.139f*scale,wsRust,n);
            if(!far){
                WsRim(a+Z*sign*.075f*scale,Z,Y,r*1.03f,.032f*scale,.038f*scale,wsGold,n);
                WsRim(a,Z,Y,r*.67f,.14f*scale,.178f*scale,wsRust,n);
            }
            for(int k=0;k<12;k++){
                var dir=Cos(PI*k/6)*X+Sin(PI*k/6)*Y;
                Beam(a,a+r*dir,.096f*scale,.12f*scale,wsRust);
                var cap=a+dir*r*.968f+sign*Z*scale*.077f;
                if(!far)Bar(cap,cap+Z*sign*.032f*scale,.039f*scale,wsGold,6);
            }
            var hub=a+Z*sign*.34f*scale;
            Bar(a-Z*sign*scale*.13f,hub+sign*Z*.244f*scale,.251f*scale,wsGold,n);
            Bar(hub+sign*Z*.24f*scale,hub+sign*Z*.285f*scale,.158f*scale,wsBlack,n);
            Beam(A(-1.73f,.14f,sign*1.13f),A(1.73f,.14f,sign*1.13f),.51f*scale,.224f*scale,wsBlack);
            for(int k=0;k<2;k++){
                var foot=A(k==0?1.37f:-1.37f,.245f,sign*1.13f);
                Beam(foot,hub,.26f*scale,.268f*scale,wsGold);
                if(far)continue;
                Bar(foot,foot+Y*.21f*scale,.221f*scale,bronze,9);
                for(int j=1;j<6;j++){
                    var stud=Vector3.Lerp(foot,hub,j/6f)+Z*sign*.135f*scale;
                    Bar(stud,stud+Z*sign*.084f*scale,.054f*scale,wsBlack,6);
                }
            }
            int steps=far?7:19;
            for(int k=0;k<steps;k++){
                Vector3 Foot(int j)=>A(1.18f*Cos(PI*j/steps),.214f+.968f*Sin(PI*j/steps),sign*1.13f);
                Beam(Foot(k),Foot(k+1),.23f*scale,.184f*scale,wsGold);
            }
        }
    }
    void WsLogger(Vector3 centre,bool far){
        var p=centre;
        ByOak(p-X*1.41f,p+X*1.41f,1.182f,.121f,wsPlank);
        foreach(int a in sides)foreach(int b in sides){
            var foot=p+P(a*1.19f,-.048f,b*.442f);
            Beam(foot,foot-Y*.865f,.113f,.12f,byDark);
        }
        p+=Y*.09f;
        Beam(p-X*.859f,p+X*.859f,.837f,.086f,wsBlack);
        var spool=p+Y*.449f;
        Bar(spool-X*.625f,spool+X*.625f,.306f,wsSilk,far?12:36);
        foreach(int side in sides){
            var u=spool+X*side*.624f;
            Bar(u,u+side*X*.053f,.346f,wsGold,far?10:24);
            Bar(u+side*X*.05f,u+side*X*.218f,.09f,bronze,12);
            foreach(int k in sides){
                var leg=p+P(side*.733f,0,k*.328f);
                Bar(leg,leg+Y*.861f,.043f,wsGold,8);
                if(!far)Bar(leg+Y*.742f,leg+Y*.813f,.064f,wsBlack,8);
            }
            Beam(p+P(side*.733f,.806f,-.33f),p+P(side*.733f,.806f,.33f),.088f,.046f,wsGold);
        }
        if(far)return;
        foreach(int k in sides)Bar(p+P(-.74f,.808f,k*.326f),p+P(.74f,.808f,k*.326f),.026f,bronze,8);
        for(int k=-10;k<=10;k++)WsRim(spool+X*k*.059f,X,Y,.3066f,.0018f,.0026f,H("B6845D"),36);
        for(int k=0;k<30;k++){
            float a=k*PI/15;
            var u=spool+.307f*(Y*Cos(a)+Z*Sin(a));
            Beam(u-X*.62f,u+X*.62f,.0027f,.0021f,byDark);
        }
        for(int k=0;k<95;k++){
            Vector3 Ink(int j){float a=Sin(.26f*j)*.32f+Cos(.173f*j)*.21f+.079f*Sin(j*1.18f)+.014f*j-.72f;
                return spool+.311f*(Y*Sin(a)-Z*Cos(a))+X*(j-47)*.0125f;}
            Bar(Ink(k),Ink(k+1),.0053f,wsNavy,5);
            var a=Ink(k)-spool;var b=Ink(k+1)-spool;
            Bar(spool+P(a.x,a.y,-a.z),spool+P(b.x,b.y,-b.z),.0053f,wsNavy,5);
        }
        var mug=centre+X*1.083f+Y*.064f;
        Drum(mug,mug+Y*.178f,.073f,.085f,cream,16);
        Bar(mug+Y*.178f,mug+Y*.186f,.069f,wsBlack,14);
        for(int i=-2;i<=2;i++)Bar(mug+Y*.164f,mug+P(.039f*i,.349f,-.025f*i),.011f,i%2==0?wsRust:wsGold,7);
    }


    static readonly Vector3[] wsKnots={new Vector3(-13,18,5),new Vector3(-33,64,49),new Vector3(-54,125,131),new Vector3(-80,193,251),new Vector3(-107,249,398)};
    static readonly float[] wsRadii={16.5f,24,21,29,25};
    static Vector3 WsLead()=>WsP(1,36.8f,7.4f,5.84f);
    static Vector3 WsJunction(int i)=>i<0?WsLead():WsLead()+wsKnots[i];
    static Vector3 WsWingCentre(int i)=>WsJunction(i)+wsRadii[i]*(i==4?P(-.38f,1.21f,.83f):i==0?P(-1.32f,1.01f,-.26f):P(-1.39f,1.08f,.075f));
    static Vector3 WsWire(int i,float t)=>Vector3.Lerp(WsJunction(i-1),WsJunction(i),t)-Y*((.52f+i*.39f)*4*t*(1-t));
    void WsFlight(int i,bool far){
        float r=wsRadii[i];
        var p=WsWingCentre(i);
        var across=Quaternion.AngleAxis(new[]{-68,-44,-34,-22,-13}[i],Y)*X;
        var axis=(Vector3.Cross(across,Y)-Y*(.045f+.035f*i)).normalized;
        across=Quaternion.AngleAxis(new[]{-6,10,-8,9,3}[i],axis)*across;
        var up=Vector3.Cross(axis,across).normalized;
        WsRay(p,across,axis,r,i,far);
        int n=far?5:16;
        for(int k=0;k<n;k++)Bar(WsWire(i,k/(float)n),WsWire(i,(k+1f)/n),far?.098f:.043f,wsBlack,far?4:6);
        var touch=WsJunction(i);
        var equaliser=Vector3.Lerp(touch,p,.633f);
        Bar(touch,equaliser,far?.084f:.046f,wsLine,6);
        Bar(touch-Y*.15f,touch+Y*.181f,.18f,wsGold,8);
        foreach(int s in sides)foreach(float t in new[]{0f,1f}){
            var point=p+r*(across*(s*.25f)+axis*((t-.4f)*.605f)+up*(.062f*Cos(.25f*1.74f*PI)-.248f));
            Bar(equaliser,point,far?.069f:.029f,wsLine,5);
            if(!far)Bar(point,Vector3.Lerp(point,equaliser,.081f),.066f,wsRust,6);
        }
        if(i!=0&&i!=3)return;
        // Suspended instrument package below the load junction.
        var q=touch-Y*2.19f;
        foreach(int k in sides){
            Bar(touch,q+X*.573f*k,.028f,wsLine,5);
            Beam(q-X*.624f+Z*.29f*k,q+X*.624f+Z*.29f*k,.093f,.092f,wsGold);
        }
        Bar(q-X*.49f-Y*.321f,q+X*.49f-Y*.321f,.34f,wsSilk,12);
        foreach(int k in sides){
            var side=q+X*(k*.55f);
            Bar(side-X*.069f-Y*.32f,side+X*.069f-Y*.32f,.388f,wsRust,12);
        }
    }
    void WsWinch(bool far){
        Vector3 A(float x,float z,float h=0)=>WsP(1,x,z,h);
        WsReel(A(32,7.4f),1.44f,far,true);
        WsReel(A(32,12.13f),1.13f,far,false);
        var q=WsLead();
        int n=far?6:18;
        foreach(int side in sides){
            Vector3 Arm(int k){
                float t=k/(float)n;
                return A(33.86f+2.94f*(1-Cos(t*PI*.5f)),7.4f+side*(.447f+1.31f*(1-t)),.16f+5.68f*Sin(t*PI*.5f));
            }
            var foot=Arm(0);
            Bar(foot-Y*.16f,foot+Y*.26f,.38f,wsBlack,12);
            for(int k=0;k<n;k++){
                Beam(Arm(k),Arm(k+1),.326f,.354f,wsRust);
                if(k%3==0&&!far){
                    var dir=(Arm(k+1)-Arm(k)).normalized;
                    Beam(Arm(k)-dir*.089f,Arm(k)+dir*.089f,.404f,.429f,wsGold);
                    Bar(Arm(k)-Z*.234f,Arm(k)+Z*.234f,.062f,wsBlack,6);
                }
            }
            Bar(Arm(0)+Y*.38f,Arm(n/2),.083f,wsGold,8);
            Bar(q+Z*side*.298f,q+Z*side*.416f,.463f,wsGold,far?9:24);
        }
        Bar(q-Z*.622f,q+Z*.622f,.179f,wsBlack,14);
        Bar(q-Z*.306f,q+Z*.306f,.297f,cream,far?10:23);
        Bar(A(31.38f,7.4f,3.55f),q+X*.166f+Y*.231f,.047f,wsLine);
        Bar(q+X*.166f+Y*.231f,q,.05f,wsLine);
        // Gearing at the free end of the spare reel.
        if(far)return;
        var gear=A(32,13.63f,2.05f);
        Bar(gear-Z*.12f,gear+Z*.145f,.694f,bronze,32);
        for(int i=0;i<36;i++){
            float a=i*PI/18;var d=Cos(a)*X+Sin(a)*Y;
            Beam(gear+d*.634f,gear+d*.762f,.073f,.201f,wsGold);
        }
        var handle=gear+Z*.45f;
        Bar(gear,handle,.115f,wsBlack,12);
        Beam(handle,handle-X*.481f,.085f,.106f,wsGold);
        Bar(handle-X*.481f,handle-X*.481f+Z*.299f,.059f,byDark,10);
    }


    void WsShed(int j,bool far){
        // The ribs spring from the ends of cast feet and curl inward over the work floor.
        float start=j==0?12:14,len=j==0?17:j==1?21:10;
        float z0=j==0?-2:j==1?-8.82f:3.96f;
        float r=j==0?6.85f:j==1?5.05f:3.46f;
        int bays=j==0?4:j==1?5:3;
        int pieces=far?8:18;
        Vector3 At(float x,float z,float h)=>WsP(j,start+x,z0+z,h);
        Vector3 Arc(float x,float a,float d=0)=>At(x,(r+d)*Cos(a),3.81f+(.516f*r+d)*Sin(a));
        for(int k=0;k<=bays;k++){
            float x=len*k/bays;
            foreach(int side in sides){
                var foot=At(x,side*(r-.27f),0);
                Beam(foot,foot+Y*3.89f,.311f,.318f,byDark);
                Bar(foot,foot+Y*.423f,.237f,wsBlack,8);
                Beam(foot+Y*2.62f,Arc(x,side>0?.67f:PI-.67f,-.16f),.23f,.23f,byDark);
                if(far)continue;
                Bar(foot+Y*.383f,foot+Y*.484f,.252f,wsGold,8);
                foreach(int t in sides){
                    if(k==0&&t<0||k==bays&&t>0)continue;
                    for(int m=0;m<6;m++){
                        Vector3 Bracket(int b){
                            float y=b*PI/12;
                            return foot-X*t*(1.286f*(1-Cos(y)))+Y*(2.393f+1.36f*Sin(y));
                        }
                        Beam(Bracket(m),Bracket(m+1),.179f,.208f,byDark);
                        if(m%2==1)Bar(Bracket(m)-Z*.104f,Bracket(m)+Z*.104f,.056f,wsGold,7);
                    }
                }
            }
            for(int m=0;m<pieces;m++){
                float a=m*PI/pieces,b=(m+1)*PI/pieces;
                Beam(Arc(x,a),Arc(x,b),.183f,.245f,byDark);
                if(k==bays)continue;
                var dx=len/bays;
                var coat=j==0?wsRust:j==1?wsNavy:wsSilk;
                var col=m%5==0?wsGold:coat;
                if(j==0&&k==2&&a>1.12f&&a<2.05f)continue;
                Face(Arc(x,a,.129f),Arc(x,b,.129f),Arc(x+dx,b,.129f),Arc(x+dx,a,.129f),Shade(col,1-.07f*(k%2)));
                if(!far){
                    Beam(Arc(x,a,.165f),Arc(x,b,.165f),.121f,.136f,bronze);
                    if(m%3==0)Beam(Arc(x,a,-.162f),Arc(x+dx,a,-.162f),.11f,.154f,byDark);
                }
            }
            if(k>0&&k<bays&&!far){
                var p=Arc(x,PI*.5f,-.22f);
                Bar(p,p-Y*.916f,.022f,wsBlack);
                p-=Y*.916f;
                Drum(p,p-Y*.196f,.134f,.384f,wsGold,14);
                ByTag(2);Bar(p-Y*.551f,p-Y*.203f,.177f,wsSilk,10);ByTag(6);
                Bar(p-Y*.613f,p-Y*.556f,.202f,wsBlack,12);
                for(int n=0;n<6;n++){
                    var d=(X*Cos(n*PI/3)+Z*Sin(n*PI/3))*.184f;
                    Bar(p+d-Y*.59f,p+d-Y*.162f,.012f,bronze,5);
                }
            }
        }
        foreach(int side in sides){
            Beam(At(-.23f,side*r,3.794f),At(len+.23f,side*r,3.794f),.245f,.275f,wsRust);
            if(far)continue;
            for(int k=0;k<bays;k++){
                float t=(k+.5f)*len/bays;
                var p=At(t,side*r,3.716f);var dx=X*(len/bays*.46f);
                if(j==2||side==-1&&k%2==0){
                    float drop=j==2?1.62f:2.53f;
                    var q=p-Y*drop+Z*.124f*side;
                    Face(p-dx,p+dx,q+dx,q-dx,k%2==0?wsSilk:wsRed);
                    Bar(q-dx,q+dx,.048f,wsBlack,8);
                }
            }
        }
        if(j==0||j==1){
            // Spare sailcloth, a partially dressed frame and the building cradles.
            var p=At(.52f,-r+1.34f,0);
            foreach(int k in sides){
                var c=p+X*(k-1)*1.94f;
                Beam(c,c+Y*3.05f,.167f,.178f,wsBlack);
                Beam(c-Z*.636f+Y*.123f,c+Z*.636f+Y*.123f,.23f,.24f,wsBlack);
            }
            for(int i=0;i<5;i++){
                var c=p+Y*(.423f+i*.534f);
                Bar(c+X*.12f,c-X*4.03f,.065f,wsGold,far?5:10);
                Bar(c-X*.19f,c-X*(3.63f-.182f*(i%3)),.219f,i%3==0?wsSilk:i%3==1?wsNavy:wsRed,far?7:18);
                if(!far)for(int t=0;t<2;t++){
                    var b=c-X*(.56f+t*1.83f);
                    Bar(b,b-X*.059f,.229f,byDark,12);
                }
            }
            var o=At(len*.56f,0,0);
            float half=j==0?5.31f:3.87f;
            // Chord points toward the uphill door, the span runs along the shed.
            ByTag(2);WsRay(o+Y*(1.53f+half*.25f),X,Z,half,j,far,true);
            foreach(int s in sides){
                var top=o+X*(s*half*.25f)+Y*(1.527f+.012f*half);
                ByOak(top-Z*half*.29f,top+Z*half*.38f,.209f,.156f,byDark);
                foreach(int k in sides){
                    var a=top+Z*k*.796f;
                    foreach(int v in sides)Beam(a+X*v*.573f-Y*top.y+Y*o.y,a,.125f,.126f,byDark);
                    Beam(a-X*.45f-Y*.96f,a+X*.45f-Y*.96f,.084f,.108f,wsGold);
                }
            }
        }
    }


    void WsWork(int j,bool far){
        Vector3 A(float x,float z,float h=0)=>WsP(j,x,z,h);
        if(j==1)WsWinch(far);
        // At the loft the rib jigs match the curve over the shop door.
        if(j==0){
            for(int t=0;t<2;t++){
                float x=15+12*t;
                var a=A(x,8.69f,.891f);
                ByOak(a-X*3.21f,a+X*3.21f,1.4f,.145f,wsPlank);
                foreach(int s in sides)foreach(int d in sides){
                    var c=a+X*s*2.62f+Z*d*.498f;
                    Beam(c,c-Y*.89f,.136f,.161f,byDark);
                }
                if(far)continue;
                for(int k=0;k<6;k++){
                    Vector3 Rib(int i)=>a+P(i*.429f-2.57f,.116f+k*.066f,.458f*Cos(i*PI/6));
                    for(int h=0;h<12;h++)Beam(Rib(h),Rib(h+1),.093f,.065f,k%2==0?byDark:wsPlank);
                }
                for(int v=0;v<13;v++){
                    var b=a+X*(v*.429f-2.57f)+Z*(.458f*Cos(v*PI/6)+.081f*(v%2==0?1:-1));
                    Bar(b,b+Y*.534f,.029f,wsBlack,7);
                    Bar(b+Y*.511f,b+Y*.567f,.055f,wsGold,8);
                }
            }
        }else{
            float z=j==1?5.14f:3.99f;
            float x=j==1?15.75f:18;
            WsLogger(A(x,z,.889f),far);
            if(j==2){
                for(int k=0;k<3;k++){
                    var a=A(21.04f-k*2.68f,6.77f);
                    foreach(int s in sides){
                        Beam(a+X*1.21f*s,a+X*1.21f*s+Y*2.77f,.105f,.164f,byDark);
                    }
                    int n=far?2:6;
                    for(int t=0;t<=n;t++){
                        var p=a+Y*(.208f+t*2.46f/n);
                        Beam(p-X*1.24f,p+X*1.24f,.671f,.068f,wsPlank);
                        if(far||t==n)continue;
                        for(int m=0;m<7;m++){
                            var u=p+X*(m-3)*.321f+Y*.199f;
                            Bar(u-Z*.294f,u+Z*.27f,.145f,(m+t+k)%4==1?wsNavy:wsSilk,9);
                            Bar(u-Z*.305f,u-Z*.29f,.047f,wsLine,7);
                        }
                    }
                }
                var mast=A(23.7f,-6.41f);
                Drum(mast,mast+Y*18,.237f,.092f,byDark,11);
                Bar(mast,mast+Y*.81f,.33f,wsBlack,10);
                foreach(int s in sides){
                    Bar(mast+Y*13.9f,mast+Y*16.1f+X*s*3.43f,.038f,wsBlack,6);
                    Bar(mast+Y*11,mast+Z*s*2.18f,.026f,wsLine,5);
                    Bar(mast+Y*16.1f+X*s*3.43f,mast+X*s*.52f,.024f,wsLine,5);
                }
                Bar(mast+Y*16.1f-X*3.51f,mast+Y*16.1f+X*3.51f,.117f,wsPlank,9);
                for(int k=0;k<3;k++){
                    float h=14.04f-k*2.78f;
                    var a=mast+X*(k==2?-1:1)*(.52f+h*2.91f/16.1f)+Y*h;
                    Drum(a-Y*1.045f,a,.092f,.841f,k==1?wsNavy:wsRust,8);
                    Drum(a,a+Y*1.045f,.841f,.092f,k==1?wsNavy:wsRust,8);
                    Bar(a-Y*.129f,a+Y*.129f,.86f,wsSilk,8);
                }
            }
        }
        float loc=WsOuter(j)-(j==1?-1.093f:2.17f);
        var p0=A(loc,0);
        if(j==1){
            var u=p0-X*.382f;
            Bar(u,u+Y*.292f,.239f,wsBlack,10);
            Bar(u,u+Y*1.346f,.083f,wsGold,9);
            var a=u+Y*1.375f;
            var dir=P(-1,.29f,.14f).normalized;
            Drum(a-dir*.317f,a+dir*.855f,.077f,.178f,wsGold,16);
            Bar(a-dir*.493f,a-dir*.308f,.077f,wsBlack,12);
            Bar(a+dir*.85f,a+dir*.89f,.169f,glaze,12);
        }else{
            foreach(int s in sides){
                var a=p0+Z*s*4.57f;
                if(j==2&&s<0)continue;
                ByOak(a-Z*1.58f+Y*.511f,a+Z*1.58f+Y*.511f,.64f,.097f,wsPlank);
                Beam(a-X*.29f+Y*.887f-Z*1.58f,a-X*.29f+Y*.887f+Z*1.58f,.088f,.536f,byDark);
                foreach(int t in sides)Beam(a+Z*t*1.176f,a+Z*t*1.176f+Y*.51f,.467f,.185f,byInk);
            }
        }
    }


    [MenuItem("Tools/Nightjar/Build Weather")]
    static void WsBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=WsScene||!File.Exists(WsOut+"/Roof.tsv"))throw new Exception("Survey Weather first");
        var old=GameObject.Find("/"+WsName);
        if(old){
            File.Copy(WsScene,"Library/NightjarReview/Weather "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }
        var k=new Keelhouse{root=new GameObject(WsName).transform,byCoat=WsSilk()};
        k.WsRails();
        for(int j=0;j<3;j++){
            k.WsFloor(j);
            k.WsLayer(wsStops[j]+" deck",f=>k.WsWalk(j,f));
            k.WsLayer(wsStops[j]+" guard",f=>k.WsGuards(j,f),true,71);
            k.WsLayer(wsStops[j]+" shelter",f=>k.WsShed(j,f),true,92);
            k.WsLayer(wsStops[j]+" instruments",f=>k.WsWork(j,f),true,57);
        }
        for(int i=0;i<5;i++)k.WsLayer("Sky ray "+(i+1),f=>k.WsFlight(i,f),true,145);
        var field=k.SunField(WsDir+"/Kite light.asset",1536,3072,-320,270,256,544,370,490,new Vector2(1,0));
        k.byCoat.SetTexture("_Field",field);EditorUtility.SetDirty(k.byCoat);
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Weather");
        WsCheck();
    }
    [MenuItem("Tools/Nightjar/Check Weather")]
    static void WsCheck(){
        HpClean();var s=SceneManager.GetActiveScene();var root=GameObject.Find("/"+WsName);
        if(s.path!=WsScene||!root)throw new Exception("Weather scene");
        CheckReachModels(s);Physics.SyncTransforms();
        var report=new List<string>();var rows=new List<string>{"route\tlane\tx\ty\tz\tissues"};int bad=0,lineBad=0;
        void Route(string title,Func<float,float,Vector3> get,int steps){
            float length=0,maxSlope=0;
            foreach(float lane in new[]{-.503f,0,.503f}){
                var prev=get(0,lane);
                for(int i=0;i<=steps;i++){
                    var p=get(i/(float)steps,lane);
                    var list=new List<string>();
                    var h=Physics.RaycastAll(p+.256f*Y,-Y,.511f,~0,QueryTriggerInteraction.Ignore).Where(t=>t.normal.y>.8f).OrderBy(t=>t.distance).FirstOrDefault();
                    if(!h.collider)list.Add("gap");else{
                        p=h.point;
                        foreach(var shape in Physics.OverlapCapsule(p+Y*.349f,p+Y*1.664f,.239f,~0,QueryTriggerInteraction.Ignore))list.Add(shape.name);
                        if(i>0&&lane==0){
                            float grade=Atan2(Abs(p.y-prev.y),Vector3.ProjectOnPlane(p-prev,Y).magnitude)*Rad2Deg;
                            maxSlope=Max(grade,maxSlope);
                            if(Abs(prev.y-p.y)>.212f)list.Add("step");
                            length+=Vector3.Distance(prev,p);
                        }
                        prev=p;
                    }
                    rows.Add($"{title}\t{lane:F3}\t{p.x:F3}\t{p.y:F3}\t{p.z:F3}\t"+string.Join("|",list));
                    if(list.Count>0)bad++;
                }
            }
            report.Add($"{title}   {length:F2} m   maximum grade {maxSlope:F2} degrees");
        }
        Route("Road",(t,l)=>WsBed(Lerp(-414,25,t),-7.5f+l),1317);
        for(int j=0;j<3;j++){
            float x=j==0?10.52f:12;
            Route(wsStops[j],(t,l)=>WsP(j,Lerp(-1.35f,x,t),l),66);
            if(j!=1){
                float z=j==0?6.98f:-2.36f;
                Route("Turn "+j,(t,l)=>WsP(j,x+l,z*t),32);
                Route("Outer walk "+j,(t,l)=>WsP(j,Lerp(x,WsOuter(j)-1.36f,t),z+l),108);
            }else Route("Spyglass",(t,l)=>WsP(1,Lerp(12,42.17f,t),l),140);
        }
        Route("Recorder",(t,l)=>WsP(2,12+5.87f*t,2.32f+l),34);
        Route("Drive",(t,l)=>WsP(1,28.34f+l,t*13.14f),68);
        File.WriteAllLines(WsOut+"/Treads.tsv",rows);
        report.Add($"{rows.Count-1} samples   {bad} flagged");
        var line=new List<string>{"section\tend x\tend y\tend z\tspan\tlength\tobstructions"};float wire=0;
        for(int j=0;j<5;j++){
            var obs=new HashSet<string>();var prev=WsWire(j,0);float length=0;
            for(int m=1;m<=48;m++){
                var p=WsWire(j,m/48f);
                foreach(var c in Physics.OverlapCapsule(prev,p,.21f,~0,QueryTriggerInteraction.Ignore))
                    if(!c.transform.IsChildOf(root.transform))obs.Add(c.name);
                prev=WsWire(j,(m-1)/48f);length+=Vector3.Distance(prev,p);prev=p;
            }
            var ctr=WsWingCentre(j);float r=wsRadii[j];
            foreach(var c in Physics.OverlapSphere(ctr,r*1.04f,~0,QueryTriggerInteraction.Ignore))
                if(!c.transform.IsChildOf(root.transform))obs.Add(c.name);
            wire+=length;lineBad+=obs.Count;
            line.Add($"{j+1}\t{prev.x:F2}\t{prev.y:F2}\t{prev.z:F2}\t{r*2:F2}\t{length:F2}\t"+string.Join("|",obs));
        }
        report.Add($"{wire:F2} m of wire   {lineBad} external contacts");
        File.WriteAllLines(WsOut+"/Flight.tsv",line);
        var fs=root.GetComponentsInChildren<MeshFilter>();
        var low=fs.Where(f=>f.name==FarTag).ToArray();var high=fs.Except(low).ToArray();
        report.Add($"{high.Length} near or fixed meshes, {low.Length} distant meshes");
        report.Add($"Near {high.Sum(f=>ReachCount(f.sharedMesh))} triangles, far including fixed {low.Concat(high.Where(f=>!f.GetComponent<LODGroup>())).Sum(f=>ReachCount(f.sharedMesh))}");
        File.WriteAllLines(WsOut+"/Walk.txt",report);
        var rail=new List<string>();Clearance(SaltLine(),rail);
        File.WriteAllLines(WsOut+"/Track.txt",rail);
        WsScenes("After");WsShots();
    }
    static void WsShots(){
        HazePhotos("Walk",WsOut,s=>{
            void V(string name,int j,float x,float z,float u,float v,float y=1.61f,float angle=72)=>s(name,WsP(j,x,z,1.61f),WsP(j,u,v,y),angle);
            V("01 The loft",0,2,0,20,-2,2.18f);
            V("02 Two cells",0,21,-8,21,-2,2.76f,84);
            V("03 On trestles",0,14.35f,2.19f,20.4f,-2,2.61f,84);
            V("04 Rib jig",0,16.1f,7.48f,15,8.69f,1.14f);
            V("05 Shelf",0,30.7f,7.8f,32,3.8f,1.14f);
            V("06 Wire house",1,3,0,28,2,2.94f,79);
            V("07 Silk",1,18,-1.3f,23,-8.6f,2.01f);
            V("08 The paired drums",1,25.38f,3.29f,32,8.61f,2.49f,81);
            V("09 The windlass",1,29.36f,9.68f,32,8.42f,2.18f,84);
            V("10 The lead",1,35.75f,3.1f,35.28f,7.48f,4.84f,86);
            V("11 The instrument",1,15.38f,4.2f,15.76f,5.14f,1.38f,79);
            V("12 Sight",1,40.92f,.75f,43.47f,.04f,1.39f);
            s("13 The first flight",WsP(1,34,2.12f,1.63f),WsWingCentre(0),47);
            s("14 A train of kites",WsP(1,36,-2,1.63f),WsWingCentre(1),86);
            s("15 Under the silk",WsP(2,26,-1.1f,1.63f),WsWingCentre(2),79);
            V("16 In the lee",2,4,0,18,2,2.06f);
            V("17 Roll room",2,15.95f,1.76f,18.61f,5.36f,1.4f);
            V("18 Pressure",2,18.21f,3.2f,17.98f,3.89f,1.29f,75);
            V("19 Signals",2,9.37f,-1.33f,23,-5.9f,7.94f);
            s("20 High water",WsP(2,26.38f,-5.16f,1.62f),WsP(1,39,3,1),54);
            s("21 From the eye",WsP(1,176,-70,106),WsP(1,19,4,64),76);
            s("22 Aerial",WsP(1,80,23,50),WsP(1,22,2,4),58);
            s("23 Along the wire",WsP(1,177,-91,86),WsWingCentre(1),71);
            s("24 On the climb",WsBed(-239,-7,1.62f),WsP(1,30,4,22),70);
            s("25 Five flights",WsP(1,26,-1,1.66f),WsP(1,105,66,68),81);
            s("26 From the road",WsBed(-188,-9,1.61f),WsP(1,34,8,12),76);
            s("27 Turning the corner",WsP(1,21,-.75f,1.61f),WsP(1,46,15,15),87);
            s("28 Over the balcony",WsP(1,39.1f,-4.94f,1.61f),WsP(1,73,18,25),85);
        },28);
    }

 }
}
