using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void BellSurvey(){
        var rows=new List<string>();
        var edge=GameObject.Find(GaleRoot+"/Sea walk 748").GetComponent<MeshCollider>();
        int open=0,rails=0;
        foreach(float height in new[]{.49f,1.06f})for(int i=-7;i<=7;i++){
            bool blocked=edge.Raycast(new Ray(Found(12,i,height),X),out var _,5);
            if(Abs(i)<5&&!blocked)open++;if(Abs(i)>5&&blocked)rails++;
        }
        rows.Add($"Bell entrance {open}/18 open, {rails}/8 rails");
        for(int i=0;i<4;i++){
            float min=float.MaxValue;
            var origin=Found(93,StrikeZ(i),rims[i]+.15f*flare[i]+9.1f);
            var mesh=root.Find(guild[i]+" pendulum").GetComponentInChildren<MeshFilter>().sharedMesh;
            var points=mesh.vertices;
            for(int step=0;step<=52;step++){
                var turn=Quaternion.AngleAxis(.5f*step,X);
                foreach(var pt in points)min=Min(min,(turn*pt+origin).y-walkH);
            }
            var c=Casting(i);
            var body=root.Find("Bell "+guild[i]+" casting").GetComponent<MeshCollider>();
            var from=origin-Y*9.1f;
            float depth=body.Raycast(new Ray(from,Z),out var hit,5)?hit.distance:-1;
            rows.Add($"{guild[i]} hammer minimum {min:F2} m above street. Reach 1.040 m. Bronze at {depth:F3} m. Height {c.y:F1} m.");
        }
        System.IO.File.WriteAllLines(BellOut+"/Clearance.txt",rows);
    }
    void BellShots(Action<string,Vector3,Vector3,float> shot){
        void View(string title,Vector3 p,Vector3 to,float f=67)=>shot(title,p+Y*1.62f,to,f);
        void Ground(string title,float x,float z,float tx,float tz,float h,float f=67)=>View(title,Found(x,z),Found(tx,tz,h),f);
        View("01 Chorus",Found(235,-174,65),Found(72,25,23),53);
        View("02 Promenade",Found(9,-34),Found(88,8,22),68);
        Ground("03 Approach",16,0,89,4,13,68);
        Ground("04 Core",48,9,43,18,3.47f,65);
        Ground("05 Cope",53,11,54,18,3,69);
        Ground("06 Scrap",48,24,48,36,5,68);
        Ground("07 Blade",54,31,47,36,2.73f,69);
        Ground("08 Fire",55.6f,-13,43,-15,3,67);
        Ground("09 Trough",54.8f,-16.6f,52.81f,-15,.92f,59);
        Ground("10 Hoist",47,14,49,32,11,65);
        View("11 Stair",Found(28,-42,11.21f),Found(44,-66,19),75);
        View("12 Listening room",Found(34,-67,16),Found(53,-66,18),71);
        View("13 Bells",Found(51.33f,-66.24f,16),Found(91,-23,20),66);
        View("14 Table",Found(50.2f,-66.93f,16),Found(54,-64.04f,17.3f),62);
        View("15 Tern",Found(51.58f,-65.92f,16),TrialBell(0)+Y*.24f,58);
        View("16 Patterns",Found(55.37f,-66.01f,16),TrialBell(2)+Y*.211f,69);
        View("17 Mallet",Found(49.41f,-66.19f,16),Found(49.02f,-64.83f,17),60);
        View("18 Book",Found(52.1f,-73.2f,16),Found(50.3f,-74.42f,16.88f),62);
        View("19 Terrace",Found(57,-62,16),Found(94,-23,22),78);
        View("20 Overlook",Found(51,-34,30),Found(93,-36,27),75);
        View("21 Across",Found(51,-8,30),Found(103,26,20),61);
        View("22 Bridge",Found(65,-35,30),Found(93,-35,31),72);
        View("23 Under the crown",Found(93,-35-Belt(0),30),Found(93,-35,44),76);
        View("24 Rim",Found(93+Belt(0),-35,30),Found(104,37,20),68);
        View("25 Shaft",Found(51,100,30),Found(51,18,32),71);
        View("26 Last bell",Found(93+Belt(3),142,30),Found(85,89,22),67);
        Ground("27 Sounding walk",93,3,91,-35,15,76);
        Ground("28 Tern below",93,-26,94,-51,15,83);
        Ground("29 Levers",91.45f,-55.91f,90.14f,StrikeZ(0),1.2f,58);
        Ground("30 Beater",93,-65,93,-55,13,77);
        Ground("31 Underpass",93,28,93,111,13,61);
        Ground("32 Ray",93,157,93,142,21,71);
        Ground("33 Sea walk",93,79,38,93,29,71);
        Ground("34 Leaving",62,0,22,1,4,72);
        View("35 Distant",Found(52,-82,26),Found(91,28,20),66);
        View("36 Frame",Found(42,-67,16),Found(71,-54,21),77);
        View("37 Workshop",Found(56,-67,16),Found(44,-65,18),69);
        View("38 Bells at noon",Found(55.94f,-66.34f,16),Found(75,-35,25),68);
        View("39 Room",Found(44,-71,16),Found(66,-61,18),74);
        View("41 Echo",Ear(-4.6f,-.7f),Ear(0,4.83f,2.37f),69);
        View("42 Listening",Ear(2.61f,-.71f),Ear(2.93f,-4,1.58f),72);
        View("43 Looking back",Ear(4.81f,.11f),Found(91,142,26),70);
        View("44 Beyond Ray",Found(98,136,30),Ear(-2,0,31-30),67);
        View("45 Rim plate",Found(93-Belt(0),-35,30),Found(92,-35,31.57f),65);
        View("46 At the gap",Found(51.32f,-66.11f,16),Found(63,-39,21),76);
        View("47 Cradle",Found(72,0),Found(93,-35,18),70);
        View("48 Weights",Found(94,-64),Found(96,-55,16),54);
        View("49 Plate",Found(91.03f,StrikeZ(0)-1.24f),ChimeHandle(0),59);
        View("50 Coppers",Found(50,-66.53f,16),Found(59,-60,17.89f),58);
        View("40 Crown",Found(112,-82,55),Found(94,10,24),65);
    }
 }
}
