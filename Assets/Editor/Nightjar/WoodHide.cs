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
    // The old tide gauge is now a hunting perch. A level slot gives a seated view of the feet.
    void EgretBlind(){
        var o=GP(-20,21.08f);
        var ash=H("836449");var dark=H("3A4138");var paint=H("276353");
        foreach(int s in sides){
            foreach(int t in sides){
                var p=o+P(s*2.19f,0,t*1.92f);
                Block(p+Y*1.33f,.165f,2.66f,.174f,ash);
                Block(p+Y*.123f,.227f,.246f,.224f,ironW);
                Beam(p+Y*1.87f,p+Y*2.56f-X*s*.71f,.115f,.112f,ash);
                Beam(p+Y*1.86f,p+Y*2.56f-Z*t*.74f,.106f,.114f,dark);
            }
            Block(o+P(0,2.61f,s*1.92f),4.75f,.19f,.23f,dark);
            for(int j=0;j<13;j++)Block(o+P(s*2.21f,.112f+.191f*j,.42f),.082f,.177f,3.18f,j%3==2?dark:paint);
            Block(o+P(s*1.83f,.434f,.27f),.501f,.089f,2.98f,ash);
            foreach(float z in new[]{-.93f,1.46f})Block(o+P(s*1.81f,.196f,z),.321f,.391f,.152f,dark);
            for(int j=0;j<26;j++){
                float z=(j-12.5f)*.186f;
                Beam(o+P(0,3.39f,z),o+P(s*2.57f,2.52f,z),.183f,.104f,j%7==4?ash:dark);
            }
            foreach(int i in new[]{-1,0,1})Beam(o+P(0,3.29f,i*1.93f),o+P(s*2.42f,2.48f,i*1.93f),.172f,.152f,ash);
        }
        Block(o+Y*3.4f,.234f,.136f,4.99f,kelpW);
        for(int j=0;j<13;j++){
            if(j>=5&&j<10)continue;
            Block(o+P(0,.112f+j*.191f,1.97f),4.41f,.183f,.097f,j==4?ash:paint);
        }
        Block(o+P(0,.994f,1.84f),4.34f,.065f,.376f,ash);
        for(int j=-2;j<=2;j++)Block(o+P(j*.878f,1.463f,1.96f),.061f,1,.073f,ash);
        // Folded shutters on strap hinges, propped open.
        foreach(int j in new[]{-2,-1,0,1}){
            var p=o+P((j+.5f)*.878f,1.94f,2.059f);
            Beam(p,p+Z*.917f-Y*.167f,.809f,.049f,paint);
            foreach(int s in sides){
                var a=p+X*s*.357f;
                Drum(a-X*.067f,a+X*.067f,.034f,.034f,goldB,8);
                Drum(a-Y*.915f,a+Z*.787f-Y*.153f,.014f,.014f,bronze,6);
            }
        }
        MangrovePart("Observation house",0,true);
        var baseW=GP(-19.64f,25.35f,1.284f);
        Drum(baseW-Y*4.77f,baseW,.25f,.189f,ash,14);
        Drum(baseW-Y*.273f,baseW-Y*.167f,.204f,.204f,kelpW,14);
        for(int j=0;j<17;j++)Block(baseW+P(0,-.14f-.1f*j,-.211f),j%5==0?.127f:.069f,.025f,.025f,j%5==0?goldW:pearlW);
        Block(baseW-Y*.95f-Z*.19f,.156f,1.82f,.032f,ironW);
        MangrovePart("Gauge",0,true);
        WhiteEgret(baseW,-X*.92f-Z*.39f);
        MangrovePart("Night fisher",0);
    }
    // Loft a series of elliptical sections with a common lateral axis.
    void PlumageW(Vector3 side,Color color,int n,params (Vector3 p,float w,float h)[] shape){
        Vector3[] last=null;
        for(int i=0;i<shape.Length;i++){
            var q=shape[i];var ring=new Vector3[n];
            var f=(shape[Min(shape.Length-1,i+1)].p-shape[Max(0,i-1)].p).normalized;
            var up=Vector3.Cross(f,side).normalized;
            for(int k=0;k<n;k++){
                float a=k*2*PI/n;
                ring[k]=q.p+side*(q.w*Cos(a))+up*(q.h*Sin(a));
            }
            if(last!=null)Join(last,ring,color);else Cap(ring,color,false);
            last=ring;
        }
        Cap(last,color,true);
    }
    void WhiteEgret(Vector3 p,Vector3 f){
        var r=Vector3.Cross(Y,f).normalized;
        Vector3 A(float x,float y,float z=0)=>p+x*f+y*Y+z*r;
        var ink=H("263538");var snow=H("FFFDF0");var slate=H("CEDDDB");
        foreach(int s in sides){
            float d=s*.043f;
            var toe=A(s*.038f,.011f,d);var knee=A(-.055f,.228f,d);
            Drum(toe,knee,.011f,.014f,ink,8);Drum(knee,A(.023f,.446f,d),.014f,.025f,ink,8);
            Drum(knee-Y*.019f,knee+Y*.015f,.018f,.019f,ink,8);
            for(int i=-1;i<=1;i++)Drum(toe,toe+f*(.112f-.024f*Abs(i))+r*i*.044f-Y*.006f,.008f,.003f,bronze,6);
            Drum(toe,toe-f*.089f-Y*.006f,.008f,.003f,ink,5);
        }
        PlumageW(r,snow,16,(A(-.319f,.519f),.018f,.006f),(A(-.142f,.474f),.098f,.083f),(A(.016f,.468f),.121f,.134f),(A(.114f,.481f),.1f,.119f),(A(.193f,.521f),.055f,.063f),(A(.197f,.563f),.028f,.019f));
        foreach(int s in sides){
            for(int i=0;i<7;i++){
                float y=.544f-i*.017f,z=s*(.059f+.011f*i);
                PlumageW(r,i%2==1?slate:snow,7,(A(-.341f+.016f*i,y+.026f,z*.37f),.004f,.002f),(A(-.127f,y,z),.031f,.028f),(A(.076f,y+.019f,z*.85f),.018f,.026f));
            }
        }
        var spine=new List<(Vector3,float,float)>();
        for(int j=0;j<=24;j++){
            float t=j/24f;
            var q=t<.5f?CurveW(A(.134f,.488f),A(.342f,.687f),A(.002f,.675f),A(.059f,.828f),2*t):
                 CurveW(A(.059f,.828f),A(.104f,.938f),A(.197f,.944f),A(.298f,.878f),2*t-1);
            float d=.033f+.044f*Pow(1-t,4)+.011f*Pow(t,5);spine.Add((q,d,d*1.1f));
        }
        PlumageW(r,snow,12,spine.ToArray());
        PlumageW(r,snow,14,(A(.171f,.925f),.019f,.026f),(A(.255f,.911f),.052f,.061f),(A(.315f,.886f),.049f,.047f),(A(.353f,.856f),.024f,.021f));
        var beak=A(.508f,.751f);
        Drum(A(.316f,.873f),beak,.022f,.0014f,goldW,10);
        Drum(A(.33f,.863f),beak,.003f,.001f,ink,6);
        foreach(int s in sides){
            var eye=A(.309f,.898f,s*.046f);
            Drum(eye-r*s*.011f,eye+r*s*.005f,.015f,.013f,goldW,12);
            Drum(eye+r*s*.005f,eye+r*s*.007f,.008f,.007f,ink,10);
        }
    }
 }
}
