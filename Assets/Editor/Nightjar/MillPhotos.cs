using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    partial void MillPhotos(Action<string,Vector3,Vector3,float> shot){
        Vector3 A(float x,float y,float z)=>Mill(x,y,z);
        void Room(string key,Vector3 from,Vector3 at,float fov=69)=>shot(key,from,at,fov);
        Room("01 Kite bridge",P(1160,110.33f,919),A(-12,6,4),54);
        Room("02 Arrival",A(-27,1.61f,-40),A(-6,6,-6),59);
        Room("03 Paper mill",A(-5.3f,1.61f,-19.91f),A(-6.5f,3.11f,-13.3f),79);
        Room("04 Bamboo screen",A(-4.27f,1.55f,-19.71f),A(-2.13f,1.02f,-17.41f),62);
        Room("05 Moths",A(-8.21f,1.53f,-20.64f),A(-8.61f,1.09f,-19.19f),58);
        Room("06 Daylight",A(-2.31f,1.55f,-12.6f),A(-1.18f,1.89f,-9.68f),62);
        Room("07 Hinge",A(-17,1.69f,-16.4f),A(-6,8,-6),73);
        Room("08 Overhead",A(6.28f,7.78f,5.2f),A(-10.9f,6,-7.7f),69);
        Room("09 Orchard",A(-30.08f,1.53f,27.61f),A(-19.32f,4,2.45f),67);
        Room("10 Six places",A(-15.1f,1.75f,11.92f),A(-10.72f,1.65f,16.49f),57);
        Room("11 Booth",A(8.88f,7.71f,18.87f),A(11.5f,7.67f,19.2f),63);
        Room("12 Loft",A(8.3f,7.74f,-19),A(11,7.25f,-11),66);
        Room("13 Valley",A(-32.46f,1.76f,-8),P(1250,35,798),61);
        Room("14 Cantilever",P(1395,212,814),A(-4,-5,0),59);
        Room("15 Rib",P(1462,111,742),A(-21,5,-29),67);
        Room("17 Proofs",P(1129,105.1f,919),P(1200,128,919),71);
        Room("18 Entrance",A(-8,1.65f,-36),A(-8,5,-18),62);
        Room("19 Hinge side",A(-6.9f,1.57f,-15.25f),A(-5.2f,4.1f,-6.01f),73);
        Room("16 Delivery",A(-21.2f,1.65f,-4),A(0,7,-6),74);
    }
 }
}
