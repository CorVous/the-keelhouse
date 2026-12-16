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
    void HpHouse(){
        var centre=(HpWay(21,true)+HpWay(22,true))*.5f;
        float length=(HpWay(23,true).z-HpWay(20,true).z)*.5f;
        Vector3 V(float x,float y,float z)=>centre+P(x,y,z);
        Vector3 Arch(float t,float z)=>V(7.48f*Cos(t),5.44f+5.32f*Sin(t),z);
        // The roof is rolled in overlapping short shells, each carried by a bow truss.
        for(int j=0;j<10;j++){
            float z=Lerp(-length-1.12f,length+1.12f,j*.1f),e=z+(length+1.12f)*.2f;
            for(int k=0;k<22;k++){
                float t=PI*k/22,u=PI*(k+1)/22;
                var a=Arch(t,z);var b=Arch(u,z);var c=Arch(u,e);var d=Arch(t,e);
                Face(a,b,c+Y*.22f,d+Y*.22f,Shade(srRed,.96f+.16f*Sin(j*10.4f+k*1.53f)));
                Face(a-Y*.25f,d-Y*.25f,c-Y*.25f,b-Y*.25f,srDark);
                Beam(a-Y*.24f,b-Y*.24f,.21f,.31f,srDark);
                Beam(d,c,.26f,.51f,j==9?hpCopper:srRust);
                if(k%3==1)Beam(a-Y*.41f,d-Y*.41f,.18f,.186f,srPine);
                if(j==0)Beam(a,b,.29f,.38f,hpCopper);
            }
        }
        SrPart("Harp barrel",5);
        for(int j=0;j<=9;j++){
            float z=Lerp(-length,length,j/9f);
            Beam(V(-6.42f,5.39f,z),V(6.42f,5.39f,z),.28f,.41f,srDark);
            foreach(int s in sides){
                var p=V(s*6.28f,0,z);
                Beam(p-Y*.55f,p+Y*8.08f,.38f,.39f,srDark);
                Beam(p+Y*3.48f,p-X*s*2.09f+Y*5.48f,.24f,.24f,srPine);
                Beam(p+Y*5.48f,V(s*1.1f,10.14f,z),.16f,.19f,srPine);
                if(j==9)continue;
                float dz=length*2/9;
                Block(p+Z*dz*.5f+Y*.53f,.32f,1.12f,dz,srTeal);
                foreach(float h in new[]{1.17f,4.17f,5.39f,7.74f})Beam(p+Y*h,p+Y*h+Z*dz,.23f,.14f,srPine);
                for(int k=0;k<5;k++){
                    var a=p+Z*(k*dz/5);
                    Beam(a+Y*4.17f,a+Y*7.71f,.09f,.09f,srDark);
                    if(k>0&&j%3==0)Beam(a+Y*1.14f,a+Y*4.19f,.086f,.083f,srDark);
                }
                if(j%3!=0)Beam(p+Y*2.05f,p+Y*2.05f+Z*dz,.096f,.114f,srDark);
            }
        }
        foreach(int s in sides){
            var p=V(0,0,s*length);
            for(int k=-12;k<=12;k++){
                var a=p+X*k*.5f;
                float h=4.94f+5.27f*Sqrt(1-k*k/224f);
                float y=Abs(k)<4?4.18f:0;
                Beam(a+Y*y,a+Y*h,.116f,.129f,srDark);
                if(Abs(k)==4)Beam(a,a+Y*5.4f,.32f,.33f,srPine);
                if(Abs(k)>4)Block(a+Y*.51f,.5f,1.02f,.22f,srTeal);
            }
            foreach(float h in new[]{4.21f,6.72f,7.91f,9.08f}){
                float width=h<8?6.27f:4.43f;
                Beam(p-X*width+Y*h,p+X*width+Y*h,.18f,.17f,srPine);
            }
        }
        SrPart("Harp glazed cage",0,true);
        for(int j=0;j<9;j++){
            float z=Lerp(-length,length,(j+.5f)/9f);
            foreach(int s in sides){
                var p=V(6.33f*s,5.52f,z);
                Block(p,.03f,2.01f,2.96f,j%3==1?H("F9C276"):H("CB8A4B"));
                if(j%3!=1)continue;
                var q=V(1.8f*s,5.36f,z);
                Bar(q,q-Y*.94f,.035f,srDark,6);
                Drum(q-Y*.8f,q-Y*1.14f,.16f,.59f,srTeal,18);
                Drum(q-Y*1.14f,q-Y*1.47f,.32f,.15f,H("FFD698"),18);
            }
        }
        SrPart("Harp lanterns",6);
        foreach(int side in sides){
            var baseP=V(4.16f*side,0,-3.25f*side);var head=baseP+Y*2.31f;
            var feed=P(baseP.x,5.71f,baseP.z);
            Bar(feed,baseP,.665f,srTeal,18);
            for(int k=0;k<8;k++){
                var p=Vector3.Lerp(feed,baseP,k/8f);
                Bar(p-Y*.2f,p+Y*.2f,.801f,hpCopper,14);
                if(k%2==1)Beam(p,p-X*side*3.7f,.38f,.431f,srDark);
            }
            Drum(feed-Y*.19f,feed+Y*1.64f,1.57f,.68f,srBlack,14);
            Block(baseP+Y*.21f,3.22f,.48f,3.61f,srBlack);
            Drum(baseP+Y*.39f,head,1.36f,.87f,srTeal,20);
            for(int k=0;k<18;k++){
                var d=Horiz(k*PI/9);
                Beam(baseP+Y*.51f+d*1.36f,head+d*.857f,.123f,.16f,srTeal);
            }
            Bar(head-Y*.32f,head+Y*.43f,1.14f,hpCopper,24);
            Drum(head+Y*.42f,head+Y*1.23f,1.12f,.63f,srTeal,24);
            for(int i=0;i<3;i++)RingAt(head+Y*(1.22f+i*.144f),.65f-i*.16f,.122f,srGold,20);
            foreach(int s in sides){
                // Centreline feed lies out of the visitor's way beside each entrance.
                var outflow=HpMain(s<0?20:23,side);
                var a=head+Z*s*1.65f;
                var b=P(a.x,a.y,outflow.z-s*1.57f);
                var bend=P(outflow.x,b.y-.72f,outflow.z-s*.76f);
                Bar(head,b,.374f,srTeal,15);
                Bar(b,bend,.387f,hpCopper,14);Bar(bend,outflow,.369f,srTeal,14);
                foreach(var p in new[]{a,b,Vector3.Lerp(a,b,.6f)}){
                    Bar(p-Z*.106f,p+Z*.106f,.49f,hpCopper,14);
                    for(int k=0;k<10;k++){
                        var q=p+P(Cos(k*PI*.2f),Sin(k*PI*.2f),0)*.42f;
                        Bar(q-Z*.15f,q+Z*.15f,.041f,srGold,5);
                    }
                }
            }
            // Paired dials and spoked shutoff wheel on the aisle side.
            var n=-X*side;
            var hub=head+n*1.61f-Y*.84f;
            Bar(hub,hub-n*.67f,.089f,hpCopper,10);
            for(int j=0;j<24;j++){
                Vector3 Spoke(int k)=>hub+.48f*(Z*Sin(k*PI/12)+Y*Cos(k*PI/12));
                Bar(Spoke(j),Spoke(j+1),.047f,srRed,6);
                if(j%6==0)Bar(hub,Spoke(j),.032f,srRed,6);
            }
            WetTag(1);
            foreach(int s in sides){
                var p=hub+Y*.91f+Z*.31f*s;
                Bar(p-n*.63f,p,.258f,srGold,20);Bar(p,p+n*.024f,.208f,hpSalt,20);
                var c=p+n*.031f;
                for(int j=-6;j<=6;j++){
                    var d=Y*Cos(j*.33f)+Z*Sin(j*.33f);Beam(c+d*.141f,c+d*.194f,.013f,.012f,srDark);
                }
                Beam(c,c+Y*.104f+Z*s*.092f,.018f,.018f,srRed);
            }
            WetTag(12);
        }
        SrPart("Harp twin risers",1,true);
        var bench=V(4.97f,0,8.63f);
        WorkTable(bench,1.04f,3.5f,.91f,srPine);
        WorkTable(bench-X*1.26f,.57f,2.77f,.53f,srPine);
        WorkTable(V(-5.31f,0,-7.72f),.78f,5.16f,.54f,srPine);
        SrPart("Harp watch",0,true);
        for(int j=0;j<5;j++){
            var p=bench+Y*.91f+Z*(j*.54f-1.12f);
            Stoneware(p,.18f,j%2==0?srTeal:srGold,j==0);
            if(j!=0)Drum(p+Y*.119f,p+Y*(.149f+j*.03f),.136f,.034f,Color.Lerp(hpSalt,H("FA9E84"),j*.23f),10);
        }
        Lantern(bench+Y*1.12f+Z*1.4f);
        SrPart("Harp samples",12);
        routes.Add(("Harp sample table",new[]{HpWay(22,true),V(2.73f,0,8.25f),V(2.85f,0,10.61f)}));
        routes.Add(("Harp west watch",new[]{HpWay(21,true),V(-2.75f,0,-8),V(-4.36f,0,-8)}));
    }
 }
}
