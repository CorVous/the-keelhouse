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
    static Vector3 CabinT(float x,float h,float z)=>TW(x-10,h,z+10);
    void AlmanacOffice(){
        Vector3 A(float x,float y,float z)=>CabinT(x,y,z);
        Block(A(0,-.47f,0),18,.94f,14,wood);
        for(int j=-8;j<=8;j++)Block(A(j,0,0),.985f,.021f,14,Shade(plank,.84f+.08f*Cos(j*7)));
        foreach(int s in sides){
            Rail(A(9*s,0,-7),A(9*s,0,7));
            Rail(A(9*s,0,7),A(0,0,7));
            Beam(A(s*7,-.78f,6.4f),A(s*7,-.78f,-13),.82f,.86f,gun);
            Beam(A(7*s,-1.43f,6.1f),TW(0,-52,-56),1.99f,2.19f,metalT);
            Beam(A(s*7,-1.43f,-11.1f),TW(0,-69,-56),1.54f,1.68f,metalT);
            Beam(A(6.85f*s,.04f,-4.57f),A(6.85f*s,.04f,4.57f),.42f,.34f,dryOak);
            for(int k=-1;k<=1;k++){
                float z=k*4.56f;
                var p=A(6.85f*s,0,z);
                Block(p+Y*2.26f,.31f,4.54f,.31f,dryOak);
                Block(p+Y*.22f,.49f,.44f,.49f,metalT);Block(p+Y*4.07f,.49f,.28f,.49f,gilt);
                for(int t=-1;t<2;t+=2)Beam(p+Y*3.03f,p+Y*4.33f+X*t*1.16f,.157f,.163f,bronze);
                if(k==0)continue;
                foreach(float x in new[]{1.46f,4.1f}){
                    var q=A(x*s,0,z);
                    Block(q+Y*2.171f,.212f,4.31f,.212f,dryOak);
                    Block(q+Y*.25f,.39f,.5f,.39f,bronze);
                }
                Block(A(4.14f*s,.407f,z),5.51f,.78f,.211f,metalT);
                Block(A(4.14f*s,.881f,z),5.71f,.173f,.45f,plank);
                Block(A(4.14f*s,3.68f,z),5.71f,.17f,.24f,wood);
                for(int j=0;j<12;j++)Block(A((1.71f+j*.44f)*s,3.99f,z),.073f,.71f,.079f,bronze);
            }
            Beam(A(s*6.85f,4.27f,-5.3f),A(s*6.85f,4.27f,5.3f),.369f,.37f,wood);
            Beam(A(-7.45f,4.26f,s*4.56f),A(7.45f,4.26f,s*4.56f),.36f,.39f,wood);
        }
        DialPart("Record office",3,true);
        for(int j=-6;j<=6;j++){
            foreach(int s in sides)Beam(A(j,4.45f,5.26f*s),A(Clamp(j,-3,3),7.04f,0),.189f,.229f,dryOak);
            if(j%3==0)Beam(A(j,4.33f,-4.58f),A(j,4.33f,4.58f),.133f,.232f,plank);
        }
        DialPart("Tie beams",3,true);
        foreach(int s in sides){
            var a=A(-7.81f,4.56f,s*5.53f);var b=A(7.81f,4.56f,s*5.53f);
            var c=A(3,7.17f,0);var e=A(-3,7.17f,0);
            Face(a,b,c,e,redT);Face(b,A(7.81f,4.56f,0),c,b,ox);Face(a,A(-7.81f,4.56f,0),e,a,ox);
            for(int i=0;i<=25;i++){
                var p=Vector3.Lerp(a,b,i/25f);var q=Vector3.Lerp(e,c,i/25f);
                Bar(p,q,.091f,copper,6);
            }
            for(int i=0;i<9;i++){
                float t=i/9f;
                Beam(Vector3.Lerp(a,e,t),Vector3.Lerp(b,c,t),.14f,.12f,ox);
            }
            foreach(int sign in sides){
                var q=A(7.81f*sign,4.56f,s*5.53f);
                Bar(q,A(3*sign,7.17f,0),.21f,bronze);
                Bar(q-Y*.21f,q+Y*.57f,.161f,gilt);
            }
        }
        Bar(A(-3.5f,7.17f,0),A(3.5f,7.17f,0),.295f,metalT,12);
        Block(A(-4.87f,6.24f,-2.6f),.77f,4.81f,.83f,ox);
        Block(A(-4.87f,8.63f,-2.6f),1.13f,.23f,1.11f,gun);
        Bar(A(-4.87f,8.66f,-2.6f),A(-4.87f,9.41f,-2.6f),.356f,bronze,14);
        DialPart("Hipped roof",5,true);
        foreach(int s in sides){
            var desk=A(2.78f*s,1.02f,.05f);
            Block(desk,2.18f,.121f,1.16f,plank);
            foreach(int j in sides)foreach(int k in sides)Block(desk+P(.929f*j,-.55f,k*.42f),.12f,1.12f,.12f,wood);
            foreach(float h in new[]{-.29f,-.625f}){
                Block(desk+Y*h,1.84f,.326f,.848f,wood);
                Block(desk+Y*h+Z*.435f,1.75f,.251f,.081f,dryOak);
                foreach(int t in sides)Bar(desk+P(.47f*t,h,.46f),desk+P(.47f*t,h,.56f),.057f,bronze);
            }
            var p=A(5.85f*s,0,2.32f);
            Block(p+Y*.46f,.71f,.109f,2.78f,wood);
            Block(p+Y*.546f,.689f,.108f,2.66f,s<0?redT:metalT);
            foreach(int j in sides)Block(p+Z*1.07f*j+Y*.211f,.47f,.423f,.19f,bronze);
        }
        Block(A(0,.492f,0),3.4f,.98f,1.36f,wood);
        Block(A(0,.99f,0),3.69f,.13f,1.59f,dryOak);
        Block(A(0,1.86f,-.511f),3.39f,1.73f,.18f,wood);
        DialPart("Winding desk",3,true);
        // An enamel book of tide curves. The two small dials and the plotted curve use the same two terms.
        var chart=A(-2.83f,1.094f,.14f);
        Block(chart,1.244f,.014f,.736f,ivoryT);
        for(int j=0;j<17;j++)Block(chart+X*((j-8)*.072f)+Y*.009f,.003f,.002f,.681f,stone);
        for(int j=-3;j<=3;j++)Block(chart+Z*(.099f*j)+Y*.009f,1.16f,.002f,.002f,stone);
        for(int j=0;j<128;j++){
            Vector3 Plot(int k)=>chart+P(.576f-.009f*k,.013f,.00481f*ReadingT(k*.375f));
            Beam(Plot(j),Plot(j+1),.009f,.004f,enamelT);
        }
        for(int i=0;i<5;i++){
            var a=A(2.59f,1.17f+.121f*(i/3),.08f+.138f*(i%3));
            Bar(a-X*.558f,a+X*.547f,.078f,ivoryT,14);
            Bar(a+X*.544f,a+X*.55f,.046f,umber);
            foreach(int t in sides)Bar(a+X*t*.288f,a+X*t*.325f,.083f,i==2?redT:metalT);
        }
        DialPart("Tide tables",6);
        foreach(var p in new[]{A(2,2.36f,.28f),A(-2.62f,2.19f,.31f)}){
            Bar(p+Y*.26f,P(p.x,154.34f,p.z),.02f,gun);
            Drum(p+Y*.13f,p+Y*.351f,.404f,.094f,metalT,18);
            Bar(p-Y*.104f,p+Y*.136f,.108f,lamp,14);
            Bar(p-Y*.149f,p-Y*.101f,.147f,bronze,14);
        }
        DialPart("Oil pendants",0);
        CabinetT();
        routes.Add(("Through the office",new[]{A(0,0,-9),A(0,0,-2.2f),A(4.64f,0,-2.2f),A(4.64f,0,2),A(0,0,2),A(0,0,6.36f)}));
        routes.Add(("West of the predictor",new[]{A(0,0,-2.2f),A(-4.61f,0,-2.2f),A(-4.61f,0,2),A(-.93f,0,1.54f)}));
    }
 }
}
