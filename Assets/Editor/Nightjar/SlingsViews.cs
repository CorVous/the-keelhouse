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
    void LoftAudit(){
        var proof=new List<string>();
        var iron=GameObject.Find(Root+"/"+Slung).GetComponent<MeshFilter>();
        proof.Add($"Retained {iron.sharedMesh.triangles.Length/3} triangles");
        foreach(bool east in new[]{false,true}){
            var hull=root.Find(east?"Slings Seed case":"Slings Mending shell").GetComponent<MeshCollider>();
            proof.Add(StoneEdges(hull.sharedMesh));
            foreach(var hole in east?smallM:largeM){
                var p=Nacre(east,hole.t,hole.a,.41f);
                var v=Nacre(east,hole.t,hole.a,1.23f)-p;
                proof.Add(hole.name+" "+(hull.Raycast(new Ray(p,v.normalized),out var hit,v.magnitude)?"closed":"open"));
            }
        }
        proof.AddRange(bearingM);
        File.WriteAllLines(SlingsOut+"/Shells.txt",proof);
    }
    void SlingsShots(Action<string,Vector3,Vector3,float> shot){
        void Eye(string title,Vector3 foot,Vector3 at,float angle=68)=>shot(title,foot+Y*1.62f,at,angle);
        Eye("01 Off the incline",InclineM(-1526,4.5f),InclineM(-1510)+X*25+Y*3);
        Eye("02 Lower entrance",InclineM(-1510,4.6f),Loom(-12,0,1.8f),61);
        Eye("03 Sill",P(343,148,-1510),Loom(0,0,2));
        Eye("04 Through stone",P(384,151,-1510),Loom(0,0,2));
        Eye("05 Pattern floor",Loom(-11,0),Loom(1,1,1.6f));
        Eye("06 Both scales",Loom(1,1.91f),RackM(1,0,6),73);
        Eye("07 Pricking",Loom(.83f,2.37f),Loom(.51f,3.46f,1),53);
        Eye("08 Lofting",Loom(7,-6),RackM(-2,0,2),64);
        Eye("09 Across the floor",Loom(6,-1),RackM(-3,0,9),59);
        Eye("10 Lower gallery",Loom(-7,9.3f),RackM(-3,0,4));
        Eye("11 The first pair",RackM(3,-14),RackM(-3.5f,-12,4.2f),82);
        Eye("12 Draw wheel",RackM(1.22f,-10.4f),crankM,58);
        Eye("13 Six weights",RackM(4.4f,-14.4f),RackM(-3,-4,4),69);
        Eye("14 Fracture",RackM(5,0),PinM(5,0),85);
        Eye("15 Strand",RackM(2,1),PinM(1,0),71);
        Eye("16 From underneath",RackM(-2,-5.71f),PinM(9,0),74);
        Eye("17 Upper turn",RackM(3,9),P(450,158,-1473));
        Eye("18 Pin rail",P(446,157.3f,-1474),PinM(3,0),75);
        Eye("19 Full seam",P(456,159.1f,-1470),PinM(5,0),76);
        Eye("20 Upper eye",LookM(6,-6),LookM(-9,2,2));
        Eye("21 Half turn",LookM(-4,-4),RackM(-3,0,2));
        Eye("22 The way out",LookM(-9,0),InclineM(-1450));
        Eye("23 Back to the works",InclineM(-1450,5),LookM(0,0,2));
        Eye("24 Tail",Loom(3,-9),P(451,149,-1561));
        Eye("25 After curve",P(439,137,-1592),P(450,138,-1640));
        Eye("26 Far awning",P(456,141,-1657),P(456,143,-1662));
        Eye("27 Under the hem",P(458,141,-1665),P(446,97,-1765));
        Eye("28 Toward light",LookM(0,6),P(460,145,-1364));
        Eye("29 Tow port",P(438,150,-1385),P(481,134,-1316));
        Eye("30 First lip",P(491,128,-1316),P(611,128,-1063),53);
        Eye("31 Span",P(543,118,-1216),P(621,122,-1061),57);
        Eye("32 Backstay",P(615,114,-1103),P(491,143,-1316),62);
        Eye("33 Second lip",P(621,115,-1061),NurseryM(0,0,3));
        Eye("34 Green air",P(613,108,-999),NurseryM(0,0,3),55);
        Eye("35 In the nursery",NurseryM(0,-15),NurseryM(0,0,5),83);
        Eye("36 Hanging garden",NurseryM(-12,-12),NurseryM(2,0,6),78);
        Eye("37 Samples",NurseryM(-10,-5),NurseryM(-8,-5,1),58);
        Eye("38 Root window",NurseryM(0,-9.6f),P(629,80,-950),78);
        Eye("39 Training trees",NurseryM(12,0),NurseryM(15,4,3));
        Eye("40 At the rail",NurseryM(7.74f,1),NurseryM(-3,-2,4),87);
        Eye("41 Canopy",NurseryM(0,9.61f),P(628,150,-949),89);
        Eye("42 North path",NurseryM(0,15),P(647,109,-904));
        Eye("43 Forelight",P(647,112,-866),P(640,113,-831));
        Eye("44 East head",P(640,112,-832),P(682,103,-837));
        Eye("45 East descent",P(715,94,-864),P(750,71,-934));
        Eye("46 Foot",P(879,20,-960),P(836,37,-972));
        Eye("51 Between pots",NurseryM(13,-12.5f),P(659,103,-964));
        Eye("52 Behind the beds",P(654,99.31f,-950.7f),P(634,96,-951),62);
        Eye("53 Drip ledge",P(633.31f,95.15f,-952.39f),P(630,96,-950),67);
        Eye("54 Low pool",P(631.83f,95.15f,-950.72f),P(629,64,-951),52);
        Eye("55 Sounding line",P(630.21f,95.15f,-951.61f),P(621,72,-946),55);
        shot("47 Two cradles",P(163,362,-1208),P(560,133,-1240),69);
        shot("48 Menders section",P(507,182,-1498),RackM(-8,4,9),61);
        shot("49 Between",P(653,173,-1230),P(532,122,-1190),81);
        shot("50 Root section",P(613,108,-964),NurseryM(2,0,4),64);
    }
 }
}
