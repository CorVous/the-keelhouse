using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void YardShots(Action<string,Vector3,Vector3,float> shot){
        void Shot(string name,Vector3 pos,Vector3 to,float f=68)=>shot(name,pos+Y*1.63f,to,f);
        Shot("01 Corner",Wt(.83f,14.69f),Wt(-1.1f,23,2.38f),70);
        Shot("02 Footway",Wt(0,2),Wt(0,19,4),69);
        Shot("03 Looking west",Shore(-76,-12,1),Wt(-6,28,11),58);
        Shot("04 Balcony",Firing+Rad(PI*1.89f)*8.01f+Y*5.4f,Wt(.4f,34,3.3f),72);
        Shot("31 Rose",Firing+Rad(-PI/4)*1.79f,Firing-Rad(-PI/4)*2+Y*1.54f,70);
        Shot("32 Colors",Wt(2.08f,18.31f),Wt(4.15f,18,1.39f),61);
        Shot("33 Up",Wt(-18.21f,26),Wt(-12.84f,19,3.87f),73);
        Shot("34 Evening",Wt(-3.26f,15.83f),Wt(2,18,2.29f),76);
        Shot("35 Firing",Wt(-2.26f,44.63f),Wt(-8,45,1.58f),69);
        Shot("36 Shrine",Firing+Rad(-PI/4)*4.64f,Firing-Rad(-PI/4)*2+Y*1.67f,57);
        Shot("21 Sails",Wt(.51f,38.04f),Wt(8,44,2.31f),62);
        Shot("22 Through",Wt(5.46f,40.11f),Wt(5.46f,49,1.48f),66);
        Shot("23 Game",Wt(15.19f,43.3f),Wt(15.1f,45,.92f),59);
        Shot("24 Wheel",Wt(9.32f,25.62f),Wt(10.51f,25.64f,.81f),68);
        Shot("25 Bench",Wt(4.87f,23),Wt(9.7f,26,1.45f),68);
        Shot("26 Saggar",Wt(-2.79f,15),Wt(-6,18,1.51f),73);
        Shot("27 Loading",Wt(1.64f,31.56f),Wt(4,35,1.32f),65);
        Shot("28 Witnesses",Wt(2.54f,17.68f),Wt(3.84f,17.68f,1.41f),61);
        Shot("29 Rail",Shore(-80,-6,9.52f),Wt(2,27,5),52);
        Shot("30 Late break",Wt(16.64f,42.61f),Wt(13,46,1.33f),68);
        Shot("05 Gates",Wt(-1.41f,17.9f),Firing+Y*1.53f,69);
        Shot("06 Inside",Firing-Y*.01f,Firing+Rad(-PI/4)*6+Y*2,68);
        Shot("07 Coast",Firing+Y*5.4f+X,Firing-X*1.41f+Y*6.36f,68);
        Shot("08 Skylight",Firing+Y*5.4f,Firing+Y*16-Z*.15f,80);
        Shot("09 Aerial",Wt(41,-2,29),Wt(0,32,7),54);
        Shot("10 Studio",Wt(.85f,15.64f),Wt(4,17,1.61f),64);
        Shot("11 Glaze",Wt(2.74f,16.86f),Wt(4,17.24f,1.52f),72);
        Shot("12 Sea",Wt(0,33),Wt(11,30,2),67);
        Shot("13 Second",Wt(1,43),Wt(-8,45,3),72);
        Shot("14 Front",Wt(-.76f,22),Wt(3,24,2.14f),70);
        Shot("15 Station",Shore(-103,-3,9.52f),Wt(0,28,12),60);
        Shot("16 North",Wt(0,52),Wt(0,29,3),64);
        Shot("17 Walkers",Wt(0,20),Wt(0,41,2.48f),68);
        Shot("18 Bench",Wt(8,26),Wt(9,28,1.31f),62);
        Shot("19 Doorway",Wt(-6.53f,25.26f,5.4f),Wt(-1,31,6.54f),69);
        Shot("20 Still",Wt(-2.21f,20.31f),Wt(-5,17,1.16f),67);
    }
 }
}
