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
    static partial void MudViews(){
        CaptureDistrict(MudOut+"/After",shot=>{
            void V(string n,float x,float z,float y,float a,float b,float d,float f=68)=>shot(n,MW(x,z,y),MW(a,b,d),f);
            V("19 New landing",-37,-24,2.24f,-62,-14,1.51f);
            V("20 Fork",-47,-24,2.24f,-61,-14,2.88f,78);
            V("21 Sample station",-57,-23.2f,2.24f,-61,-14,2.67f,81);
            V("22 Between ribs",-61,-17.46f,2.24f,-60.5f,-10,3,82);
            V("23 The cores",-59.7f,-14.7f,2.23f,-56.8f,-14,1.61f,62);
            V("24 Port side",-62,-12.21f,2.24f,-65,-13,1.29f);
            V("25 Out to the banks",-61,-8.7f,2.25f,-60.2f,7,.15f);
            V("26 The launch",-61,-5,2.24f,-57,-15,.55f);
            V("27 Stakes",-58.23f,4.7f,2.24f,-45,12,.15f);
            V("28 At the fence",-69.45f,19.9f,2.22f,-62,25,-.13f);
            V("29 In the current",-80,27,2.24f,-83,16,.39f);
            V("30 Bird bank",-85,27.96f,2.18f,-86,32.17f,.13f,52);
            V("31 Blind side",-85,24.35f,2.21f,-85,16,-.51f);
            V("32 Root mass",-101.2f,14.14f,2.21f,-113,17,2.05f);
            V("33 Crossing the creek",-88,-3,2.28f,-78,-5,.27f);
            V("34 Water steps",-90.76f,-5,1.93f,-95,-5,-.4f);
            V("35 Looking back",-92.79f,-21,2.28f,-60,-14,1.87f,49);
            V("36 Along the roots",-94.32f,-26,2.22f,-105,-29,1.12f);
            V("37 Crab bank",-78,-45.11f,2.19f,-78,-47.24f,-.01f,72);
            V("38 The return",-68,-43,2.27f,-47,-25,1.51f);
            V("39 Along the spur",-47,-30,2.27f,-34,-26,.71f);
            V("40 From the slip",-47,-15.9f,.22f,-47,-22,.55f);
            V("41 From the creek",-96,-5,.27f,-89,-5,.63f);
            V("42 Mouth",-60.94f,-20.21f,2.19f,-64,-14,2.32f);
            V("43 On the flats",-70,33,.79f,-81,27,1.52f);
            V("44 Above the banks",-35,-52,23,-80,2,0);
            V("45 The big claw",-78.09f,-46.52f,.396f,-77.71f,-46.91f,.046f,54);
            V("46 The pellet field",-77.49f,-46.317f,.594f,-77.53f,-47.11f,.056f,57);
            V("47 The sample book",-57.96f,-12.48f,2.15f,-56.94f,-12.77f,1.69f,50);
            V("48 At the slip",-53,-18.42f,1.72f,-52.1f,-13.7f,-.32f,62);
            V("49 Reading the rack",-58.43f,-14.74f,2.11f,-56.63f,-14.83f,2.04f,54);
            V("50 Birdwatch",-84.08f,29.52f,1.64f,-85.28f,32.22f,.31f,59);
        });
    }
 }
}
