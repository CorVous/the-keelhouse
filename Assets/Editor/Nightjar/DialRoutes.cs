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
    void TideWays(){
        // A pair of inspection spurs, with return ramps up to both sides of the axle.
        void Deck(Vector3 a,Vector3 b,float w){
            var r=Vector3.Cross(Y,b-a).normalized;
            var l=Rect(a-Y*.495f,r*w*.5f,Y*.495f);var h=Rect(b-Y*.495f,r*w*.5f,Y*.495f);
            Join(l,h,gun,new[]{coalT,metalT,ivoryT,metalT});Cap(l,gun,false);Cap(h,gun,true);
        }
        void Edge(Vector3 a,Vector3 b){
            Rail(a,b);Beam(a-Y*.87f,b-Y*.87f,.37f,.33f,bronze);
            int n=Max(1,CeilToInt((b-a).magnitude/16));
            for(int j=0;j<n;j++){
                var u=Vector3.Lerp(a,b,(j+.5f)/n);
                Bar(u,u+Y*1.39f,.089f,gun);Bar(u+1.39f*Y,u+1.79f*Y,.11f,lamp);
                Drum(u+Y*1.8f,u+Y*1.92f,.226f,.068f,bronze);
            }
        }
        Deck(TW(-46,0,0),TW(46,0,0),6);
        foreach(int s in sides){
            Vector3 L(float x,float h,float z)=>TW(x*s,h,z);
            Deck(L(42.5f,0,-214.01f),L(42.5f,0,-3),5);
            Deck(L(46,0,0),L(222,42,0),5.94f);
            Deck(L(225,42,-27),L(225,42,3),6);
            Deck(L(222,42,-24),L(60,83.5f,-24),5.94f);
            Deck(L(56,83.5f,-33),L(56,83.5f,-21),8);
            DialPart(s<0?"Ebb ramp":"Flood ramp",4,true);
            routes.Add(("From Head Reach "+s,new[]{L(42.5f,0,-220),L(42.5f,0,-212),L(42.5f,0,-4),L(42.5f,0,0)}));
            routes.Add(("To the bearing "+s,new[]{L(42.5f,0,0),L(46,0,0),L(222,42,0),L(225,42,0),L(225,42,-24),L(222,42,-24),L(60,83.5f,-24),L(56,83.5f,-24),L(56,83.5f,-42),L(24,83.5f,-42)}));
            routes.Add(("Crown sockets "+s,new[]{L(56,83.5f,-42),L(245,83.5f,-42),L(483,83.5f,-42),L(567,83.5f,-42)}));
            foreach(int t in sides){
                Edge(L(42.5f+2.47f*t,0,-213.75f),L(42.5f+2.47f*t,0,-3));
                Edge(L(46,0,2.92f*t),L(222,42,2.92f*t));
                Edge(L(222,42,-24+2.92f*t),L(60,83.5f,-24+2.92f*t));
                Edge(L(56+3.93f*t,83.5f,-33),L(56+3.93f*t,83.5f,-27));
            }
            Edge(L(228,42,-27),L(228,42,3));Edge(L(222,42,-21),L(222,42,-3));
            Edge(L(222,42,3),L(228,42,3));Edge(L(222,42,-27),L(228,42,-27));
            Edge(L(52,83.5f,-21),L(60,83.5f,-21));Edge(L(52,83.5f,-21),L(52,83.5f,-27));
            Edge(L(22,83.5f,-33.2f),L(22,83.5f,-60));
            Edge(L(22,83.5f,-60),L(0,83.5f,-60));
            Edge(L(22,83.5f,-33.2f),L(52,83.5f,-33.2f));
            Edge(L(60,83.5f,-33.2f),L(586,83.5f,-33.2f));
            Edge(L(586,83.5f,-33.2f),L(586,83.5f,-68));
            Edge(L(0,0,-2.93f),L(40,0,-2.93f));
            Edge(L(45,0,-2.93f),L(46,0,-2.93f));
            DialPart(s<0?"Ebb rail":"Flood rail",0,true);
            // Suspend the upper truss from the head. The lower braces land on concrete.
            for(int j=0;j<10;j++){
                float x=49+19*j,h=(x-46)*42/176;
                var p=L(x,h-1.31f,0);
                Beam(p-4*Z,p+Z*4,1.56f,.78f,gun);
                var crown=L(x,27,-42);
                if(j<2){
                    var knee=L(x,-3,-37);
                    Beam(p-Z*3,knee,1.6f,1.9f,metalT);
                    Beam(knee,crown,1.6f,1.9f,metalT);
                    Beam(knee,L(Mathf.Round(x/85)*85,-57,-65),1.9f,1.9f,gun);
                }else Beam(p-Z*3,crown,1.6f,1.9f,metalT);
                if(j%2==0){
                    var q=L(Mathf.Round(x/85)*85,-100,-23);
                    Beam(q,p+Z*3,2.91f,3.32f,metalT);
                    Beam(q,p-Z*3,1.8f,1.87f,gun);
                }
                if(j==0)continue;
                var top=L(x,42+(222-x)*41.5f/162-1.6f,-24);
                Beam(top+Z*4,top-Z*12,1.51f,1.35f,gun);
                Beam(top+(j==1?-11:3)*Z,L(x,Min(39,top.y-169),-42),1.47f,1.94f,bronze);
            }
            for(int j=0;j<4;j++){
                var mid=L(42.5f,-1.47f,-183+j*39);
                Beam(mid-X*4,mid+X*4,1.8f,1.2f,metalT);
                foreach(int t in sides){
                    var ledge=mid+X*29*t;
                    Beam(mid,ledge-Y*18,1.96f,2.17f,gun);
                    Beam(mid,ledge,1.69f,1.66f,bronze);
                }
            }
            // Tide marks in paired colours lead from the road to daylight.
            for(int j=0;j<10;j++){
                var p=L(42.5f,0,-208+j*14.8f);
                foreach(int t in sides){
                    var e=p+X*t*2.34f;
                    Beam(e,e+Y*4.58f,.17f,.21f,metalT);
                    Beam(e+Y*3.91f,p+Y*5.03f,.26f,.28f,bronze);
                    Bar(e+3.21f*Y,e+3.89f*Y,.152f,lamp,8);
                    Block(e+Y*2.83f,.27f,.61f,.26f,s<0?glaze:redT);
                }
                Bar(p+Y*4.69f,p+Y*5.03f,.083f,bronze);
                Bar(p+Y*4.48f-Z*.165f,p+Y*4.48f+Z*.165f,.38f,gilt,18);
                Bar(p+Y*4.48f-Z*.17f,p+Y*4.48f+Z*.17f,.323f,s<0?enamelT:redT,18);
            }
            DialPart("Gate lamps and brackets "+s,0,true);
            GateLiningT(s);
        }
        Edge(TW(-46,0,2.93f),TW(-19,0,2.93f));Edge(TW(-1,0,2.93f),TW(46,0,2.93f));
        DialPart("Seaward rail",0,true);
        GalleriesT();
        routes.Add(("The office crossing",new[]{TW(-46,0,0),TW(-11,0,0),TW(42.5f,0,0),TW(46,0,0)}));
    }
 }
}
