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
    void DressingDw(){
        void Cage(Vector3 p){
            Drum(p-Y*.195f,p+Y*.196f,.132f,.119f,honeyDw,16);WetTag(6);
            Bar(p-Y*.217f,p-Y*.178f,.169f,darkDw,16);
            Drum(p+Y*.183f,p+Y*.292f,.208f,.062f,rimDw,16);
            for(int i=0;i<6;i++){
                var d=Horiz(i*PI/3);
                Bar(p-Y*.18f+d*.154f,p+Y*.194f+d*.154f,.013f,bronze,5);
            }
            WetLoop(p+Y*.314f,X,.079f,.016f,gun,14);WetTag(1);
        }
        void Coil(Vector3 o,float radius,int turns){
            for(int i=0;i<turns*22;i++){
                Vector3 Pt(int j)=>o+Horiz(j*PI/11)*(radius+.011f*Sin(.71f*j))+Y*(.021f+j*.00147f);
                Drum(Pt(i),Pt(i+1),.019f,.019f,bone,5,false);
            }
            WetTag(7);
        }
        void Tub(Vector3 a,float w,float h){
            Drum(a,a+Y*h,w*.76f,w,umber,18,false);
            Drum(a+Y*h,a+Y*h*.73f,w,w*.92f,wood,18,false);
            Bar(a+Y*h*.7f,a+Y*h*.731f,w*.921f,deep,18);
            for(int i=0;i<18;i++){
                var d=Horiz(i*PI/9);
                Bar(a+d*w*.757f,a+d*w+Y*h,.014f,wetPine,5);
            }
            WetTag(0);
            foreach(float x in new[]{.142f,.791f}){
                var b=a+Y*h*x;float r=w*(.76f+x*.24f)+.021f;
                Drum(b,b+Y*.057f,r,r+.009f,enamelDw,18,false);
            }
            WetLoop(a+Y*(h-.038f),X,w,.019f,bronze,22);WetTag(1);
        }
        foreach(int s in sides){
            var o=poolDw+P(s*4.232f,0,-2.85f);
            Bar(o+P(0,.312f,-.58f),o+P(0,2.22f,-.58f),.046f,enamelDw);
            Bar(o+P(0,2.21f,-.58f),o+Y*2.21f,.043f,enamelDw);
            Cage(o+Y*1.84f);
            // Drain riser, a pair of face panels, hinges and a brass stop.
            Bar(o+Y*.723f,o-Y*1.19f,.112f,bronze);
            foreach(int k in sides){
                var q=o+X*k*.851f;
                Bar(q+P(0,.88f,-.732f),q+P(0,.66f,-.732f),.067f,bronze);
                Bar(q+P(0,.712f,-.732f),o+Y*.704f,.036f,bronze);
                var front=q+P(0,.338f,.628f);
                Block(front,1.548f,.428f,.068f,enamelDw);
                for(int j=0;j<5;j++)Block(front+P(0,-.131f+.063f*j,.047f),1.037f,.021f,.047f,darkDw);
                foreach(int u in sides)Bar(front+P(.651f*u,0,.037f),front+P(.651f*u,0,.089f),.046f,bronze);
            }
            WetTag(1);
            var back=poolDw+P(4.93f*s,.034f,2.942f);
            Tub(back,.448f,.634f);
            Coil(back-X*s*.886f,.272f,5);
            WetCord(back-X*s*.891f+Z*.25f+Y*.172f,back-X*s*1.94f+Z*.13f+Y*.028f,.035f,.022f,bone);
            var c=nurseryDw+Z*s*3.32f;
            var lampPoint=c+Y*2.11f;
            WetCord(lampPoint+Y*.316f,c+Y*4.451f+Z*1.06f*s,.013f,.023f,bronze);
            Cage(lampPoint);
            var work=c-X*4.381f*s;
            Tub(work+Y*.031f,.451f,.68f);
            var broom=work+X*.73f*s;
            for(int j=0;j<7;j++){
                var u=broom+Z*.109f*Cos(j)+X*.109f*Sin(j);
                var v=u+Y*(1.934f+.12f*Sin(j*17))+Z*.28f*s;
                Bar(u+Y*.031f,v,.039f,Shade(wood,.83f+.058f*j),6);
                Bar(v-Y*.121f,v,.047f,tide,7);
            }
            Bar(broom+Y*.66f+Z*s*.091f,broom+Y*.739f+Z*s*.105f,.172f,bronze,10);
            Bar(broom+Y*.362f+Z*s*.055f,broom+Y*.463f+Z*s*.061f,.172f,wetWhite,10);
            Coil(c+P(2.32f*s,.033f,-.17f*s),.349f,7);
            // Twin grading trays under the rack.
            for(int i=0;i<2;i++){
                var box=c+P((5.4f+.98f*i)*s,.15f,0);
                Block(box,.826f,.229f,.731f,wood);
                Block(box+Y*.112f,.773f,.04f,.641f,darkDw);
                for(int j=0;j<3;j++)for(int k=0;k<2;k++)
                    Drum(box+P(j*.241f-.241f,.132f,.254f*k-.131f),box+P(j*.241f-.241f,.321f,.254f*k-.131f),.107f,.074f,potDw,10);
            }
        }
        WetTag(0);PartDw("Garden tools");
        // Spore prints dry on cloth behind the hoops. A single blank at the end of the row.
        for(int j=0;j<6;j++){
            int side=j<3?-1:1;
            float r=.452f+.067f*(j%3);
            var o=loftDw+P(side*(2.71f+1.22f*(j%3)),2.31f+.37f*(j%3),2.91f-.104f);
            Bar(o+Z*.167f,o-Z*.125f,.083f,bronze,14);
            if(j==2)continue;
            var c=o-Z*.041f;
            Drum(c,c-Z*.003f,r*.941f,r*.941f,j%2==0?cream:H("DAC18B"),32);
            WetTag(7);
            for(int k=0;k<7;k++){
                float u=PI*k/3.5f+.3f*j;
                var branch=X*Cos(u)+Y*Sin(u);var normal=Vector3.Cross(Z,branch);
                Vector3 At(float t,float across)=>c-Z*.012f+branch*t*r+normal*(across+.06f*Sin(4*t))*r;
                for(int h=0;h<8;h++){
                    float v=h*.084f+.09f;
                    var col=Color.Lerp(H("804226"),H("A55828"),.5f+.45f*Sin(k+j));
                    Bar(At(v,0),At(v+.086f,0),.008f,col,4);
                    if(h<2)continue;
                    foreach(int s in sides)Face(At(v,0),At(v+.076f,s*.113f),At(v+.202f,s*.135f),At(v+.077f,0),col);
                }
            }
            WetTag(7);
        }
        var p=nookDw+P(1.52f,.539f,-2.31f);
        var saucer=p+X*.47f;
        foreach(var cup in new[]{p,saucer}){
            Bar(cup,cup+Y*.022f,.148f,pearl,16);
            Drum(cup+Y*.024f,cup+Y*.139f,.057f,.083f,cream,16,false);
            Bar(cup+Y*.121f,cup+Y*.124f,.079f,H("703921"),16);
            WetLoop(cup+Y*.088f+X*.081f,X,.043f,.011f,pearl,16);
        }
        WetTag(5);PartDw("Prints and tea");
    }
 }
}
