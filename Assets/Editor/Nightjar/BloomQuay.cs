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
    void NewQuayBl(bool place){
        var west=P(-43,5,104);var east=P(65.85f,5,104);var home=P(-43,5,135);var market=P(65.85f,5,135);
        JettyBl("Net makers",P(-43,5,66),P(-39,5,82),west,home);
        JettyBl("The cloth gate",P(65.85f,5,63.96f),P(65.85f,5,83),east,market);
        JettyBl("New quay",west,P(-10,5,104),P(29,5,104),east);
        JettyBl("North terrace",home,P(-10,5,135),P(29,5,135),market);
        JettyBl("Washing line",P(-10,5,104),P(-10,5,135));
        JettyBl("Wholesalers",P(29,5,104),P(29,5,135));
        JettyBl("Orchard incline",market,P(74,5,135),P(82.72f,5.48f,134));
        routes.Add(("The seed crossing",new[]{P(81.72f,5.48f,134),P(87,5.48f,134),P(92,5.48f,134)}));
        foreach(int z in new[]{104,135}){
            for(int m=0;m<16;m++)LandingBl(P(-43.25f+7.5f*m,5,z),7.5f,6.7f);
            for(int i=0;i<5;i++){
                int side=(i%2==0?1:-1)*(z==104?1:-1);
                float x=new[]{-35,-21,-1,11,22}[i];
                var p=P(x,5,z);int k=i+(z==104?0:5);
                LandingBl(p+Z*side*8.04f,10.22f,9.49f);
                routes.Add(("Dwelling "+(k+1),new[]{p,p+Z*side*4,p+Z*side*9.24f}));
                if(place)HomeBl(p,side,k);
            }
            for(int i=0;i<4;i++){
                float x=33.76f+8.62f*i;
                int side=z==104?1:-1;
                var o=P(x,5,z);int k=i+(z==104?0:4);
                LandingBl(o+Z*side*7.82f,8.64f,9.14f);
                routes.Add(("Market bay "+(k+1),new[]{o,o+Z*side*4,o+Z*side*7.34f}));
                if(place)StallBl(o,side,k);
            }
        }
        if(!place)return;
        foreach(int z in new[]{104,135}){
            int side=z==104?1:-1;
            var from=P(29,5,z+side*11.7f);
            for(int j=0;j<5;j++){
                var basePoint=from+X*(.44f+8.6f*j);
                for(int l=0;l<19;l++){
                    Vector3 Rib(int b)=>basePoint+P(0,3.39f+4.61f*Sin(b*PI/19),-side*(6.78f-6.78f*Cos(b*PI/19)));
                    Beam(Rib(l),Rib(l+1),.228f,.31f,ivoryT);
                    if(j<4){
                        var a=Rib(l);var b=Rib(l+1);
                        var d=a+X*8.57f;var e=b+X*8.57f;
                        if(l%6!=4)Face(a,b,e,d,(l+j)%6==0?wetRust:wetGreen);
                        if(l%3==0)Beam(a,d,.102f,.113f,bronze);
                    }
                }
                foreach(float q in new[]{0f,13.56f}){
                    var m=basePoint-Z*side*q;
                    Block(m+Y*1.71f,.256f,3.42f,.273f,wetGreen);
                    Block(m+Y*.41f,.42f,.81f,.44f,stone);
                }
            }
        }
        MarkBl("Vaulted cloth market",true);
        // Shorten the guard at the end of the old quay for the opening in the through aisle.
        foreach(var t in Object.FindObjectsOfType<Transform>()){
            if(t.parent&&t.parent.name=="Orchard - cultivation walk"&&(t.name=="Railing collision"||t.name=="Handrail"||t.name=="Rail infill"||t.name=="Stanchion")){
                var a=t.position;
                if((Abs(a.z-4.13f)<.01f&&Abs(a.x-131)<4)||(Abs(a.z-48.87f)<.01f&&Abs(a.x-87)<3))t.gameObject.SetActive(false);
            }
            var p=t.position;
            if(Abs(p.z-63.86f)>.02f||p.y<5.01f||p.y>6.19f)continue;
            if(t.name=="Stanchion"&&p.x>64.13f&&p.x<67.49f){t.position=P(64.11f,p.y,p.z);continue;}
            if(t.name!="Railing collision"&&t.name!="Handrail"&&t.name!="Rail infill")continue;
            if(Abs(p.x-46)>.08f)continue;
            var scale=t.localScale;scale.z-=3.87f;t.localScale=scale;
            t.position-=X*1.935f;
        }
    }
    void HomeBl(Vector3 baseP,int side,int k){
        Vector3 Hs(float x,float z,float y=0)=>baseP+P(x,y,z*side);
        Color hue=new[]{H("9F3C25"),H("257071"),H("EBB866"),H("9AA488"),H("535E79")}[k%5];
        float height=3.14f+.327f*(k%3);
        // A narrow threshold, a sleeping bay to the left, a shaded window toward the water.
        foreach(var s in sides){
            Block(Hs(s*4.11f,8.32f,height/2),.23f,height,7.33f,hue);
            Block(Hs(s*2.712f,4.74f,height/2),2.823f,height,.25f,k%2==0?bone:hue);
            Block(Hs(s*3.43f,11.89f,height/2),1.61f,height,.26f,hue);
            foreach(float t in new[]{3.63f,8,12.04f})Block(Hs(s*4.26f,t,(height-.1f)/2),.213f,height+.37f,.22f,wood);
            Block(Hs(1.396f*s,4.53f,1.36f),.12f,2.73f,.323f,bronze);
            Beam(Hs(4.3f*s,3.7f,height),Hs(4.3f*s,12.15f,height),.344f,.224f,wood);
        }
        Block(Hs(0,4.72f,height-.31f),2.74f,.64f,.271f,hue);
        Block(Hs(0,11.88f,.47f),5.3f,.94f,.36f,bone);
        Block(Hs(0,11.82f,.95f),5.39f,.14f,.62f,wood);
        for(int m=-2;m<=2;m++)Block(Hs(m*.89f,11.84f,height/2+.45f),.092f,height-1,.13f,bronze);
        float pitch=k%2==0?1.78f:1.02f;
        for(int m=0;m<2;m++){
            float z0=m==0?3.3f:8.41f,z1=m==0?8.41f:12.77f;
            var p=Hs(0,z0,height+(m==0?0:pitch));var q=Hs(0,z1,height+(m==0?pitch:.18f));
            Beam(p,q,9.66f,.228f,k%3==0?wetRust:wetGreen);
            for(int r=-7;r<=7;r++)Beam(p+Y*.118f+X*r*.64f,q+Y*.118f+X*r*.64f,.069f,.112f,bronze);
            foreach(int t in sides)Beam(p+X*4.527f*t-Y*.18f,q+X*4.527f*t-Y*.18f,.27f,.31f,wood);
        }
        Block(Hs(-2.94f,9.53f,.26f),1.85f,.54f,3.81f,wetPine);
        Block(Hs(-2.94f,9.53f,.61f),1.826f,.186f,3.78f,cream);
        Block(Hs(-2.94f,8.92f,.77f),1.826f,.169f,2.45f,hue);
        Block(Hs(-2.94f,10.87f,.753f),1.43f,.196f,.68f,cream);
        var o=Hs(2.87f,8.24f);
        foreach(var s in sides)Block(o+Z*.89f*s+Y*.45f,.86f,.9f,.16f,wood);
        Block(o+Y*.9f,1.44f,.153f,2.59f,plank);
        for(int j=0;j<=k%4;j++){
            var a=o+Y*.966f+Z*(j*.48f-.84f);
            Drum(a,a+Y*(k%3==0?.41f:.204f),.119f,.17f,j%2==0?hue:cream,9);
        }
        if(k%3==0){
            Block(Hs(-2.92f,8.36f,2.29f),1.85f,.14f,3.7f,wood);
            foreach(int s in sides)Bar(Hs(-2.1f,8.36f+s*1.7f),Hs(-2.1f,8.36f+s*1.7f,2.49f),.06f,wood);
            Block(Hs(-2.92f,8.36f,2.45f),1.78f,.211f,3.67f,wetOchre);
        }else if(k%3==1){
            for(int j=0;j<11;j++)Bar(o+P(.5f,.96f,.17f*j-.9f),o+P(.5f,1.49f+.11f*j,.17f*j-.9f),.062f,bronze);
        }else{
            for(int j=0;j<5;j++)Block(Hs(2.21f+j*.34f,4.21f,2.05f),.274f,.77f+.17f*Cos(j),.055f,j%2==0?hue:milk);
        }
        Bar(Hs(-1.69f,4.32f,1.97f),Hs(-1.69f,4.32f,2.39f),.144f,lamp);
        MarkBl("House "+k,true);
    }
    void StallBl(Vector3 p,int side,int k){
        Vector3 St(float x,float z,float y=0)=>p+P(x,y,z*side);
        var colors=new[]{kelpM,ochre,wetRust,cream,wetBlue,milk,H("D57652"),rose};
        var col=colors[k];
        foreach(var s in sides){
            Block(St(2.84f*s,7.44f,.487f),1.296f,.976f,6.46f,wetPine);
            Block(St(2.84f*s,7.44f,1.011f),1.4f,.138f,6.62f,dryOak);
            for(int j=0;j<7;j++){
                var a=St(2.87f*s,4.98f+j*.807f,1.087f);
                if(k%4==0){
                    for(int n=0;n<4;n++)Bar(a+X*(n*.245f-.36f),a+X*(n*.245f-.34f)+Y*(.29f+.094f*Sin(n*j)),.111f,n%2==0?col:wetOchre,8);
                }else if(k%4==1){
                    for(int n=0;n<4;n++)Block(a+Y*(.068f+.129f*n),1.07f,.114f,.675f,(j+n)%2==0?col:cream);
                }else if(k%4==2){
                    Drum(a,a+Y*.244f,.24f,.319f,col,16);
                    Drum(a+Y*.244f,a+Y*.483f,.319f,.11f,cream,16);
                    Bar(a+Y*.483f,a+Y*.49f,.098f,gun);
                }else{
                    for(int n=0;n<3;n++)Bar(a+X*(n*.31f-.33f),a+X*(n*.31f-.33f)+Y*(.46f+.36f*Sin(j+n)),.112f,n==0?gilt:col);
                }
            }
            Bar(St(s*3.61f,3.76f),St(s*3.61f,3.76f,3.5f),.084f,wetGreen);
            for(int r=0;r<10;r++){
                float q=r*.347f;
                Beam(St(s*(q+.17f),3.3f,3.35f),St(s*(q+.17f),6.97f,4.77f),.352f,.082f,r%5==0?cream:col);
                Block(St(s*(q+.17f),3.3f,3.18f),.347f,.402f,.09f,r%5==0?cream:col);
            }
        }
        SeatBl(St(0,10.63f),X,wood);
        Beam(St(-3.73f,3.64f,3.45f),St(3.73f,3.64f,3.45f),.117f,.103f,wood);
        Beam(St(-4.3f,6.99f,4.73f),St(4.3f,6.99f,4.73f),.174f,.179f,bronze);
        MarkBl("Counter "+k,true);
    }
 }
}
