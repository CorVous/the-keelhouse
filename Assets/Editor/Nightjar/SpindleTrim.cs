using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The interlocking eyes are made from two spliced ends. Each linen and each
    // repair tag carries this sign, including the old eave above the meal hall.
    void Splice(Vector3 center,Vector3 right,Vector3 up,float radius,Color paint){
        var depth=Vector3.Cross(right,up).normalized;
        foreach(int s in sides)for(int j=0;j<16;j++){
            Vector3 Pt(int k,float r){
                float a=k*PI*.125f;
                return center+right*(radius*.64f*s+r*Cos(a))+up*(r*Sin(a))+depth*(s*radius*.04f*Sin(a));
            }
            Face(Pt(j,radius),Pt(j+1,radius),Pt(j+1,radius*.774f),Pt(j,radius*.774f),paint);
        }
    }
    void FlowerJar(Vector3 p,float r,Color body,Color bloom){
        Vector3 At(float h)=>p+Y*h*r;
        Drum(p,At(.68f),r*.61f,r,body,12);
        Drum(At(.68f),At(1.32f),r,r*.75f,body,12,false);
        Drum(At(1.32f),At(1.49f),r*.8f,r*.8f,cream,12,false);
        Drum(At(1.22f),At(1.42f),r*.68f,r*.722f,wood,12);
        Drum(At(.64f),At(.74f),r*1.01f,r*1.012f,ochre,12,false);
        for(int i=0;i<11;i++){
            var dir=Horiz(2.39996f*i);
            var across=Vector3.Cross(Y,dir);
            var start=At(1.415f)+dir*r*.329f;
            float rise=i%3==1?R(1.57f,2.33f):R(.64f,1.38f);
            var mid=start+(dir*.41f+Y*rise*.87f)*r;
            var tip=start+(dir*(i%3==1?.71f:1.14f)+Y*rise*.78f)*r;
            var wide=across*r*.292f;
            var color=i%2==0?H("729245"):H("55764D");
            Face(start,mid+wide,tip,mid+Y*.18f*r,color);
            Face(start,mid+Y*.18f*r,tip,mid-wide,Color.Lerp(color,reed,.48f));
            if(i%3!=1)continue;
            var flower=tip+Y*.24f*r;
            Bar(start,flower,.006f,reed,4);
            for(int j=0;j<5;j++){
                float a=j*PI*.4f;
                var v=(across*Sin(a)+(Y*.68f-dir*.73f)*Cos(a))*.439f*r;
                var edge=Vector3.Cross((dir*.68f+Y*.73f),v)*.487f;
                Face(flower,flower+v*.68f+edge,flower+v+Y*.073f*r,flower+v*.68f-edge,bloom);
            }
            Drum(flower,flower+Y*r*.131f,r*.177f,r*.109f,gilt,6);
        }
    }
    void Willow(Vector3 p,float r,bool laden){
        Drum(p,p+Y*r*1.18f,r*.716f,r,umber,14,false);
        for(int j=0;j<6;j++){
            float t=(j+.4f)/6;
            var q=p+Y*r*t*1.18f;
            Drum(q,q+Y*r*.111f,r*(.731f+.289f*t),r*(.754f+.289f*t),j%2==0?rope:plank,14,false);
        }
        for(int j=0;j<10;j++){
            var d=Horiz(j*PI*.2f);
            Bar(p+d*r*.741f,p+(Y*1.19f+d)*r,.018f,rope,4);
        }
        RingAt(p+Y*1.18f*r,r,.047f,ochre,14);
        if(!laden)return;
        Drum(p+Y*.984f*r,p+Y*r*1.13f,.933f*r,.977f*r,wood,14);
        for(int k=0;k<8;k++){
            var q=p+Y*r*1.08f+Horiz(2.4f*k)*Sqrt(k/8f)*r*.74f;
            Drum(q,q+Y*.198f*r,.148f*r,.229f*r,ox,7);
            Drum(q+Y*.198f*r,q+Y*.358f*r,.229f*r,.117f*r,k%3==1?ochre:copper,7);
        }
    }
    void CottageEaves(){
        // Salt-streaked clinker ends and half-round gutters.
        foreach(int s in sides){
            var edge=Sp(30.38f,3.57f,-9+5.2f*s);
            Bar(edge,edge-X*13.19f,.137f,glaze,10);
            for(int i=0;i<12;i++){
                var p=edge-X*(.21f+1.14f*i);
                Bar(p,p-X*.089f,.168f,brass,10);
                Beam(p-Y*.11f,p-Z*s*.63f-Y*.364f,.093f,.086f,wood);
            }
            var drain=Sp(30.72f,0,-9+4.38f*s);
            var cap=drain+Y*2.98f;
            Bar(drain+Y*.112f,cap,.106f,H("488989"),10);
            Bar(cap,edge-X*.34f,.109f,H("488989"),10);
            foreach(float y in new[]{.18f,.672f,2.51f,2.91f}){
                var q=drain+Y*y;
                Bar(q,q+Y*.099f,.148f,bronze,10);
                Beam(q,q-X*.31f,.123f,.108f,brass);
            }
            var a=Sp(30.41f,6.27f,-9);
            for(int j=0;j<18;j++){
                var p=Vector3.Lerp(a,edge,j/18f);
                Bar(p,p-X*.577f,.164f,H("377676"),8);
                Bar(p+X*.015f,p-X*.068f,.184f,glaze,9);
            }
        }
        Block(Sp(30.76f,3.434f,-9),.226f,.523f,8.87f,wood);
        for(int j=0;j<8;j++)Splice(Sp(30.637f,3.434f,-12.69f+j*1.05f),Z,Y,.202f,brass);
        foreach(float x in new[]{31.2f,34.94f,39.07f,42.82f}){
            var p=Sp(x,0,-4.28f);
            Block(p+Y*.291f,.341f,.582f,.344f,stone);
            Block(p+Y*.596f,.374f,.094f,.377f,glaze);
            Block(p+Y*1.82f,.193f,2.49f,.182f,wood);
            Beam(p+Y*2.26f,p+Y*3.12f+Z*.58f,.103f,.109f,umber);
        }
        for(int j=0;j<3;j++){
            var p=Sp(32.77f+j*4.12f,3.261f,-3.289f);
            Line(p-X*1.91f,p+X*1.91f,.122f,.029f,wood);
        }
        Batch("Sluice and finials",7,false);
        var reds=H("EE5334");
        foreach(int s in sides)for(int k=0;k<3;k++){
            var p=Sp(30.69f,1.017f,-9+2.29f*s+.71f*(k-1));
            FlowerJar(p,.184f,k==0?tide:k==2?bone:copper,k==0?cream:reds);
        }
        for(int i=0;i<5;i++)FlowerJar(Sp(32.15f+.428f*i,1.016f,-4.273f),R(.14f,.211f),i%2==0?cream:glaze,i%3==0?ochre:reds);
        Willow(Sp(28.51f,0,-4.16f),.433f,true);
        Willow(Sp(25.47f,0,-4.93f),.372f,true);
        Willow(Sp(24.32f,0,-4.88f),.379f,false);
        Willow(Sp(42.36f,0,-3.57f),.531f,true);
        FlowerJar(Sp(35.29f,0,-3.7f),.414f,tide,cream);
        FlowerJar(Sp(34.67f,0,-3.62f),.276f,umber,reds);
        for(int i=0;i<8;i++){
            var p=Sp(22.27f+R(0,.84f)+i*.807f,2.53f,-3.54f);
            Bar(p,p+Y*.157f,.013f,rope,4);
            Drum(p,p-Y*.116f,.043f,.039f,ochre,6);
            for(int j=0;j<7;j++){
                var d=Horiz(j*2.39f);
                var up=Vector3.Cross(Y,d);
                var end=p-Y*R(.284f,.534f)+d*R(.064f,.172f);
                var m=Vector3.Lerp(p,end,.67f);
                Face(p,m+up*.044f,end,m-up*.044f,i%3==0?reed:i%3==1?H("94A951"):H("BA805B"));
            }
        }
        Batch("Market bouquets",5,false);
    }
    void SailorRail(){
        // Rope ends stay in long hanks to dry. The cleat carries them below the open stair.
        var rack=Sp(31.76f,0,4.58f);
        Block(rack+Y*2.38f,.18f,.224f,2.08f,plank);
        foreach(int s in sides){
            var p=rack+Z*s*.969f;
            Block(p+Y*1.62f,.183f,3.24f,.159f,wood);
            Block(p+Y*.221f,.23f,.442f,.216f,bronze);
            Beam(p+Y*1.86f,p+X*.347f+Y*2.32f,.091f,.088f,umber);
        }
        for(int k=-1;k<=1;k++){
            var p=rack+Y*2.358f+Z*.601f*k;
            Bar(p,p+X*.471f,.071f,wood,9);
            Bar(p+X*.429f,p+X*.429f+Y*.161f,.044f,gilt);
            float h=k==0?.493f:.62f;
            for(int j=0;j<4;j++){
                Vector3 Turn(int i){
                    float t=i*PI/7;
                    return p+X*(.128f+j*.08f+.034f*Sin(2*t))+Z*(.216f*Sin(t)*(.88f-.246f*Cos(t)))+Y*(h*(Cos(t)-1)+.106f);
                }
                for(int i=0;i<14;i++)Drum(Turn(i),Turn(i+1),.043f,.043f,j%2==0?rope:bone,6,false);
            }
            for(int j=0;j<3;j++)RingAt(p+X*.24f+Y*(j*.061f-.421f),.252f,.058f,k==1?ox:glaze,12);
        }
        Bar(rack+Y*.61f-Z*.98f,rack+Y*.61f+Z*.98f,.138f,plank);
        for(int j=0;j<14;j++){
            var p=rack+Y*.61f-Z*(.84f-.12f*j);
            Drum(p,p+Z*.121f,.294f,.283f,j%3==0?bone:rope,14,false);
        }
        for(int i=0;i<5;i++){
            var post=Sp(32+i*3.5f,4.2f,3.328f);
            Block(post+Y*1.364f,.139f,2.8f,.151f,wood);
            Block(post+Y*2.82f,.221f,.12f,.22f,brass);
            Beam(post+Y*2.6f,post+Z*2.72f+Y*3.43f,.156f,.141f,wood);
            if(i<4)Line(post+Y*2.57f,post+Y*2.57f-X*3.5f,.242f,.023f,rope);
        }
        Beam(Sp(31.91f,5.23f,3.36f),Sp(46.1f,5.23f,3.36f),.162f,.147f,wood);
        foreach(float x in new[]{32.57f,37.68f,43.46f}){
            Block(Sp(x,4.94f,3.04f),1.914f,.104f,.527f,wood);
            foreach(int s in sides)Beam(Sp(x+.698f*s,4.37f,3.4f),Sp(x+.698f*s,4.88f,2.91f),.094f,.104f,umber);
        }
        Batch("Hanks and pegs",6,false);
        var red=H("E9451F");
        foreach(float x in new[]{32.57f,37.68f,43.46f})for(int j=-1;j<=1;j++){
            float d=x+.567f*j;
            FlowerJar(Sp(d,5,3.069f),R(.238f,.277f),j==1?cream:glaze,j==0?ochre:j==1?red:cream);
            if(j!=0)continue;
            var head=Sp(d,5.41f,2.849f);
            for(int k=0;k<3;k++){
                var t=head+X*(k-1)*.168f;var prev=t;
                for(int i=0;i<11-k*2;i++){
                    var q=t+P(.089f*Sin(1.1f*i+k),-i*.129f,-.126f*Min(1,i*.62f));
                    Bar(prev,q,.012f,reed,4);prev=q;
                    var v=X*(i%2==0?.152f:-.169f);
                    Face(q,q+v*.443f-Z*.06f,q+v-Y*.152f,q-Y*.135f,Color.Lerp(reed,moss,R(.1f,.8f)));
                }
            }
        }
        FlowerJar(Sp(31.74f,0,5.99f),.422f,cream,red);
        FlowerJar(Sp(32.36f,0,5.24f),.234f,glaze,ochre);
        FlowerJar(Sp(39.09f,0,5.14f),.336f,cream,red);
        Willow(Sp(40.18f,0,5.16f),.39f,false);
        Willow(Sp(44.43f,0,4.86f),.469f,true);
        Batch("Sailors garden",5,false);
        for(int i=0;i<4;i++)for(int j=0;j<3;j++){
            if(i==2&&j>0||i==0&&j==0)continue;
            float f=.173f+j*.322f;float h=R(.553f,1.19f);
            var p=Sp(32+i*3.5f+3.5f*f,6.77f-.967f*f*(1-f),3.327f);
            float w=R(.319f,.497f);float dy=-.967f*(1-2*f)*w/3.5f;
            var axis=-X*w+Y*dy;
            SailPatch(p-Y*h*.5f,axis,Y*h*.5f,Z,.081f,j==1?cream:i%2==1?pearl:bone,i==1?1:0);
            foreach(int s in sides)Block(p+s*axis*.876f,.043f,.121f,.054f,wood);
        }
        foreach(float d in new[]{34.52f,40.72f,45.35f}){
            var p=Sp(d,5.36f,3.236f);
            float w=d==40.72f?.69f:.486f;
            SailPatch(p-Y*.648f-Z*.064f,X*w,Y*.672f,-Z,.063f,d==40.72f?ox:indigo,1);
            SailPatch(p+Z*.169f,X*w,Z*.213f,-Y,.014f,ox,1);
            for(int j=0;j<15;j++){
                var q=p+X*w*(j/7f-1)-Z*.075f-Y*1.28f;
                Bar(q,q+P(.011f,-R(.086f,.148f),-.028f),.012f,shell,4);
            }
        }
        Batch("Sheets on the line",2,false);
    }
 }
}
