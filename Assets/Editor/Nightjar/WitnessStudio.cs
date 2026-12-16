using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Noren(){
        // Five bays. The street counter gives way to a through passage and two workbenches.
        foreach(float x in new[]{3.59f,12.38f}){
            for(int j=0;j<=5;j++){
                var post=Wt(x,15.36f+j*3.1f+(j==1&&x<5?1.59f:0));
                Block(post+Y*2.07f,.199f,4.14f,.207f,wood);
                Block(post+Y*.226f,.26f,.452f,.26f,gun);
                foreach(int s in sides){
                    if(j+s<0||j+s>5)continue;
                    Beam(post+Y*2.96f,post+Y*3.87f+Z*s*.92f,.123f,.14f,umber);
                }
                Beam(post+Y*2.81f,post+Y*3.57f+X*Sign(x-8)*.81f,.125f,.13f,umber);
            }
            Block(Wt(x,23.11f,3.94f),.29f,.31f,16.47f,wood);
            Block(Wt(x,23.11f,3.64f),.32f,.083f,16.47f,bronze);
        }
        foreach(int s in sides){
            var a=Wt(8,23.11f,6.31f);var b=Wt(8+s*5.89f,23.11f,3.48f);
            Beam(a,b,17.46f,.23f,s==1?tide:deep);
            Beam(b-Z*8.77f,b+Z*8.77f,.28f,.32f,glaze);
            for(int j=0;j<=25;j++){
                var q=Z*(-8.63f+j*.69f);
                Beam(a+q-Y*.2f,b+q-Y*.2f,.12f,.18f,wood);
                Bar(a+q+Y*.121f,b+q+Y*.121f,.077f,tide,6);
            }
            for(int j=0;j<6;j++){
                var q=Z*(j*3.1f-7.75f);
                Beam(a+q-Y*.42f,b+q-Y*.42f,.165f,.283f,wood);
                Beam(a+q-Y*.39f,a+q-Y*2.44f,.167f,.17f,wood);
                Beam(a+q-Y*2.45f,a+q-Y*2.45f+X*4.55f*s,.16f,.19f,wood);
            }
        }
        Bar(Wt(8,14.21f,6.33f),Wt(8,31.94f,6.33f),.218f,glaze,12);
        for(int j=0;j<2;j++){
            float z=j==0?15.36f:30.86f;
            Block(Wt(8,z,.513f),8.82f,1.026f,.116f,wood);
            for(int i=0;i<=20;i++){
                float h=4.24f-Abs(i-10)*.21f;
                var a=Wt(3.61f+i*.44f,z);
                Block(a+Y*(h*.5f+1),.079f,h,.095f,wood);
                Block(a+Y*(h*.5f+2.42f),.423f,Max(.2f,h-2.46f),.072f,umber);
            }
            foreach(float h in new[]{1.02f,1.57f,2.81f,3.3f})Block(Wt(8,z,h),8.88f,.08f,.153f,wood);
        }
        Block(Wt(12.38f,18.46f,.54f),.14f,1.08f,6.19f,wood);
        Block(Wt(12.38f,27.75f,.54f),.14f,1.08f,6.19f,wood);
        Block(Wt(3.59f,27.75f,.49f),.112f,.98f,6.09f,wood);
        FirePart("Glaze shop trusses",2);
        var cord=Wt(2.64f,15.03f,3.19f);
        Bar(cord,cord+Z*15.99f,.058f,bronze,10);
        for(int i=0;i<6;i++)Bar(cord+Z*(.33f+3.1f*i),cord+Z*(.33f+3.1f*i)+X*.98f+Y*.45f,.047f,gun);
        for(int i=0;i<15;i++){
            var a=cord+Z*(.47f+1.034f*i);
            float len= i<3? .77f : i>9? .53f : 1.012f;
            for(int j=0;j<8;j++){
                Vector3 Valance(int k,float t)=>a+Z*((k-4)*.12f)+X*(.039f*Cos(k*2.3f+i*.6f)-.26f*t*t)+Y*(-len*t+.051f*Sin(k*.81f+i)*t);
                Face(Valance(j,0),Valance(j,.49f),Valance(j+1,.49f),Valance(j+1,0),midnight);
                Face(Valance(j,.49f),Valance(j,.92f),Valance(j+1,.92f),Valance(j+1,.49f),midnight);
                Face(Valance(j,.92f),Valance(j,.956f),Valance(j+1,.956f),Valance(j+1,.92f),i%5==0?ochre:pearl);
                Face(Valance(j,.956f),Valance(j,1),Valance(j+1,1),Valance(j+1,.956f),midnight);
                if(j%2==0)Bar(Valance(j,0),Valance(j,0)+Y*.088f,.022f,rope,5);
            }
        }
        FirePart("Split indigo",5,false);
        WorkTable(Wt(3.72f,17.79f),1.12f,4.22f,.91f,wood);
        WorkTable(Wt(4.47f,26.66f),1.07f,3.65f,1,wood);
        WorkTable(Wt(9,28.23f),3.82f,1.38f,.97f,wood);
        WorkTable(Wt(10.74f,17.56f),1.46f,3.2f,.82f,wood);
        for(int i=0;i<4;i++)Block(Wt(4.52f,17.71f,.86f+.36f*i),.11f,.057f,4.6f,wood);
        foreach(int s in sides)Block(Wt(4.54f,17.71f+s*2.23f,1.39f),.081f,2.78f,.094f,umber);
        Block(Wt(4.55f,17.71f,1.69f),.072f,1.92f,4.47f,H("63351B"));
        for(int i=0;i<4;i++){
            var p=Wt(3.17f,16.13f+3.1f*i,2.44f);
            Bar(p,p+Y*1.21f,.015f,gun);
            Lantern(p,false);
            Drum(p+Y*.18f,p+Y*.32f,.273f,.076f,bronze);
        }
        var chain=Wt(8.5f,27.4f,2.15f);
        Lantern(chain,false);Bar(chain+Y*.25f,chain+Y*3.58f,.012f,gun);
        Drum(chain+Y*.14f,chain+Y*.43f,.53f,.11f,jade);
        FirePart("Mixing tables",2);
        GlazeCards();WheelRoom();
        routes.Add(("Window shopping",new[]{Wt(2.49f,14.76f),Wt(2.49f,22.87f),Wt(2.49f,30.14f)}));
        routes.Add(("Open shop passage",new[]{Wt(1.55f,23),Wt(17,23)}));
        routes.Add(("Test bench",new[]{Wt(8,23),Wt(8,26.87f),Wt(10.11f,26.87f)}));
        routes.Add(("Behind the samples",new[]{Wt(6,23),Wt(6,16.43f)}));
        routes.Add(("Under the eaves",new[]{Wt(14.48f,14.89f),Wt(14.48f,33.61f)}));
    }
    void Saggar(Vector3 p,int count,float r){
        float h=r*1.24f;
        for(int i=0;i<count;i++){
            var a=p+i*h*Y;
            var b=a+Y*h;
            var color=Color.Lerp(umber,bone,.32f+.51f*Abs(Sin(i+6*p.z)));
            Drum(a,b,r*.94f,r,color,14,false);
            Drum(b,b-Y*h*.037f,r,r*.837f,shell,14,false);
            Drum(b-Y*h*.037f,a+Y*h*.16f,r*.837f,r*.804f,soot,14,false);
            Bar(a+Y*h*.09f,a+Y*h*.147f,r*.84f,umber,14);
            foreach(int side in sides){
                var point=a+Y*h*.62f+X*(r-.004f)*side;
                Block(point,.058f,.081f,r*.61f,bronze);
                Block(point+X*.033f*side,.024f,.047f,r*.39f,soot);
            }
        }
    }
    void WareStreet(){
        foreach(int side in sides){
            for(int i=0;i<4;i++){
                var a=Firing+Rad(-PI*.25f+side*(.351f+.119f*i))*6.51f;
                Saggar(a,2+(i*3+side+3)%4,.322f);
                var b=Firing+Rad(-PI*.25f+side*(.542f+.25f*i))*2.27f;
                Saggar(b,i+1,.232f);
            }
            for(int i=0;i<3;i++){
                var q=Firing+Rad(-PI*.25f+side*(1.47f+.165f*i))*4.92f;
                Saggar(q,2+2*i,.266f);
            }
            var a0=Wt(-8.91f+side*.36f,16.38f);
            Beam(a0,a0+Y*5.46f+Z*1.28f,.112f,.138f,midnight);
        }
        for(int i=0;i<15;i++){
            var a=Wt(-8.91f,16.38f)+(i+1)*(Y*5.46f+Z*1.28f)/16;
            Beam(a-X*.36f,a+X*.36f,.113f,.069f,midnight);
        }
        for(int i=0;i<5;i++)Saggar(Wt(-5.56f+i*.72f,41),1+(i*2+2)%5,.31f);
        for(int i=0;i<6;i++){
            var p=Wt(-1.22f,26.07f+.574f*i);
            Saggar(p,i%3+1,.25f);
        }
        JugAt(Wt(-6.56f,16.47f),3.45f,soot);
        JugAt(Wt(-5.34f,16.24f),2.16f,glaze);
        JugAt(Wt(-5.51f,17.14f),2.58f,ochre);
        FirePart("Loaded saggars",4);
        var cart=Wt(4.21f,34.61f);
        Block(cart+Y*.61f,1.42f,.157f,2.72f,wood);
        foreach(int s in sides){
            Beam(cart+X*s*.52f-Z*1.09f+Y*.41f,cart+X*s*.52f+Z*2.34f+Y*.91f,.119f,.11f,umber);
            Block(cart+X*s*.67f+Y*.796f,.09f,.25f,2.72f,plank);
            var axle=cart+Z*.85f*s+Y*.39f;
            Bar(axle-X*.89f,axle+X*.89f,.074f,gun);
            foreach(int k in sides){
                var p=axle+X*.81f*k;
                Eyelet(p,.356f,.064f,.119f,gun,20);
                Eyelet(p,.298f,.044f,.097f,wood,20);
                for(int j=0;j<10;j++)Beam(p,p+.308f*(Y*Cos(j*PI/5)+Z*Sin(j*PI/5)),.043f,.042f,wood);
                Bar(p,p+X*k*.138f,.081f,brass,8);
            }
            for(int i=0;i<4;i++)Saggar(cart+X*s*.284f+Z*(.56f*i-.84f)+Y*.692f,(i+s+2)%3+1,.26f);
        }
        FirePart("Ware cart",2);
        routes.Add(("Around the cart",new[]{Wt(0,35),Wt(1.6f,37.84f),Wt(6.25f,37.84f),Wt(6.27f,33),Wt(1.39f,32.53f)}));
        routes.Add(("Cool room aisle",new[]{Firing+Rad(-PI/4)*1.92f,Firing,Firing-Rad(-PI/4)*1.33f}));
    }
    void DryingCourt(){
        WareStreet();TidalRose();
        // The waste heat from the next firing dries new racks in a covered yard.
        var rack=Wt(7,45);
        for(int i=0;i<4;i++){
            var p=rack+X*(i*3.12f-4.68f);
            foreach(int s in sides){
                var q=p+Z*4.19f*s+X*(i==1?-1.56f:i==2?1.56f:0);
                Block(q+Y*2.13f,.183f,4.26f,.175f,tide);
                Beam(q+Y*3.11f,q+Y*4.04f-Z*1.19f*s,.137f,.14f,wood);
                Block(q+Y*.26f,.317f,.541f,.317f,stone);
            }
            Beam(p+Y*4.2f-Z*5.17f,p+Y*4.2f+Z*5.17f,.144f,.23f,wood);
            if(i==3)continue;
            for(int j=0;j<12;j++){
                Vector3 Across(int k,float s)=>p+X*(3.12f*k/12)+Y*(4.34f-.69f*Sin(k*PI/12))+Z*s*5.03f;
                Face(Across(j,-1),Across(j,1),Across(j+1,1),Across(j+1,-1),i==1?H("D29F54"):cream);
                if(j%2==0)Bar(Across(j,-1),Across(j+1,-1),.024f,brass,6);
            }
        }
        foreach(int s in sides)Block(rack+Y*4.07f+Z*s*4.19f,9.77f,.27f,.18f,wood);
        FirePart("Drying sails",5);
        for(int j=0;j<3;j++){
            var p=rack+X*(3.12f*j-3.12f);
            foreach(int s in sides)foreach(int k in sides)Block(p+X*s*.51f+Z*k*2.46f+Y*.988f,.089f,1.976f,.084f,wood);
            for(int i=0;i<4;i++){
                Block(p+Y*(.34f+i*.48f),1.17f,.078f,5.09f,plank);
                for(int k=0;k<8;k++){
                    if((i+j*3+k)%7==0||i==3&&j==1)continue;
                    var a=p+Y*(.381f+.48f*i)+Z*(k*.58f-2.07f);
                    if(j==2){
                        Stoneware(a,.227f,glaze,false);
                    }else{
                        var tint=i%3==2?pearl:j==1?fired:bone;
                        Drum(a,a+Y*.201f,.237f,.164f,tint,8,false);
                        Drum(a+Y*.201f,a+Y*.185f,.164f,.135f,ochre,8,false);
                        Drum(a+Y*.185f,a,.135f,.198f,soot,8,false);
                    }
                }
            }
        }
        FirePart("Heat racks",4);
        foreach(int s in sides)routes.Add(("Rack aisle "+s,new[]{rack+X*1.56f*s-Z*6,rack+X*1.56f*s+Z*6}));
        routes.Add(("South of the sails",new[]{Wt(0,39),Wt(18.61f,39)}));
        routes.Add(("Outlet path",new[]{Wt(0,35),Wt(0,52),Wt(18.2f,52),Wt(18.2f,15)}));
        TeaBreak();
    }
    void TeaBreak(){
        var p=Wt(15.17f,45.71f);
        WorkTable(p,1.57f,3.58f,.788f,wood);
        foreach(int s in sides)WorkTable(p+X*1.21f*s,.54f,3.54f,.46f,plank);
        for(int i=0;i<6;i++){
            var a=p+Y*.789f+X*(i%2==0?-.539f:.539f)+Z*(i/2-1)*1.23f;
            if(i==3)continue;
            Stoneware(a,.148f,i==1?ochre:glaze,i==1||i==4);
            Bar(a-X*.08f+Y*.018f+Z*.224f,a+X*.113f+Z*.22f+Y*.019f,.012f,bronze);
        }
        JugAt(p+Y*.788f+Z*1.36f,.83f,tide);
        FirePart("Lunch for five",2);
        var board=p+Y*.805f-Z*.45f;
        Block(board,.707f,.034f,.706f,indigo);
        for(int j=0;j<8;j++)for(int k=0;k<8;k++){
            var cell=board+X*(j-3.5f)*.085f+Z*(k-3.5f)*.085f;
            Block(cell+Y*.021f,.083f,.013f,.083f,(j+k)%2==0?glaze:cream);
            if((j+k)%2==1||j==3&&k==1||j==6&&k==6)continue;
            if(j<2||j>5||j==4&&k==2||j==5&&k==5)
                Bar(cell+Y*.029f,cell+Y*.066f,.034f,j<4||k==2?ox:bone,10);
        }
        FirePart("Half a game",6,false);
        var exit=Wt(-3.52f,45,3.22f);
        Bar(exit,exit+X*5.84f,.182f,gun,12);
        foreach(int i in sides){
            var t=exit+X*5.84f;
            Bar(t,t+Z*3.8f*i,.14f,bronze,12);
            Bar(t+Z*3.8f*i,t+Z*3.8f*i+X*9.41f,.138f,gun,12);
            for(int j=0;j<=6;j++){
                var l=t+Z*3.8f*i+X*1.56f*j;
                Bar(l,l+Y*.69f,.026f,bronze,8);
                Bar(l-X*.045f,l+X*.045f,.17f,brass,12);
            }
        }
        FirePart("Warm air header",3);
        routes.Add(("Tea break",new[]{Wt(14,39),Wt(14,42.93f),Wt(16.6f,42.93f)}));
    }
 }
}
