using UnityEngine;
using static UnityEngine.Mathf;
using System.Linq;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The pipes share a pressure valve and a working platform. The objects hung
    // in the air column determine what each keeper can hear or recover here.
    partial void Install(int i){
        var center=Well(i);var u=Balcony(i);var w=Vector3.Cross(Y,u);var deck=Pier(i);
        Vector3 A(float x,float y,float z)=>center+u*x+Y*y+w*z;
        Vector3 D(float x,float y,float z)=>deck+u*x+Y*y+w*z;
        void Hang(Vector3 p,Vector3 q,float r=.088f){
            Bar(p,q,r,bronze,6);Bar(p,p+(q-p).normalized*.77f,r*2.1f,brass,8);
        }
        void Rack(float h,float x,float offset,float v=.81f){
            float z=Sqrt(Max(1,55*55-x*x));
            Beam(A(x,h,-z),A(x,h,z),v,v,gun);
            foreach(int s in sides){
                var p=A(x,h,s*z);
                Beam(p,p-w*s*4+Y*offset,1.23f,1.36f,bronze);
                Bar(p-Y*1.7f,p+Y*1.7f,1.18f,gilt,10);
            }
        }
        void Flare(Vector3 origin,Vector3 axis,float len,float radius,Color col){
            var direction=axis.normalized;
            Vector3 Pt(float t)=>origin+direction*len*t;
            float Size(float t)=>radius*(.09f+.1f*t+.81f*t*t*t);
            for(int k=0;k<10;k++){
                float a=k*.1f,b=(k+1)*.1f;
                Drum(Pt(a),Pt(b),Size(a),Size(b),k%4==0?bronze:col,20,false);
            }
            Bar(Pt(.23f),Pt(.24f),Size(.24f),black,20);
            Drum(Pt(.983f),Pt(1.014f),radius,radius*1.029f,gilt,20,false);
        }
        if(i==1){
            // Cylindrical reed baskets wick brine. Long drying poles above the nests.
            for(int m=-3;m<=3;m++){
                Rack(27+2*Cos(m),m*11,4,.49f);
                for(int j=-3;j<=3;j++){
                    if(m*m+j*j>19||j==0||j==1&&m>2)continue;
                    if(m<0&&Abs(Abs(j*10)-Abs(m*11))<10)continue;
                    var p=A(m*11,-stages[i]-.8f,j*10);
                    float h=R(12,33);
                    Bar(p-Y*5,p+Y*(h*.57f),1.37f,glaze,9);
                    for(int k=0;k<6;k++){
                        var q=p+Rad(k*PI/3)*1.74f;var tip=q+h*Y*R(.84f,1.24f)+Rad(k*PI/3)*R(1,3);
                        Drum(q,tip,.59f,.237f,k%2==1?moss:jade,7);
                        Drum(tip-Y*1.13f,tip+Y*1.6f,.49f,.126f,ochre,8);
                    }
                    for(int k=0;k<3;k++)RingAt(p+Y*(3+k*3.54f),2.71f,.26f,wood,11);
                    Hang(p+Y*7,A(m*11,27+2*Cos(m),j*10),.14f);
                }
            }
        }
        if(i==2){
            // Three offset coral hammers. Each has its own counterweight and keeper.
            for(int j=-1;j<=1;j++){
                float x=8+21*j;float h=36-7*j;
                Rack(h,x,5,2.14f);
                var pivot=A(x,h,0);var head=A(x-5,10+j*2,2);
                Bar(pivot-w*3.2f,pivot+w*3.2f,2.69f,gun,18);
                foreach(int s in sides){
                    Beam(head+w*s*1.41f,pivot+w*s*1.84f,1.87f,1.53f,copper);
                    var weight=A(x+5,14+5*j,s*13);
                    Hang(weight,A(x,h,s*13),.27f);
                    Drum(weight-Y*3,weight+Y*3,2.11f,2.51f,gun,14);
                    Bar(weight+Y,weight+Y*1.85f,2.59f,gilt,14);
                }
                Drum(head-w*7,head+w*7,3.48f,3.06f,ox,28);
                for(int k=-2;k<=2;k++)Bar(head+w*(k*2.93f-.32f),head+w*(k*2.93f+.32f),3.54f,k==2?rose:brass,22);
                var plate=A(x,11,14);
                Bar(plate-w*.69f,plate+w*.69f,7.8f,rose,28);
                Bar(plate-w*1.17f,plate-w*.58f,3.26f,copper,18);
                Hang(plate+Y*6,A(x,h,14),.32f);
            }
        }
        if(i==3){
            // Listening trumpets are directed across the chamber to a single receiver.
            for(int j=0;j<18;j++){
                float t=j*PI/9;var basePoint=center+Rad(t)*56+Y*(15+8*Cos(3*t));
                var target=center+Y*5;
                Flare(basePoint,target-basePoint,j%2==0?28:17,j%2==0?6.55f:4.2f,j%3==0?glaze:brass);
            }
            for(int j=0;j<5;j++){
                var c=A(1,16+j*1.8f,0);
                RingAt(c,7+j*1.8f,.373f,pearl,32);
                foreach(int s in sides)Hang(c+w*s*(7+j*1.8f),A(1,40,s*15),.093f);
            }
            Rack(40,1,5);
        }
        if(i==4){
            // A former reef dweller rebuilt from recovered vertebrae.
            Vector3 Spine(float t)=>A(5+8*Sin(t*3.81f),14+5*Sin(t*4.51f)+8*t,-38+t*75);
            for(int j=0;j<43;j++){
                float t=j/43f;
                var a=Spine(t);var b=Spine(t+1f/43);
                float radius=.33f+1.43f*Sin(PI*(.24f+.75f*t));
                Bar(a,b,radius*.64f,umber,9);
                Drum(a,Vector3.Lerp(a,b,.76f),radius,radius*.87f,cream,10);
                Drum(a,a+Y*(radius*2.76f)+w*radius,radius*.44f,.17f,bone,7);
                if(j%9==0){
                    var q=A(j-16,43,-38+t*75);
                    Rack(43,j-16,4,.72f);Hang(a,q,.099f);
                }
                if(j>=20)continue;
                foreach(int s in sides){
                    Vector3 Rib(float l)=>a+u*s*(1.05f+radius*4.75f*Sin(2.55f*l))+Y*radius*(1.62f*Cos(3.1f*l)-1.69f)+w*l*3;
                    for(int k=0;k<8;k++)Drum(Rib(k*.125f),Rib((k+1)*.125f),.514f-k*.035f,.479f-k*.035f,cream,7);
                }
            }
            foreach(int s in sides){
                var jaw=Spine(0)+u*s*5;
                Drum(Spine(0),jaw,2.78f,2.16f,bone,12);
                Drum(jaw,Spine(0)-w*14+Y*5,2.58f,.51f,shell,12);
                var last=jaw;
                for(int k=1;k<=10;k++){
                    float t=k*.1f;var q=Spine(0)+u*s*(5-4.8f*t)-w*14*t+Y*(4*t-6*Sin(t*PI));
                    Bar(last,q,.68f,shell,9);last=q;
                }
                var fin=Spine(.19f)+u*s*7-Y*3;
                Drum(fin,fin+u*s*10+w*8-Y*2,1.37f,.88f,cream,9);
                for(int k=0;k<6;k++){
                    var tip=fin+u*s*(15+k*1.65f)+w*(15-k*1.59f);
                    Drum(fin+u*s*10+w*8-Y*2,tip,.354f,.119f,bone,7);
                }
            }
        }
        if(i==5){
            // Fabric pressure reservoir and the cage which limits its stroke.
            Rack(51,-16,8,2.36f);Rack(51,16,8,2.36f);
            for(int j=0;j<18;j++){
                float h=10+j*1.84f;
                Drum(center+Y*h,center+Y*(h+1.84f),j%2==0?12:19,j%2==1?12:19,j%2==0?ox:umber,48,false);
                if(j%2==1)RingAt(center+Y*h,19.06f,.42f,gilt,48);
            }
            foreach(int s in sides){
                Beam(A(-16,51,s*16),A(16,51,s*16),1.29f,1.98f,bronze);
                foreach(int k in sides){
                    var p=A(20*s,0,k*8);
                    Beam(p+Y*51,A(16*s,51,k*8),1.62f,1.48f,bronze);
                    Bar(P(p.x,-9,p.z),p+Y*52,1.27f,iron,12);
                    Bar(p+Y*3.47f,p+Y*8.7f,1.73f,bronze,12);
                    Beam(p+Y*9.37f,center+Y*9.37f,1.89f,1.38f,gun);
                }
            }
            Drum(center+Y*8.17f,center+Y*10.1f,13.7f,13.7f,copper,32);
            Drum(center+Y*42.7f,center+Y*44.8f,14.2f,14.2f,brass,32);
            Bar(center+Y*8.03f,center+Y*8.23f,8.47f,deep,32);
            Bar(center+Y*43.87f,center+Y*52,5,gun,20);
            foreach(int s in sides)Flare(A(0,46,s*4),w*s,39,10.7f,bronze);
        }
        if(i==6){
            // Jib stays and battened skins in repair.
            for(int j=0;j<7;j++){
                float x=j*11-32,wide=Sqrt(53*53-x*x)-2;
                float top=31+4*Sin(j*.98f);Rack(top,x,4);
                foreach(int s in sides){
                    float foot=7+R(0,16);float inset=R(6,14);
                    Vector3 Cloth(float t,float h)=>A(x+3.21f*Sin(PI*h)*Sin(PI*t),Lerp(foot+7*t,top-.5f,h),s*Lerp(inset+(1-h)*5,wide,t));
                    for(int k=0;k<9;k++)for(int r=0;r<6;r++){
                        Vector3 At(int t,int z)=>Cloth(t/9f,z/6f);
                        var a=At(k,r);var b=At(k+1,r);
                        Face(a,b,At(k+1,r+1),At(k,r+1),k==0||r==0?copper:(j+r)%5==0?ochre:j%2==0?cream:bone);
                        if(k%3==0)Bar(a,At(k,r+1),.064f,wood,5);
                        if(r==5)Hang(At(k,r+1),A(x,top,s*Lerp(inset,wide,k/9f)));
                    }
                    Hang(Cloth(0,0),A(x,top,s*wide),.116f);
                }
            }
        }
        if(i==7){
            // A flock of articulated tide birds built to show where the air spills.
            for(int j=-2;j<=2;j++){
                float x=j*15; Rack(45,x,6,1.08f);
                for(int k=-1;k<=1;k++){
                    var p=A(x,14+5*Sin(j*2+k)+3*Abs(k),k*22+5*Sin(j*1.7f));
                    float size=j==0&&k==0?1.63f:R(.53f,1.01f);
                    var f=Rad(PI*.66f+.22f*j+.35f*k);var right=Vector3.Cross(Y,f);
                    Drum(p-f*4.6f*size,p,.095f,.86f*size,glaze,9);
                    Drum(p,p+f*1.9f*size,.86f*size,.39f*size,gilt,10);
                    Drum(p+f*1.86f*size,p+f*4.89f*size,.394f*size,.018f,ox,8);
                    foreach(int s in sides){
                        var elbow=p+size*(right*5.1f*s+Y*(1.68f+Sin(j+k)));
                        var tip=elbow+size*(right*5*s-f*3+Y*Cos(k+j)*2);
                        Bar(p,elbow,.17f,bronze,9);Bar(elbow,tip,.116f,gilt,8);
                        Hang(elbow,A(x,45,k*22+s*2),.048f);
                        for(int n=0;n<16;n++){
                            float t=n/8f;
                            var a=t<1?Vector3.Lerp(p,elbow,t):Vector3.Lerp(elbow,tip,t-1);
                            var end=a-size*(f*(3.4f-.98f*t)+Y*.8f-right*.94f*s);
                            var side=right*size*.36f;
                            Face(a-side,a+side,end+side*.46f,end-side*.46f,n%4==0?ox:n%2==0?bone:salt);
                            Bar(a,end,.042f,bronze,5);
                        }
                    }
                }
            }
        }
        if(i==8){
            // Series of offset catch bowls return condensate down to the measuring well.
            for(int n=0;n<9;n++){
                var d=Rad(2*PI*n/9+.31f);var p=center+d*(24+7*Sin(n*3.24f));
                if(Vector3.Dot((Well(7)-center).normalized,d)>.935f||Vector3.Dot((Well(9)-center).normalized,d)>.935f)continue;
                var anchor=center+Y*63+d*55;
                Beam(anchor,center+Y*63,.67f,.78f,bronze);
                Hang(P(p.x,-7,p.z),p+Y*63,.162f);
                for(int j=0;j<9;j++){
                    var b=p+Y*(7+j*6.19f+2*Sin(n*.77f));
                    float r=2.18f+j*.24f;
                    Drum(b,b+Y*1.34f,.44f,r,j%3==0?gilt:glaze,16,false);
                    Bar(b+Y*1.16f,b+Y*1.23f,r*.897f,j%4==0?blueLamp:tide,16);
                    Drum(b+Y*1.31f,b+Y*1.47f,r,r*1.05f,pearl,16,false);
                }
            }
        }
        if(i==9){
            // Upper carousel suspended from the casing. Hundreds of ceramic tide records.
            for(int row=0;row<3;row++){
                float h=9+row*9,r=31+row*6;
                RingAt(center+Y*h,r,.93f,wood,60);RingAt(center+Y*(h+6),r,.63f,bronze,60);
                for(int j=0;j<60;j++){
                    var d=Rad(j*PI/30);var b=center+Y*h+d*r;
                    if(j%5==0)Beam(b,center+d*55+Y*(h+7),1.11f,.92f,bronze);
                    else{
                        Bar(b,b+Y*6,.31f,bronze,6);
                        for(int k=0;k<4;k++){
                            if((k*11+j+row)%13==0)continue;
                            var p=b+Y*(.63f+1.32f*k);
                            Drum(p,p+Y*1.12f,1.04f,1.02f,k==row?ox:(j%7==1?glaze:shell),8);
                            Bar(p+Y*.79f,p+Y*.89f,1.09f,j%9==1?lamp:wood,8);
                        }
                    }
                }
            }
        }
        if(i==10){
            // Slatted wave breaker behind the intake regulator.
            Rack(44,0,6,2);
            foreach(int s in sides){
                float axle=27+8*s;
                var hub=A(0,18,axle);
                Bar(hub-w*7,hub+w*7,3.8f,copper,24);
                for(int j=0;j<26;j++){
                    float a=PI*j/13;var d=u*Cos(a)+Y*Sin(a);var v=u*Cos(a+PI/2)+Y*Sin(a+PI/2);
                    var q=hub+d*20;
                    foreach(int k in sides){
                        var b=hub+w*k*4;
                        Beam(b,q+w*k*4,.54f,.62f,gun);
                        Beam(q+w*k*4,hub+(u*Cos(a+PI/13)+Y*Sin(a+PI/13))*20+w*k*4,.84f,.76f,bronze);
                    }
                    for(int k=-2;k<=2;k++){
                        var middle=q+d*(k*.75f)+v*(k*.26f);
                        Beam(middle-w*4.86f,middle+w*4.86f,.74f,.74f,j%4==1?ox:glaze);
                    }
                }
                foreach(int k in sides){
                    var p=hub+w*k*6;
                    Beam(p,A(0,44,axle+k*6),1.83f,1.58f,bronze);
                    foreach(int r in sides)Beam(p,A(r*9,-21,axle+k*6),1.66f,1.76f,slate);
                }
            }
        }
        HallPart(i,"high works",i==6?0:i==4||i==7?3:2);
        BenchWork(i);
    }
    void BenchWork(int i){
        var d=Pier(i);var f=Balcony(i);var w=Vector3.Cross(Y,f);
        // Leave a two metre clear path in front of the station valve.
        var p=d+w*3.77f+f*1.93f;
        Vector3 B(float x,float y,float z)=>p+f*x+Y*y+w*z;
        for(int j=-2;j<=2;j++)Beam(B(-1.52f,.902f,.247f*j),B(1.52f,.902f,.247f*j),.236f,.13f,j==0?umber:plank);
        foreach(int s in sides){
            Beam(B(s*1.21f,.76f,-.62f),B(s*1.21f,.76f,.62f),.14f,.153f,bronze);
            foreach(int r in sides)Bar(B(s*1.22f,0,r*.47f),B(s*1.22f,.75f,r*.47f),.071f,gun,8);
        }
        var lampPost=B(1.28f,.95f,.5f);
        Bar(lampPost,lampPost+Y*1.28f,.032f,iron);
        Bar(lampPost+Y*1.28f,lampPost+Y*1.28f-w*.55f,.032f,bronze);
        Lantern(lampPost+Y*1.027f-w*.53f,false,i==7);
        int tile=i==2?0:i==4?1:i==7?2:i==9?3:-1;
        if(tile>=0){
            var z=B(-.17f,1.62f,.11f);
            foreach(int s in sides)Beam(B(-.17f+s*.415f,.96f,.49f),z+f*s*.415f+Y*.356f+w*.203f,.064f,.08f,brass);
            Beam(B(-.81f,1.011f,-.07f),B(.47f,1.011f,-.07f),.208f,.096f,bronze);
            PlaceRecord(tile,z,w);
        }else if(i==3||i==10){
            for(int j=-2;j<=2;j++){
                var o=B(j*.49f,1.08f,.44f);
                Fluted(o,Y*.62f-w,.71f-.09f*j,j);
            }
        }else if(i==6||i==1){
            for(int k=0;k<16;k++){
                var q=B(R(-1.13f,1),.972f,R(-.42f,.38f));
                float h=R(.12f,.55f);
                if(i==1){
                    Drum(q,q+Y*.094f,.119f,.112f,bronze,9);
                    for(int j=0;j<4;j++)Bar(q,q+Rad(j*1.52f)*.056f+Y*(h+.12f),.015f,moss,5);
                }else{
                    Bar(q,q+Y*h,.126f,k%3==0?rose:k%2==0?indigo:glaze,12);
                    foreach(float y in new[]{0,h})Bar(q+Y*y,q+Y*(y+.032f),.145f,wood,12);
                }
            }
        }else{
            for(int j=-3;j<=3;j++){
                var q=B(j*.363f,1,0);float h=.37f+.29f*Cos(j*1.27f);
                Bar(q,q+Y*h,.117f,i==5?copper:pearl,10);
                foreach(float level in new[]{0,h})Bar(q+Y*level,q+Y*(level+.06f),.148f,gilt,12);
                for(int k=0;k<6;k++)Beam(q+Y*h*k/7-w*.121f,q+Y*h*k/7-w*.121f+f*.055f,.014f,.014f,deep);
            }
        }
        HallPart(i,"keeper table",0);
        routes.Add((calls[i]+" table",new[]{d,d+f*1.67f+w*2.51f}));
        void Fluted(Vector3 origin,Vector3 axis,float len,int j){
            Bar(origin-Y*.13f,origin,.094f,brass,10);
            var e=origin+axis*len;
            Drum(origin,origin+axis*len*.67f,.051f,.086f,gun,14);
            Drum(origin+axis*len*.67f,e,.086f,.194f,j%2==0?brass:copper,16,false);
        }
    }
    partial void PlaceRecord(int tile,Vector3 p,Vector3 w);
 }
}
