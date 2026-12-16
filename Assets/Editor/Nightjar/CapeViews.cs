using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void CapeSurvey(){
        var log=new List<string>();
        var gauge=GameObject.Find(GaleRoot+"/Around the horns frames").GetComponent<MeshCollider>();
        int clear=0,hit=0;
        for(int i=-6;i<=6;i++)foreach(float h in new[]{.49f,1.06f}){
            float x=.75f*i;
            bool found=gauge.Raycast(new Ray(Horn(x)+Y*h,-Z),out var _,6);
            if(Abs(i)<=4&&!found)clear++;if(Abs(i)>4&&found)hit++;
        }
        log.Add($"Head gate {clear}/18 open, {hit}/8 rail hits");
        foreach(float d in new[]{22,94,197,241,260})log.Add($"Chainage {d} m. Deck {Slip(0,d).y:F2} m, rollers {Slip(0,d,-2.26f).y:F2} m.");
        System.IO.File.WriteAllLines(CapeOut+"/Clearance.txt",log);
    }
    void CapeShots(Action<string,Vector3,Vector3,float> shot){
        void Look(string title,Vector3 p,Vector3 target,float a=67)=>shot(title,p+Y*1.62f,target,a);
        Look("01 Reach",CP(-85,103,29),CP(0,63,-8),55);
        Look("02 Horns",Horn(51),CP(0,20,5),57);
        Look("03 Turn",Horn(0),CP(0,17,3),76);
        Look("04 Cape",CP(3.85f,14.43f),CP(0,30,1.16f),71);
        Look("05 Crank",CP(-6.21f,18.99f),CP(-8.32f,19.04f,1.58f),70);
        Look("06 Hoist",CP(-5.47f,16.35f),CP(-8,20,4),78);
        Look("07 Rescue",CP(6.68f,20.81f),Slip(0,43,1),58);
        Look("08 Above",CP(0,24,19),Slip(0,59),66);
        Look("09 Side",Slip(5.56f,31),Slip(0,40,.31f),65);
        Look("10 Board",Slip(5.54f,38.5f),Slip(-1,38.5f,.8f),70);
        Look("11 Cormorant",Slip(0,33.63f),Slip(0,46,.64f),67);
        Look("12 Needle",Slip(0,49.63f),Slip(0,50.85f,1.3f),59);
        Look("13 Astern",Slip(0,49.65f),Slip(0,34,.89f),73);
        Look("14 Cradle",Slip(-5.5f,54),Slip(0,43,-.57f),63);
        Look("15 Rail",Slip(5.52f,63),Slip(15,81,-1),62);
        Look("16 Descent",Slip(9.61f,73,-3.64f),Bilge(9.61f,96),69);
        Look("17 Beams",Bilge(9.61f,94),Bilge(-8,94,1.61f),70);
        Look("18 Keel",Bilge(0,101),Bilge(0,134,1.32f),73);
        Look("19 Sea",Bilge(0,194),Bilge(8,197,.14f),65);
        Look("20 Boots",CP(13.77f,13.27f),CP(13.52f,11.54f,.49f),76);
        Look("21 Cot",CP(13.73f,15.33f),CP(18.4f,14.86f,1.29f),71);
        Look("22 Coat",CP(7.27f,17.11f),CP(9.23f,18.09f,1.37f),70);
        Look("23 Table",CP(15.86f,18.58f),CP(13.34f,18.84f,.89f),61);
        Look("24 Log",CP(13.55f,16.66f),CP(13.47f,18.73f,1.03f),63);
        Look("25 Rain gear",CP(6.23f,15.07f),CP(9.38f,15.38f,1.65f),75);
        Look("26 Tea",CP(7.31f,12.51f),CP(8.59f,12.65f,1),58);
        Look("27 Behind",CP(-3.84f,16.21f),CP(0,18,1.22f),62);
        Look("28 Underway",Slip(5.5f,233),Slip(5.5f,246,.64f),65);
        Look("29 Home",Slip(-5.49f,229),CP(1,24,4),52);
        Look("30 Ledge",Bilge(7,197),Slip(23,229,-1),71);
        Look("31 End",Slip(-5.5f,239),Slip(1,233,-1),72);
        Look("32 Rescue line",CP(102,235,47),CP(0,123,-16),61);
        Look("33 Wheels",Slip(-5.5f,63),Slip(-15,65,-1),58);
        Look("34 Farewell",CP(1.63f,13),Slip(0,31,2.1f),79);
        Look("35 Three away",CP(-6.47f,20.08f),CallHub+Y*.62f,77);
        Look("37 Lanterns",Cove(2.16f,0),Cove(-1.9f,0,1.95f),73);
        Look("38 Nine returns",Cove(.28f,2.78f),Cove(-.41f,-2.93f,1.93f),74);
        Look("39 Boat light",Cove(-.861f,-.21f),Cove(-1.85f,0,1.83f),63);
        Look("40 Quiet",Bilge(-3.37f,197),Cove(-1,0,1.78f),68);
        Look("41 Seaward",Cove(.04f,-2.68f),Cove(.27f,13,1.48f),69);
        Look("45 Waterline",Jetty(1,0,11.93f),Jetty(1,2.05f,10.83f,.97f),62);
        Look("46 Ring",Jetty(-1,-.29f,10.48f),Jetty(-1,1.55f,11.78f,1.07f),64);
        Look("47 Aft",Jetty(1,0,13.27f),CP(-4,52,-1.5f),54);
        Look("48 Return",Slip(-5.5f,86),CP(0,16,2),58);
        Look("49 Entry",CP(4.34f,11.43f),CP(2.2f,21,3.1f),83);
        Look("50 Tern",CP(10.9f,15.64f),CP(14.36f,11.9f,.73f),64);
        Look("42 Ramp end",Slip(5.5f,238),Slip(0,252,-1),62);
        Look("43 Launch",CP(-8.52f,31,5.13f),Slip(0,44,.74f),55);
        Look("44 Standby",CP(7.12f,15.27f),CP(1.3f,19.5f,1.03f),73);
        Look("36 Channel",CP(43,40,9),Slip(0,38),55);
    }
 }
}
