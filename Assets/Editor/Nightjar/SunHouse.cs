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
    void SunKitchen(){
        // Packing house, open at both ends for a crate to travel through.
        Vector3 K(float x,float z,float h=0)=>LCit(x,z,h);
        Block(K(-7.28f,-14,2.288f),.267f,4.576f,12,limewash);
        Block(K(-2.37f,-14,.52f),.22f,1.04f,12,H("E7A047"));
        foreach(float z in new[]{-19.15f,-14.43f,-9.12f})Block(K(-2.37f,z,1.87f),.27f,z==-14.43f?3.77f:3.71f,z==-14.43f?1.94f:1.91f,H("DF9B47"));
        Block(K(-2.37f,-14,3.245f),.287f,.99f,12,H("EAA54B"));
        SunPart("Store walls",0,true);
        Block(K(-4.72f,-14,.025f),4.84f,.059f,11.97f,H("B8805E"));
        SunPart("Apron tiles",9,true);
        for(int k=0;k<44;k++){
            Vector3 Pt(float a,float z)=>K(-2.214f,-20+(k+z)*12/44f,.577f+a*.269f);
            Face(Pt(0,0),Pt(1,0),Pt(1,1),Pt(0,1),jInk);
            sunCoord.AddRange(new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)});
        }
        SunPart("Cobalt dado",7);
        foreach(float z in new[]{-8.19f,-11.5f,-14.28f,-17,-19.81f}){
            Beam(K(-7.94f,z,4.67f),K(-.94f,z,3.39f),.166f,.202f,huskS);
            Beam(K(-7,z,3.4f),K(-2.15f,z,3.4f),.139f,.174f,caneS);
        }
        for(int k=0;k<26;k++){
            float x=-7.95f+.274f*k;
            float y=4.87f-(x+7.95f)*.183f;
            Beam(K(x,-20.87f,y),K(x,-7.14f,y),.241f,.081f,k%3==0?caneS:huskS);
        }
        for(int j=0;j<35;j++){
            float x=-7.12f+j*.129f;
            Beam(K(x,-20,3.68f),K(x,-20,4.72f-(x+7.95f)*.183f),.133f,.107f,caneS);
            Beam(K(x,-8,3.68f),K(x,-8,4.72f-(x+7.95f)*.183f),.133f,.107f,caneS);
        }
        Block(K(-2.21f,-14,1.064f),1.27f,.141f,12.27f,caneS);
        Block(K(-6.63f,-14,.861f),.917f,.115f,11.81f,caneS);
        foreach(float z in new[]{-19.55f,-16,-12,-8.51f}){
            Beam(K(-6.42f,z),K(-6.42f,z,.893f),.12f,.126f,huskS);
            Beam(K(-2.29f,z,.34f),K(-1.68f,z,1.026f),.096f,.096f,huskS);
        }
        foreach(float y in new[]{1.56f,2.12f,2.68f})Block(K(-6.87f,-14,y),.5f,.092f,10.44f,caneS);
        SunPart("Grafting benches",1,true);
        foreach(float z in new[]{-16.76f,-11.77f}){
            float half=z< -15?1.38f:1.59f;
            foreach(int s in sides){
                var p=K(-2.092f,z+s*(half+.437f),1.942f);
                foreach(int d in sides){
                    Block(p+Z*.357f*d,.14f,1.57f,.09f,inkS);
                    Block(p+Y*.73f*d,.126f,.138f,.762f,tealS);
                }
                for(int i=0;i<13;i++){
                    float y=-.606f+i*.102f;
                    Beam(p+Y*y-Z*.34f,p+Y*y+Z*.34f,.094f,.079f,i%3==0?tealS:jGreen);
                }
            }
        }
        SunPart("Shutters",10);
        // Two rates of winding, with the longest rind hung near the hearth.
        foreach(int k in new[]{0,1}){
            float z=k==0?-16.72f:-11.76f;
            Bar(K(-1.411f,z-1.56f,2.705f),K(-1.411f,z+1.56f,2.705f),.037f,caneS);
            foreach(int s in sides)Bar(K(-2.34f,z+s*1.51f,2.705f),K(-1.37f,z+s*1.51f,2.705f),.034f,bronze);
            for(int j=0;j<11;j++){
                var p=K(-1.409f,z+(j-5)*.243f,2.71f);
                Bar(p,p-Y*.127f,.009f,inkS,5);
                float drop=Bud(.39f,.87f),n=Bud(2.45f,4.25f);
                Vector3 Coil(float t,float v){
                    float a=t*2*PI*n+j;
                    return p+Rad(a)*(.053f+.007f*Cos(t*27)+v*.008f)+Y*(-.123f-drop*t+v*.027f);
                }
                Bar(p-Y*.126f,Coil(0,0),.009f,jGold,6);
                for(int b=0;b<64;b++){
                    float t=b/64f,q=(b+1)/64f;
                    Face(Coil(t,-1),Coil(q,-1),Coil(q,1),Coil(t,1),j%3==0?peelS:H("FFD334"));
                }
            }
        }
        SunPart("Twenty two peels",5);
        for(int i=0;i<6;i++){
            var p=K(-6.71f,-18.1f+i*1.61f,.932f);
            Block(p+Y*.223f,.53f,.429f,.97f,inkS);
            for(int j=0;j<4;j++){
                var at=p+Z*(j-1.5f)*.223f;
                Block(at+Y*.238f+X*.28f,.053f,.382f,.206f,caneS);
                Block(at+Y*.257f+X*.322f,.038f,.047f,.091f,jGold);
            }
        }
        SunPart("Seed library",1);
        for(int i=0;i<3;i++)for(int j=0;j<14;j++){
            float z=-18.79f+.715f*j+.055f*Sin(j*3.74f+i);
            var p=K(-6.865f,z,1.61f+i*.56f);
            float r=Bud(.109f,.161f);
            Drum(p,p+Y*.249f,r*.82f,r,clayS,10);
            Drum(p+Y*.207f,p+Y*.256f,r*1.08f,r*1.08f,clayS,10);
            Drum(p+Y*.256f,p+Y*.268f,r*.956f,r*.956f,huskS,10);
            Bar(p+Y*.26f,p+Y*.381f,.011f,jGreen,5);
            if(j%4==0)Beam(p+Y*.251f,p+Y*.42f+X*.065f,.041f,.031f,milkS);
        }
        SunPart("Rootstocks",9);
        for(int i=0;i<3;i++)for(int j=0;j<14;j++){
            var p=K(-6.865f,-18.79f+.715f*j+.055f*Sin(j*3.74f+i),1.972f+i*.56f);
            for(int n=0;n<6;n++)Lance(p,Rad(n*2.4f)+Y*Bud(-.19f,.91f),Bud(.104f,.24f),fruitGreens[(i+j+n)%7]);
        }
        SunPart("Scions",4);
        foreach(float z in new[]{-18.52f,-17.72f,-14.31f,-9.18f})CitrusCrate(K(-1.038f,z));
        foreach(float z in new[]{-13.56f,-12.48f,-9.76f}){
            var p=K(-1.96f,z,1.139f);
            Drum(p,p+Y*.204f,.15f,.302f,milkS,20);
            Drum(p+Y*.191f,p+Y*.22f,.314f,.302f,jInk,20);
            for(int j=0;j<7;j++)Citron(p+Rad(j*.9f)*.164f+Y*.217f,.083f,Bud(.1f,.7f),peelS);
            Citron(p+Y*.31f,.101f,.51f,jGold);
        }
        SunPart("Glaze",5);
        for(int j=0;j<3;j++)CitrusCrate(K(5.54f+3.37f*j,33.41f,-8.5f));
        for(int j=0;j<7;j++){
            var p=K(3.1f+2.86f*j,37,-8.5f);
            Drum(p,p+Y*.61f,.29f,.396f,clayS,12);
            Drum(p+Y*.56f,p+Y*.645f,.423f,.422f,jGold,12);
            LemonTree(p+Y*.621f,.456f,j,true);
        }
        FlowerSet("Graft stock");
    }
    void CitrusCrate(Vector3 p){
        Block(p+Y*.059f,.693f,.122f,.74f,caneS);
        foreach(int s in sides){
            foreach(int q in sides)Beam(p+X*.298f*s+Z*.33f*q,p+X*.298f*s+Z*.33f*q+Y*.48f,.056f,.054f,huskS);
            for(int j=0;j<3;j++){
                Block(p+X*.335f*s+Y*(.115f+.136f*j),.032f,.105f,.744f,caneS);
                Block(p+Z*.377f*s+Y*(.121f+.136f*j),.695f,.107f,.036f,caneS);
            }
        }
        for(int j=0;j<3;j++)for(int k=0;k<4;k++)for(int l=0;l<2;l++)
            Citron(p+X*(j-1)*.177f+Z*(k-1.51f)*.171f+Y*(.19f+.191f*l+Bud(-.016f,.059f)),Bud(.082f,.105f),Bud(-.61f,.61f),j+k==1?jGold:H("FFCA1B"));
    }
 }
}
