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
    void PansSurvey(){
        var eye=BelowGlass+Y*1.62f;
        var panel=root.Find("Pans Mother liquor").GetComponent<MeshCollider>();
        var vat=root.Find("Pans Enamel bath").GetComponent<MeshCollider>();
        var report=new List<string>(pileLog);
        bool pane=panel.Raycast(new Ray(eye,Z),out var window,2.1f);
        bool floor=vat.Raycast(new Ray(BathCentre+Y,-Y),out var bottom,3);
        report.Add($"Inspection pane {pane} {window.point:F3}. Basin {floor} {bottom.point:F3}.");
        var head=SB(3.1f,1.75f,3.49f);
        float gap=10;
        foreach(var part in root.Find("Salt chair").GetComponentsInChildren<MeshFilter>()){
            var mesh=part.sharedMesh;
            foreach(var v in mesh.vertices){
                var pt=part.transform.TransformPoint(v)-BathCentre;
                gap=Min(gap,1.09f-Abs(pt.x),1.12f-Abs(pt.z),pt.y-1.29f+1.492f);
            }
        }
        report.Add($"Minimum tank clearance {gap:F3} m. Full fall {(head.y-(BathCentre.y+2.5f-1.29f)):F3} m.");
        File.WriteAllLines(PansOut+"/Survey.txt",report);
    }
    void PansShots(Action<string,Vector3,Vector3,float> shot){
        void V(string name,float x,float z,float y,float a,float b,float h,float fov=68)=>shot(name,SB(x,z,y),SB(a,b,h),fov);
        V("01 Crown",-135,110,71,3,47,5,55);
        V("02 Sluice",-45,66,12.63f,0,58,3);
        V("03 Middle",0,62,1.62f,0,0,3,55);
        V("04 Flowers",0,31,1.62f,-11,14,.57f);
        V("05 The salt house",0,17,1.62f,-.3f,0,2.6f,56);
        V("06 Copper",6.7f,7,1.62f,.4f,2,2);
        V("07 Receiving",.06f,5.18f,1.62f,1.66f,1.24f,1.42f);
        V("08 Tackle",.41f,-.28f,1.62f,2.27f,2.35f,1.68f,67);
        V("09 The Spare Room",.69f,-1.19f,1.62f,2.17f,1.97f,1.4f,59);
        V("10 Cane",1.93f,-.27f,1.62f,3.1f,1.75f,1.02f,42);
        V("11 Fingers",1.28f,.64f,1.5f,1.28f,1.75f,1.11f,43);
        V("12 Below the line",2.79f,-.19f,1.04f,3.13f,1.75f,.8f,35);
        V("13 Name tags",2.36f,-3.08f,1.61f,2.07f,-4.33f,1.27f,53);
        V("14 Two shoes",4.27f,3.35f,1.58f,5.22f,1.66f,1.8f,37);
        V("15 Hats off",-.16f,.58f,1.62f,-4.77f,2.13f,1.45f);
        V("16 Night shift",-3.72f,-1.24f,1.61f,-5.03f,-3.68f,1.12f);
        V("17 Nursery",-2.01f,-3.66f,1.62f,-5.53f,-3.91f,1.44f);
        V("18 Back door",-1,-3,1.62f,-1,-9,1.49f);
        V("19 After hours",-1,-12.72f,1.62f,11,-12.72f,-2.42f);
        V("20 Landing",12.52f,-12.72f,-1.21f,6,-4,-.16f);
        V("21 Drip gallery",7.19f,-3.63f,-1.21f,3.29f,.12f,-1.23f);
        V("22 Glass",3.1f,-1.14f,-1.21f,3.1f,1.26f,-.67f);
        V("23 Outfall",2.31f,-2.89f,-1.21f,9,-8,-3.1f);
        V("24 Last light",7.61f,-6.57f,1.62f,33,-4,-1);
        V("25 Under the sail",52.9f,18,-7.65f,53,43,2);
        V("26 Lower",53,46,-9.38f,53,68,-6);
        V("27 Compass",53,77.54f,-9.38f,53,79,-10.08f);
        V("28 On the turn",40,-1.28f,-3,0,2,1,52);
        V("29 Foundations",54,-62,-29,1,1,-12,48);
        V("30 Brackets",9,-66,9,8,19,-7,55);
        V("31 Roof",23,30,33,12,3,1,54);
        V("32 Salt run",79,-3,22,20,49,-1,54);
        V("33 Rushes",1.82f,3.88f,1.62f,3.11f,1.66f,1,46);
        V("34 Brine",3.69f,-.31f,1.62f,3.1f,1.8f,.74f,56);
        V("35 Seaward",-.56f,-.29f,1.62f,1.64f,2.7f,1.53f,62);
        V("36 Bearing",1.76f,.11f,1.62f,2.29f,1.76f,3.24f,56);
        V("41 Rakes",-2.84f,6.83f,1.62f,-4.78f,4.31f,1.437f,66);
        V("42 Bridge door",3.76f,-3.78f,1.62f,7,-4,1.42f,67);
        V("43 Archive",.89f,-1.2f,1.62f,2.21f,1.69f,1.78f,72);
        V("44 Cotton",3.83f,-3.19f,1.62f,4.23f,1.54f,1.67f,58);
        // Pose the actual assembly for the inspection view and restore all transforms before returning to edit mode.
        var g=GameObject.Find("/The Spare Room").transform;
        var sling=g.Find("Salt chair");var cable=g.Find("Fall");var crank=g.Find("Crab");
        var high=sling.localPosition;var scale=cable.localScale;var spin=crank.localRotation;
        try{
            sling.localPosition=high-Y*1.29f;cable.localScale=P(1,2.28f,1);
            crank.localRotation=Quaternion.AngleAxis(1.29f*Rad2Deg/.167f,Z);
            V("37 Soak",.69f,-1.19f,1.62f,2.17f,1.97f,1.4f,59);
            V("38 Waterline",3.1f,-1.14f,-1.21f,3.1f,1.26f,-.67f);
            V("39 Through glass",3.16f,-.28f,-.96f,3.09f,1.78f,-.59f,50);
            V("40 Submerged",3.51f,-.15f,1.56f,3.09f,1.78f,-.17f,57);
        }finally{sling.localPosition=high;cable.localScale=scale;crank.localRotation=spin;}
    }
 }
}
