using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    partial void GalePhotos(Action<string,Vector3,Vector3,float> shot){
        shot("01 Windward",P(3210,766,-1820),P(1430,167,-232),56);
        shot("02 Sea walk",Shore(569,8,1.63f),Shore(690,1,8),69);
        shot("03 Through the hull",Mouth(5,-97,1.68f),Mouth(5,-45,4),68);
        shot("04 Lanterns",Mouth(6,68,1.64f),Mouth(6,114,3),61);
        shot("05 Reef",Shore(-2588,9,1.63f),Mouth(1,149,8),68);
        shot("06 Cable",Shore(-832,1.2f,11.17f),Shore(-832,8,10.7f),72);
        shot("07 First water",Coil(4)+Y*1.63f,Bath(22,12,-17),72);
        shot("08 Baths",Bath(-10,88,-108),Bath(10,10,0),68);
        shot("09 Leading light",Bath(114,3.09f,-6),Bath(-49,23,0),56);
        shot("10 Low tide",Bath(23,1.59f,0),Bath(71,2.4f,0),70);
        shot("11 Terrace",Bath(7,3.12f,34),Bath(43,3,24),70);
        shot("12 Gallery",Bath(-4,3.08f,-8),Bath(8,3.41f,-17),68);
        shot("13 Intake",P(985,82,2846),P(1050,72,2846),62);
        shot("14 Cape",P(1040,43.9f,-3417),P(1320,81,-3322),67);
        shot("15 Moth incline",Mouth(6,-65,1.63f),Mouth(6,-33,5),65);
        shot("16 Dusk",Bath(207,32,79),Bath(-27,22,0),51);
        shot("17 Tide",Bath(2,3.1f,1),Bath(16,1.42f,0),73);
        shot("19 Hatch",Bath(4.23f,3.12f,14),Bath(5.11f,3.41f,21),62);
        shot("20 Bay",Bath(8.85f,3.13f,-31.56f),Bath(4.61f,2.85f,-32.14f),66);
        shot("21 Sun",Bath(6,7.27f,-36),Bath(11,6.31f,-24),67);
        shot("22 Spray",Bath(99,3.12f,0),Bath(109,6.42f,-10),66);
        shot("23 Weekday",Bath(18,3.16f,-36),Bath(2,4,-21),65);
        shot("24 Watch log",Bath(-41.27f,60.69f,-1.34f),Bath(-39.75f,60.25f,-1.04f),65);
        shot("25 Balcony",Bath(-40.9f,60.69f,2.6f),Bath(35,6,1),72);
        shot("26 Stripes",Dry(19,36)+Y*1.63f,Dry(34,34)+Y*1.39f,67);
        shot("27 Bridge to the light",Coil(12)+Y*1.63f,Bath(-48,60,0),64);
        shot("18 Bridge",Shore(-1110,18,32),Shore(-880,5,10),65);
    }
 }
}
