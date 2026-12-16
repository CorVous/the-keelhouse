using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void CowlSurvey(){
        var results=new List<string>();
        for(int i=0;i<3;i++){
            var body=GameObject.Find(Root+"/02  Starboard caisson wall").GetComponent<MeshCollider>();
            int clear=0,total=0,solid=0;
            for(int j=0;j<24;j++){
                foreach(float f in new[]{0f,.5f,.96f,1.37f}){
                    var src=ScoopHub(i)+DialDir(PI*j/12)*radii[i]*f+X*10;
                    bool hit=body.Raycast(new Ray(src,-X),out var where,365);
                    if(f<=1){total++;if(!hit)clear++;}
                    else if(hit)solid++;
                }
            }
            results.Add($"Bore {i}: clear {clear}/{total}, surrounding wall {solid}/24");
        }
        var mf=bowl.GetComponentInChildren<MeshFilter>();
        float clearance=float.MaxValue,street=float.MaxValue;
        for(int k=0;k<=44;k+=2){
            var rot=Quaternion.AngleAxis(-22+k,X);
            foreach(var vertex in mf.sharedMesh.vertices){
                var p=rot*vertex;
                if(p.x<76){
                    var edge=Max(0,Abs(p.z)-2.37f);
                    var rise=Max(0,Abs(p.y+3.83f)-3.85f);
                    clearance=Min(clearance,Sqrt(edge*edge+rise*rise));
                }
                var q=ScoopHub(0)+p;
                street=Min(street,Shore(q.z,-15).x-q.x);
            }
        }
        results.Add($"23 poses, shell vertex separation from truss box {clearance:F2} m and promenade {street:F2} m");
        File.WriteAllLines(DraftOut+"/Clearance.txt",results);
    }
    void CowlShots(Action<string,Vector3,Vector3,float> shot){
        void Look(string label,Vector3 eye,Vector3 to,float f=68)=>shot(label,eye+Y*1.62f,to,f);
        Look("01 Sea air",Air(431,-115,92),Air(140,67,27),56);
        Look("02 Gale",Shore(-1300,-12),Air(202,48,46),72);
        Look("03 First sight",Air(220,10),Air(190,54,37),72);
        Look("04 Three",Air(321,-220,52),Air(205,34,42),57);
        Look("05 Approach",Air(220,44,7.39f),Air(168,44,40),75);
        Look("06 Turning floor",Air(175,61,deckH),Air(171,46,28),66);
        Look("07 Wheel",Air(179.6f,45.8f,deckH),Crank,69);
        Look("08 Dust",Air(180.9f,44.09f,deckH),Air(182.8f,45,26.49f),68);
        Look("09 Braces",Air(175,35,deckH),ScoopHub(0)+Y*2,77);
        Look("10 Passage",Air(148.5f,20,42),Air(148.5f,43,42),64);
        Look("11 East",Air(148.5f,49,42),Air(201,49,48),71);
        Look("12 Beam",Air(203,49,42),Air(247,49,45),73);
        Look("13 Lip",Air(243,49,42),Air(175,49,50),79);
        Look("14 Throat",Air(98,49,42),Air(34,49,43),75);
        Look("15 Out",Air(-122,49,42),Air(-202,49,41),69);
        Look("16 Spine",Air(-196,55,42),Air(-193,125,44),67);
        Look("17 North",Air(219,160,42),Air(253,161,57),76);
        Look("18 South",Air(202,-68,42),Air(235,-67,52),74);
        Look("19 Salt bridge",Air(148.5f,4,42),Air(175,34,50),73);
        Look("20 Land",Air(-243,-130,50),Air(-114,57,36),63);
        Look("21 Horizon",Air(242,49,42),Air(268,39,39),74);
        Look("22 Northward",Shore(-1188,-10),Air(205,49,43),64);
        Look("23 Stair",Air(218,78,15.83f),Air(182,63,34),76);
        Look("25 Desk",Air(163.1f,59.57f,deckH),Air(163.4f,60.86f,deckH+1.46f),68);
        Look("26 Sluice",Air(165.49f,55.13f,deckH),Air(162.25f,57.4f,deckH+2),67);
        Look("27 Wind Library",Loggia(17.9f,0),Loggia(0,0,2.67f),67);
        Look("28 Inside",Loggia(6.57f,-.11f),Loggia(-1,1.15f,1.66f),69);
        Look("29 Three records",Loggia(.42f,.21f),Loggia(-.27f,2.21f,1.5f),67);
        Look("30 Ink",Loggia(-.24f,1.073f),Loggia(0,2.23f,1.45f),62);
        Look("31 Chart",Loggia(1.62f,-2.42f),Loggia(-1.81f,-2.37f,.93f),65);
        Look("32 Edge",Loggia(-5.24f,-7.34f),Loggia(-167,-55,-6),64);
        Look("33 Library",Air(-249,41,54),Loggia(0,0,1.5f),45);
        Look("34 Stair",Air(220,28,3.02f),Air(169,53,38),64);
        Look("35 Spray",Air(164,57,deckH),Air(162.33f,57.35f,deckH+1.36f),69);
        Look("36 Threshold",Air(168,62,deckH),Air(165.37f,55.51f,deckH+1.4f),69);
        Look("37 Sea ward",Shore(-1398,8,1),Air(212,59,52),70);
        Look("38 Rim",Air(231,49,insideH),Air(240,84,56),73);
        Look("39 Daylight",Air(-196,-50,42),Loggia(1,1,2.3f),55);
        Look("40 On watch",Air(181,40.14f,deckH),Air(177,47,deckH+2),69);
        Look("41 Sight",Air(244.38f,49,42),Air(246,49,43.6f),64);
        Look("42 Witness",Air(220.15f,-67.12f,42),Air(222.5f,-68,43.46f),57);
        Look("43 Harp",Air(251,158.93f,42),Air(255,160,43.88f),57);
        Look("24 Control",Air(179.66f,50.6f,deckH),Air(176,45.76f,25.94f),66);
    }
 }
}
