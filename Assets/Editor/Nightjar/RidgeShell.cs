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
    int cubbiesD,openD;
    void PostShell(){
        // Ring is built in five-degree bays. A backed arch in each nest block makes the niche a true recess.
        void Slab(float a,float b,float y,float top,Color col,float r=13.66f,float R=14.37f){
            Vector3[] Section(float d)=>new[]{Dv(d,r,y),Dv(d,R,y),Dv(d,R,top),Dv(d,r,top)};
            var u=Section(a);var v=Section(b);Join(u,v,col);Face(u[3],u[2],u[1],u[0],col);Face(v[0],v[1],v[2],v[3],col);
        }
        void Arch(float a,float half,float y,float t,float rise,float cap){
            int n=half>20?28:14;
            float pad=half>20?.54f:.31f;
            Vector3 On(float i,float offset,float r){
                float u=i*PI/n;
                return Dv(a-(half+offset*4.04f)*Cos(u),r,t+(rise+offset)*Sin(u));
            }
            for(int i=0;i<n;i++){
                Vector3[] Heel(int j){
                    var p=On(j,0,13.66f);var q=On(j,0,14.37f);
                    return new[]{p,q,P(q.x,806+cap,q.z),P(p.x,806+cap,p.z)};
                }
                Join(Heel(i),Heel(i+1),tileD);
                foreach(float r in new[]{13.53f,14.32f}){
                    Vector3[] Brick(int j)=>new[]{On(j,0,r),On(j,0,r+.18f),On(j,pad,r+.18f),On(j,pad,r)};
                    Join(Brick(i),Brick(i+1),i%3==0?H("F7C487"):H("DE8B61"));
                }
            }
            foreach(int s in sides){
                float angle=a+s*half;
                foreach(float r in new[]{13.55f,14.43f}){
                    var p=Dv(angle+s*pad*1.84f,r,y);
                    var q=p+Y*(t-y);
                    Beam(p,q,pad,pad,bronze);
                    Bar(q-Y*.26f,q+Y*.062f,pad*.83f,cream);
                }
            }
        }
        for(int j=0;j<72;j++){
            float a=5*j,b=a+5,m=a+2.5f;
            bool Gap(float x,float w=10)=>Abs(DeltaAngle(m,x))<w;
            bool door=Gap(90)||Gap(30)||Gap(270);
            bool wind=Gap(180,30);
            // Leave a broad arch above the sea, and a lower loggia for the archivist.
            if(!wind){
                if(!door)Slab(a,b,0,.79f,rustD);
                for(int i=0;i<9;i++){
                    if(door&&i<3)continue;
                    float y=.79f+1.238f*i;
                    if(j%6==0)Slab(a,b,y,y+1.238f,rustD);
                    else PostNest(a,b,y,j,i);
                }
                Slab(a,b,11.932f,12.31f,rustD);
            }
            if(!Gap(270)&&!Gap(180,15)&&!Gap(90,15)&&!Gap(0,15)){
                Slab(a,b,-8,-.51f,j%3==0?rustD:tileD);
            }
            foreach(float h in new[]{-.59f,-8.46f,11.95f}){
                Slab(a,b,h-.17f,h+.15f,bronze,13.31f,14.67f);
                Slab(a,b,h-.32f,h-.17f,rustD,13.44f,14.51f);
            }
            if(wind)Rail(Dv(a,13.81f),Dv(b,13.81f));
            if(Gap(180,15)||Gap(90,15)||Gap(0,15))Rail(Dv(a,13.81f,-8),Dv(b,13.81f,-8));
        }
        Arch(180,30,0,5.8f,5.42f,12.31f);
        foreach(float angle in new[]{30,90,270})Arch(angle,10,0,2.61f,1.51f,4.504f);
        Arch(270,10,-8,-5.11f,1.67f,-.51f);
        foreach(float angle in new[]{0,90,180})Arch(angle,15,-8,-5.25f,3.31f,-.51f);
        PostPart("Pigeonholes",2,true);
        for(int i=0;i<12;i++){
            float a=i*30;
            var v=Dv(a,13.42f,-.72f);
            Beam(Dv(a,.66f,-.72f),v,.42f,.61f,darkD);
            var q=Dv(a,13.42f,11.75f);
            Beam(q,Dv(a,1.1f,11.75f),.376f,.416f,darkD);
            var before=Dv(a,7.42f,12.52f);
            for(int j=1;j<=8;j++){
                var u=Dv(a,7.42f-j*.79f,12.52f+3.91f*Sin(j*.163f));
                Beam(before,u,.167f,.224f,wood);before=u;
            }
            Beam(Dv(a,7.42f,12.57f),Dv(a+30,7.42f,12.57f),.24f,.31f,bronze);
            if(i%3!=0&&i!=1){
                var toe=Dv(a,14.52f,-8);
                Beam(toe,toe+Y*20.25f,.48f,.49f,patinaD);
                foreach(float f in new[]{0,7.5f,19.9f})Bar(toe+Y*f,toe+Y*(f+.33f),.47f,goldD);
            }
        }
        RingAt(PostPt(0,0,16.31f),1.11f,.291f,bronze,36);
        RingAt(PostPt(0,0,15.22f),3.77f,.143f,copper,36);
        Bar(PostPt(0,0,-8),PostPt(0,0,16.51f),.551f,darkD,20);
        foreach(float h in new[]{-7.19f,-1.11f,1.4f,11.68f,16.13f})Bar(PostPt(0,0,h),PostPt(0,0,h+.42f),.72f,bronze,16);
        Bar(PostPt(0,0,16.42f),PostPt(0,0,18.41f),.136f,copper);
        Drum(PostPt(0,0,18.41f),PostPt(0,0,18.97f),.41f,.049f,goldD,12);
        PostPart("Lantern ribs",0,true);
        PostSigns();
    }
    void PostNest(float a,float b,float y,int j,int i){
        cubbiesD++;
        var random=(i*17+j*53+i*j*11)%31;
        bool vacant=random>10;
        if(vacant)openD++;
        float mid=(a+b)*.5f;
        var earth=random<13?H("B95135"):random<22?tileD:H("C56142");
        // Arched passage, lined with a dark fired slip. Cover strips meet on the radial faces.
        Vector3 Wall(float x,float h,float r)=>Dv(mid+2.5f*x,r,y+h);
        var names=new[]{inkD,goldD,patinaD,H("924331"),H("DAA871")};
        var shutter=names[(i+j+random)%5];
        Vector3 Rear(float x,float h)=>Wall(x,h,vacant?14.26f:13.76f);
        var ctr=Rear(0,.552f);
        var border=new List<Vector2>{new Vector2(-.508f,.181f),new Vector2(-.508f,.695f)};
        for(int k=1;k<=6;k++)border.Add(new Vector2(-.508f*Cos(k*PI/6),.695f+.326f*Sin(k*PI/6)));
        border.Add(new Vector2(.508f,.181f));
        Vector3 Front(Vector2 p)=>Wall(p.x,p.y,13.66f);
        for(int k=0;k<border.Count;k++){
            var l=border[k];var r=border[(k+1)%border.Count];
            var f=Front(l);var g=Front(r);var d=Rear(l.x,l.y);var e=Rear(r.x,r.y);
            Face(f,g,e,d,k==border.Count-1?bronze:H("693022"));
            Face(ctr,d,e,ctr,vacant?H("291E22"):shutter);
            if(k>0&&k<7)Face(f,g,Wall(r.x,1.238f,13.66f),Wall(l.x,1.238f,13.66f),earth);
        }
        foreach(int s in sides){
            Face(Wall(s,0,13.66f),Wall(s,1.238f,13.66f),Wall(s*.508f,1.238f,13.66f),Wall(s*.508f,0,13.66f),earth);
        }
        Face(Wall(-.508f,0,13.66f),Wall(.508f,0,13.66f),Wall(.508f,.181f,13.66f),Wall(-.508f,.181f,13.66f),earth);
        Face(Wall(-1,0,14.37f),Wall(-1,1.238f,14.37f),Wall(1,1.238f,14.37f),Wall(1,0,14.37f),earth);
        Beam(Wall(-.721f,.127f,13.51f),Wall(.721f,.127f,13.51f),.419f,.11f,random%3==0?bronze:H("E8A579"));
        if(!vacant){
            Bar(Rear(.233f,.51f),Wall(.233f,.51f,13.62f),.038f,goldD,6);
            foreach(float h in new[]{.31f,.68f})Beam(Wall(-.52f,h,13.737f),Wall(-.19f,h,13.737f),.041f,.044f,gun);
        }
        if(i<=1)for(int k=0;k<=random%4;k++){
            float t=-.114f+k*.076f;
            Beam(Wall(t,.073f,13.291f),Wall(t+.031f,.162f,13.291f),.012f,.012f,paperD);
        }
    }
    void PostSigns(){
        void Mark(Vector3 p,Vector3 d,string label){
            var left=p-Vector3.Cross(Y,d)*.5f;
            Bar(left,left+Y*2.91f,.061f,bronze);
            var q=left+Y*2.59f;
            Beam(q-d*1.04f,q+d*1.04f,.11f,.54f,inkD);
            Lettering(label,q-Vector3.Cross(d,Y)*.063f,d,.225f,paperD);
            Bar(q+Y*.31f,q+Y*.66f,.096f,lamp,10);
            Drum(q+Y*.66f,q+Y*.78f,.204f,.041f,gun,10);
        }
        Mark(Dv(30,17.4f)+OutD(30)*1.18f,OutD(-60),"RECORDS");
        Mark(Dv(-90,17.4f)+OutD(-90)*1.18f,OutD(180),"UPPER WALK");
        Mark(Dv(90,16.79f)-X*1.93f,X,"RIDGE");
        PostPart("Enamel plates",1,true);
    }
 }
}
