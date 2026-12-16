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
    void WeatherDeck(){
        // Four low windbreaks with protected perches face out to sea.
        foreach(int a in new[]{0,72,162,236,306}){
            Vector3 Pt(float x,float r,float h)=>Dv(a,r,postTop+h)+OutD(a+90)*x;
            foreach(int s in sides){
                var p=Pt(1.64f*s,12.52f,0);
                Beam(p,p+Y*1.831f,.125f,.13f,wood);
                Beam(p+Y*1.47f,Pt(s*1.64f,13.92f,1.72f),.118f,.164f,bronze);
                Beam(Pt(s*1.64f,13.88f,0),Pt(s*1.64f,13.88f,1.72f),.091f,.089f,gun);
                Beam(Pt(1.48f*s,12.32f,0),Pt(1.48f*s,12.32f,.42f),.14f,.154f,wood);
            }
            Beam(Pt(-1.78f,12.61f,.446f),Pt(1.78f,12.61f,.446f),.81f,.105f,dryOak);
            for(int j=0;j<3;j++)Beam(Pt(-1.76f,12.97f,.66f+j*.219f),Pt(1.76f,12.97f,.66f+j*.219f),.096f,.184f,j==2?patinaD:wood);
            for(int j=0;j<7;j++){
                float x=(j-3)*.48f;
                Beam(Pt(x-.22f,13.244f,1.32f),Pt(x+.22f,13.244f,1.32f),1.07f,.076f,dryOak);
                Beam(Pt(x-.225f,13.18f,1.55f),Pt(x-.225f,13.91f,1.55f),.067f,.421f,wood);
            }
            Beam(Pt(-1.88f,13.23f,1.814f),Pt(1.88f,13.23f,1.814f),1.72f,.161f,patinaD);
            Beam(Pt(-1.88f,12.43f,1.828f),Pt(1.88f,12.43f,1.828f),.082f,.218f,bronze);
        }
        PostPart("Wind seats",0,true);
        // Glazed bands and a courier mark on the north front, visible on the long walk in.
        foreach(float h in new[]{-7.42f,4.82f,5.22f,11.25f}){
            for(int i=0;i<96;i++){
                var a=i*3.75f;var m=a+1.875f;
                if(h>0&&Abs(m-180)<30)continue;
                if(h<0&&new[]{0,90,180,270}.Any(v=>Abs(DeltaAngle(m,v))<15))continue;
                Beam(Dv(a,14.418f,h),Dv(a+3.75f,14.418f,h),.163f,.18f,h==5.22f?goldD:patinaD);
            }
        }
        var centre=Dv(90,14.565f,8.03f);
        Bar(centre-Z*.235f,centre,.241f*8,inkD,42);
        for(int i=0;i<42;i++){
            Vector3 Pt(int j)=>centre+P(Cos(j*PI/21)*1.886f,Sin(j*PI/21)*1.886f,.036f);
            Bar(Pt(i),Pt(i+1),.066f,goldD,6);
        }
        foreach(int s in sides){
            for(int j=0;j<5;j++){
                var p=centre+P(s*(.096f+.086f*j),.268f-.192f*j,.071f);
                var q=centre+P(s*(1.42f-.129f*j),1.18f-.282f*j,.071f);
                Face(p,q,q-Y*.17f,p-Y*.146f,cream);
            }
        }
        Block(centre+P(0,-.61f,.066f),.79f,.543f,.081f,goldD);
        Block(centre+P(0,-1.296f,.063f),1.39f,.073f,.08f,paperD);
        for(int j=0;j<24;j++){
            float a=j*15;
            var p=Dv(a,8.34f,postTop+.014f);
            var right=OutD(a+90)*.184f;
            var v=Dv(a,9.68f-(j%6==0?0:.478f),postTop+.015f);
            Face(p-right,v,p,p,inkD);
            Face(p+right,v,p,p,cream);
        }
        PostPart("Wing mark",1);
    }
 }
}
