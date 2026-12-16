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
    void SrBase(){
        // The three-way landing and the long quay. Each face has an
        // independent pile cap so the raised deck can be kept level.
        var q=P(1062,1.94f,-1430); 
        Block(q-Y*.426f,20,.84f,72,srSalt);
        Block(srMeet-Y*.322f,8,.64f,8,srTeal);
        WetTag(2);
        for(int i=0;i<25;i++){
            float z=-1465.6f+i*71.2f/24;
            foreach(float x in new[]{1052.46f,1058.54f,1065.9f,1071.56f}){
                if(i%2==1&&x>1054&&x<1070)continue;
                var p=P(x,1.18f,z);
                Drum(p-Y*7,p,.456f,.366f,srDark,9);
                Drum(p-Y*.54f,p-Y*.38f,.433f,.437f,srTeal,9);
            }
            Beam(P(1052,1.04f,z),P(1072,1.04f,z),.41f,.38f,srDark);
        }
        foreach(int t in sides)foreach(int s in sides){
            var u=srMeet+X*t*3.62f+Z*s*3.62f;
            Bar(u-Y*6,u-Y*.21f,.267f,srDark,10);
            Bar(u-Y*.14f,u+Y*.9f,.092f,srTeal,8);
            foreach(var axis in new[]{-X*t,-Z*s}){
                Beam(u+Y*.829f,u+Y*.829f+axis*1.65f,.09f,.07f,srGold);
                Bar(u+axis*1.65f,u+axis*1.65f+Y*.87f,.062f,srTeal,7);
            }
        }
        SrPart("Quay",0,true);
        for(int i=0;i<24;i++){
            var a=srMeet+Z*(i/3f-4)+Y*.007f;
            WetBoard(a-X*4,a+X*4,a+X*4+Z*.322f,a-X*4+Z*.322f,srPine);
        }
        for(int i=0;i<225;i++)for(int j=0;j<4;j++){
            var u=P(1052+j*5,1.957f,-1466+i*.32f);
            WetBoard(u,u+X*4.986f,u+X*4.986f+Z*.312f,u+Z*.312f,Shade(srPine,.91f+.12f*Sin(19*i+j*21)));
        }
        SrPart("Seamed oak");
        for(int s=0;s<2;s++){
            float x=s==0?1052.14f:1071.86f;
            for(int i=0;i<24;i++){
                float z=-1466+3*i;
                if(s==0&&(i==2||i==3||i==18||i==19))continue;
                if(s==1&&(i==12||i==13))continue;
                var a=P(x,1.94f,z);var b=a+Z*3;
                if(i==0||i==4||i==20||i==14)Bar(a-Y*.31f,a+Y*.87f,.098f,srDark,8);
                Bar(b-Y*.31f,b+Y*.87f,.098f,srDark,8);
                Bar(b+Y*.72f,b+Y*.79f,.124f,bronze,9);
                WetCord(a+Y*.744f,b+Y*.744f,.186f,.037f,salt,6);
            }
        }
        foreach(float z in new[]{-1465.85f,-1394.15f}){
            foreach(float x in new[]{1052.14f,1057.18f,1060.7f,1064.2f,1068,1071.86f})Bar(P(x,1.84f,z),P(x,2.95f,z),.096f,srTeal,8);
            for(int i=0;i<2;i++)Beam(P(1057.18f,2.91f-i*.48f,z),P(1071.86f,2.91f-i*.48f,z),.1f,.08f,bronze);
        }
        SrPart("Belaying pins",0,true);
        // Looking across the water the sea wall is built up from separate,
        // variably dressed stones below the caps.
        for(int s=0;s<2;s++)for(int i=0;i<7;i++){
            float x=s==0?1052.01f:1071.99f;
            for(int j=0;j<60;j++){
                var u=P(x,-1.012f+.404f*i,-1465.38f+1.19f*j+(i%2)*.538f);
                Block(u,.29f+.106f*Sin(j+13*i),.383f,1.16f,Shade(srSalt,.86f+.16f*Cos(i*11+j*7)));
            }
        }
        SrPart("Salt courses",2);
        Block(P(1044.25f,-1.736f,-1430),16.5f,.584f,72,srSalt);
        for(int i=0;i<18;i++)Block(P(1036.15f,-1.371f,-1464+i*4),.295f,.156f,3.98f,srDark);
        SrPart("Shallow berth",2,true);
        foreach(float z in new[]{-1457,-1409}){
            var a=P(1052.21f,1.966f,z);var b=P(1042.51f,-1.37f,z);
            var u=Z*2.11f;
            Face(a-u,b-u,b+u,a+u,srTeal);Face(a+u-Y*.28f,b+u-Y*.28f,b-u-Y*.28f,a-u-Y*.28f,srBlack);
            foreach(int s in sides){
                var r=a+s*u;var t=b+s*u;
                foreach(var pair in new[]{(0f,.427f),(.748f,1f)}){
                    var c=Vector3.Lerp(r,t,pair.Item1);var d=Vector3.Lerp(r,t,pair.Item2);
                    Beam(c-Y*.1f,d-Y*.1f,.14f,.31f,srDark);
                    Beam(c+Y*.827f,d+Y*.827f,.093f,.099f,srGold);
                }
                foreach(float point in new[]{0f,.21f,.427f,.748f,1f}){
                    var v=Vector3.Lerp(r,t,point);
                    Bar(P(v.x,-4,v.z),v+Y*.85f,.087f,srTeal,8);
                }
            }
            WetTag(1);
            for(int i=0;i<36;i++){
                var k=Vector3.Lerp(a,b,i/36f)+Y*.018f;var l=Vector3.Lerp(a,b,(i+.956f)/36)+Y*.018f;
                WetBoard(k-u,k+u,l+u,l-u,i%4==0?srGold:srPine);
            }
        }
        SrPart("Slipways",1,true);
    }
    void SrSlipTests(){
        foreach(float z in new[]{-1457,-1409})foreach(float side in new[]{-1.36f,0,1.36f}){
            routes.Add(("Wash slip "+z+" "+side,new[]{P(1042.74f,-1.234f,z+side),P(1052.21f,1.966f,z+side),P(1055,1.94f,z+side)}));
        }
    }
 }
}
