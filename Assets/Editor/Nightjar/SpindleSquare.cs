using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Floaters(Vector3 p,Vector3 q,float sag,int n){
        Vector3 Point(float t)=>Vector3.Lerp(p,q,t)-Y*(4*t*(1-t)*sag);
        for(int i=0;i<n;i++){
            var a=Point(i/(float)n);var b=Point((i+1f)/n);
            Bar(a,b,.024f,rope,6);
            if(i==0||i==n-1)continue;
            var u=Vector3.Lerp(a,b,.12f);var v=Vector3.Lerp(a,b,.88f);
            var fall=Y*(i%3==2?1.03f:.73f)+X*.164f;
            var col=new[]{ox,pearl,shell,ochre,tide}[i%5];
            Face(u,v,v-fall*.7f,u-fall*.7f,col);
            var across=(v-u).normalized;var down=fall.normalized;
            var normal=Vector3.Cross(across,down).normalized;
            float r=Min((u-v).magnitude*.237f,fall.magnitude*.203f);
            foreach(int s in sides)Splice((u+v)*.5f-fall*.359f+normal*.012f*s,across,down,r,i%5==2||i%5==3?deep:cream);
            if(i%3==1){
                Face(u-fall*.7f,v-fall*.7f,v-fall,u-fall,ox);
            }else{
                Face(u-fall*.7f,v-fall*.7f,(u+v)*.5f-fall,u-fall*.8f,col);
            }
        }
    }
    partial void Square(){
        Washbasin();
        // Portico built from two decommissioned shuttles.
        foreach(int s in sides){
            var foot=Sp(19,0,5.47f*s);
            Drum(foot,foot+Y*1.19f,.646f,.57f,deep,10);
            Drum(foot+Y*1.19f,foot+Y*6.71f,.318f,.203f,copper,10);
            for(int k=0;k<6;k++)RingAt(foot+Y*(1.29f+.093f*k),.332f,.05f,rope,14);
            Beam(foot+Y*3.38f,foot+Y*5.44f-Z*2.27f*s,.24f,.251f,plank);
            Warm(foot+Y*2.87f-Z*.672f*s);
            Beam(foot+Y*3.21f,foot+Y*3.21f-Z*.78f*s,.137f,.127f,wood);
            Line(foot+Y*6.69f,Sp(32,7.95f,s<0?-9:6),.73f,.042f,black);
        }
        var marker=Sp(19,4.443f);
        Block(marker+Y*1.021f,.49f,.37f,12.21f,wood);
        Block(marker,.288f,1.15f,6.53f,deep);
        foreach(int s in sides){
            Bar(marker+Z*s*2.73f+Y*.561f,marker+Z*s*2.73f+Y*.882f,.055f,brass);
            Lettering(s==1?"SPINDLE":"CROSSING",marker+X*s*.16f,Z*s,.724f,cream);
            Block(marker+Y*s*.54f,.316f,.061f,6.6f,ochre);
        }
        Batch("Shuttle gate",6);
        for(int i=0;i<2;i++){
            var p=Sp(23.65f+i*4,0,-5.13f);
            WorkTable(p,3.41f,1.22f,.932f,umber);
            foreach(int s in sides)foreach(int t in sides){
                var pole=p+X*s*1.74f+Z*t*1.64f;
                Beam(pole,pole+Y*(3.02f-t*.37f),.11f,.131f,wood);
                if(t==1)Beam(pole+Y*2.64f,pole-Z*3.39f+Y*3.414f,.121f,.124f,plank);
            }
            foreach(int s in sides){
                var e=p+Y*(3.02f-s*.37f)+Z*1.64f*s;
                Beam(e-X*1.83f,e+X*1.83f,.13f,.127f,wood);
            }
            Warm(p+Y*2.12f+X*.95f);
            Bar(p+Y*2.32f+X*.95f,p+Y*3.06f+X*.95f,.025f,iron);
            for(int j=-1;j<=1;j++){
                var q=p+X*j*1.085f+Y*.94f;
                Block(q,.979f,.074f,.985f,wood);
                foreach(int s in sides){
                    Block(q+Y*.117f+Z*s*.491f,.99f,.211f,.047f,plank);
                    Block(q+Y*.117f+X*s*.47f,.058f,.211f,.951f,umber);
                }
            }
        }
        Batch("Produce exchange",6);
        for(int i=0;i<2;i++){
            var p=Sp(23.65f+i*4,0,-5.13f);
            SailPatch(p+Y*3.109f,X*1.966f,Z*1.99f-Y*.45f,-Y,.201f,i==0?ox:deep,3);
            for(int j=-1;j<=1;j++)for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++){
                var q=p+P(j*1.085f+x*.272f,1.023f,.281f*z);
                var color=i==0?(j==0?ochre:j==1?ox:copper):j==0?tide:j==1?reed:pearl;
                Drum(q,q+Y*.138f,.077f,.144f,color,7);
                Drum(q+Y*.138f,q+Y*R(.196f,.279f),.145f,.048f,color,7);
                if(i==1)for(int t=0;t<3;t++){
                    var r=Horiz(t*2.094f);var u=Vector3.Cross(r,Y);
                    var leaf=q+Y*.214f;
                    Face(leaf,leaf+u*.052f+Y*.11f,leaf+r*.143f+Y*R(.17f,.27f),leaf-u*.052f+Y*.12f,reed);
                }
            }
        }
        Floaters(Sp(19,6.67f,-5.43f),Sp(32,7.96f,6),2.33f,19);
        Floaters(Sp(31,6.1f,-9),Sp(39,7.89f,6),2,18);
        Floaters(Sp(43,6.1f,-9),Sp(46,7.91f,6),2.33f,20);
        for(int j=0;j<3;j++){
            var p=Sp(34+j*4,3.58f,-4.42f);
            SailPatch(p+Z*.88f-Y*.27f,X*1.72f,Z*.968f-Y*.33f,-Y,.06f,ox,1);
            foreach(int s in sides)Beam(p+X*1.66f*s-Y*1.26f,p+X*1.66f*s+Z*1.72f-Y*.606f,.068f,.088f,wood);
        }
        Batch("Days catch",2,false);
        CheckStreet("exchange",Sp(20),Sp(21,0,-2.51f),Sp(30,0,-2.51f),Sp(37,0,-1.25f));
        CheckStreet("fishwives lane",Sp(21,0,-2.51f),Sp(21,0,-7.22f),Sp(26,0,-8.09f),Sp(29.83f,0,-8.09f),Sp(29.83f,0,-2.51f));
        Underwing();
    }
    void Underwing(){
        Block(Sp(121.23f,-.195f,9.42f),2.72f,.39f,2.37f,wood);
        Block(Sp(109.66f,-4.363f,9.42f),2.69f,.391f,2.37f,wood);
        Block(Sp(115.52f,-4.363f,5.78f),14.38f,.391f,5.03f,wood);
        StepStreet(Sp(110.95f,-4.17f,9.43f),Sp(119.93f,0,9.43f),2.18f,25);
        void Edge(float x,float z,float b,float r,float y=-4.17f)=>Rail(Sp(x,y,z),Sp(b,y,r));
        Edge(119.93f,10.51f,122.51f,10.51f,0);Edge(122.51f,10.51f,122.51f,8.26f,0);
        Edge(108.41f,10.51f,110.95f,10.51f);Edge(108.41f,3.4f,108.41f,10.51f);
        Edge(108.41f,3.4f,122.57f,3.4f);Edge(122.57f,3.4f,122.57f,8.15f);Edge(122.57f,8.15f,110.99f,8.15f);
        foreach(float d in new[]{108.57f,112.85f,118.11f,122.41f}){
            foreach(float z in new[]{3.46f,8.1f}){
                var p=Sp(d,-4.59f,z);
                Bar(p,p+Y*3.61f,.117f,bronze);
                Beam(p,p+Y*3.46f-Z*1.33f,.14f,.17f,gun);
            }
            Beam(Sp(d,-4.66f,3.29f),Sp(d,-4.66f,8.41f),.34f,.31f,wood);
        }
        foreach(float d in new[]{108.57f,122.42f})Beam(Sp(d,-4.65f,10.41f),Sp(d,-.94f,7.81f),.164f,.24f,gun);
        WorkTable(Sp(119.88f,-4.17f,4.46f),3.48f,.57f,.492f,plank);
        Block(Sp(119.88f,-3.56f,4.16f),3.48f,.74f,.12f,wood);
        Batch("Swallow walk",6);
        // Bird counting desk and a pair of occupied clay nesting flasks.
        WorkTable(Sp(112.81f,-4.17f,7.36f),2.21f,.91f,.96f,wood);
        var table=Sp(112.82f,-3.208f,7.31f);
        Block(table+Y*.02f,1.09f,.034f,.62f,cream);
        for(int i=0;i<27;i++){
            var q=table+P(.437f-(i%10)*.092f,.043f,(i/10-1)*.178f);
            Bar(q-Z*.061f,q+Z*.061f+(i%5==4?X*.35f:X*.015f),.009f,ox,5);
        }
        Warm(table+X*.863f+Y*.183f);Stoneware(table-X*.824f,.121f,glaze,false);
        for(int i=0;i<5;i++){
            var q=Sp(115.91f+i*1.04f,-1.16f,7.57f);
            Bar(q,q+Y*.249f,.14f,wood);
            Drum(q,q-Y*.471f,.192f,.431f,copper,14);
            Drum(q-Y*.471f,q-Y*.81f,.431f,.206f,copper,14);
                Bar(q-Y*.52f-Z*.327f,q-Y*.52f-Z*.483f,.176f,umber,12);
                Bar(q-Y*.52f-Z*.469f,q-Y*.52f-Z*.491f,.132f,black,12);
                Bar(q-Y*.72f-Z*.234f,q-Y*.72f-Z*.731f,.028f,plank);
            if(i==1||i==4){
                var p=q-Y*.693f-Z*.596f;
                Drum(p,p+Y*.153f,.052f,.119f,deep,9);
                Drum(p+Y*.153f,p+Y*.275f,.12f,.057f,indigo,9);
                Drum(p+Y*.202f-Z*.091f,p+Y*.176f-Z*.183f,.047f,.006f,ochre,7);
                foreach(int s in sides)Bar(p+Z*.056f+Y*.069f,p+Z*.286f+X*s*.053f-Y*.047f,.018f,deep,5);
            }
        }
        Batch("Count the swallows",3,false);
        CheckStreet("swallow census",Sp(121,0,0),Sp(121,0,9.43f),Sp(119.93f,0,9.43f),Sp(110.95f,-4.17f,9.43f),Sp(109.69f,-4.17f,9.43f),Sp(109.69f,-4.17f,5.89f),Sp(121.58f,-4.17f,5.89f));
    }
 }
}
