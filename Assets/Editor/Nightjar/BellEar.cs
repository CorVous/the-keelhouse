using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 Ear(float x,float z,float h=0)=>Found(131+x,142+z,30+h);
    void ListeningPost(){
        // A last service deck suspended from the seaward end of Ray's lifting frame.
        var start=Found(102.21f,142,30);
        var edge=Ear(-6.02f,0);
        Block((start+edge)*.5f-Y*.313f,edge.x-start.x+.034f,.625f,3.47f,plank);
        Block(Ear(0,0,-.373f),12.16f,.747f,14.36f,wood);
        Rail(Ear(6.02f,-7.09f),Ear(6.02f,7.09f));
        foreach(int s in sides){
            Rail(Ear(-6.02f,s*7.09f),Ear(6.02f,s*7.09f));
            Rail(edge+Z*s*1.73f,edge+Z*s*7.09f);
            Rail(edge+Z*s*1.73f,start+Z*s*1.73f);
            Beam(start+Z*s*1.46f-Y,edge+Z*s*1.46f-Y,.32f,.626f,gun);
            var top=Found(121,142+5.61f*s,56);
            Beam(top-X*9,top+X*16,.942f,1.14f,marine);
            Beam(top+Y*5,top+X*15.49f,.51f,.61f,bronze);
            Beam(top-Z*7*s,top+Z*7*s,1.53f,1.18f,gun);
            Beam(Ear(-6.37f,s*5.63f,-1.12f),Ear(6.37f,s*5.63f,-1.12f),.691f,.86f,bronze);
            Beam(Ear(-5.67f,s*5.61f,-1.12f),Found(116,142+s*1.48f,29),.452f,.54f,marine);
            foreach(int t in sides){
                var p=Ear(5.54f*t,5.61f*s);
                Bar(p-Y*1.28f,p+Y*26,.15f,gun,10);
                Bar(p+Y*.1f,p+Y*2.22f,.199f,copper,10);
                Lantern(p-X*t*.142f+Y*2.28f,false,true);
            }
            WorkTable(Ear(3.37f,s*1.81f),.68f,2.11f,.492f,plank);
        }
        BellPart("Listening bridge",0);
        // A pair of shoreward receivers. Follow each flared tube back to its earpiece.
        foreach(int s in sides){
            Vector3 Point(float t)=>Ear(-.61f+2.29f*t,4.54f*s,2.33f-1.18f*t);
            float Aperture(float t)=>.092f+1.73f*Pow(1-t,3.6f);
            for(int j=0;j<18;j++){
                float u=j/18f,v=(j+1)/18f;
                Drum(Point(u),Point(v),Aperture(u),Aperture(v),brass,28,false);
                Drum(Point(u),Point(v),Aperture(u)+.055f,Aperture(v)+.055f,s>0?wetTeal:ox,28,false);
                if(j%5==0)Drum(Point(u),Point(u+.022f),Aperture(u)+.081f,Aperture(u+.022f)+.081f,copper,28,false);
            }
            Drum(Point(0),Point(.001f),Aperture(0)+.079f,Aperture(0),polish,28,false);
            var joint=Point(1);var e=Ear(3.29f,3.31f*s,1.62f);
            var foot=Ear(3.25f,4.54f*s);
            Bar(foot,foot+Y*1.22f,.085f,marine,10);
            Bar(foot,foot+Y*.14f,.18f,bronze,10);
            Bar(foot+Y*.41f,e-Z*.061f*s,.048f,brass,8);
            Bar(joint,joint+X*1.57f,.117f,copper);
            Bar(joint+X*1.57f,e,.117f,bronze);
            Drum(e,e-Z*.25f*s,.113f,.26f,brass,20,false);
            Drum(e-Z*.25f*s,e-Z*.211f*s,.26f,.282f,ox,20,false);
            Bar(Ear(1.24f,4.54f*s),Ear(1.24f,4.54f*s,1.44f),.151f,marine,10);
            Bar(Ear(-.611f,4.54f*s),Ear(-.61f,4.54f*s,.83f),.21f,wood,12);
        }
        BellPart("Listening horns",3);
        routes.Add(("Beyond Ray",new[]{Found(93+Belt(3),142,30),start,Ear(-15,0),edge,Ear(4,0)}));
        routes.Add(("Listen to the sea",new[]{Ear(0,0),Ear(2.18f,-2.6f),Ear(2.25f,2.64f),Ear(2.2f,0),Ear(5,0),Ear(5,4.45f)}));
    }
 }
}
