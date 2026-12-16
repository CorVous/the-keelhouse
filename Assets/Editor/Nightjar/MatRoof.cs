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
    static readonly Color matBlue=H("2557BE"),matTie=H("17645B"),matStraw=H("EEC071"),matShade=H("9E6029"),matWood=H("6D4833");
    static Vector3 OnMat(float x,float z,float h=0)=>P(x,1.55f+h,z);
    // The ridge is a bent pair of poles. The roof kicks up over the end with the lunch shelf.
    static Vector3 MatTop(float u,float t){
        float rise=Pow(Abs(2*t-1),4);
        float crown=Sin(PI*u);
        return OnMat(-230.46f+3.49f*u,-46.96f+5.92f*t,
            1.85f+u*.56f+.94f*crown+(.29f+.77f*(1-t))*rise+.048f*Cos(14*PI*t)*u*u);
    }
    void MatWoven(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color hue,float x,float y,float w,float h){
        WetTag(0);int start=verts.Count;Face(a,b,c,d,hue);
        if(verts.Count-start!=4)throw new Exception("Folded weave");
        foreach(var v in new[]{new Vector4(x,y,0,14),new Vector4(x+w,y,0,14),new Vector4(x+w,y+h,0,14),new Vector4(x,y+h,0,14)})wetUv.Add(v);
    }
    void MatAwning(){
        int n=srFar?7:14,m=srFar?14:70;
        for(int j=0;j<m;j++){
            float t=j/(float)m,v=(j+1f)/m;
            for(int i=0;i<n;i++){
                float u=i/(float)n,w=(i+1f)/n;
                MatWoven(MatTop(u,t),MatTop(u,v),MatTop(w,v),MatTop(w,t),Shade(matStraw,.86f+.066f*Cos(j*4.1f)),6*t,4*u,6f/m,4f/n);
            }
            foreach(float edge in new[]{0f,1f}){
                var a=MatTop(edge,t);var b=MatTop(edge,v);var f=Y*.125f;
                Face(a,b,b-f,a-f,matShade);Bar(a-f,b-f,.042f,matTie,6);
                if(srFar)continue;
                for(int i=0;i<5;i++){
                    var p=Vector3.Lerp(a,b,(i+.5f)/5);
                    var lean=X*(edge==0?-.064f:.069f);
                    Bar(p-Y*.041f,p+lean-Y*(.126f+.044f*Cos(j*3+i)),.008f,Shade(matStraw,.88f+.14f*Sin(i*4.1f)),4);
                }
            }
        }
        WetTag(7);
        // Supports curve into the two eaves and carry a projecting hook.
        foreach(int side in sides){
            float z=-44+side*2.685f;
            var start=OnMat(-227.70f,z);
            float t=(z+46.96f)/5.92f;
            Vector3 Horn(float h)=>Vector3.Lerp(start,MatTop(.825f,t),h)+X*Sin(PI*h)*.244f;
            Vector3 last=Horn(0);
            for(int j=1;j<=10;j++){
                var a=Horn(j*.1f);
                Bar(last,a,.082f,matWood,8);last=a;
            }
            Bar(start,start+Y*.31f,.116f,srTeal,8);
            var p=OnMat(-229.79f,z);
            Bar(p,MatTop(.193f,t),.099f,matWood,9);
            var q=MatTop(.57f,side<0?0:1);
            for(int j=0;j<10;j++){
                Vector3 Hk(float a)=>q+Z*(side*.234f*Sin(a))+Y*.234f*(1-Cos(a));
                float a=j*.293f;
                Drum(Hk(a),Hk(a+.293f),.089f-.0041f*j,.085f-.0041f*j,j>7?srGold:matWood,8);
            }
            if(!srFar)for(int i=0;i<5;i++){
                var o=Horn(.69f+.013f*i);Bar(o,o+Y*.024f,.096f,matBlue,8);
                var b=p+Y*(1.4f+i*.032f);Bar(b,b+Y*.024f,.111f,matBlue,9);
            }
        }
        for(int j=0;j<7;j++){
            float t=j==0?.0465f:j==6?.9535f:j/6f;
            for(int i=0;i<12;i++)Bar(MatTop(i/12f,t)-Y*.078f,MatTop((i+1f)/12,t)-Y*.078f,.049f,matWood,7);
        }
        for(int j=0;j<24;j++)
            foreach(float u in new[]{.193f,.57f,.825f})
                Bar(MatTop(u,j/24f)-Y*.119f,MatTop(u,(j+1f)/24)-Y*.119f,.066f,matWood,7);
        WetTag(0);
        if(!srFar)for(int i=0;i<13;i++){
            var p=MatTop(1,(i+.5f)/13)-Y*.124f;
            for(int j=0;j<12;j++){
                Vector3 Eye(float a)=>p+Z*(.053f*Sin(a))+Y*(.112f*(Cos(a)-1));
                Bar(Eye(j*PI/6),Eye((j+1)*PI/6),.012f,matBlue,5);
            }
            Bar(p+Y*.027f,p-Y*.022f,.027f,matTie,6);
        }
        SrPart("Mat hook and canopy",12);
    }
    void MatBlind(){
        var p=OnMat(-229.84f,-44,1.03f);
        int n=srFar?12:54;
        for(int j=0;j<n;j++){
            float a=j/(float)n;var k=p+Z*((a-.5f)*5.45f);
            MatWoven(k-Y*.85f,k+Z*(5.44f/n)-Y*.85f,k+Z*(5.44f/n)+Y*1.06f,k+Y*1.06f,Shade(matStraw,.75f+.048f*Sin(2.73f*j)),a*5.45f,0,5.44f/n,1.91f);
        }
        for(int i=0;i<6;i++){
            var q=p+Y*(.33f*i-.76f);Bar(q-2.7f*Z,q+2.7f*Z,.027f,matWood,6);
        }
        // Rush blind rolled above the north seat, with visible spiral ends.
        var q0=OnMat(-229.82f,-41.38f,2.12f);var q1=q0+X*2.24f;
        Bar(q0,q1,.166f,matStraw,18);
        for(int i=0;i<3;i++){
            var q=q0+X*(.17f+.93f*i);
            Bar(q,q+X*.043f,.18f,matBlue,16);
            Bar(q+Y*.11f,q+Y*(i==1?1.06f:.72f),.014f,matBlue,5);
        }
        if(!srFar){
            for(int j=0;j<52;j++){
                Vector3 Curl(float i)=>q1+X*.004f+(Z*Cos(.342f*i)+Y*Sin(.342f*i))*(.025f+.00262f*i);
                Bar(Curl(j),Curl(j+1),.009f,matShade,6);
            }
            for(int j=0;j<30;j++){
                var q=(Z*Cos(j*PI/15)+Y*Sin(j*PI/15))*.167f;
                Bar(q0+q,q1+q,.012f,Shade(matStraw,.91f+.15f*Sin(5*j)),5);
            }
        }
        SrPart("Mat rolled blind",7);
    }
 }
}
