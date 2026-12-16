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
    static void CrustViews(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,Shot=>{
            Shot("01 Sea",P(5910,3030,-5690),P(535,287,-440),29);
            Shot("02 Organ",P(-5110,2480,4700),P(321,398,287),38);
            Shot("03 Gate",P(790,86,-4820),P(517,306,-1510),37);
            Shot("04 Basin",P(-4,66,-348),P(333,138,311),69);
            Shot("05 Orchard",P(87,1.72f,45),P(412,157,557),77);
            Shot("06 Slings",P(490,281.65f,-2032),P(490,151,-1440),63);
            Shot("07 Spring",P(600,47,101),P(1270,162,571),71);
            Shot("08 Flood",P(205,150,2165),P(-327,366,1570),74);
            Shot("09 Roof",P(451,994.65f,1480),P(-352,1010,1771),65);
            Shot("11 Spine",P(80,1980,-3840),P(500,311,310),60);
            Shot("12 Quay",P(9,1.64f,33),P(82,79,-256),76);
            Shot("14 Ridge",P(1031,1580,3001),P(-264,663,1310),74);
            Shot("15 Chamber",P(622,315,-1955),P(426,149,-1353),66);
            Shot("16 Scale",P(-261,269,-410),P(195,75,155),70);
            Shot("18 Profile",P(-6940,1370,58),P(530,483,-177),34);
            Shot("19 Channel",P(530,76,-2260),P(506,165,-1179),73);
            Shot("20 Canopy",P(135,15,162),P(33,181,633),80);
            Shot("21 Watch",P(0,1.65f,13),P(163,101,324),78);
            Shot("22 Slip",P(40,21,-65),P(38,23,78),63);
            Shot("23 Under the eye",P(280,160,-146),P(320,659,178),79);
            Shot("24 Swimming foot",P(-80,13,-449),P(-205,114,-691),68);
            Shot("25 At the shoulder",P(327,340,-1158),P(223,561,-1363),65);
            Shot("26 Intake",P(899,188,1767),P(1142,355,2256),68);
            Shot("27 Pier from the road",P(199,27,-785),P(-286,143,-671),67);
            Shot("28 Approach",SW(21,-16,-2.8f),SW(2,6,7.61f),74);
        });
    }
    void CastHouse(){
        var old=GameObject.Find("/"+CrustRoot);
        if(!old)CrustViews(CrustOut+"/Before");
        if(old)Object.DestroyImmediate(old);
        var prior=root;root=new GameObject(CrustRoot).transform;
        VaultWeb();BearingSkin();HeadRelief();ForestCrowns();
        var log=new List<string>();int tris=0;
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            int n=ReachCount(f.sharedMesh);tris+=n;log.Add(f.name+" | "+n);
        }
        log.Add(log.Count+" meshes, "+tris+" triangles");File.WriteAllLines(CrustOut+"/Meshes.txt",log);
        root=prior;
    }
 }
}
