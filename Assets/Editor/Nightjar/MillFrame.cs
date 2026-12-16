using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    partial void MillFrame(){
        Block(Mill(-3,-.11f,0),34,.38f,54,plank);
        millFloor=MillPart("Footworn boards",7).GetComponent<Renderer>();
        var beam=H("794132");var timber=H("603833");
        foreach(float z in new[]{-26,-20,-13,-6,1,8,15,22,26}){
            var south=Mill(-3.5f,16,z);var crown=Mill(4,19.1f,z);var eave=Mill(14,10.9f,z);
            foreach(float x in new[]{-3.5f,6,13.6f}){
                if(x<0&&z>-20&&z<8)continue;
                float h=x<0?16:x<10?17.6f:11.28f;
                var foot=Mill(x,.04f,z);
                Beam(foot,foot+Y*h,.49f,.49f,timber);
                Block(foot+Y*.32f,.74f,.64f,.74f,iron);
                foreach(float k in new[]{.58f,1.01f,h-.78f,h-.38f})
                    Block(foot+Y*k,.56f,.102f,.56f,k==.58f?brass:ox);
                foreach(int s in sides)if(Abs(z+s*3.1f)<27)
                    Beam(foot+Y*(h-3.65f),foot+Y*(h-.54f)+Z*s*2.76f,.23f,.31f,beam);
                if(x>0)foreach(int s in sides)Beam(foot+Y*3.6f,foot+Y*5.83f+Z*2.18f*s,.27f,.34f,beam);
            }
            Beam(south,crown,.53f,.67f,wood);
            Beam(crown,eave,.53f,.67f,beam);
            Beam(Mill(5.95f,9.78f,z),Mill(13.62f,9.78f,z),.41f,.57f,wood);
            Beam(Mill(6,10,z),Mill(10.5f,13.55f,z),.34f,.39f,beam);
            Beam(Mill(6,11,z),south,.34f,.49f,timber);
            if(z<=-20||z>=8){
                Beam(Mill(-3.5f,12.04f,z),Mill(5.8f,15,z),.31f,.47f,wood);
                Beam(Mill(-3.5f,15.67f,z),Mill(-18.1f,10.6f,z),.55f,.62f,timber);
                Beam(Mill(-17.7f,.06f,z),Mill(-17.7f,10.72f,z),.51f,.51f,timber);
                Beam(Mill(-17.7f,7,z),Mill(-14.34f,11.71f,z),.32f,.36f,beam);
            }
        }
        for(int j=0;j<=28;j++){
            float x=-4+j*.68f,h=19.12f-(x<4?(4-x)*.411f:(x-4)*.82f);
            Block(Mill(x,h,0),.141f,.22f,55.6f,beam);
        }
        foreach(float x in new[]{-3.5f,4,6,13.6f}){
            float h=x<0?15.82f:x==4?19.29f:x==6?17.5f:11.27f;
            Block(Mill(x,h,0),.59f,.61f,55.8f,wood);
        }
        foreach(int s in sides){
            float z=s<0?-23:17;
            for(int j=0;j<14;j++)Block(Mill(-4.3f-j,15.51f-j*.347f,z),.16f,.2f,s<0?7.2f:19.2f,timber);
        }
        MillPart("Larch trusses",0);
        for(int j=0;j<18;j++){
            float z=-27.45f+j*3.05f;
            void RoofTile(float x,float y,float u,float v){
                Face(Mill(x,y,z),Mill(x,y,z+3.05f),Mill(u,v,z+3.05f),Mill(u,v,z),Shade(j%5==0?ox:H("CC794E"),R(.81f,1.2f)));
            }
            RoofTile(-3.76f,16.02f,4,19.24f);RoofTile(4,19.24f,15.01f,10.24f);
            if(j<2||j>=12)RoofTile(-18.74f,10.76f,-3.76f,16.02f);
        }
        MillPart("Saffron roof",5);
        Block(Mill(9.68f,5.96f,0),8.64f,.48f,46,plank);
        Rail(Mill(5.42f,6.2f,-22.88f),Mill(5.42f,6.2f,22.88f));
        foreach(int s in sides)Rail(Mill(5.42f,6.2f,s*22.88f),Mill(13.83f,6.2f,s*22.88f));
        Rail(Mill(13.83f,6.2f,-22.88f),Mill(13.83f,6.2f,-4.7f));
        Rail(Mill(13.83f,6.2f,-1.3f),Mill(13.83f,6.2f,22.88f));
        MillPart("Dry loft",0);
        Span("Loft incline",new[]{Mill(18,0,-28),Mill(18,0,-25),Mill(18,5.7f,-7),Mill(18,6.2f,-4.7f),Mill(16.4f,6.2f,-3),Mill(13.9f,6.2f,-3)},2.83f,.47f,0);
        for(int i=0;i<5;i++){
            var p=Mill(18,0,-20+4*i);
            Beam(p,p+Y*(1+i*1.16f),.43f,.44f,wood);
            Beam(p+Y*(1+i*1.16f),p+Y*(1+i*1.16f)-X*4.45f,.32f,.3f,wood);
        }
        MillPart("Loft piles",0);
        VisitMill("The wet floor",Mill(-6,0,-40),Mill(-6,.08f,-24),Mill(-6,.08f,26),Mill(-6,0,37));
        VisitMill("West gable",Mill(-30.5f,0,-24),Mill(-6,.08f,-24),Mill(3,.08f,-24));
        VisitMill("Back aisle",Mill(3,0,-40),Mill(3,.08f,-23),Mill(3,.08f,21),Mill(3,0,37));
        VisitMill("At the second vat",Mill(-6,.08f,-14),Mill(.5f,.08f,-14),Mill(3,.08f,-14));
        VisitMill("Out to drying",Mill(18,0,-40),Mill(18,0,-28));
        VisitMill("Loft landing",Mill(15,6.2f,-3),Mill(8.3f,6.2f,-3));
        VisitMill("High inspection",Mill(8.3f,6.2f,-21),Mill(8.3f,6.2f,21));
        VisitMill("Wing tip",Mill(-6,.08f,-5),Mill(-14,.08f,-5),Mill(-25,0,-5),Mill(-30.5f,0,-5));
    }
 }
}
