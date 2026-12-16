using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void HiddenWalks(){
        // An old storm kite bench hangs from the outside of the east truss.
        var top=RailBed(P(293.35f,614,64))+Y*.082f;
        var a=P(314,600,39);
        var ps=Curve(top,top+X*3.65f,P(300,610,64),P(308,607,61),P(313,604,54),a+Z*5.08f);
        var run=ps.Where((q,i)=>i%2==0||i==ps.Length-1).ToArray();
        Span("Wind reader",run,1.79f,.27f,0);
        routes.Add(("Weather ledge",new[]{run.Last(),a,a-X*1.63f-Z*3.56f}));
        Block(a-Y*.32f,7.9f,.64f,10.34f,wood);
        for(int j=-14;j<=14;j++)Block(a+Z*j*.354f-Y*.037f,7.94f,.083f,.339f,j%3==1?umber:plank);
        foreach(int s in sides){
            var b=a+X*s*3.923f;
            Rail(b-Z*5.08f,b+Z*5.08f);Rail(b+Z*5.08f,a+X*s*.9f+Z*5.08f);
            var p=a+Z*s*4.56f;
            Beam(p-X*4.37f-Y*.68f,p+X*4.47f-Y*.68f,.44f,.52f,gun);
            var back=P(292,577.9f+s*1.4f,39+s*4.56f);
            Beam(p+X*3.83f-Y*.67f,P(292,593.5f+s*1.4f,39+s*4.56f),.38f,.44f,iron);
            Beam(p-X*3.79f-Y*.69f,back,.54f,.62f,gun);
            Beam(p+X*3.78f-Y*.68f,back,.35f,.37f,bronze);
        }
        Rail(a-X*3.93f-Z*5.1f,a+X*3.93f-Z*5.1f);
        FinishPart("Outrider floor",0);
        var desk=a+P(-2.87f,0,.32f);
        Block(desk+Y*.85f,1.38f,.14f,4.72f,plank);
        foreach(int edge in sides){
            Block(desk+Z*edge*1.99f+Y*.38f,1.07f,.8f,.17f,wood);
            var q=desk-X*.51f+Z*edge*2.12f;
            Beam(q,q+Y*3.86f,.139f,.158f,bronze);
            var spar=a+X*3.79f+Z*edge*4.59f;
            Bar(spar,spar+Y*3.44f,.068f,bronze);
            Line(q+Y*3.84f,spar+Y*3.4f,.44f,.022f,rope);
        }
        // Cup anemograph with a take-up drum, old paper roll and brass nib.
        var drum=desk+Z*1.17f;
        Bar(drum+Y*.91f,drum+Y*1.68f,.31f,shell,32);
        foreach(float h in new[]{.945f,1.652f})Bar(drum+Y*h,drum+Y*(h+.041f),.345f,bronze,32);
        for(int j=0;j<7;j++)RingAt(drum+Y*(1+j*.097f),.311f,.006f,umber);
        for(int j=0;j<28;j++){
            Vector3 Mark(int n)=>drum+Rad(-1.37f+n*.095f)*.318f+Y*(1.28f+.11f*Sin(n*.39f)+.035f*Sin(n*1.6f));
            Bar(Mark(j),Mark(j+1),.01f,indigo,5);
        }
        var nib=drum+Z*.53f;
        Bar(nib+Y*.91f,nib+Y*1.6f,.034f,iron);
        Beam(nib+Y*1.27f,drum+Y*1.23f+X*.312f,.047f,.042f,gilt);
        Bar(drum+Y*1.65f,drum+Y*3.94f,.051f,bronze);
        for(int j=0;j<3;j++){
            var r=Rad(j*2*PI/3);var d=Vector3.Cross(Y,r);
            var q=drum+Y*3.91f+.73f*r;
            Bar(q,drum+Y*3.91f,.031f,brass);
            Drum(q-d*.19f,q,.046f,.182f,bronze,16,false);Bar(q-d*.013f,q,.162f,iron,16);
        }
        Lantern(desk+Y*1.14f-Z*1.89f,false);
        for(int j=0;j<5;j++){
            var q=desk+Z*(j*.24f-1.47f)+X*R(-.2f,.22f);
            Bar(q+Y*.93f,q+Y*1.17f,.091f,j%2==0?ox:cream,12);
            foreach(float h in new[]{.925f,1.17f})Bar(q+Y*h,q+Y*(h+.025f),.107f,wood,12);
        }
        // Silk observation kites drying on their spars. Each has a different repair.
        void Kite(Vector3 p,float size,int id){
            var l=p-Z*.81f*size;var r=p+Z*.81f*size;
            var tip=p+Y*size;var tail=p-Y*1.67f*size;var ridge=p+X*.32f*size;
            var dye=id==0?jade:id==1?ochre:ox;
            foreach(int s in sides){
                var wing=s==1?r:l;
                for(int j=0;j<6;j++){
                    float f=j/6f,g=(j+1)/6f;
                    var b=Vector3.Lerp(ridge,wing,f);var c=Vector3.Lerp(ridge,wing,g);
                    Face(tip,b,c,tip,j==id+2?dye:wax);
                    Face(tail,b,c,tail,j%3==0?cream:dye);
                }
                Bar(tip,wing,.019f,wood);Bar(tail,wing,.017f,wood);
                Bar(ridge+X*.015f,wing,.022f,brass);
                Line(tip+Y*.19f,wing,.12f,.009f,rope);
            }
            Bar(tip,ridge,.023f,wood);Bar(tail,ridge,.024f,wood);
            for(int j=0;j<4;j++)Block(Vector3.Lerp(tail,ridge,.48f+j*.075f)+X*.018f,.06f,.039f,.208f,id==1?ox:gilt);
        }
        var rack=a-X*3.38f+Y*3.91f;
        Beam(rack-Z*3.98f,rack+Z*3.68f,.12f,.12f,wood);
        for(int j=0;j<3;j++){
            var point=rack+Z*(j*2.56f-2.61f);
            float size=j==0?1.31f:j==1?.94f:1.16f;
            Kite(point-Y*(size+.18f),size,j);
        }
        var seat=a+P(2.52f,0,-.78f);
        for(int j=0;j<5;j++)Block(seat+X*(j-2)*.147f+Y*.465f,.133f,.074f,3.15f,plank);
        foreach(int s in sides)Block(seat+Z*s*1.32f+Y*.22f,.68f,.44f,.12f,gun);
        FinishPart("Weather log",2);
        Loop("Wind across silk","Cable strain",a+Y*3,2,16,.13f,1.42f);
        // A decommissioned sea strainer turned into a shell nursery below the gauge walk.
        var b0=RailBed(P(89.42f,37,795))+Y*.095f;
        var cove=P(71,1.34f,697);
        ps=Curve(b0,b0-X*2.88f,P(80,34,795),P(72,31,788),P(68,24,769),P(67,10,731),cove+Z*6.03f);
        run=ps.Where((q,i)=>i%3==0||i==ps.Length-1).ToArray();
        Span("Former strainer",run,1.68f,.28f,0);
        for(int j=2;j<run.Length;j+=3){
            var p=run[j]-Y*.63f;
            Drum(P(p.x,-9,p.z),p,.76f,.44f,slate,10);
            Block(p,1.61f,.56f,.44f,bronze);
        }
        routes.Add(("Strainer balcony",new[]{run.Last(),cove,cove-Z*4.29f}));
        Block(cove-Y*.27f,10.2f,.53f,12.33f,plank);
        foreach(int s in sides){
            var p=cove+X*s*5;
            Rail(p+Z*6.06f,cove+X*s*.88f+Z*6.06f);
            Rail(p-Z*6.05f,p+Z*6.05f);
            foreach(int edge in sides){
                var q=p+Z*edge*4.86f;
                Drum(q-Y*10,q-Y*.4f,.69f,.43f,slate,12);
                Bar(q-Y*.58f,q+Y*.97f,.203f,gun);
                Bar(q+Y*.96f,q+Y*1.13f,.271f,copper);
            }
        }
        Rail(cove-X*5-Z*6.04f,cove+X*5-Z*6.04f);
        FinishPart("Spat landing",0);
        Vector3 Arch(float a,float z,float radius)=>cove+Z*z+X*(radius*Cos(a))+Y*(.12f+radius*Sin(a));
        for(int k=0;k<6;k++){
            float z=5.54f-k*1.94f;
            for(int j=0;j<26;j++){
                float f=PI*j/26,g=PI*(j+1)/26;
                var u=Arch(f,z,4.84f);var v=Arch(g,z,4.84f);
                Beam(u,v,.213f,.176f,k%2==1?bronze:glaze);
                if(k==5)continue;
                if(j%3==0)Beam(u,u-Z*1.94f,.106f,.108f,gun);
                if(j<6||j>21||(k+j)%9==0)continue;
                Face(u,v,v-Z*1.93f,u-Z*1.93f,j%3==1?glaze:deep);
            }
        }
        FinishPart("Filter hood",2);
        // Strings of graded shells intercept larvae from the growing bed.
        for(int j=0;j<15;j++){
            float z=4.9f-j*.63f;
            var p=Arch(PI*21/26,z,4.81f);
            int n=7+j%4;
            Bar(p,p-Y*n*.252f,.018f,rope,5);
            for(int i=0;i<n;i++){
                var m=p-Y*(.173f+i*.249f);
                var axis=(X*.165f+Y*R(.08f,.23f)+Z*R(-.09f,.09f));
                float r=R(.132f,.232f);
                Drum(m-axis*.58f,m,r*.25f,r,shadeShell(j+i),9);
                Drum(m,m+axis*.31f,r,r*.47f,(i+j)%7==0?blueLamp:pearl,9);
                Bar(m-axis*.07f,m+axis*.014f,r*1.021f,gilt,9);
            }
        }
        Color shadeShell(int i)=>i%3==1?jade:i%3==0?H("944B64"):shell;
        var bank=cove+X*3.45f;
        Block(bank+Y*.256f,1.31f,.51f,7.5f,glaze);
        for(int j=-4;j<=4;j++){
            var p=bank+Z*j*.81f;
            Block(p+Y*.58f,1.51f,.129f,.79f,plank);
            if(j%4==0)Lantern(p+Y*.853f,false,true);
            else{
                Drum(p+Y*.67f,p+Y*.816f,.214f,.281f,cream,16);
                Bar(p+Y*.816f,p+Y*.827f,.244f,deep,16);
                for(int k=0;k<7;k++){
                    var q=p+Y*.831f+Rad(k*2*PI/7)*.141f;
                    Drum(q,q+Y*R(.055f,.125f),.075f,.029f,k%4==1?rose:pearl,7);
                }
            }
        }
        FinishPart("Nursery strings",3);
        var cot=cove+P(-2.28f,0,-1.57f);
        foreach(int s in sides){
            var post=cot+Z*s*2.01f;
            Bar(post,post+Y*1.78f,.077f,wood,10);
            Bar(post+Y*1.24f,post+Y*1.49f,.095f,rope,10);
            Bar(post+Y*1.77f,post+Y*1.83f,.109f,bronze,10);
            for(int j=-4;j<=4;j++)Bar(post+Y*1.43f,post+P(j*.104f,1.07f,-s*.58f),.013f,rope,5);
        }
        Vector3 Sling(float t,float u)=>cot+P(.423f*u,.49f+.58f*t*t+.14f*u*u,1.43f*t);
        for(int i=-10;i<10;i++){
            float l=i*.1f,r=l+.1f;
            for(int j=-4;j<4;j++){
                float u=j*.25f,v=u+.25f;
                Face(Sling(l,u),Sling(l,v),Sling(r,v),Sling(r,u),j==-4||j==3?indigo:i%4==0?copper:bone);
            }
            foreach(int s in sides)Bar(Sling(l,s),Sling(r,s),.017f,rope,5);
        }
        var drumSeat=cove+P(-1.99f,0,1.64f);
        Drum(drumSeat,drumSeat+Y*.55f,.33f,.41f,wood,16);
        Bar(drumSeat+Y*.55f,drumSeat+Y*.61f,.448f,bronze,20);
        Lantern(drumSeat+Y*.821f,false);
        for(int i=0;i<7;i++)RingAt(drumSeat+Y*(.067f+i*.046f),.42f,.042f,rope,17);
        FinishPart("Sleeping net",0);
        Loop("Slap of tide","Runoff",bank,1.2f,14,.18f,.68f);
        Loop("Seed shells","Shell chimes",cove-X*4,1.5f,10,.135f,1.17f);
    }
 }
}
