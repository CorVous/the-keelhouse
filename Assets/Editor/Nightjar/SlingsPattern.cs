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
    void PatternRoom(){
        var desk=Loom(.68f,3.34f);
        WorkTable(desk,3.73f,1.51f,.88f,dryOak);
        foreach(int s in sides){
            WorkTable(desk+X*1.49f*s-Z*1.28f,.52f,.56f,.463f,umberM);
            var p=Loom(10,s*5);
            WorkTable(p,1.66f,6.4f,.87f,wood);
            for(int j=0;j<7;j++){
                var q=p+Z*(j-3)*.67f;
                float r=.12f+.047f*Cos(j*2.7f+s);q+=Y*(.87f+r);
                Bar(q-X*.63f,q+X*.63f,r,j%3==0?cream:milkM,14);
                Bar(q-X*.671f,q+X*.671f,r*.56f,umber);
                Bar(q+X*.21f,q+X*.27f,r+.009f,navyM,14);
            }
        }
        WorkTable(LookM(-4.58f,4),5.84f,.91f,.494f,dryOak);
        WorkTable(LookM(-4.58f,5.34f),5.84f,.91f,.83f,dryOak);
        foreach(int s in sides){
            var p=LookM(9.81f,s*4.71f);
            for(int i=0;i<6;i++){
                var q=p+Z*(i%3-1)*.81f+Y*(.41f+.81f*(i/3));
                Bar(q-X*.78f,q+X*.78f,.392f,cream,14);
                Bar(q-X*.84f,q+X*.84f,.182f,wood);
                Bar(q-X*.68f,q-X*.54f,.411f,navyM,14);
            }
        }
        MendPart("Drafting tables",0,true);
        var o=desk+Y*.88f;
        Block(o,.88f,.03f,1.45f,navyM);
        var pillow=o+Z*.29f+Y*.18f;
        Drum(pillow-X*.46f,pillow-X*.37f,.116f,.252f,H("917542"));
        Bar(pillow-X*.37f,pillow+X*.37f,.252f,H("D5B581"),24);
        Drum(pillow+X*.37f,pillow+X*.46f,.252f,.116f,H("917542"));
        Block(o+Z*.344f,.96f,.081f,.64f,wood);
        for(int i=0;i<14;i++){
            var q=o+X*((i-6.5f)*.061f)-Z*(.19f+.079f*Sin(i*1.63f))+Y*.074f;
            var t=o+P((i-6.5f)*.036f,.427f,.211f+.04f*Cos(i*PI));
            Bar(t-Y*.082f,t+Y*.051f,.005f,bronze,5);Bar(t+Y*.045f,t+Y*.059f,.012f,navyM,6);
            Bar(q,t,.0041f,goldM,4);
            Bar(t,t+Z*.151f+X*(i%2==0?.031f:-.031f),.005f,milkM,5);
            Bar(q,q-Z*.427f-Y*.039f,.017f,umberM);
            Bar(q-Z*.046f,q-Z*.169f-Y*.013f,.029f,goldM,10);
            Drum(q-Z*.18f-Y*.016f,q-Z*.39f-Y*.036f,.017f,.036f,i%2==0?copper:wood,9);
            Bar(q-Z*.37f-Y*.034f,q-Z*.412f-Y*.038f,.038f,bronze);
        }
        Block(o-X*1.09f,1.1f,.012f,1.28f,milkM);
        for(int i=0;i<7;i++){
            Vector3 Pt(int j)=>o+P(-1.09f+Sin(j*.32f+i*.81f)*.31f,.009f,-.53f+j*.054f);
            for(int j=0;j<20;j++)Beam(Pt(j),Pt(j+1),.005f,.004f,navyM);
        }
        for(int i=0;i<3;i++){
            var v=o+X*(1.63f-.32f*i)+Z*.377f;
            Bar(v,v+Y*.571f,.057f,wood);
            foreach(float h in new[]{0,.421f})Bar(v+Y*h,v+Y*(h+.044f),.151f,bronze,12);
            Bar(v+Y*.021f,v+Y*.423f,.114f,i==0?cream:goldM,16);
            for(int j=0;j<11;j++)Bar(v+Y*(.055f+j*.031f),v+Y*(.067f+j*.031f),.121f,ochre,12);
        }
        var tin=o+X*.84f-Z*.41f;
        Bar(tin,tin+Y*.117f,.168f,gun,18);
        for(int j=0;j<6;j++){
            var q=tin+Y*.139f+Z*(j-2.5f)*.041f;
            Bar(q-X*.084f,q+X*.091f,.02f,milkM,6);
        }
        MendPart("The teaching pillow",2);
        for(int i=0;i<10;i++){
            Vector3 Mark(float t)=>Loom(-10.75f+t*20.72f,-7.61f+i*.47f+(12-i*.41f)*Sin(PI*t+i*.11f),.01f);
            for(int j=0;j<62;j++){
                var a=Mark(j/62f);var b=Mark((j+1)/62f);
                var h=Z*(i%3==0?.039f:.018f);
                Face(a-h,a+h,b+h,b-h,i%3==0?goldM:cream);
                if(i%3!=0)continue;
                Beam(a+Y*.057f,b+Y*.057f,.061f,.072f,ochre);
                if(j%5==0)Bar(a,a+Y*.167f,.036f,bronze);
            }
        }
        for(int i=0;i<23;i++){
            var p=Loom(i-11,-8.7f,.007f);
            Block(p,.016f,.004f,1.19f,cream);
            for(int k=1;k<5&&i<22;k++)Block(p+X*(k*.2f)-Z*.32f,.013f,.004f,.45f,cream);
        }
        MendPart("Lofting lines",3);
        void Post(Vector3 p,string title,Vector3 right,float len){
            var back=Vector3.Cross(right,Y);
            Bar(p,p+Y*3.06f,.065f,gun);
            Bar(p,p+Y*.35f,.119f,bronze);
            var q=p+Y*2.47f;
            var a=q-right*len*.5f;var b=q+right*len*.5f;
            Beam(a,b,.107f,.56f,navyM);
            foreach(int s in sides)Beam(a+Y*s*.292f,b+Y*s*.292f,.13f,.04f,goldM);
            Lettering(title,q-back*.062f,right,.271f,milkM);
            Drum(p+Y*3,p+Y*3.21f,.092f,.185f,bronze);
            Bar(p+Y*3.21f,p+Y*3.67f,.18f,lamp,12);
            Drum(p+Y*3.67f,p+Y*3.91f,.329f,.051f,gun,12);
        }
        Post(LookM(-2.46f,6.78f),"NURSERY",X,2f);
        Post(LookM(8.52f,-6.78f),"LOFT",-X,1.61f);
        Post(P(494.21f,128,-1309.31f),"SEED CASE",X,2.26f);
        Post(P(617.69f,115,-1067.61f),"MENDERS",-X,2.17f);
        Post(P(647.21f,112,-828.76f),"EAST LOCK",-Z,2.26f);
        Post(NurseryM(2.83f,15.73f),"EAST LOCK",X,2.1f);
        foreach(var v in new[]{Loom(2.33f,3.91f,.88f),RackM(-.74f,-11.6f),P(637.21f,95.599f,-948.74f)}){
            Bar(v,v+Y*.83f,.036f,bronze);
            Bar(v,v+Y*.09f,.144f,gun);
            Drum(v+Y*.58f,v+Y*.64f,.122f,.101f,bronze);
            Bar(v+Y*.64f,v+Y*.88f,.093f,lamp,10);
            Drum(v+Y*.89f,v+Y*.981f,.176f,.041f,gun,10);
        }
        MendPart("Lamp standards",1,true);
        Loop("Quiet work","Lower air",desk,4,25,.23f,1.11f);
    }
 }
}
