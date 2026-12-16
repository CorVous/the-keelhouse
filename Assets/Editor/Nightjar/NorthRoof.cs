using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Color grassGold=H("C49C58"),strawWr=H("DBBC80"),reedDark=H("785433");
    // A thick mantle laid over the battens. The ridge and both eaves vary along the shed.
    void WrackRoof(){
        var hue=new[]{strawWr,grassGold,reedDark,wood,H("B48B51"),H("A29062")};
        for(int j=0;j<4;j++){
            float z=-24+6*j;
            var peak=Wr(86,z,6.49f);
            foreach(int s in sides){
                var post=Wr(86+s*8.74f,z);
                Bar(post,post+Y*6.07f,.227f,wood,9);
                Bar(post,post+Y*.66f,.34f,marine,10);
                Bar(post+Y*4.9f,post+Y*5.47f,.272f,brass,10);
                Beam(post+Y*5.28f-X*s*1.83f,post+Y*3.34f,.31f,.29f,plank);
                Beam(peak,post+Y*5.19f+X*s*1.38f,.45f,.56f,wood);
                Beam(peak-Y*1.44f,post+Y*5.41f,.27f,.31f,wood);
                if(j<3){
                    Beam(post+Y*5.4f,post+Y*5.4f+Z*6,.41f,.51f,plank);
                    foreach(int t in sides)Beam(post+Y*3.56f+Z*(3+t*3),post+Y*5.33f+Z*(3+t*1.24f),.25f,.23f,wood);
                }
                if(j==0||j==3){
                    for(int k=0;k<14;k++){
                        var a=peak+X*s*(.31f+.619f*k);
                        float h=(1-k/16f)*5.66f;
                        Beam(a-Y*5.86f,a-Y*(5.86f-h),.154f,.587f,k%3==0?plank:wood);
                    }
                }
            }
            Beam(Wr(77,z,.42f),Wr(95,z,.42f),.52f,.43f,plank);
        }
        for(int j=0;j<=6;j++){
            var p=Wr(77.26f,-24+j*3);
            if(j!=0&&j!=6)Bar(p,p+Y*5.51f,.122f,wood,8);
            if(j<6){
                Block(p+Z*1.5f+Y*.863f,.164f,1.72f,3.01f,marine);
                foreach(float h in new[]{1.72f,4.61f,5.08f})Beam(p+Y*h,p+Z*3+Y*h,.24f,.235f,plank);
            }
        }
        for(int i=0;i<17;i++){
            var a=Wr(77.74f+i*1.021f,-24,-4.97f);
            Beam(a,a+Y*5.4f,.96f,.18f,i%3==1?wood:plank);
        }
        foreach(int s in sides)for(int k=0;k<=10;k++){
            var p=Wr(86+s*k,-25,6.43f-.612f*k);
            Beam(p,p+Z*20,.22f,.21f,wood);
        }
        WrackPart("Thatching frame",0);
        foreach(int s in sides){
            for(int j=0;j<40;j++){
                float z=-25+j*.51f;
                float drape=RollWr(-.43f,.4f);
                var col=hue[(j*13+(s+1)*j)%6];
                Vector3 Roof(float t,float dz,float d)=>Wr(86+s*(10.38f*t+d*.36f),z+dz,6.51f-6.37f*t+d+drape*t*t);
                Vector3[] Section(float u)=>new[]{Roof(u,-.09f,0),Roof(u,.56f,0),Roof(u,.49f,1.21f),Roof(u,.18f,1.47f),Roof(u,-.06f,1.31f)};
                Join(Section(0),Section(1),col);Cap(Section(1),col,true);Cap(Section(0),col,false);
                var eave=Roof(1,.23f,.39f);
                var tip=eave+P(.28f*s,drape-.916f,0);
                Drum(tip,eave+Y*.38f,.255f,.49f,col,7);
                for(int k=0;k<5;k++){
                    var a=eave+P(s*RollWr(.14f,.41f),.43f,k*.102f-.26f);
                    Beam(a,tip+P(s*RollWr(.06f,.24f),RollWr(-.26f,.16f),k*.08f-.14f),.076f,.098f,hue[(k+j)%6]);
                }
                if(j%4==1)Beam(Roof(1,.31f,1.26f),Roof(.38f,.3f,1.43f),.108f,.087f,bronze);
            }
        }
        Bar(Wr(86,-25.6f,7.56f),Wr(86,-4.51f,7.56f),.69f,grassGold,14);
        WrackPart("Drift thatch",4,false);
        foreach(var p in new[]{Wr(93,-13,-1.33f),Wr(84,-18,-1.64f),Wr(98.5f,-4.5f,-2.34f)}){
            var hanger=p.x>northX+96?Wr(94.74f,-6,.31f):P(p.x,.49f,p.z);
            Bar(hanger,p+Y*.31f,.037f,bronze,8);
            Bar(p-Y*.3f,p+Y*.3f,.198f,lamp,10);
            Drum(p+Y*.21f,p+Y*.47f,.54f,.139f,copper,12);
            Bar(p-Y*.36f,p-Y*.27f,.244f,gun,10);
        }
        WrackPart("Wash lamps",0,false);
        routes.Add(("Inside the shed",new[]{Wr(96,-10),Wr(92,-10),Wr(88,-11),Wr(88,-21),Wr(92,-21),Wr(97,-21)}));
        routes.Add(("Back of the shed",new[]{Wr(75,0),Wr(75,-27),Wr(97,-27)}));
    }
 }
}
