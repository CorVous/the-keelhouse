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
    void PostAudit(){
        var result=new List<string>{$"{cubbiesD} nest holes, {openD} open. {loftBirds.Count} birds."};
        var hits=new HashSet<string>();
        float closest=100;
        for(int i=0;i<720;i++){
            float a=.5f*i;
            void Check(float r,float y,Vector3 half){
                foreach(var c in Physics.OverlapBox(Dv(a,r,y),half,Quaternion.AngleAxis(-a,Y),~0,QueryTriggerInteraction.Ignore))
                    hits.Add(c.name+" at "+a);
            }
            Check(12.03f,7.05f,P(.334f,3.92f,.816f));
            Check(6.87f,10.37f,P(5.77f,.39f,.32f));
            foreach(var b in loftBirds){
                var d=b.p-Dv(a,12.03f);
                d.y-=Clamp(d.y,3.28f,10.79f);
                closest=Min(closest,d.magnitude-b.radius-.729f);
            }
        }
        result.Add($"720 ladder and beam positions, {hits.Count} overlaps, nearest bird margin {closest:F3} m");
        result.AddRange(hits.Take(12));
        result.AddRange(toeD);
        File.WriteAllLines(RidgeOut+"/Sweep.txt",result);
    }
    void RidgeShots(Action<string,Vector3,Vector3,float> shot){
        void Eye(string title,Vector3 v,Vector3 t,float fov=72)=>shot(title,v+Y*1.62f,t,fov);
        var o=PostPt(0,0);
        Eye("01 Ridge",P(396,812.7f,2650),P(408,810,2590),62);
        Eye("02 Turn",P(401,808.15f,2600),P(426,810,2600));
        Eye("03 Open sea",P(446,806,2595),P(491,804,2566));
        Eye("04 Long approach",P(500,799,2508),o+Y*5,38);
        Eye("05 Split bridges",P(486,799,2443),o+Y*2,42);
        Eye("06 The post",P(498,805,2388),o+Y*4,56);
        Eye("07 Door",P(500,806,2365),o+Y*3,69);
        Eye("08 First look",Dv(90,13.35f),Dv(-118,8.6f,4.2f),79);
        Eye("09 Western wall",Dv(88,9.47f),Dv(197,9,3.74f),74);
        Eye("10 Sea arch",Dv(142,9.1f),Dv(195,14.5f,4.56f),71);
        Eye("11 Organ",Dv(178,13),P(-133,846,2354),79);
        Eye("12 Perch",Dv(169,13.02f),Dv(172,13.81f,1.29f),48);
        Eye("13 The ladder",Dv(262,9.33f),Dv(169,9.26f,6.01f),72);
        Eye("14 Reading room",Dv(-79,9.66f),Paper(0,0,.32f),62);
        Eye("15 Post clerk",Dv(-52,8.98f),Paper(0,0,.105f),67);
        Eye("16 The desk",Dv(-52,8.99f),Dv(127,8,1.47f),83);
        Eye("17 Grey hen",Paper(1,-1.14f,.02f)-Y*.911f,Paper(1.21f,-.13f,.177f),37);
        Eye("18 New soundings",Paper(-.82f,-.91f)-Y*.911f,Paper(-.825f,0,.036f),56);
        Eye("19 Tube and ink",Paper(.354f,-.92f)-Y*.911f,Paper(.36f,-.14f,.062f),52);
        Eye("20 Nest doors",Dv(-46,11.74f),Dv(-54,13.62f,1.66f),62);
        Eye("21 Brake walk",Dv(0,10.26f),o+Y*2.7f,76);
        Eye("22 Ring gear",PostPt(3.23f,.157f),driveD+Y*.26f,53);
        Eye("23 Hand drive",PostPt(2.56f,-1.34f),driveD+Y*.228f,56);
        Eye("24 Looking up",PostPt(4.95f,.22f),o+Y*11,85);
        Eye("25 Down stair",Dv(30,12.18f),Dv(27,17.9f,1.55f));
        Eye("26 East ramp",Dv(28,17.36f),Dv(5,17.34f,.23f),71);
        Eye("27 Below",Dv(-30,17.39f,-4),Dv(-61,17.39f,-5.28f),75);
        Eye("28 Door into shade",Dv(-90,17.4f,-8),o-Y*5.6f);
        Eye("29 Registry",Dv(-90,11.6f,-8),Dv(53,9,-5.73f));
        Eye("30 Drawer banks",Dv(-25,8.52f,-8),Dv(52,11.51f,-6.43f));
        Eye("31 Empty beds",Registry(0,-.44f,-1.57f),Registry(0,-.41f,-.43f,1.003f),47);
        Eye("32 Home shore",Registry(6,-.44f,-1.41f),Registry(6,-.41f,-.43f,1.022f),43);
        Eye("33 Over the archive",Dv(104,8.72f,-8),o+Y*2.36f);
        Eye("34 Lower window",Dv(89,13,-8),P(468,725,2610));
        Eye("35 Sorting stair",Dv(-90,10.18f),Dv(-91,17.37f,2.33f));
        Eye("36 Upper stair",Dv(-86,17.3f),Dv(-62,17.27f,4.1f));
        Eye("37 Rising",Dv(-30,17.37f,6.35f),Dv(-4,17.41f,10.7f));
        Eye("38 Summit",Dv(30,17.38f,postTop),o+Y*14);
        Eye("39 Roof lantern",Dv(57,12.4f,postTop),Dv(196,6,13.4f));
        Eye("40 Well",Dv(108,8.09f,postTop),o+Y*5.51f,85);
        Eye("41 Horizon",Dv(194,12.83f,postTop),P(-225,903,2275));
        Eye("42 High return",Dv(120,12.81f,postTop),P(460,837,2434));
        Eye("43 Under the rails",P(467,825,2399),P(405,853,2474),66);
        Eye("44 From uphill",P(455,834,2440),o+Y*2.75f,52);
        Eye("45 Upper junction",P(401,848.13f,2474),P(425,850,2474));
        Eye("49 Sounding table",Dv(-90,6.62f,-8),Dv(95,1,-6.79f),73);
        Eye("50 Tow",Dv(-87,4.611f,-8),Dv(-85,2.11f,-7),49);
        Eye("51 Under the beam",Dv(85,6.6f,-8),Dv(197,3.1f,-6.07f),64);
        Eye("52 Windbreak",Dv(135,10.67f,postTop),Dv(160,12.77f,postTop+.87f),67);
        Eye("53 A clerk sees the sea",Paper(.866f,-1.18f)-Y*.911f,Dv(142,6,1.8f),74);
        Eye("54 Sandpiper",Dv(43,8.76f,-8),Registry(6,.02f,0,1.911f),69);
        Eye("55 Pigeon",Paper(.951f,-.949f)-Y*.911f,Paper(1.235f,-.112f,.199f),28);
        Eye("56 Copper bell",Dv(-59,10.23f),Dv(137,3.91f,3.02f),72);
        shot("46 Both approaches",P(610,931,2454),P(462,795,2455),79);
        shot("47 Eaves",P(539,826,2372),o+Y*2.8f,59);
        shot("48 Above desk",PostPt(-5.26f,-.32f,6.21f),postDesk+Y*1.55f,66);
    }
 }
}
