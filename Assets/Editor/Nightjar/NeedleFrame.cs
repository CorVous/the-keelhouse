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

    static readonly Color nkOx=H("AE4125"),nkClay=H("D85D32"),nkBlack=H("253F46"),nkLime=H("EDE1B8"),nkJade=H("2E7370"),nkBrass=H("E6A24A");
    static float[] nkP=>NkFeet();
    void NkIron(){
        // The tapered original stems remain. A tidal collar, corbel and rocker carry the floor beams.
        for(int i=1;i<=10;i++){
            float s=nkP[i];var top=Nk(s);var side=NkRight(s);var dir=NkForward(s);
            bool main=i==5||i==7||i==10;
            var foot=P(top.x,-.608f,top.z);
            float rad=Min(top.y*.12f,6.89f);
            float R(float h)=>rad*Lerp(1.6f,.7f,(h+8.392f)/(top.y+7.3f));
            Drum(foot-Y*1.45f,foot+Y*1.91f,R(-1.45f)+.89f,R(1.91f)+.69f,nkBlack,16);
            Drum(foot+Y*1.91f,foot+Y*2.38f,R(1.91f)+.82f,R(2.38f)+.75f,nkLime,16);
            Drum(foot+Y*2.38f,foot+Y*3.12f,R(2.38f)+.37f,R(3.12f)+.19f,nkJade,16);
            int flutes=main?16:10;
            float reach=main?10.65f:8.12f;
            for(int j=0;j<flutes;j++){
                float a=j*2*PI/flutes;var r=side*Cos(a)+dir*Sin(a);
                float hi=top.y-7.35f;
                var p=foot+r*R(2.45f)+Y*2.45f;var q=foot+r*R(hi)+Y*hi;
                Beam(p,q,main?.93f:.62f,.68f,j%2==0?H("978D78"):H("807866"));
                Beam(p+r*.39f,p+r*.32f+Y*1.96f,.43f,.21f,nkOx);
            }
            var hub=top-Y*6.41f;
            Drum(hub-Y*1.68f,hub+Y*1.21f,rad*.93f,rad*1.17f,stone,12);
            Drum(hub+Y*.34f,hub+Y*.81f,rad*1.23f,rad*1.23f,nkBrass,12);
            foreach(int t in sides){
                var yoke=top+dir*1.87f*t-Y*3.89f;
                Beam(yoke-side*reach,yoke+side*reach,1.65f,1.81f,nkBlack);
                foreach(int d in sides){
                    var end=yoke+side*d*(reach-.88f);
                    Beam(hub+dir*t*1.27f+side*d*rad*.58f,end,1.37f,1.6f,nkOx);
                    Drum(end+Y*.81f,end+Y*2.05f,.78f,.65f,nkBrass,10);
                }
            }
            Beam(top-Y*2.32f-side*reach,top-Y*2.32f+side*reach,5.57f,.86f,nkOx);
            foreach(int t in sides){
                var q=top+side*t*(reach-.05f)-Y*3.31f;
                Drum(q-side*t*.66f,q+side*t*.21f,1.0f,1.0f,nkBlack,14);
                Drum(q+side*t*.21f,q+side*t*.34f,.76f,.76f,nkBrass,14);
                Drum(q+side*t*.34f,q+side*t*.42f,.51f,.51f,nkOx,10);
            }
            WetTag(2);
        }
        SrPart("Needle stone shoes",2);
        for(int i=1;i<=10;i++){
            foreach(int d in sides){
                float a=nkP[i],b=nkP[i+1];int n=i==10?6:10;
                Vector3 Q(float k,float h,float r)=>Nk(Lerp(a,b,k/n),d*r,h);
                for(int j=0;j<n;j++){
                    var pa=Q(j,-1.97f,6.11f);var pb=Q(j+1,-1.97f,6.11f);
                    Beam(pa,pb,.83f,.8f,nkBlack);
                    if(i<5){
                        // Inverted arches under the western climb. The tie runs along the road.
                        Vector3 Low(float k)=>Q(k,-3.21f-6.3f*Pow(k/n*2-1,2),5.9f);
                        Beam(Low(j),Low(j+1),.95f,1.11f,nkOx);
                        Beam(Low(j),pa,.49f,.44f,nkJade);
                        Beam(Low(j+.5f),pa,.32f,.23f,nkBrass);Beam(Low(j+.5f),pb,.32f,.23f,nkBrass);
                        if(j%2==0)Beam(Low(j),Low(j)-NkRight(a)*d*11.8f,.41f,.46f,nkBlack);
                    }else{
                        Beam(Q(j,-3.87f,5.86f),Q(j+1,-3.87f,5.86f),.43f,.54f,nkOx);
                        Beam(pa,Q(j+.5f,-3.88f,5.86f),.27f,.31f,nkClay);
                        Beam(Q(j+.5f,-3.88f,5.86f),pb,.27f,.31f,nkClay);
                    }
                }
            }
            SrPart("Needle webs "+i,1);
        }
        foreach(int j in new[]{5,7,10})NkPortal(j);
        NkLens(5,7,12,16.2f,14.4f);NkLens(7,10,18,27.8f,14.4f);
    }
    void NkPortal(int id){
        float s=nkP[id];var dir=NkForward(s);var side=NkRight(s);
        foreach(int d in sides){
            var col=Nk(s,8.16f*d);
            Beam(col-Y*1.93f,col+Y*17.2f,2.88f,2.97f,nkOx);
            for(int k=0;k<4;k++){
                var a=col+dir*(k<2?1.57f:-1.57f)+side*d*(k%2==0?1.23f:-1.23f);
                Beam(a-Y*1.91f,a+Y*17.34f,.39f,.37f,nkClay);
            }
            foreach(float h in new[]{.78f,5.09f,10.4f,16.7f}){
                var q=col+Y*h;
                Beam(q-dir*2.12f,q+dir*2.12f,3.94f,.53f,h<1?nkBrass:nkBlack);
            }
            var hub=col+Y*14.4f;
            Drum(hub-side*d*1.96f,hub+side*d*1.98f,2.38f,2.38f,nkOx,24);
            foreach(int t in sides){
                var q=hub+side*t*1.99f;
                WetLoop(q,dir,1.98f,.14f,nkBrass,24);
                Drum(q,q+side*t*.39f,1.08f,.98f,nkBlack,14);
                Drum(q+side*t*.39f,q+side*t*.57f,.68f,.68f,nkBrass,8);
                for(int j=0;j<12;j++){
                    var pin=q+1.54f*(dir*Cos(j*PI/6)+Y*Sin(j*PI/6));
                    Drum(pin,pin+side*t*.14f,.11f,.11f,nkLime,6);
                }
            }
            foreach(int t in sides){
                var shoe=col+dir*t*5.37f-Y*1.11f;
                Beam(shoe,col+Y*8,.88f,.94f,nkOx);
                Beam(shoe,col-Y*1.23f,1.39f,1.44f,nkBlack);
                Beam(col+Y*8+dir*t,col+Y*12+dir*t-side*d*5.7f,.74f,.77f,nkClay);
            }
            var cap=col+Y*17;
            Drum(cap,cap+Y*.79f,2.1f,1.76f,nkJade,8);
            Drum(cap+Y*.79f,cap+Y*1.84f,.79f,.66f,nkBlack,10);
            Drum(cap+Y*1.84f,cap+Y*2.66f,.66f,.66f,nkLime,12);
            Drum(cap+Y*2.66f,cap+Y*3.13f,.94f,.15f,nkJade,12);
        }
        for(int j=0;j<2;j++)Beam(Nk(s,-8,11.9f+j*2.5f),Nk(s,8,11.9f+j*2.5f),2.68f,.58f,nkBlack);
        for(int j=0;j<10;j++)Beam(Nk(s,-8+j*1.6f,j%2==0?11.9f:14.4f),Nk(s,-6.4f+j*1.6f,j%2==0?14.4f:11.9f),.32f,.35f,nkBrass);
        SrPart("Needle pivots "+id,1,true);
    }
    void NkLens(int lo,int hi,int n,float rise,float height){
        float a=nkP[lo],b=nkP[hi];var dir=NkForward(a);var side=NkRight(a);
        Vector3 At(float k,float x,float arch){
            float u=k/n;
            return Nk(Lerp(a,b,u),x,height+arch*4*u*(1-u));
        }
        foreach(int d in sides){
            for(int j=0;j<n;j++){
                var upper=At(j,8.16f*d,rise);var next=At(j+1,8.16f*d,rise);
                var bottom=At(j,8.16f*d,-10.17f);var heel=At(j+1,8.16f*d,-10.17f);
                var tangent=(next-upper).normalized;
                // Plate-built tube, double chain and staggered internal lacing.
                Drum(upper-tangent*.17f,next+tangent*.17f,1.14f,1.14f,j%5==1?nkClay:nkOx,14,false);
                foreach(int r in sides){
                    var ex=side*r*.47f;
                    Beam(bottom+ex,heel+ex,.26f,.62f,nkBlack);
                    Beam(bottom+ex+Y*.29f,heel+ex+Y*.29f,.29f,.062f,nkBrass);
                }
                Drum(upper-tangent*.43f,upper+tangent*.43f,1.32f,1.32f,nkBlack,14,false);
                Drum(upper-tangent*.14f,upper+tangent*.14f,1.34f,1.34f,nkLime,14,false);
                if(j>0){
                    var deck=Nk(Lerp(a,b,j/(float)n),8.16f*d,-1.5f);
                    Beam(upper,deck,.58f,.59f,nkOx);
                    var pin=bottom+side*d*.96f;
                    Drum(bottom-side*d*.86f,pin,.71f,.71f,nkClay,12);
                    Drum(pin,pin+side*d*.18f,.38f,.38f,nkBrass,8);
                    Beam(deck+side*d*1.04f,deck-side*d*2.11f,1.08f,.98f,nkBlack);
                    if(j<n/2)Beam(bottom,next,.39f,.32f,nkOx);
                    else Beam(upper,heel,.39f,.32f,nkOx);
                    Beam(upper,At(j,-8.16f*d,rise),.4f,.43f,nkJade);
                    Beam(upper,At(j+1,-8.16f*d,rise),.21f,.26f,nkBlack);
                    if(j%2==0)Beam(upper-Y*3.8f,upper-side*d*4.21f,.41f,.51f,nkOx);
                }
            }
        }
        SrPart("Needle eye "+lo,1);
    }
 }
}
