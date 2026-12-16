using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    partial void Cistern(){
        Vector3 A(float x,float h,float z)=>P(1160+x,bankY+h,765+z);
        var well=A(6,0,-4);
        Drum(well-Y,well+Y*6.3f,3.84f,3.34f,stone,36);
        Drum(well+Y*6.3f,well+Y*6.58f,3.4f,3.4f,slate,36,false);
        RingAt(well+Y*6.55f,3.4f,.14f,bone,36);
        Block(A(-2.65f,-.3f,-2.4f),11.6f,.68f,9.1f,stone);
        Block(A(-2.65f,3.32f,-2.4f),11.7f,.36f,9.2f,stone);
        Block(A(-2.65f,3.36f,-6.8f),11.8f,7,.5f,stone);
        foreach(float x in new[]{-8.22f,2.88f})Block(A(x,3.26f,-2.4f),.43f,6.72f,8.9f,stone);
        Block(A(-4.9f,1.55f,1.85f),6.91f,3.2f,.42f,stone);
        Block(A(2,1.55f,1.85f),1.84f,3.2f,.42f,stone);
        Block(A(-1.94f,6.84f,-2.29f),13.85f,.61f,10.46f,slate);
        Block(A(-7.03f,3.26f,3.37f),4.52f,.48f,3.06f,slate);
        Block(A(6,.2f,3.78f),6.38f,.44f,2.38f,stone);
        foreach(int s in sides){
            Block(A(6+s*3.04f,.5f,3.78f),.32f,1,2.38f,stone);
            Block(A(6,.5f,3.78f+1.05f*s),6.4f,1,.29f,stone);
        }
        Block(A(6,.89f,3.79f),5.8f,.07f,1.83f,tide);
        RainPart("Wash court",3);
        Span("Night watch stair",new[]{A(-22,0,3.33f),A(-20,0,3.33f),A(-10,3.5f,3.33f),A(-8.97f,3.5f,3.33f)},2.43f,.55f,0);
        for(int j=0;j<3;j++)Block(A(-17.4f+3.7f*j,.16f+.645f*j,3.33f),.55f,1.08f+j*1.29f,2.31f,slate);
        routes.Add(("Night watch turn",new[]{A(-9.5f,3.5f,3.33f),A(-6.45f,3.5f,3.33f),A(-6.45f,3.5f,-1),A(.57f,3.5f,-1)}));
        routes.Add(("Wash arch",new[]{Wet(1160,-14),A(0,0,0),A(0,0,-4.68f),A(-6.55f,0,-4.68f)}));
        routes.Add(("Wash stones",new[]{A(0,0,6.58f),A(11,0,6.58f),Wet(1171,-14)}));
        routes.Add(("Loft approach",new[]{Wet(1136,-14),A(-24,0,3.33f),A(-21,0,3.33f)}));
        for(int j=0;j<4;j++)RingAt(well+Y*(.57f+1.76f*j),3.8f-.14f*j,.122f,bronze,36);
        var tap=A(6,1.96f,3.46f);
        Bar(tap-5*Z,tap,.152f,brass,16);Bar(tap,tap-Y*.25f,.151f,brass,16);
        for(int i=0;i<4;i++)Bar(tap-Z*(.44f+i*.86f),tap-Z*(.55f+i*.86f),.21f,iron);
        Bar(A(6,7.25f,-4),well+6.31f*Y,.3f,bronze);
        for(int i=0;i<21;i++)Block(A(7.1f,1.26f+i*.204f,-.37f),i%5==0?.68f:.32f,.05f,.26f,cream);
        Block(A(7.1f,3.3f,-.55f),.73f,4.91f,.35f,gun);
        Bar(A(7.1f,.74f,-.34f),A(7.1f,3.85f,-.34f),.062f,blueLamp);
        for(int i=0;i<9;i++){
            float a=PI*i/9,b=PI*(i+1)/9;
            Beam(A(Cos(a)*1.19f,2.01f+.98f*Sin(a),1.93f),A(Cos(b)*1.19f,2.01f+.98f*Sin(b),1.93f),.58f,.27f,bone);
        }
        for(int i=0;i<2;i++){
            var w=A(-6.2f+3.2f*i,1.74f,2.1f);
            Block(w,1.28f,1.66f,.14f,lamp);
            foreach(int t in new[]{-1,0,1}){
                Block(w+X*.63f*t+Z*.086f,.084f,1.78f,.16f,wood);
                Block(w+Y*.83f*t+Z*.086f,1.43f,.07f,.16f,wood);
            }
        }
        RainPart("Gauge and spout",6);
        Bar(tap-Y*.23f,tap-Y*1.05f,.075f,new Color(.49f,.77f,.85f,.5f));
        RainPart("Falling thread",9,false);
        Loop("Keeper spout","Runoff",tap,2.1f,23,.37f,1.16f);
        Rail(A(-9.18f,3.5f,4.79f),A(-4.84f,3.5f,4.79f));
        Rail(A(-4.84f,3.5f,4.79f),A(-4.84f,3.5f,2.09f));
        Rail(A(-4.84f,3.5f,2.09f),A(2.82f,3.5f,2.09f));
        for(int i=0;i<4;i++){
            var p=A(-6.96f+2.55f*i,3.5f,-4.64f);
            Block(p+Y*.29f,1.53f,.52f,3.09f,wood);
            Block(p+Y*.69f,1.43f,.33f,3,shell);
            Block(p+Y*.87f-Z*1.01f,1.07f,.23f,.55f,bone);
            Block(p+Y*.87f+Z*.55f,1.55f,.19f,1.95f,i%2==1?glaze:ox);
            for(int j=0;j<3;j++)Block(p+Y*.969f+Z*(.04f+j*.087f),1.56f,.02f,.048f,cream);
            Bar(p-1.61f*Z+X*.98f,p-1.61f*Z+X*.98f+Y*3.1f,.081f,wood);
            Line(p+P(.98f,2.64f,-1.61f),p+P(.98f,2.64f,2.46f),.21f,.024f,rope);
            Block(p+P(.98f,1.56f,-1),.071f,1.88f,1.35f,Shade(tide,.67f));
            Lantern(p+P(.78f,1.84f,-1.43f),false);
        }
        for(int i=0;i<3;i++){
            var p=A(4.18f+i*1.8f,0,5.56f);
            Block(p+Y*.124f,.82f,.21f,.89f,wood);
            Block(p+Y*.245f,.71f,.134f,.72f,rope);
            foreach(int s in sides)Block(p+X*s*.39f+Y*.23f,.08f,.45f,.91f,wood);
            Block(p-Z*.43f+Y*.31f,.85f,.62f,.09f,wood);
            Block(p+P(.36f,1.04f,-.77f),.48f,.087f,.34f,i==1?indigo:shell);
        }
        var table=A(-3.71f,.04f,-1.41f);
        WorkTable(table,3.31f,1.63f,.81f,wood);
        foreach(int s in sides){
            WorkTable(table+Z*s*1.29f,3.19f,.49f,.45f,plank);
            Stoneware(table+P(s*.93f,.83f,s*.42f),.16f,glaze);
            Stoneware(table+P(-s*.93f,.83f,s*.42f),.232f,cream);
        }
        Lantern(table+Y*1.03f,false);
        for(int j=0;j<5;j++){
            var p=A(-7.63f,.27f+j*.562f,-1.7f);
            Block(p,.74f,.08f,4.42f,wood);
            for(int k=0;k<5;k++)Stoneware(p+Z*(k-2)*.74f+Y*.044f,R(.148f,.25f),j%2==0?copper:glaze,false);
        }
        for(int j=0;j<3;j++){
            var pole=A(-7.36f+j*4.32f,0,7.74f);
            Bar(pole,pole+Y*3,.073f,wood);
            if(j==2)break;
            Line(pole+Y*2.84f,pole+Y*2.84f+X*4.32f,.18f,.023f,rope);
            if(j==1||j==2)continue;
            for(int k=0;k<3;k++){
                var q=pole+X*(.85f+k*1.25f)+Y*2.71f;
                float h=R(.84f,1.66f);
                for(int t=0;t<6;t++){
                    Vector3 F(int a,float u)=>q+X*(a-3)*.16f+Z*(.076f*Sin(2.41f*a)+u*.15f)-Y*u;
                    Face(F(t,0),F(t+1,0),F(t+1,h),F(t,h),k==0?ochre:k==1?shell:glaze);
                }
            }
        }
        foreach(float x in new[]{-7.83f,-4.82f,-1.75f,1.31f,2.56f}){
            var p=A(x,3.51f,1.8f);
            Block(p+1.5f*Y,.18f,3.09f,.22f,wood);
            Beam(p+2*Y,p+Y*3+Z*.91f,.13f,.17f,wood);
            Block(p+Y*2.92f-Z*3.68f,.16f,.23f,9.89f,wood);
        }
        Block(A(-2.69f,6.34f,1.87f),11.89f,.38f,.32f,wood);
        Block(A(-2.69f,3.32f,2.18f),11.89f,.23f,.24f,wood);
        Block(A(0,2.98f,2.32f),3.14f,.49f,.22f,indigo);
        Lettering("COMB BATH",A(0,2.98f,2.45f),X,.338f,bone);
        for(int i=0;i<5;i++){
            var a=A(-6.6f+i*.52f,2.57f,2.17f);var b=a+P(0,-.39f,1.57f);
            Face(a,a+X*.529f,b+X*.529f,b,i%2==0?glaze:shell);
            Block(b+P(.26f,-.097f,0),.523f,.2f,.06f,i%2==0?glaze:shell);
            if(i%4==0)Bar(b+X*.22f,b+X*.22f-2.18f*Y,.051f,wood);
        }
        Lantern(A(1.57f,1.91f,2.35f),false);
        Bar(A(1.57f,2.16f,2.35f),A(1.57f,2.16f,1.86f),.052f,bronze);
        for(int j=0;j<3;j++){
            var p=A(3.69f+1.82f*j,1.015f,4.84f);
            for(int i=0;i<5;i++)Block(p+Z*(i-2)*.042f,.256f,.028f,.022f,wood);
            Block(p+Y*.06f,.26f,.08f,.223f,plank);
            Block(p+Y*.129f,.17f,.069f,.071f,wood);
        }
        for(int i=0;i<4;i++){
            var p=A(-6.95f+2.55f*i,3.52f,-2.63f);
            Block(p+Y*.243f,1.31f,.48f,.61f,wood);
            Block(p+Y*.504f,1.33f,.086f,.63f,plank);
            foreach(int s in sides)Block(p+Y*.267f+X*s*.51f,.064f,.564f,.651f,iron);
            Block(p+Y*.372f+Z*.313f,.184f,.174f,.044f,brass);
        }
        // Nets are repaired beside the laundry. Each watch has a patch colour and a locker.
        for(int i=0;i<4;i++){
            var p=A(-5.76f+i*1.45f,.04f,-6.19f);
            var c=new[]{ochre,indigo,ox,glaze}[i];
            Block(p+Y*1.23f,1.37f,2.46f,.67f,wood);
            Block(p+Y*1.24f+Z*.36f,1.21f,2.32f,.13f,c);
            for(int j=0;j<=i;j++)Block(p+P(.35f-j*.18f,1.95f,.44f),.066f,.2f,.04f,cream);
            Bar(p+P(-.46f,.76f,.54f),p+P(-.46f,1.28f,.54f),.036f,brass);
            foreach(int s in sides)Bar(p+P(-.46f,1.02f+s*.26f,.54f),p+P(-.46f,1.02f+s*.26f,.39f),.041f,brass);
            var bunk=A(-6.95f+i*2.55f,4.095f,-2.63f);
            Block(bunk,.65f,.06f,.55f,c);
            for(int j=0;j<=i;j++)Block(bunk+P(.24f-j*.14f,.038f,0),.036f,.017f,.28f,cream);
        }
        var rail=A(1.82f,.04f,-2.44f);
        WorkTable(rail,1.34f,4.81f,.86f,wood);
        foreach(int s in sides){
            var p=rail+Z*s*1.72f;
            Bar(p+Y*.86f,p+Y*2.74f,.072f,wood);
            for(int j=0;j<12;j++){
                var a=p-X*.4f+Y*(.89f+j*.051f);
                RingAt(a,.194f,.028f,ochre,14);
            }
        }
        for(int j=0;j<16;j++){
            float z=-1.68f+j*.224f;
            Bar(rail+P(0,1.13f,z),rail+P(0,2.57f,z),.01f,ochre,4);
        }
        for(int j=0;j<8;j++){
            float y=1.13f+.206f*j;
            Bar(rail+P(0,y,-1.73f),rail+P(0,y,1.73f),.012f,ox,4);
        }
        for(int i=0;i<8;i++){
            var p=A(-7.54f+i*1.36f,.04f,-2.41f);
            Block(p+Y*2.94f, .067f,.36f,8.44f,wood);
        }
        RainPart("Four bunks and chabots",5);
    }
 }
}
