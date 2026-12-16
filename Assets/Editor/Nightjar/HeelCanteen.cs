using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void ShiftCanteen(){
        var d=Rad(PI/6);var u=Rad(PI*2/3);
        var yellow=H("E3A53A");var enamel=H("FEC75A");var wall=H("32616B");
        Vector3 At(float r,float h,float s)=>Pivot(25+h)+d*r+u*s;
        void Board(float r,float h,float s,float depth,float height,float width,Color col){
            Beam(At(r,h,s-width*.5f),At(r,h,s+width*.5f),depth,height,col);
        }
        Board(39.08f,-.321f,0,6.97f,.642f,19.24f,deep);
        Board(42.48f,2.58f,0,.31f,5.17f,19.19f,wall);
        Board(39.08f,5.11f,0,7.02f,.34f,19.24f,bone);
        foreach(int s in sides){
            Board(39.08f,2.51f,9.51f*s,6.97f,5.1f,.221f,wall);
            Board(37.16f,2.38f,5.11f*s,.63f,4.8f,2.4f,wall);
            Board(37.17f,2.38f,8.96f*s,.57f,4.8f,1.12f,wall);
            Board(37.13f,3.9f,7.37f*s,.62f,2.2f,2.37f,wall);
        }
        Board(37.14f,4.01f,0,.62f,2.07f,8.1f,wall);
        Board(37,.536f,0,.72f,1.07f,8.14f,yellow);
        Board(36.72f,1.131f,0,1.61f,.145f,8.32f,enamel);
        Board(36.98f,2.88f,0,1.03f,.136f,8.47f,yellow);
        for(int i=-1;i<=1;i++){
            Board(37,1.97f,3.89f*i,.33f,1.84f,.227f,yellow);
            Board(41.68f,.509f,i*5,1.26f,.986f,4.88f,wood);
            Board(41.6f,1.04f,i*5,1.41f,.12f,4.99f,stone);
        }
        foreach(int s in sides){
            var edge=At(36.68f,1.149f,3.96f*s);
            Beam(edge,edge-d*.67f+u*.83f*s,.134f,1.72f,yellow);
            var stool=At(35.22f,0,1.55f*s);
            for(int i=0;i<2;i++){
                var p=stool+u*(1.477f*i*s);
                Bar(p,p+Y*.114f,.268f,iron);
                Bar(p,p+Y*.692f,.077f,gun);
                RingAt(p+Y*.27f,.245f,.029f,bronze,14);
                Bar(p+Y*.653f,p+Y*.792f,.305f,wood,18);
                Bar(p+Y*.684f,p+Y*.712f,.321f,brass,18);
            }
        }
        FinishPart("Shift galley",1,3);
        // A canopy carries the exhaust riser to the cavity over the galley.
        Board(35.01f,4.81f,0,5.34f,.224f,19.22f,gun);
        for(int i=-3;i<=3;i++){
            float s=i*3;
            var q=At(36.5f,0,s);
            Beam(q+Y*4.57f,q+Y*4.57f-d*4.1f,.163f,.35f,gun);
            if(Abs(i)>=2){
                Beam(q,q+Y*4.47f,.189f,.216f,gun);
                Beam(q+Y*2.847f,q+Y*4.56f-d*1.69f,.152f,.21f,gun);
            }
            var eye=At(35.46f,i==0?4.14f:2.883f,s);
            Bar(eye,eye+Y*1.76f,.03f,iron);
            Drum(eye,eye+Y*.282f,.345f,.123f,yellow,18,false);
            Bar(eye-Y*.081f,eye+Y*.072f,.166f,lamp,12);
            RingAt(eye,.342f,.03f,brass,16);
        }
        Board(36.73f,3.662f,0,.28f,.792f,8.92f,deep);
        Lettering("THE GREASE CUP",At(36.558f,3.648f,0),-u,.525f,enamel);
        foreach(int s in sides){
            var p=At(37.21f,1.21f,2.88f*s);
            foreach(int t in sides){
                var leg=p+d*t*.209f;
                Bar(leg,leg+Y*.134f,.043f,bronze);
            }
            Drum(p+Y*.097f,p+Y*.19f,.289f,.429f,umber,18);
            Bar(p+Y*.19f,p+Y*.879f,.431f,copper,22);
            Drum(p+Y*.88f,p+Y*1.048f,.441f,.154f,brass,18);
            Bar(p+Y*1.04f,p+Y*1.164f,.091f,black);
            var tap=p+Y*.291f-d*.548f;
            Bar(tap,tap+d*.2f,.048f,brass);
            Bar(tap-Y*.077f,tap+Y*.095f,.032f,bronze);
            Bar(tap+Y*.108f-u*.088f,tap+Y*.108f+u*.088f,.022f,iron);
            var flue=p+d*.37f+Y*.75f;
            Bar(flue,flue+Y*3.14f,.093f,bronze);
            Board(36.69f,1.98f,s*5.228f,.11f,.13f,2.11f,brass);
            Board(36.69f,1.147f,s*5.228f,.11f,.116f,2.06f,bronze);
            for(int j=0;j<5;j++){
                var q=At(36.51f,1.421f,s*(4.501f+j*.369f));
                var col=new[]{indigo,bone,ox,tide,slate}[j];
                Bar(q,q+Y*.348f,.143f,col,12);
                Bar(q+Y*.349f,q+Y*.396f,.155f,stone,12);
                foreach(int t in sides)Bar(q+u*.152f*t+Y*.224f,q+Y*.567f,.013f,brass,5);
                Bar(q+Y*.557f,q+d*.214f+Y*.557f,.021f,gilt);
                if(j==1&&s<0)continue;
                var pin=q-Y*.352f;
                Bar(pin+d*.2f,pin,.027f,brass);
                for(int i=0;i<12;i++){
                    Vector3 Hole(int k,float r)=>pin+u*Cos(k*PI/6)*r+Y*(Sin(k*PI/6)*r-.073f);
                    Face(Hole(i,.122f),Hole(i+1,.122f),Hole(i+1,.056f),Hole(i,.056f),gilt);
                }
            }
            for(int i=0;i<3;i++)Board(41.994f,1.49f+.452f*i,4.21f*s,.62f,.074f,6.25f,wood);
        }
        for(int j=-3;j<=3;j++){
            Board(35.943f,.967f,j*1.04f,.094f,.144f,.063f,brass);
            Beam(At(36.61f,.542f,j*1.04f),At(35.964f,1.067f,j*1.04f),.092f,.102f,bronze);
        }
        Bar(At(36.05f,.219f,-4),At(36.05f,.219f,4),.051f,brass);
        for(int j=-4;j<=4;j++)Bar(At(36.05f,.219f,j),At(36.79f,.22f,j),.041f,bronze);
        FinishPart("Urns and tokens",2,3,false);
        void Mug(Vector3 p,Color col){
            Drum(p,p+Y*.149f,.062f,.081f,col,12,false);
            RingAt(p+Y*.149f,.08f,.014f,indigo,12);
            Bar(p,p+Y*.122f,.071f,umber,10);
            for(int i=0;i<6;i++){
                Vector3 Handle(int j)=>p+Y*(.081f+.052f*Sin(PI*j/6-PI/2))+u*(.07f+.058f*Cos(PI*j/6-PI/2));
                Bar(Handle(i),Handle(i+1),.011f,bone,5);
            }
        }
        for(int k=0;k<5;k++)for(int j=0;j<5-k;j++)Mug(At(36.46f,1.205f+k*.154f,1.16f+.237f*j+k*.119f),cream);
        Mug(At(36.11f,1.205f,-2.23f),cream);
        for(int i=0;i<7;i++){
            var p=At(36.53f,1.207f,-.336f-.297f*i);
            Drum(p,p+Y*.076f,.094f,.132f,stone,11);
            Drum(p+Y*.076f,p+Y*.131f,.13f,.076f,ochre,11);
        }
        Board(36.39f,1.303f,.52f,.462f,.197f,.429f,ox);
        Board(36.443f,1.492f,.52f,.248f,.259f,.409f,ox);
        for(int i=0;i<4;i++)for(int j=0;j<3;j++){
            var p=At(36.211f+.041f*j,1.405f,.38f+i*.089f);Bar(p,p+Y*.019f,.019f,shell,5);
        }
        for(int i=0;i<15;i++){
            var p=At(41.91f,1.533f+(i%3)*.452f,-6.149f+i*.863f);
            Bar(p,p+Y*.28f,.153f,i%3==0?ochre:i%3==1?cream:glaze,9);
            Bar(p+Y*.281f,p+Y*.341f,.167f,wood,9);
        }
        FinishPart("Grease cup service",1,3,false);
        Loop("Kettle draw","Lower air",At(37.7f,2.12f,-2.89f),1,8,.138f,1.32f);
        routes.Add(("Serving hatch",new[]{At(33.5f,0,-7.43f),At(34,0,-3),At(34,0,0),At(35.39f,0,0)}));
        routes.Add(("Both kitchen doors",new[]{At(33.36f,0,-7.31f),At(39.31f,0,-7.31f),At(39.31f,0,7.31f),At(33.36f,0,7.31f)}));
    }
 }
}
