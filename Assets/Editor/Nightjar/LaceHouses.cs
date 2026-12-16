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
    static bool LcHigh(int k)=>k%3==1;
    static Vector3 LcPos(Vector3 o,int k,float x,float y,float z)=>o+P((k%2==0?1:-1)*x,y,z);
    static Color LcFabric(int k)=>new[]{H("B34F24"),H("305992"),H("D0932D"),H("468379"),H("AF3921"),H("664557"),H("385D68")}[k%7];
    // At the living edge the shell grows around a wooden door mould. The main lip rises
    // into a second turn. On twelve older shells the back of the spiral forms a landing.
    static Vector3 LcValve(Vector3 o,int k,float a,float t,float inset){
        bool upper=LcHigh(k);float phase=k*2.391f,heel= -3.48f;
        float Bell(float centre,float width,float peak){
            float f=Abs(DeltaAngle(centre*Rad2Deg,a*Rad2Deg))*Deg2Rad/width;
            return Lerp(heel,peak,Pow(Max(0,1-f*f),.35f));
        }
        float baseY=Max(Bell(0,.63f+.094f*Sin(phase),3.78f+.21f*Cos(phase)),Bell(PI+.12f*Cos(phase),.45f,2.85f));
        baseY=Max(baseY,Bell(-1.57f+.12f*Sin(phase),.35f+.084f*Sin(k),2.09f+Sin(k*4.6f)));
        if(k%4!=0)baseY=Max(baseY,Bell(1.448f,.29f,.97f));
        float flute=6+(k%5);
        // The mantel glances down to the water on one side and grows a high hood on the other.
        float front=Cos(a),sail=Sin(phase*.7f);
        float crest=(upper?9.4f:7.02f)+1.34f*Sin(phase+a)+.48f*Cos(2*a+phase)+.29f*Sin(4*a-phase);
        if(k%4==0)crest+=1.42f*Cos(a+1.41f);
        if(k%4==2)crest-=.72f*Cos(a*2-1);
        crest=Max(crest,(upper?9.28f:6.87f)-2.21f*(1-front));
        crest=Max(crest,(upper?8.79f:6.87f)-2.7f*(1+front));
        if(upper){
            float slot=Abs(DeltaAngle(a*Rad2Deg,131.78f))*Deg2Rad;
            crest=Lerp(3.944f,crest,SmoothStep(0,1,InverseLerp(.287f,.78f,slot)));
        }
        float y=Lerp(baseY,Max(crest,baseY+.69f),t);
        float v=Clamp01((y-(upper?4.26f:3.15f))/(upper?5.55f:4.14f));
        float swirl=a*flute+phase-(y+.6f)*(.51f+.182f*Sin(k))+.33f*Sin(3*a+.4f*y);
        float foot=Clamp01((.91f-y)*.28f);
        float r=6.36f+.23f*Sin(phase)+.278f*Cos(swirl)+.084f*Cos(2*swirl+.46f)+.129f*Sin(3*a+phase);
        r+=foot*foot*(.85f+.69f*Cos(10*a+phase))+.186f*Pow(Abs(2*t-1),9);
        float fold=Pow(.5f+.5f*Cos(swirl+.59f),4);
        r+=SmoothStep(0,1,Clamp01((y-.35f)/1.68f))*(.16f+.59f*fold+.074f*Cos(2*swirl+1.6f));
        float curl=3.62f+.64f*Sin(phase+1.71f)+.49f*Sin(2*a+phase);
        r-=inset+Pow(v,2.09f)*curl;
        r+=.235f*Pow(t,16)+.38f*Sin(a+phase)*v;
        float sweep=v*v*(.88f+.44f*sail);
        return LcPos(o,k,r*Cos(a)+sweep*Cos(phase+1),y,r*Sin(a)+sweep*Sin(phase+1));
    }
    void LcPorches(Vector3[] homes){
        for(int k=0;k<homes.Length;k++){
            var o=homes[k];int id=k;string key="Lace doorstep "+(id+1);
            Vector3 At(float x,float y,float z)=>LcPos(o,id,x,y,z);
            Drum(o-Y*.43f,o,5.57f,5.62f,srDark,48);
            // Scribe a sill into the shell at floor level, including beneath the shutters.
            Vector3 Rim(int j){
                float angle=j*PI/44;
                float y=LcValve(o,id,angle,0,0).y;
                float t=InverseLerp(y,LcValve(o,id,angle,1,0).y,o.y);
                var v=LcValve(o,id,angle,t,.224f)-o;v.y=0;
                return o+v.normalized*Min(6.82f,v.magnitude);
            }
            for(int j=0;j<88;j++){
                var a=Rim(j);var b=Rim(j+1);
                var r=o+(a-o).normalized*5.51f;var s=o+(b-o).normalized*5.51f;
                var h=Y*.38f;
                if(k%2==0){Face(r,s,b,a,srPine);Face(a,b,b-h,a-h,srTeal);Face(a-h,b-h,s-h,r-h,srDark);}
                else{Face(r,a,b,s,srPine);Face(b,a,a-h,b-h,srTeal);Face(r-h,s-h,b-h,a-h,srDark);}
            }
            // Recessed fireproof floor, sleepered on the lower lip, with a plank passage to the street.
            foreach(int t in sides){
                foreach(int j in sides){
                    var p=At(3.84f*j,-.39f,t*3.28f);
                    Bar(p-Y*8,p,.21f,wetIron,8);
                    Beam(p-Y*2,p+Z*t*1.13f,.125f,.208f,srTeal);
                }
                var q=At(7.88f,0,t*2.37f);
                Bar(q-Y*7,q+Y*3.21f,.098f,wetPine,8);
                Bar(q+Y*2.82f,q+Y*3.09f,.113f,bronze,10);
                var sill=At(-5.14f,.86f,t*1.93f);
                Bar(sill-Y*.86f,sill+Y*2.16f,.106f,srTeal,8);
            }
            Beam(At(-5.12f,.89f,-2.12f),At(-5.12f,.89f,2.12f),.52f,.14f,srPine);
            Block(At(7.07f,-.18f,0),4.35f,.36f,5.11f,srDark);
            if((k+1)%6==0)SrPart(key,0,true);
        }
        for(int k=0;k<homes.Length;k++){
            var o=homes[k];float side=k%2==0?1:-1;
            for(int i=0;i<38;i++){
                float z=-5.6f+i*11.2f/38,b=z+.287f;
                float a=Sqrt(Max(.01f,31.4f-z*z)),c=Sqrt(Max(.01f,31.4f-b*b));
                WetBoard(o+P(-a,.014f,z),o+P(a,.014f,z),o+P(c,.014f,b),o+P(-c,.014f,b),Shade(srPine,.68f+.23f*Cos(i*k+31*i)),.046f);
            }
            for(int j=0;j<12;j++){
                var p=o+P(side*(5.47f+.314f*j),.033f,0);
                WetBoard(p-Z*2.53f,p+Z*2.53f,p+Z*2.53f+X*.305f*side,p-Z*2.53f+X*.305f*side,plank,.067f);
            }
            if((k+1)%6==0)SrPart("Lace fumed oak "+(k+1));
        }
    }
    void LcCloth(Vector3[] homes){
        for(int k=0;k<homes.Length;k++){
            int id=k;var o=homes[id];var hue=LcFabric(id);
            Vector3 At(float x,float y,float z)=>LcPos(o,id,x,y,z);
            Vector3 Cloth(float t,float u){
                float sag=(.198f+.061f*Sin(id))*Sin(PI*t);
                float edge=.036f*Sin(5*PI*u+id)*(1-t);
                return At(5.14f+3.11f*t,4.06f-1.03f*t-sag+(.39f+.07f*Cos(id))*Cos(PI*u*.5f)+edge,(2.19f+.32f*t)*u);
            }
            // The outer hoop and a sewn tape carry the weight of the scalloped edge.
            for(int m=0;m<6;m++)for(int j=0;j<32;j++){
                float t=m/6f,w=(m+1)/6f,u=j/16f-1,v=u+1/16f;
                var a=Cloth(t,u);var b=Cloth(t,v);var c=Cloth(w,v);var e=Cloth(w,u);
                var tone=id%3==2&&j%8<4||id%3==0&&(j==3||j==28)?srCloth:Shade(hue,.93f+.063f*Cos(.74f*j));
                Face(a,b,c,e,tone);
                if(m==5){
                    Vector3 Hem(int q)=>Y*(.119f+.155f*Abs(Sin(q*PI/4)));
                    var g=c-Hem(j+1);var h=e-Hem(j);
                    Face(e,c,g,h,tone);
                    Face(h,g,g-Y*.04f,h-Y*.04f,srGold);
                }
            }
            WetTag(4);
            for(int j=0;j<12;j++)Bar(Cloth(1,j/6f-1)-Y*.029f,Cloth(1,(j+1)/6f-1)-Y*.029f,.036f,bronze,6);
            foreach(int t in sides){
                var p=At(7.88f,3.03f,t*2.37f);
                for(int q=0;q<5;q++)Bar(Cloth(q*.2f,t)-Y*.038f,Cloth(q*.2f+.2f,t)-Y*.038f,.045f,srDark,7);
                Bar(p,Cloth(1,t),.042f,bronze,7);
                Bar(p-Y*.48f,Cloth(.63f,t)-Y*.046f,.036f,srGold,7);
                var end=At(-5.14f,1.02f,t*1.8f);
                if((id+t)%3==0)continue;
                for(int j=0;j<11;j++)Beam(end+Y*(.159f*j),end-Z*t*1.01f+Y*(.159f*j+.037f),.109f,.081f,hue);
            }
            var lampPosition=At(7.86f,2.48f,-2.07f);
            Bar(lampPosition,At(7.86f,3,-2.37f),.037f,gun,6);
            Drum(lampPosition-Y*.29f,lampPosition,.239f,.19f,bronze,8);
            Bar(lampPosition-Y*.76f,lampPosition-Y*.65f,.164f,gun,8);
            WetTag(1);Drum(lampPosition-Y*.68f,lampPosition-Y*.29f,.157f,.209f,H("FFBA5C"),8);WetTag(6);
            if((k+1)%6==0)SrPart("Lace sailcloth "+(k+1),0);
        }
    }
 }
}
