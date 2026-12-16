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
    void StageAudit(){
        var log=new List<string>();
        var seats=root.GetComponentsInChildren<VRC.SDK3.Components.VRCStation>();
        int open=0,sight=0;
        var sheet=root.Find("Lantern Kite silk").GetComponent<MeshCollider>();
        foreach(var seat in seats){
            var p=seat.stationExitPlayerLocation.position;
            bool exit=Physics.Raycast(p+Y*.13f,-Y,out var ground,.38f,~0,QueryTriggerInteraction.Ignore)
                &&!Physics.CheckCapsule(p+Y*.374f,p+Y*1.494f,.321f,~0,QueryTriggerInteraction.Ignore);
            var eye=seat.stationEnterPlayerLocation.position+Y*.86f;
            int clear=0;
            for(int i=-1;i<=1;i++){
                var d=LC(i*2.16f,0,1.73f)-eye;
                if(Physics.Raycast(eye,d.normalized,out var hit,d.magnitude+.03f,~0,QueryTriggerInteraction.Ignore)&&hit.collider==sheet)clear++;
            }
            if(exit)open++;if(clear==3)sight++;
            log.Add($"{seat.name} | {eye:F3} | {p:F3} | clear exit {exit}, visible {clear}/3");
        }
        log.Add($"Stations {seats.Length}. Exits {open}. Unobstructed seats {sight}.");
        File.WriteAllLines(LanternOut+"/Seats.txt",log);
    }
    void LanternShots(Action<string,Vector3,Vector3,float> shot){
        void V(string name,float x,float z,float y,float a,float b,float h,float fov=68)=>shot(name,LC(x,z,y),LC(a,b,h),fov);
        V("01 Crown road",-22.52f,17.88f,14.83f,-16.19f,18.38f,15.22f,64);
        V("02 Descent",-10,31,11.96f,7,12,0,70);
        V("03 Balcony",16,31,6.02f,0,4,1,58);
        V("04 Overhang",18,12,2.66f,0,1,1.83f,62);
        V("05 Back row",7.56f,10.69f,1.62f,.23f,1.19f,1.31f,62);
        V("06 Open seats",0,10.9f,1.62f,0,1,1.49f,58);
        V("07 Aisle",0,7.43f,1.62f,0,0,1.81f,54);
        V("08 The Long Fish",0,5.62f,1.62f,0,0,1.78f,51);
        V("09 From the rail",5.4f,6.26f,1.71f,-.14f,0,1.61f,64);
        V("10 Front row",-2.39f,3.76f,1.34f,.23f,0,1.65f,64);
        V("11 Fretwork",.24f,2.57f,1.62f,.24f,0,1.88f,43);
        V("12 Lark",2.24f,1.75f,1.62f,2.19f,0,1.68f,47);
        V("13 Tree",-.22f,1.16f,1.62f,-.22f,0,2.21f,45);
        V("14 Call",-4.89f,3.21f,1.62f,-4.81f,2.29f,.92f,54);
        V("15 Storm kites",-7.57f,1.46f,1.62f,-6.28f,-.79f,1.83f,64);
        V("16 Bent bow",-7.54f,2.47f,1.62f,-4.68f,-.49f,2.52f,76);
        V("17 Wings",-6.3f,-3.36f,1.62f,-.6f,-1.33f,1.45f,66);
        V("18 Backstage",-.72f,-3.56f,1.62f,0,-.72f,1.77f,74);
        V("19 Rivets",.09f,-2.26f,1.62f,-.36f,-.72f,1.85f,44);
        V("20 Lamp",1.77f,-3.27f,1.62f,0,-4.65f,1.62f,58);
        V("21 Drawer",-2,-5.62f,1.62f,-4.61f,-6.47f,1.53f,57);
        V("22 Offcut",1.64f,-5.49f,1.62f,1.54f,-6.48f,1.77f,57);
        V("23 Left behind",7.56f,-6.18f,1.62f,8.39f,-6.79f,1.24f,49);
        V("24 Behind the shelf",-5.88f,-7.83f,1.62f,-.19f,-7.12f,1.47f,69);
        V("25 Two cups",8.45f,-2.26f,1.62f,9.4f,-3.57f,1.24f,50);
        V("26 The drop",9.19f,1,1.62f,34,0,-27,75);
        V("27 Between shows",7.65f,1.54f,1.62f,0,6.7f,1.2f,59);
        V("28 Glaze",.05f,6.02f,1.62f,2.89f,6.06f,.61f,58);
        V("29 Shelter",-8.49f,8.2f,1.62f,1,5,.94f,65);
        V("30 Players door",-15.9f,-7,2.91f,-5,-4,1.87f,54);
        V("31 Fan",47,-34,-17,-9,1,-4,49);
        V("32 Truss",51,45,-28,-8,8,-6,52);
        V("33 From above",21,26,49,-4,8,0,52);
        V("34 Small theatre",137,66,29,-11,2,5,54);
        V("35 Interval",-3.56f,9.48f,1.95f,1.27f,1.47f,1.85f,63);
        V("36 Ticket",-.2f,3.09f,1.62f,-3.6f,.29f,1.77f,64);
        V("43 You are here",-.21f,-8.28f,1.62f,-.083f,-7.17f,1.67f,57);
        V("44 Model coast",2.38f,-8.51f,1.62f,-2.7f,-6.91f,1.54f,71);
        V("45 View from the aisle",1.33f,9.74f,1.62f,.4f,0,1.53f,57);
        V("46 From the platform",-35,1,24.65f,0,3,0,52);
        shot("47 Tread",LCroad(85,7.79f)+Y*1.62f,LCroad(90,6.54f),64);
        V("48 Profiles",-.68f,-8.42f,1.62f,1.84f,-6.95f,1.4f,85);
        var g=GameObject.Find("/The Long Fish/Shadow engine").transform;
        var links=g.Cast<Transform>().ToArray();
        var rest=links.Select(t=>(t.localPosition,t.localRotation,t.localScale)).ToArray();
        try{
            for(int j=0;j<3;j++){
                float a=(j+1)*PI*.5f;
                var p=P(1.396f+.37f*Sin(a),1.68f+.106f*Sin(a*3),-.72f);
                g.Find("Lark in tow").localPosition=p;
                for(int i=0;i<7;i++){
                    var t=g.Find("Reef link "+i);var rod=g.Find("Slide "+i);
                    t.localPosition=p;t.localRotation=Quaternion.AngleAxis((11+i*1.37f)*Sin(a*3-i*.9f),Z);
                    rod.localPosition=P(p.x,.164f,-.658f);rod.localScale=P(1,p.y-.164f,1);
                    p-=t.localRotation*X*.49f;
                }
                V((37+j)+" Tide",0,5.62f,1.62f,0,0,1.78f,51);
                V((40+j)+" Mechanism",-.72f,-3.56f,1.62f,0,-.72f,1.77f,74);
            }
        }finally{for(int i=0;i<links.Length;i++){links[i].localPosition=rest[i].Item1;links[i].localRotation=rest[i].Item2;links[i].localScale=rest[i].Item3;}}
    }
 }
}
