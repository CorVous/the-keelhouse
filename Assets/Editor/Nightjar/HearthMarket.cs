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
    sealed partial class HearthBay{
        public void Hall(int k){
            Color col=H(new[]{"C47538","315073","A44B37","648F76","BB4934","497B71","B4833C","497A90"}[k]);
            int variant=k%4;
            float height=3.15f+.205f*(variant%3);
            foreach(int s in sides){
                var o=A(3.61f*s,0,3.77f);
                Stock(o,o+Y*(height+.12f),.174f,.172f,wetPine);
                Round(o,o+Y*.48f,.191f,.152f,bronze);
                var apex=A(3.61f*s,4.782f,7.02f);
                Stock(o+Y*height,apex,.146f,.189f,wood);
                Stock(apex,A(3.612f*s,3.1f,11.64f),.147f,.193f,wood);
                Stock(A(3.612f*s,0,11.64f),A(3.612f*s,3.14f,11.64f),.153f,.17f,wetGreen);
                float c=2.46f*s;
                Tray(A(c,.953f,7.27f),1.556f,.154f,6.47f,wood);
                BoxH(c,.527f,7.281f,1.37f,.881f,6.329f,wetPine);
                for(int m=0;m<13;m++){
                    float z=4.351f+.49f*m;
                    BoxH(1.733f*s,.524f,z,.144f,.673f,.464f,m%4==1?Shade(col,.84f):col);
                    Rod(A(1.653f*s,.714f,z),A(1.58f*s,.714f,z),.043f,bronze);
                }
                for(int m=0;m<7;m++){
                    float z=4.581f+.878f*m;
                    if((m*3+k+s+8)%7==0)continue;
                    var c0=A(c,1.036f,z);
                    if(k==0){
                        Round(c0,c0+.147f*Y,.339f,.404f,wetRope,Fabric,14);
                        for(int j=0;j<7;j++){
                            var d=c0+Y*.146f+w.Horiz(j*2.378f)*(.069f+.043f*j);
                            Round(d,d+Y*.099f,.118f,.08f,(m+j)%2==0?cream:pearl,Glaze,7);
                        }
                    }else if(k==1){
                        for(int j=0;j<4-(m%3);j++){
                            var dye=Color.Lerp(cream,col,.29f*(j+1)+.05f*m);
                            BoxH(c,1.106f+.147f*j,z,1.156f,.14f,.699f,dye,j%2==1?Print:Fabric);
                        }
                    }else if(k==2){
                        Jar(c0,.47f+.193f*Sin(m+1.3f*s),m%2==0?wetRust:cream,m%3==0);
                        Jar(c0-X*s*.45f,.262f,m%3==1?wetGreen:ochre);
                    }else if(k==3){
                        PotPlant(c0,.9f+.27f*(m%3),m);Jar(c0-X*s*.449f,.213f,col,true);
                    }else if(k==4){
                        Fork(c0,.691f+.066f*m,m%3==0?stone:bronze);
                        BoxH(c-s*.51f,1.087f,z,.269f,.104f,.417f,wetRope,Fabric);
                    }else if(k==5){
                        for(int j=0;j<4;j++){
                            var a=c0+X*(j*.303f-.454f);
                            Rod(a,a+Y*.044f,.14f,wood,Plain);
                            Rod(a+Y*.042f,a+Y*(.334f+.062f*(m%3)),.113f,(j+m)%2==1?col:wetRope,Fabric);
                            Rod(a+Y*(.334f+.062f*(m%3)),a+Y*(.38f+.062f*(m%3)),.138f,wood,Plain);
                        }
                    }else if(k==6){
                        for(int j=0;j<m%4+2;j++){
                            BoxH(c,1.089f+.11f*j,z,1.036f,.101f,.619f,(m+j)%2==1?bone:cream,Fabric);
                            BoxH(c,1.099f+.11f*j,z,.123f,.127f,.638f,wetRust,Fabric);
                        }
                    }else{
                        for(int j=0;j<4;j++){
                            var a=c0+X*(j*.32f-.49f);
                            Jar(a,.29f+.083f*(m%3),m%2==0?col:cream,true);
                        }
                    }
                }
                if(s==1||variant==1){
                    Rod(A(3.34f*s,2.65f,4.49f),A(3.34f*s,2.65f,10.37f),.041f,bronze);
                    for(int j=0;j<6;j++){
                        var b=A(3.34f*s,2.684f,4.89f+j*.911f);
                        if(variant==1||k==6)Ruffle(b,F,.74f,.601f+.243f*Cos(j*5),j%2==0?col:bone,Print);
                        else{
                            Rod(b,b-Y*.316f,.016f,wetRope,Fabric);
                            Round(b-Y*.536f,b-Y*.316f,.111f,.181f,j%2==1?col:cream,Glaze);
                        }
                    }
                    foreach(int t in sides)Rod(A(3.34f*s,2.65f,7.43f+t*2.91f),A(3.61f*s,t==1?3.63f:3.53f,7.43f+t*2.91f),.044f,bronze);
                }
            }
            BoxH(0,height,3.74f,7.53f,.128f,.183f,wetPine);
            BoxH(0,4.743f,7.02f,8.64f,.166f,.209f,bronze,Brass);
            for(int j=0;j<20;j++){
                Vector3 Cloth(int t,float u)=>A(-3.726f+.371f*t,Lerp(height,4.84f,u)-.324f*Sin(PI*u),Lerp(3.44f,7.02f,u));
                Color hue=(j+k)%5==0?bone:col;
                for(int m=0;m<6;m++)Quad(Cloth(j,m/6f),Cloth(j+1,m/6f),Cloth(j+1,(m+1)/6f),Cloth(j,(m+1)/6f),hue);
                var a=Cloth(j,0);var b=Cloth(j+1,0);var f=(a+b)/2-Y*(.409f+.044f*Sin(j*PI*.5f));
                Quad(a,b,b-Y*.329f,a-Y*.329f,hue);
                Quad(a-Y*.329f,b-Y*.329f,f,f,hue);
                Rod(a-Y*.321f,b-Y*.321f,.014f,cream,Fabric,5);
            }
            LampH(source,2.216f,1.19f);
            Stool(A(-.42f,0,10.77f));
            Finish("Stall "+k);
        }
        public void Shaft(){
            // The operator's gallery runs along the existing counterweight casing.
            for(int j=0;j<5;j++){
                float x=-8.94f+4.47f*j;
                BoxH(x,5.9f,-.039f,4.452f,28.43f,.273f,j%2==0?wetGreen:H("506465"),Brass);
                for(int t=0;t<4;t++){
                    float y=2.58f+5.04f*t;
                    BoxH(x,y,.171f,3.47f,3.3f,.227f,wetPine);
                    BoxH(x,y,.283f,3.16f,2.964f,.1f,deep,Plain);
                    for(int m=-5;m<=5;m++)BoxH(x,y+.246f*m,.411f,3.078f,.122f,.227f,m==4||m==-4?ochre:j%2==0?wetRust:wetGreen,Brass);
                    foreach(int s in sides){
                        BoxH(x+1.741f*s,y,.217f,.192f,3.963f,.224f,bronze,Brass);
                        for(int h=-2;h<=2;h++)Rod(A(x+s*1.741f,y+.892f*h,.33f),A(x+s*1.741f,y+.892f*h,.409f),.083f,iron);
                    }
                    BoxH(x,y+1.756f,.593f,3.965f,.172f,1.155f,wetRust,Brass);
                }
                Stock(A(x,0,.156f),A(x,0,1.81f),.34f,.19f,iron,Brass);
                BoxH(x,.084f,.536f,3.57f,.12f,.29f,bronze,Brass);
                for(int s=0;s<2;s++){
                    var v=A(x-2.218f+s*4.45f,0,.193f);
                    Stock(v-Y*6,v+Y*20.91f,.29f,.43f,wetRust,Brass);
                    Stock(v-Y*3.54f,v+Z*3.16f-Y*.34f,.239f,.26f,iron,Brass);
                }
                Stock(A(x-2.26f,5.091f,0),A(x+2.26f,5.091f,0),.812f,.319f,bronze,Brass);
                LampH(A(x,2.938f,.908f),1.369f,.867f);
            }
            foreach(int s in sides){
                float x=s*11.41f;
                for(int j=0;j<5;j++){
                    var a=A(x,-6,-1.55f-j*3.58f);
                    Stock(a,a+Y*26.91f,.27f,.312f,wetGreen,Brass);
                    if(j>0)for(int m=0;m<4;m++){
                        var lo=a+Y*(m*5.1f+6);
                        Stock(lo,lo+Y*5+Z*3.61f,.29f,.25f,wetRust,Brass);
                    }
                }
            }
            Finish("Lift inspection shutters");
        }
    }
 }
}
