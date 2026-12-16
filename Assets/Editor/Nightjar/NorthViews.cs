using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void NorthSurvey(){
        var log=new List<string>();
        var road=GameObject.Find(GaleRoot+"/Sea walk 839").GetComponent<MeshCollider>();
        int open=0,posts=0;
        foreach(float h in new[]{.49f,1.06f})for(int j=-5;j<=5;j++){
            bool hit=road.Raycast(new Ray(Wr(12,j,walkH+h),X),out var _,5);
            if(Abs(j)<3&&!hit)open++;if(Abs(j)>3&&hit)posts++;
        }
        log.Add($"Opening {open}/10, rail {posts}/8");
        var pane=root.Find("North Pressure panes").GetComponent<MeshCollider>();
        int count=0;
        for(int z=-31;z<36;z+=2){
            float x=.5f*(CoveX(z-1)+CoveX(z+1));
            foreach(float y in new[]{-4.18f,-.608f,1.01f})if(pane.Raycast(new Ray(Wr(x-3,z,y),X),out var hit,5)&&Abs(hit.distance-3)<.007f)count++;
        }
        log.Add($"Sill, surface and crown {count}/102");
        // Sweep the bucket vertices through both turnarounds. Bearings are on the outboard extensions of the shafts.
        var vertices=root.Find("Rake 00").GetComponent<MeshFilter>().sharedMesh.vertices;
        var axis=(RakeHead-RakeFoot).normalized;
        float extent=0,inside=100,clear=100,maxGap=0,maxTravel=0;
        for(int j=0;j<720;j++){
            float turn=j/720f;
            SlatPose(turn,out var a,out var q);
            SlatPose(turn+1f/rakeCount,out var b,out var u);
            maxTravel=Max(maxTravel,(b-a).magnitude);
            maxGap=Max(maxGap,(a+q*Y*.97f-b+u*Y*.97f).magnitude);
            foreach(var pt in vertices){
                var v=a+q*pt;
                extent=Max(extent,Abs(v.x-RakeFoot.x));
                if(v.z<2846-45)clear=Min(clear,22-.65f-v.y);
                var d=v-RakeFoot;
                inside=Min(inside,(d-axis*Clamp(Vector3.Dot(d,axis),0,(RakeHead-RakeFoot).magnitude)-X*d.x).magnitude);
            }
        }
        log.Add($"720 poses. Half width {extent:F3}, underside gap {clear:F3}, minimum radius {inside:F3}, max pitch {maxTravel:F3}, link joint gap {maxGap:F3}.");
        System.IO.File.WriteAllLines(NorthOut+"/Clearance.txt",log);
    }
    void NorthShots(Action<string,Vector3,Vector3,float> shot){
        void V(string name,Vector3 p,Vector3 target,float f=69)=>shot(name,p+Y*1.62f,target,f);
        V("01 Outside",Wr(236,-164,96),Wr(104,0,14),53);
        V("02 Approach",Wr(9,0,68.5f),Wr(70,-5,58));
        V("03 Helix",Wr(50.77f,-32,57.93f),Wr(109,-39,19));
        V("04 Drive",Wr(116,-69.06f,32.08f),Wr(87,-48,18));
        V("05 End",Wr(98,-51,22),Wr(86,-51,22.64f));
        V("06 Crest",Wr(112,-45.41f,22),Wr(111,-23,2),78);
        V("07 Sweep",Wr(147.33f,10,11.8f),Wr(129,-11,-1));
        V("08 Loft",Wr(132,47,6),Wr(95,48,8));
        V("09 Drying",Wr(110,47,6),Wr(107,44,8.54f));
        V("10 Turn",Wr(118,70,6),Wr(84,49,2));
        V("11 Last ramp",Wr(84,43,2.8f),Wr(84,-4,-2));
        V("12 Waterline",Wr(84,21,-1.62f),Wr(112,-9,-2.33f),77);
        V("13 Floor",Wr(84,3),Wr(101,-12,-1));
        V("14 Rake",Wr(101,2),Wr(109,-25,4),76);
        V("15 Cove",Wr(103,6),Wr(112,-8,-2),78);
        V("16 Glass",Wr(99,-1.42f),Wr(99,-3.32f,-3.82f),61);
        V("17 Sorting",Wr(98.48f,-1.52f),Wr(100.3f,-5,-3.23f),69);
        V("18 Colour",Wr(100.42f,-2.57f),Wr(99,-3.25f,-3.81f),57);
        V("19 Stalls",Wr(100,-7),Wr(94,-15,-2));
        V("20 Rushes",Wr(99.34f,-11),Wr(97,-13,-3.78f),65);
        V("21 Shed",Wr(92,-8),Wr(85,-18,-2.28f),76);
        V("22 Straw",Wr(84,-13),Wr(82,-14,-4),68);
        V("23 Baskets",Wr(90,-15),Wr(93,-15,-3.71f));
        V("24 Return",Wr(90,-21),Wr(107,-9,-1));
        V("25 Lever",Wr(102,-25.64f),ScreenControl,65);
        V("26 Below",Wr(105,-27),Wr(109,-43,9),80);
        V("27 Bank",Wr(117,-28),Wr(106,0,-1),82);
        V("28 Out",Wr(105,-1),Wr(113,3,-3.21f));
        V("29 Forest",Wr(106,7),Wr(111,12,-2));
        V("30 Landward",Wr(105,3),Wr(87,-14,1));
        V("31 Sill",Wr(109,-20.47f,-5.47f),Wr(109,-18.7f,-4.41f));
        V("32 Sea",Wr(111,-30),Wr(109,-39,-2));
        V("33 High",Wr(99,-69.38f,36.32f),Wr(118,-15,1));
        V("34 Steps",Wr(132,-69.34f,28),Wr(149,27,8));
        V("35 Bundles",Wr(100,47,6),Wr(95,50.88f,8.69f),54);
        V("36 Lane",Wr(101,-4),Wr(98,-22,1),79);
        V("37 Lip",Wr(104,4),Wr(112,-23,-1),75);
        V("38 Low",Wr(99,-1.91f,-5.52f),Wr(99,-3.38f,-3.83f),57);
        V("39 Intake",Wr(105,-12),Wr(111,-37,3),64);
        V("40 Back",Wr(74,-28),Wr(95,12,1));
        V("43 Wheel",Wr(90,-51,22),Wr(85.5f,-49,22.2f),71);
        V("44 Comb",Wr(108,-29),Wr(109,-42,9),57);
        V("45 Spray",Wr(103,-8),Wr(111,-34,6),69);
        V("46 Glass by the sea",Wr(99,-1.85f,-5.3f),Wr(100.17f,-4.96f,-3.33f),74);
        V("47 Lift",Wr(113,-53,22),Wr(88,-49,23),61);
        V("48 Eaves",Wr(99.81f,-18),Wr(94,-12,1),71);
        V("49 Gauge",Wr(116.3f,-53.54f,22),Wr(117,-54.2f,23.37f),68);
        V("50 Glass room",Wr(96,-1),Wr(104,-10,-2.69f),70);
        V("51 Shore",Wr(105,1,-4.98f),Wr(114,10,-2.86f),73);
        V("52 Dryer",Wr(144,47,6),Wr(96,47,7.78f),65);
        V("53 Drain",Wr(150,33,7.89f),Wr(109,22,-1),67);
        V("54 Pennant",Wr(123,-52,22),Wr(111,-47,24),70);
        V("55 Weighing",Wr(98.37f,-1.94f,-5.18f),Wr(99.82f,-4.96f,-3.35f),74);
        V("56 West sill",Wr(75.13f,-16.38f,-5.33f),Wr(76.46f,-16.97f,-3.94f),63);
        V("57 Small roof",Wr(75.47f,-17.67f,-5.56f),Wr(76.48f,-17.09f,-3.91f),68);
        V("58 Scale",Wr(100.49f,-4.72f),Wr(99,-4.3f,-3.72f),69);
        V("59 Home",Wr(76.08f,-19.14f,-5.44f),Wr(76.46f,-17,-3.99f),52);
        V("60 Rinse",Wr(100.32f,-1.52f,-5.41f),Wr(100.16f,-5.54f,-3.17f),76);
        V("41 Seaward",Wr(126,36,49),Wr(93,0,-4));
        V("42 Window",Wr(100,-6),Wr(109,-28,-.47f),72);
    }
 }
}
