using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void ProofSpan(Vector3 a,Vector3 b,int n,int side){
        var along=(b-a).normalized;
        var start=Vector3.Lerp(a,b,.5f)-along*(n-1)*13.78f;
        for(int i=0;i<n;i++){
            var center=start+along*i*27.56f;
            int s=side;
            var pivot=center+Z*s*4.41f+Y*(11.4f+1.2f*Sin(i*1.32f));
            float angle=(13+i*8f)*PI/180;
            Vector3 Out(float u,float v){
                var w=Feather(u,v);
                return pivot+along*w.z+Z*s*w.x*Cos(angle)+Y*(w.x*Sin(angle)+w.y);
            }
            foreach(int sign in sides){
                var op=pivot+along*sign*13.6f;
                var foot=center+along*sign*13.6f+Z*s*4.41f;
                Beam(foot-Y*1.63f,op+Y*3.6f,.28f,.26f,wood);
                Beam(foot-Y*1.56f,foot-Z*s*4-Y*1.56f,.43f,.45f,gun);
                Beam(foot,foot-Z*s*2.3f-Y*1.69f,.19f,.23f,bronze);
                Bar(op+Y*3.29f,Out(1,sign),.051f,iron,5);
                Bar(op+Y*3.42f,op+Y*3.77f,.21f,lamp);
                var badge=foot-Z*s*1.36f;
                Bar(badge+Y*1.26f,foot+Y*1.26f,.062f,bronze);
                if(sign==1)continue;
                Bar(badge+Y*1.26f,badge+Y*2.29f,.072f,iron);
                Lantern(badge+Y*2.5f,false);
            }
            Beam(Out(0,-1)-along*.47f,Out(0,1)+along*.47f,.36f,.31f,wood);
            for(int j=0;j<13;j++){
                float v=(j-6)/6f;
                for(int k=0;k<8;k++){
                    float u=k/8f;
                    Bar(Out(u,v),Out(u+.125f,v),j%3==0?.087f:.048f,wood,5);
                    if(k==7&&j<12)Bar(Out(1,v),Out(1,v+1/6f),.071f,ox);
                }
            }
            MillPart("Proof rig "+side+" "+i,1);
            for(int j=0;j<24;j++)for(int k=0;k<8;k++){
                float v=(j-12)/12f,u=k/8f;
                var col=(k>=6&&((i==1&&j<7)||(i==0&&j>14)))?ox:(i%2==0?H("F2B168"):shell);
                Face(Out(u,v),Out(u+.125f,v),Out(u+.125f,v+1/12f),Out(u,v+1/12f),col);
            }
            MillPart("Trial shade "+side+" "+i,2);
        }
    }
    void BatchMark(Vector3 p,Vector3 right,float w,float h,Color c){
        var n=Vector3.Cross(right,Y);
        for(int k=0;k<6;k++){
            Vector3 A(int a,float f)=>p+right*w*(a/6f-.5f)+n*(.039f*Sin(a*2.73f)+.13f*f)-Y*f*h;
            Face(A(k,0),A(k+1,0),A(k+1,1),A(k,1),c);
            Face(A(k,.841f)+n*.013f,A(k+1,.841f)+n*.013f,A(k+1,.886f)+n*.013f,A(k,.886f)+n*.013f,shell);
        }
        var mid=p-Y*h*.41f+n*.17f;
        foreach(int s in sides){
            Vector3 B(float u,float v)=>mid+right*s*w*u+Y*h*v;
            Face(B(.014f,0),B(.31f,.19f),B(.35f,.04f),B(.08f,-.051f),cream);
            Face(B(.014f,0),B(.28f,-.04f),B(.17f,-.15f),B(.024f,-.078f),ochre);
        }
    }
    void MillDetails(){
        // Two sets face opposite ways. The different pitches belong to proof loads on the service bridge.
        ProofSpan(P(1005,77,919),P(1080,94,919),2,-1);
        ProofSpan(P(1155,108,919),P(1230,119,919),2,1);
        foreach(int s in sides){
            var edge=Mill(-9,5.25f,26*s);
            Beam(edge-X*8.8f,edge+X*5.5f,.23f,.28f,wood);
            var a=edge+X*.85f;
            Block(a-Y*.73f,6.41f,1.22f,.28f,indigo);
            Lettering("MOTH HOUSE",a-Y*.72f-Z*.154f,X,.786f,cream);
            Lettering("MOTH HOUSE",a-Y*.72f+Z*.154f,-X,.786f,cream);
            foreach(int t in sides){
                var p=a+t*X*4.41f;
                BatchMark(p,-X*s,1.71f,2.26f,redCord);
                Bar(p-X*t*.91f,p+X*t*.91f,.047f,brass);
            }
        }
        for(int i=0;i<8;i++){
            var p=Mill(-3.5f,4.22f,9+i*2.12f);
            BatchMark(p,Z,1.86f,1.98f,i%3==0?glaze:ox);
            Beam(p-Z*1.16f,p+Z*1.16f,.083f,.079f,wood);
        }
        for(int j=0;j<6;j++){
            var p=Mill(5.35f,5.52f,-18.5f+j*7);
            var q=p-Y*1.96f;
            Bar(p,q,.021f,rope);
            Drum(q,q-Y*.65f,.21f,.26f,lamp,12);
            foreach(float h in new[]{.02f,.16f,.51f,.64f})RingAt(q-Y*h,.22f+.08f*h,.023f,wood,12);
        }
        foreach(int t in sides){
            var p=Mill(-3.5f,4,-20);
            var q=Mill(-17.7f,4,-20);
            if(t==1){p+=Z*42;q+=Z*42;}
            for(int i=0;i<4;i++){
                var at=Vector3.Lerp(p,q,.42f+i*.12f)+Y*(4.46f-i*.46f);
                Bar(at,at+Y*4.89f,.035f,rope);
                Eyelet(at,.36f,.107f,.29f,brass,14);
                Bar(at-X*.21f,at+X*.21f,.093f,wood);
            }
        }
        MillPart("Gable colors and pulley blocks",5,false);
    }
 }
}
