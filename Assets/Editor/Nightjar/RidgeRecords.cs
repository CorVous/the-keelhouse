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
    static Vector3 Registry(int i,float x=0,float z=0,float h=0)=>Dv(135+45*i,11.51f+z,postLow+h)+OutD(45+45*i)*x;
    static Vector3 PebbleD(float a,int id,float size){
        float k=size*(1+.145f*Cos(3*a+id)+.064f*Cos(5*a-id*.41f)+.087f*Sin(2*a+id));
        return P(k*Cos(a),0,k*Sin(a)*.72f);
    }
    void ShoreStone(Vector3 p,int id,float size,bool hole){
        var shade=new[]{H("496275"),H("AF7652"),H("B8B4A1"),H("566F61"),H("C57C64"),H("60777B")}[id%6];
        Vector3 Pt(int i,float k,float h)=>p+PebbleD(i*PI/9,id,size)*k+Y*(size*h);
        for(int i=0;i<18;i++){
            if(hole){
                Vector3 Edge(int n){
                    var v=P(Cos(n*PI/9),0,Sin(n*PI/9));
                    return p+v*.142f/Max(Abs(v.x),Abs(v.z));
                }
                Face(Edge(i),Edge(i+1),Pt(i+1,1,0),Pt(i,1,0),wood);
                Face(Pt(i,1,0),Pt(i+1,1,0),Pt(i+1,.91f,-.31f),Pt(i,.91f,-.31f),umberM);
                Face(Pt(i,.91f,-.31f),Pt(i+1,.91f,-.31f),p-Y*size*.31f,p-Y*size*.31f,darkD);
            }else{
                Face(Pt(i,.81f,0),Pt(i+1,.81f,0),Pt(i+1,1,.32f),Pt(i,1,.32f),shade);
                Face(Pt(i,1,.32f),Pt(i+1,1,.32f),Pt(i+1,.69f,.65f),Pt(i,.69f,.65f),shade);
                Face(Pt(i,.69f,.65f),Pt(i+1,.69f,.65f),p+Y*(size*.78f),p+Y*(size*.78f),shade);
            }
        }
    }
    void PostFurniture(){
        var desk=postDesk;
        Beam(Paper(-1.94f,0,-.073f),Paper(1.94f,0,-.073f),1.19f,.146f,dryOak);
        foreach(int s in sides)foreach(int t in sides){
            var p=Paper(s*1.79f,t*.47f);
            Bar(p-Y*.911f,p-Y*.076f,.074f,darkD);
            Bar(p-Y*.861f,p-Y*.73f,.093f,bronze);
            Beam(p-Y*.21f,Paper(0,t*.47f,-.21f),.089f,.212f,wood);
        }
        Beam(Paper(-1.75f,0,-.74f),Paper(1.75f,0,-.74f),.86f,.076f,wood);
        WorkTable(PostPt(-4.54f,10.73f),2.53f,1.21f,.81f,dryOak);
        foreach(int s in sides)WorkTable(Dv(s>0?164:197,11.92f),.925f,2.43f,.432f,wood);
        PostPart("Sorting bench",0,true);
        for(int i=0;i<11;i++){
            int j=i%4,k=i/4;
            float x=-1.66f+j*.416f+.017f*Sin(i*12),z=-.375f+.369f*k+.036f*Cos(i);
            var o=Paper(x,z,.006f);
            var u=OutD(38+5*Sin(i))*.158f;var v=OutD(128+5*Sin(i))*.122f;
            Face(o-u-v,o-u+v,o+u+v,o+u-v,i%3==0?cream:paperD);
            var crease=o+Y*.004f;
            Face(crease-u+v,crease+u+v,crease-v*.36f,crease-v*.36f,H("E1D0AF"));
            for(int l=0;l<3;l++){
                var baseP=o-u*.78f-v*(.51f+.145f*l)+Y*.002f;
                Beam(baseP,baseP+u*(.46f+.31f*Cos(i*l)),.004f,.002f,inkD);
            }
            ShoreStone(o+Y*.006f,i,.074f,false);
        }
        // Ledger and date rules, ink well, partly unrolled tube and sealing twine.
        for(int s=-1;s<=1;s+=2){
            var o=Paper(.42f,.194f,.028f)+OutD(38)*.19f*s;
            var u=OutD(38)*.18f;var v=OutD(128)*.259f;
            Beam(o-v,o+v,.376f,.053f,darkD);
            o+=Y*.054f;
            Beam(o-v*.93f,o+v*.93f,.351f,.052f,paperD);
            for(int i=0;i<12;i++){
                var a=o+v*((i-5.5f)*.142f)+Y*.0276f;
                Beam(a-u*.88f,a+u*.86f,.0027f,.0021f,rose);
                if(i<9)Beam(a-u*.77f+v*.041f,a+u*(.32f+.29f*Cos(i))+v*.041f,.005f,.0024f,inkD);
            }
        }
        var well=Paper(.075f,-.344f);
        Bar(well,well+Y*.137f,.083f,inkD,16);
        Bar(well+Y*.131f,well+Y*.145f,.091f,goldD,16);
        Bar(well+Y*.143f,well+Y*.147f,.069f,gun,16);
        Bar(well+Y*.132f,well+Y*.41f+X*.095f,.009f,darkD);
        for(int i=0;i<3;i++){
            var q=Paper(.482f,-.433f+i*.091f,.026f);
            var v=OutD(36-i*3);
            Bar(q-v*.127f,q+v*.078f,.025f,bronze,12);
            Bar(q+v*.078f,q+v*.13f,.023f,i==0?cream:goldD);
            foreach(float f in new[]{-.12f,-.062f,.068f})Bar(q+v*f,q+v*(f+.014f),.029f,goldD,10);
        }
        for(int i=0;i<8;i++)RingAt(Paper(1.07f,-.436f,.008f+.009f*i),.109f+.014f*Sin(i*6.62f),.011f,goldD,16);
        var shade=Paper(1.71f,.407f);
        Bar(shade,shade+Y*1.62f,.032f,gun);
        var cap=Paper(1.31f,.407f,1.62f);
        Bar(cap,shade+Y*1.62f,.036f,gun);Bar(cap,cap-Y*.33f,.016f,gun);
        Drum(cap-Y*.53f,cap-Y*.322f,.278f,.084f,patinaD,16);
        Bar(cap-Y*.55f,cap-Y*.522f,.29f,paperD,16);
        Bar(cap-Y*.64f,cap-Y*.55f,.09f,lamp);
        PostPart("Paperweights",3);
        for(int i=0;i<3;i++)PostHamper(Paper((i-1)*1.02f,0,-.702f),i);
        foreach(int s in sides)PostHamper(PostPt(-4.54f+.56f*s,10.73f,.81f),1+s);
        PostPart("Carrying crates",0);
        for(int i=0;i<8;i++){
            if(i==3)continue;
            Vector3 V(float x,float z,float h)=>Registry(i,x,z,h);
            float height=i%2==0?2.09f:1.65f;
            Beam(V(-1.67f,.51f,height*.5f),V(1.67f,.51f,height*.5f),.94f,height,wood);
            Beam(V(-1.75f,.51f,height),V(1.75f,.51f,height),1.14f,.08f,bronze);
            for(int j=0;j<4;j++){
                float x=(j-1.5f)*.813f;
                for(int k=0;k<(i%2==0?8:6);k++){
                    float y=.215f+k*.233f;
                    bool open=j==1&&k==3;
                    if(open){
                        Beam(V(x-.389f,-.382f,y-.079f),V(x+.389f,-.382f,y-.079f),.788f,.052f,wood);
                        foreach(int s in sides)Beam(V(x+s*.363f,-.78f,y),V(x+s*.363f,0,y),.04f,.182f,bronze);
                    }
                    float z=open?-.776f:-.02f;
                    Beam(V(x-.386f,z,y),V(x+.386f,z,y),.084f,.216f,k%3==0?umberM:dryOak);
                    Beam(V(x-.096f,z-.052f,y),V(x+.096f,z-.052f,y),.027f,.056f,cream);
                    foreach(int s in sides)Bar(V(x+s*.247f,z-.026f,y),V(x+s*.247f,z-.133f,y),.035f,goldD);
                }
            }
        }
        PostPart("Stone drawers",0,true);
        // Each open tray is big enough to compare a pebble to the recess by hand.
        int slot=0;
        for(int i=0;i<8;i++){
            if(i==3)continue;
            foreach(int s in sides){
                var p=Registry(i,-.408f+s*.164f,-.455f,.962f);
                ShoreStone(p,slot,.084f,true);
                if(i==6)ShoreStone(p-Y*.009f,slot,.078f,false);
                slot++;
            }
            var top=Registry(i,.837f,.43f,i%2==0?2.132f:1.692f);
            Bar(top,top+Y*.23f,.138f,bronze);
            Bar(top+Y*.23f,top+Y*.58f,.12f,lamp,12);
            Drum(top+Y*.58f,top+Y*.71f,.246f,.048f,gun);
        }
        PostPart("Drawers under glass lamps",4);
        routes.Add(("At the desk",new[]{Dv(-52,9.35f),Dv(-52,8.78f)}));
        routes.Add(("Last drawer",new[]{Dv(45,8.52f,postLow),Registry(6,-.405f,-1.461f)}));
        Loop("Under the post","Lower air",PostPt(0,0,-6.7f),5,24,.24f,.74f);
        Loop("From sea","High wind",Dv(180,13,3),6,34,.23f,.75f);
        Loop("Roof rib","High wind",Dv(30,10,postTop+1),7,28,.27f,.98f);
    }
    void PostHamper(Vector3 p,int id){
        for(int i=0;i<12;i++){
            float a=i*PI/6;
            var v=P(.41f*Cos(a),0,.283f*Sin(a));
            Bar(p+v,p+v+Y*.388f,.018f,wood,5);
            Beam(p+v+Y*.391f,p+Y*.532f,.031f,.026f,bronze);
        }
        for(int j=0;j<=8;j++){
            Vector3 Edge(int k)=>p+P(.408f*Cos(k*PI/10),.038f+j*.042f,.282f*Sin(k*PI/10));
            for(int i=0;i<20;i++)Beam(Edge(i),Edge(i+1),.024f,.032f,j==3?(id==1?inkD:patinaD):ochre);
        }
        Bar(p+Y*.487f,p+Y*.541f,.095f,bronze,12);
        Block(p+Y*.185f-Z*.29f,.225f,.124f,.025f,cream);
    }
 }
}
