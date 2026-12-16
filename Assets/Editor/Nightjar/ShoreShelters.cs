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
    Vector3[] neapWalk,springWalk;
    void Shelters(){
        // A sheet is hemmed to both rails of a bay and laced to the ridge rope.
        foreach(int s in sides){
            var p=s<0?neapWalk:springWalk;
            Vector3 Across(int i)=>Vector3.Cross(Y,p[Min(p.Length-1,i+1)]-p[Max(0,i-1)]).normalized;
            void Canvas(int j,bool tall){
                int count=CeilToInt(Vector3.Distance(p[j-1],p[j])/18f);
                Vector3 Point(int k,float u,float v){
                    float f=(k+u)/count;
                    var q=Vector3.Lerp(p[j-1],p[j],f);
                    var right=Vector3.Lerp(Across(j-1),Across(j),f);
                    float dip=Sin(u*PI),edge=Pow(Abs(v),1.5f);
                    float height=(tall?7.75f:5.71f)-(tall?3.31f:1.09f)*edge-(.23f+.44f*edge)*dip;
                    return q+Y*height+right*(v*3.26f);
                }
                for(int k=0;k<count;k++){
                    var canvas=tall?H("AF4531"):(j+k)%3==0?H("E69139"):H("EFD79F");
                    for(int b=-5;b<5;b++){
                        for(int a=0;a<8;a++){
                            Vector3 T(int u,int v)=>Point(k,u/8f,v*.2f);
                            Face(T(a,b),T(a,b+1),T(a+1,b+1),T(a+1,b),a==0||a==7?bronze:canvas);
                        }
                    }
                    if(!tall)continue;
                    foreach(int side in sides){
                        var st=Point(k,0,side);
                        var cap=Point(k,0,0);
                        Beam(st-Y*4.48f,st,.31f,.29f,verdSea);
                        Beam(st,cap,.26f,.31f,gun);
                        Beam(st-1.64f*Y,Vector3.Lerp(st,cap,.4f),.19f,.17f,bronze);
                        Beam(st,Point(k,1,side),.19f,.18f,gun);
                        var end=Point(k,1,side);
                        if(k==count-1){
                            Beam(end-Y*4.48f,end,.31f,.29f,verdSea);
                            Beam(end,Point(k,1,0),.26f,.31f,gun);
                        }
                        if(k%2==0){
                            for(int r=0;r<6;r++){
                                Vector3 Louvre(float t,float h)=>Point(k,t,side)-Y*(h+1.04f);
                                Beam(Louvre(0,.35f*r),Louvre(1,.35f*r),.092f,.17f,wineSea);
                            }
                        }
                    }
                    Beam(Point(k,0,0),Point(k,1,0),.21f,.19f,inkSea);
                }
            }
            for(int j=1;j<5;j++)Canvas(j,false);
            if(s<0){for(int j=11;j<p.Length-1;j++)Canvas(j,false);}
            else{Canvas(10,true);Canvas(11,true);Canvas(12,true);}
            ShorePart(s<0?"Sun cloth":"Red wind house",2,true);
        }
        // A shallow backless waiting seat on the landward side of each rest bay.
        foreach(var path in new[]{neapWalk,springWalk}){
            int j=path==neapWalk?10:11;
            var f=Vector3.ProjectOnPlane(path[j+1]-path[j-1],Y).normalized;
            var u=Vector3.Cross(Y,f);if(u.z>0)u=-u;
            var q=path[j]+u*2.14f;
            for(int i=0;i<3;i++){
                var a=q+Y*.51f+u*(.18f*(i-1));
                Beam(a-f*1.68f,a+f*1.68f,.171f,.099f,wineSea);
            }
            foreach(int side in sides){
                var a=q+f*1.31f*side;
                Beam(a-Y*.52f,a+Y*.419f,.32f,.32f,verdSea);
                Beam(a+Y*.42f-u*.29f,a+Y*.42f+u*.29f,.14f,.11f,bronze);
            }
        }
        ShorePart("Watch benches",0,true);
        // Rectangular copper drain grates, recessed lines and rim bolts on the station floor.
        for(int j=-15;j<=15;j++){
            var p=Atoll(j,-4.64f);
            Block(p+Y*.004f,.972f,.016f,.344f,gun);
            for(int i=-5;i<=5;i++)Block(p+X*(i*.082f)+Y*.016f,.049f,.009f,.284f,inkSea);
        }
        foreach(int side in sides)for(int i=0;i<4;i++){
            float x=side*(3.66f+4*i);
            var q=Atoll(x,-5.63f,well+.09f);
            Beam(q,q+Y*7.56f,.233f,.232f,verdSea);
            for(int j=0;j<9;j++){
                var c=q+Y*(j*.81f+.47f);
                Bar(c+Z*.114f,c+Z*.161f,.056f,bronze);
            }
        }
        ShorePart("Tide drains",1);
        // A bearing compass on the seaward bridge with a physical telescope trained on the cleaning reef.
        var b0=Atoll(-1.88f,44.76f,2);
        Drum(b0,b0+Y*.14f,.32f,.29f,inkSea,18);
        Drum(b0+Y*.14f,b0+Y*1.21f,.146f,.094f,bronze,18);
        for(int i=0;i<12;i++){
            var q=b0+Rad(i*PI/6)*.228f;
            Bar(q+Y*.12f,q+Y*.17f,.028f,gilt,6);
        }
        var centre=b0+Y*1.43f;var dir=(RayPos(0,0,0)-centre).normalized;
        foreach(int s in sides)Beam(b0+Y*1.12f,centre+X*s*.166f,.092f,.127f,inkSea);
        Bar(centre-X*.226f,centre+X*.226f,.057f,gilt,12);
        Drum(centre-dir*.47f,centre+dir*.59f,.094f,.143f,verdSea,24);
        foreach(float a in new[]{-.451f,-.31f,.18f,.466f,.592f})Bar(centre+dir*(a-.03f),centre+dir*a,.132f+.046f*a,gilt,20);
        Bar(centre-dir*.58f,centre-dir*.47f,.072f,black,18);
        Bar(centre+dir*.567f,centre+dir*.604f,.126f,inkSea,24);
        ShorePart("Viewing tube",1,true);
        routes.Add(("Over the station",new[]{Atoll(0,47,2),Atoll(-1.88f,45.62f,2)}));
    }
 }
}
