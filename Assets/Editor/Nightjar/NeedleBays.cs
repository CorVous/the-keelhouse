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

    void NkDetails(){
        foreach(int d in sides){
            float s=d>0?nkP[7]:nkP[8];float edge=nkSide+1.56f;
            Vector3 Q(float t,float x,float y)=>NkLow(s+t,d*x,y);
            NkStage("Bay "+d,s-6.03f,s+6.03f,d>0?edge:-21.8f,d>0?21.8f:-edge,nkLow,nkLow);
            foreach(int sign in sides){
                NkRail(Q(6*sign,edge-.09f,0),Q(6*sign,21.69f,0));
                var q=Q(sign*5.59f,21.37f,-.69f);
                var inboard=Q(sign*5.59f,7.61f,6.81f);
                Beam(q,Q(sign*5.59f,6.56f,-.69f),.56f,.77f,nkBlack);
                Bar(q,inboard,.137f,nkClay);
                Beam(inboard,Q(sign*5.59f,5.61f,6.81f),.55f,.45f,nkBlack);
                Beam(q,Q(sign*5.59f,6.58f,-4.99f),.35f,.39f,nkOx);
                Beam(Q(sign*5.59f,6.58f,-4.99f),Q(sign*5.59f,6.58f,6.81f),.62f,.61f,nkOx);
            }
            NkRail(Q(-6,21.69f,0),Q(6,21.69f,0));
            SrPart("Needle balcony "+d,1,true);
            // A cloth roof trained around ribs on the observation bay. The rain edge drains into two chains.
            for(int j=0;j<=6;j++){
                float t=-4.5f+j*1.5f;
                Vector3 Top(float a,float b)=>Q(a,14.87f+b*6.28f,3.35f+1.51f*Sin(PI*b)+.23f*b-.19f*Abs(Cos(a*PI/1.5f)));
                if(j==0||j==6||j==3)
                    foreach(float x in new[]{14.87f,21.15f}){
                        var p=Q(t,x,0);
                        Drum(p,p+Y*3.65f,.145f,.081f,nkJade,8);
                        Drum(p,p+Y*.39f,.21f,.21f,nkBlack,8);
                        Drum(p+Y*2.95f,p+Y*3.04f,.177f,.177f,nkBrass,8);
                    }
                WetTag(1);
                for(int k=0;k<14;k++){
                    float a=k/14f,b=(k+1)/14f;
                    Beam(Top(t,a)-Y*.046f,Top(t,b)-Y*.046f,.11f,.095f,nkJade);WetTag(1);
                    if(j==6)continue;
                    for(int f=0;f<4;f++){
                        float u=t+f*.375f,v=u+.375f;
                        Face(Top(u,a),Top(v,a),Top(v,b),Top(u,b),k==1||k==12?nkOx:d>0?nkLime:H("96BDB4"));
                    }
                    WetTag(4);
                }
            }
            for(int i=0;i<2;i++)Beam(Q(-4.72f,14.87f+i*6.28f,3.27f+i*.23f),Q(4.72f,14.87f+i*6.28f,3.27f+i*.23f),.18f,.19f,nkOx);
            SrPart("Needle rain shelter "+d,1);
            if(d>0){
                // A witness needle travels with the suspended beam over a scale fixed to the pier.
                var u=Q(-2.68f,17.85f,0);
                var along=NkForward(s);var outboard=NkRight(s);
                foreach(int side in sides){
                    var p=u+side*along*1.69f;
                    Beam(p,p+Y*2.44f,.18f,.24f,nkJade);
                    Beam(p-outboard*.47f+Y*.08f,p+outboard*.47f+Y*.08f,.28f,.16f,nkBlack);
                    Beam(p+Y*2.2f,p+Y*3.29f+along*side*.08f,.092f,.12f,nkBlack);
                }
                Beam(u-along*1.93f+Y*1.29f,u+along*1.93f+Y*1.29f,.21f,1.34f,nkBlack);
                Beam(u-along*1.78f+Y*1.25f-outboard*.12f,u+along*1.78f+Y*1.25f-outboard*.12f,.06f,.92f,nkLime);
                WetTag(1);
                for(int j=-30;j<=30;j++){
                    var p=u+along*j*.055f+Y*1.69f-outboard*.16f;
                    Beam(p,p-Y*(j%10==0?.47f:j%5==0?.31f:.146f),.019f,.022f,Abs(j)>23?nkOx:nkBlack);
                    if(j%5==0)Drum(p-Y*.632f,p-Y*.632f-outboard*.024f,.049f,.049f,nkJade,10);
                }
                var pivot=u+Y*2.37f-outboard*.24f;
                Beam(pivot,pivot-Y*1.14f+along*.32f,.048f,.089f,nkClay);
                Bar(pivot,pivot+Y*4.04f,.047f,nkBrass);
                Bar(pivot+Y*4.04f,Q(-2.68f,7.62f,6.41f),.071f,nkOx);
                Drum(pivot+outboard*.34f,pivot-outboard*.1f,.138f,.138f,nkBrass,12);
                WetTag(7);
                foreach(int t in sides){
                    var p=Q(2.04f+t*1.26f,16.9f,.07f);
                    Beam(p-Y*.08f,p+Y*.82f,.22f,.31f,srDark);
                    Beam(p-outboard*.48f+Y*.66f,p+outboard*.48f+Y*.66f,.17f,.14f,srDark);
                }
                for(int j=0;j<5;j++)Beam(Q(.38f,16.49f+j*.206f,.869f),Q(3.73f,16.49f+j*.206f,.869f),.203f,.128f,wetPine);
                WetTag(0);
                for(int j=0;j<3;j++){
                    var p=Q(1+j*.93f,16.93f,1.03f);
                    Drum(p-Y*.105f,p+Y*.035f,.4f,.4f,nkBlack,18);
                    Drum(p+Y*.035f,p+Y*.092f,.31f,.31f,nkBrass,16);
                    Drum(p+Y*.092f,p+Y*(.19f+j*.086f),.13f,.13f,nkOx,10);
                    for(int i=0;i<6;i++){
                        var q=p+Horiz(i*PI/3)*.24f;
                        Drum(q+Y*.093f,q+Y*.14f,.037f,.037f,nkBlack,6);
                    }
                }
                SrPart("Needle witness and pins",1,true);
            }else{
                for(int j=0;j<2;j++){
                    float t=j==0?-2.31f:2.31f;
                    foreach(int side in sides){
                        var p=Q(t+side*1.03f,17.97f,0);
                        Beam(p,p+Y*.465f,.21f,.18f,nkJade);
                        Beam(p-Y*.05f-NkRight(s)*.36f,p+NkRight(s)*.36f,.15f,.135f,nkBlack);
                        Beam(p+NkRight(s)*.29f+Y*.38f,p+NkRight(s)*.45f+Y*1.02f,.101f,.098f,nkJade);
                    }
                    WetTag(1);
                    for(int k=0;k<4;k++){
                        Beam(Q(t-1.41f,17.72f+k*.17f,.455f),Q(t+1.41f,17.72f+k*.17f,.455f),.161f,.086f,k==2?nkLime:wetPine);
                        Beam(Q(t-1.41f,17.69f-k*.03f,.588f+k*.121f),Q(t+1.41f,17.69f-k*.03f,.588f+k*.121f),.111f,.109f,wetPine);
                    }
                    WetTag(0);
                }
                // Enamel thermos and two handled cups, looking north towards the rain terraces.
                Drum(Q(0,18.09f,0),Q(0,18.09f,.64f),.28f,.17f,nkJade,12);
                Drum(Q(0,18.09f,.64f),Q(0,18.09f,.712f),.47f,.47f,nkBrass,18);
                for(int j=-1;j<=1;j++){
                    var p=Q(j*.236f,j==0?18.28f:17.99f,.714f);
                    float h=j==0?.388f:.118f;
                    Drum(p,p+Y*h,.076f,.082f,j==0?nkOx:nkLime,14);
                    Drum(p+Y*h,p+Y*(h+.009f),.071f,.071f,j==0?nkBrass:srDark,14);
                    if(j!=0)WetLoop(p+Y*.064f+NkForward(s)*j*.091f,NkForward(s),.039f,.009f,nkLime,10);
                }
                SrPart("Needle two shifts",7,true);
            }
            routes.Add(("Porch "+d,new[]{Q(0,nkSide,0),Q(1.19f,nkSide,0),Q(1.19f,15.73f,0),Q(-1,15.73f,0),Q(-1,16.86f,0)}));
            Loop("Load pin "+d,"Cable strain",Q(0,9,3.5f),1.3f,19,.16f,d==1?.82f:1.15f);
        }
        // Shelters for the climb. Their backs turn into the prevailing draught.
        foreach(float s in new[]{82f,183f,269f,362f,519f,676f,776f}){
            int d=s<100||s>350&&s<430||s>670&&s<750?1:-1;
            Vector3 Q(float t,float x,float y)=>Nk(s+t,d*x,y);
            for(int j=-1;j<=1;j++){
                var p=Q(j*3,5.85f,0);
                Drum(p,p+Y*3.36f,.124f,.082f,nkJade,10);
                Drum(p,p+Y*.27f,.22f,.165f,nkBlack,8);
                Beam(p+Y*2.19f,Q(j*3,3.89f,3.11f),.145f,.16f,nkOx);
                Beam(p+Y*3.32f,Q(j*3,3.22f,3.01f),.126f,.146f,nkBlack);
                Beam(Q(j*3,5.52f,0),Q(j*3,5.52f,.43f),.184f,.176f,nkBlack);
            }
            WetTag(1);
            for(int j=0;j<4;j++)Beam(Q(-3.12f,5.21f+j*.164f,.431f),Q(3.12f,5.21f+j*.164f,.431f),.155f,.099f,j==3?nkOx:srPine);
            WetTag(0);
            for(int k=0;k<24;k++){
                Vector3 At(int n,float u)=>Q(-3.29f+n*6.58f/24,6.21f-u*3.12f,3.42f-u*.39f-.128f*Abs(Sin(n*PI/12))+.235f*Sin(u*PI));
                for(int j=0;j<6;j++)Face(At(k,j/6f),At(k+1,j/6f),At(k+1,(j+1)/6f),At(k,(j+1)/6f),k%6==0?nkBrass:s>400?nkJade:nkLime);
            }
            SrPart("Needle pause "+s,4,true);
            routes.Add(("Rest "+s,new[]{Q(-5,2,0),Q(0,4.52f,0),Q(5,2,0)}));
        }
    }
 }
}
