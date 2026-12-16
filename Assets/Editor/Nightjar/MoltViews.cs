using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    static void MoPhotos(string dir){
        Directory.CreateDirectory(MoOut+"/"+dir);
        CaptureDistrict(MoOut+"/"+dir,shot=>{
            shot("01 At the fork",P(86,3.52f,198),P(119,9.25f,210),71);
            shot("02 From above",P(52,58,330),P(126,2,253),72);
            shot("03 Rail",P(165,17.47f,315),P(123,6,267),75);
            shot("04 West gate",P(94,2.99f,257.6f),P(118,3,257),69);
            shot("05 The cut",P(114,2.91f,257),P(129,4.61f,268),74);
            shot("06 At the loom",P(120.2f,2.87f,269),P(119.8f,4.1f,279.5f),76);
            shot("07 Bronze lip",P(123.81f,2.87f,259),P(127,4.67f,273),72);
            shot("08 Shallows",P(128.41f,.45f,263.7f),P(119,3.41f,278),75);
            shot("09 Rakes",P(118.6f,2.83f,278.1f),P(116.4f,2.56f,276.75f),68);
            shot("10 Warp",P(120.5f,2.84f,275.4f),P(123.1f,2.77f,276.9f),65);
            shot("11 Spun",P(119.7f,2.83f,279.75f),P(116.32f,3.32f,282.1f),67);
            shot("12 From Spool",P(114,3.62f,326),P(135,5,311),70);
            shot("13 High trestle",P(123.2f,2.92f,294.24f),P(147,8,283),77);
            shot("14 The elders",P(130,2.93f,306),P(139,4.2f,322),78);
            shot("15 Evening tea",P(143.65f,2.86f,326.84f),P(148,1.89f,328.18f),68);
            shot("16 Swimming in",P(145,.34f,345),P(145,2.6f,329),69);
            shot("17 The climb",P(109.93f,6.11f,280.25f),P(118,5,265),73);
            shot("18 Along the bank",P(120.91f,10.13f,228.5f),P(123,2.5f,262),74);
            shot("19 Sun yard",P(121.05f,10.15f,224),P(121,10.6f,216.2f),76);
            shot("20 Gear",P(119.4f,10.15f,222.24f),P(115.25f,10.62f,219.7f),67);
            shot("21 Table",P(125.2f,10.15f,222.31f),P(126.5f,9.11f,220.85f),71);
            shot("22 Looking down",P(141.67f,13.64f,270.09f),P(122,2,281.5f),76);
            shot("23 Orchard",P(135.45f,12.15f,249.81f),P(148,6,220),75);
            shot("24 Back to town",P(111.24f,7.61f,198),P(83,4,198),72);
            shot("25 Pearl",P(126,2.89f,263.4f),P(130.8f,5.92f,268.23f),83);
            shot("26 Threads",P(126.77f,.67f,267.31f),P(130.8f,.12f,268.23f),72);
            shot("27 Bow",P(131.8f,.39f,283),P(123,3.21f,278),75);
            shot("28 Lagoon",P(130,6.75f,356),P(125,6,257),72);
        });
    }
 }
}
