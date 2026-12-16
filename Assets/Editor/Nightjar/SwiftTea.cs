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
    void SwiftTea(){
        Vector3 RoofTea(int u,int v){
            float x=(u/48f-.5f)*8.25f,z=(v/32f)*9.06f;
            float h=3.73f+.794f*Cos(x*1.082f)+.24f*Cos(z*.88f+x*.64f)+.128f*Sin(z*1.18f);
            return SP(5.58f+x,z-.312f+.372f*Sin(x*.97f),h);
        }
        for(int u=0;u<48;u++)for(int v=0;v<32;v++){
            var p=RoofTea(u,v);var q=RoofTea(u+1,v);var r=RoofTea(u+1,v+1);var t=RoofTea(u,v+1);
            Face(p,t,r,q,kelpW);Face(p-Y*.098f,q-Y*.098f,r-Y*.098f,t-Y*.098f,weatherS);
            if(u==0)Face(t,p,p-Y*.098f,t-Y*.098f,bronze);
            if(u==47)Face(q,r,r-Y*.098f,q-Y*.098f,bronze);
            if(v==0)Face(p,q,q-Y*.098f,p-Y*.098f,bronze);
            if(v==31)Face(r,t,t-Y*.098f,r-Y*.098f,bronze);
        }
        SwiftPart(root,"Swept roof",5,true);
        for(int u=0;u<=48;u+=6)for(int v=0;v<32;v++)
            Drum(RoofTea(u,v),RoofTea(u,v+1),.027f,.027f,bronze,6,false);
        for(int u=0;u<48;u++)Drum(RoofTea(u,0),RoofTea(u+1,0),.066f,.066f,goldS,8,false);
        SwiftPart(root,"Standing seams",2);
        // Open arcade with a knee wall and gridded sea windows.
        Block(SP(5.64f,7.97f,1.69f),6.51f,3.38f,.216f,timberS);
        Block(SP(8.83f,4.64f,.63f),.17f,1.26f,6.64f,timberS);
        Block(SP(3.101f,1.52f,.53f),1.92f,1.06f,.18f,timberS);
        foreach(float x in new[]{2.33f,4.03f,6.53f,8.79f}){
            foreach(float z in new[]{1.48f,7.93f}){
                var p=SP(x,z);
                Block(p+Y*1.73f,.18f,3.46f,.187f,timberS);
                foreach(int s in sides)Beam(p+Y*2.29f,p+X*s*.653f+Y*2.905f,.096f,.111f,timberS);
            }
        }
        for(int j=0;j<9;j++)Block(SP(8.82f,1.49f+j*.805f,2.05f),.117f,2.244f,.09f,timberS);
        foreach(float y in new[]{1.26f,2.32f,2.89f}){
            Block(SP(8.82f,4.66f,y),.213f,.072f,6.55f,timberS);
            Block(SP(3.16f,1.49f,y),1.7f,.068f,.121f,timberS);
        }
        Block(SP(5.51f,1.49f,2.94f),6.6f,.183f,.19f,timberS);
        for(int j=0;j<4;j++)Block(SP(5.14f,7.56f,.891f+.56f*j),5.263f,.078f,.595f,timberS);
        for(int j=0;j<7;j++)Block(SP(2.53f+.872f*j,7.62f,1.61f),.055f,2.24f,.49f,timberS);
        foreach(float z in new[]{3.58f,5.91f}){
            Block(SP(3.02f,z,.82f),1.42f,.114f,1.028f,timberS);
            foreach(int s in sides){
                Block(SP(3.02f+.528f*s,z,.4f),.113f,.804f,.59f,bronze);
                var seat=SP(3.02f,z+s*.799f);
                Block(seat+Y*.444f,1.336f,.097f,.391f,timberS);
                foreach(int t in sides)Block(seat+X*t*.477f+Y*.198f,.099f,.396f,.268f,timberS);
            }
        }
        Block(SP(7.33f,5.62f,.972f),2.58f,.13f,1.148f,bronze);
        Block(SP(7.34f,5.62f,.45f),2.48f,.925f,1.028f,timberS);
        SwiftPart(root,"Teahouse",0,true);
        var stove=SP(7.57f,2.13f);
        Drum(stove,stove+Y*.21f,.574f,.52f,bronze,19);
        Drum(stove+Y*.21f,stove+Y*1.18f,.456f,.372f,nightS,20);
        Drum(stove+Y*1.173f,stove+Y*1.357f,.477f,.429f,bronze,20);
        Drum(stove+Y*1.34f,stove+Y*1.61f,.41f,.153f,nightS,20);
        var door=stove+Y*.748f-Z*.426f;
        Drum(door+Z*.064f,door-Z*.045f,.272f,.25f,bronze,20);
        Drum(door-Z*.047f,door-Z*.054f,.186f,.186f,glowS,20);
        for(int k=-2;k<=2;k++)Block(door+X*k*.071f-Z*.069f,.017f,.375f,.026f,nightS);
        var flue=new[]{stove+Y*1.53f,stove+Y*4.88f,stove+Y*5.65f-X*.492f,stove+Y*7.28f-X*.492f};
        for(int j=1;j<flue.Length;j++){
            Drum(flue[j-1],flue[j],.159f,.164f,bronze,14);
            Drum(flue[j]-Y*.094f,flue[j]+Y*.085f,.209f,.212f,goldS,14);
        }
        var cap=flue.Last();Drum(cap,cap+Y*.414f,.106f,.108f,nightS,12);
        Drum(cap+Y*.331f,cap+Y*.658f,.444f,.038f,bronze,18);
        SwiftPart(root,"Stove",2,true);
        void Pot(Vector3 foot,float h,Color dye){
            Drum(foot,foot+Y*h*.49f,h*.31f,h*.46f,dye,12);
            Drum(foot+Y*h*.49f,foot+Y*h*.92f,h*.46f,h*.285f,dye,12);
            Drum(foot+Y*h*.92f,foot+Y*h,h*.358f,h*.367f,chalkS,12);
            Drum(foot+Y*h,foot+Y*(h+.007f),h*.26f,h*.26f,nightS,12);
        }
        for(int j=0;j<6;j++)for(int k=0;k<4;k++){
            if((j+3*k)%7==0)continue;
            for(int t=0;t<2;t++){
                var p=SP(2.748f+.872f*j+.361f*t,7.54f,.932f+.56f*k);
                Pot(p,.212f+.081f*(1+Sin(j*9+k+t)),new[]{kelpW,pearlW,dyeW,goldS}[(j*2+k+t)%4]);
            }
        }
        foreach(float z in new[]{3.58f,5.91f}){
            Pot(SP(3.07f,z,.88f),.287f,kelpW);
            foreach(int s in sides)Pot(SP(2.69f,z+s*.25f,.88f),.135f,chalkS);
        }
        Pot(SP(7.91f,5.76f,1.038f),.443f,kelpW);
        for(int j=0;j<5;j++)Pot(SP(6.351f+j*.24f,5.31f,1.038f),.153f,chalkS);
        SwiftLamp(SP(5.15f,4.71f,2.73f),1.77f);
        SwiftLamp(SP(3.21f,3.58f,2.24f),1.04f);
        SwiftLamp(SP(7.02f,5.53f,2.35f),1.67f);
        SwiftPart(root,"Tea service",2);
        // The drying line on the west gallery. Loads hang from the lossy centre of the line.
        var a=SP(-16.84f,.6f,loftS);var b=SP(-16.84f,8.32f,loftS);
        Vector3 Sag(float t)=>Vector3.Lerp(a,b,t)+Y*(2.79f-.28f*Sin(t*PI));
        foreach(var f in new[]{a,b})Drum(f,f+Y*2.89f,.053f,.036f,bronze,9);
        for(int j=0;j<40;j++)Drum(Sag(j/40f),Sag((j+1)/40f),.014f,.014f,bronze,6,false);
        SwiftPart(root,"Drying line",2);
        for(int i=0;i<4;i++){
            Vector3 Cloth(int j,int k){
                float t=j/20f,q=k/16f;
                var p=Sag(.079f+i*.219f+t*.163f);
                return p-Y*((1.09f+.304f*Sin(i*5)+.039f*Cos(16*t))*q)+X*(q*.153f+.064f*Sin(t*19+q*2)+.006f);
            }
            for(int j=0;j<20;j++)for(int k=0;k<16;k++)Face(Cloth(j,k),Cloth(j,k+1),Cloth(j+1,k+1),Cloth(j+1,k),i%2==0?nightS:goldW);
            SwiftPart(root,"Drying "+i,i%2==0?6:7);
        }
    }
 }
}
