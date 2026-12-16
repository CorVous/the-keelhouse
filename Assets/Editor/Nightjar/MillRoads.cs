using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void VisitMill(string label,params Vector3[] pts)=>routes.Add((label,pts));
    partial void MillRoads(){
        var a=new[]{P(1535,68.5f,666),P(1522,68.5f,666),P(1495,77,666),P(1476,84,676),P(1462,94,699),
            P(1461,105,731),P(1463,114,760),P(1468,123,786),P(1476,132,808),P(1487,138,820),P(1504,144,827),Mill(-35,0,-40),Mill(-31,0,-40)};
        Span("Paper stair around the rib",a,5,1.22f,0);
        VisitMill("From Rain Comb",P(1541,68.5f,625),P(1549,68.5f,625),P(1549,68.5f,666),a[0]);
        VisitMill("Rain descent regression",Wet(1464,14)-X,Wet(1464,14)+X*5,Wet(1464,14)+P(10,1,-6),
            P(1474,25,768),P(1474,35,736),P(1474,45,704),P(1474,55,672),P(1474,61,650),P(1482,64,634),P(1496,66,625),P(1513,68.5f,625),P(1542,68.5f,625));
        for(int j=1;j<a.Length-1;j++){
            var p=a[j]-Y*2.92f;
            Block(p+Y*.88f,2.52f,1.54f,2.51f,gun);
            var anchor=P(C+Width(p.z)-92,60,p.z);
            if(j<3||j>9)anchor.y=p.y-19;
            Beam(p,anchor,1.6f,2.2f,copper);
            if(j>2&&j<10){
                var q=P(anchor.x,136,anchor.z);
                Beam(p-Y*.56f,p+X*4-Y*.56f,6,.94f,iron);
                Bar(p+X*3,q, .41f,gun);
                Bar(p+X*3,q+Z*9,.29f,bronze);
                Beam(p-Y*.74f,p-X*3-Y*.74f,1.15f,1.19f,ox);
            }
        }
        MillPart("Rib brackets",1);
        var cross=P(899,49,620)+P(40,0,520).normalized*16;
        var west=Vector3.Lerp(cross,P(939,78,1140),InverseLerp(cross.z,1140,919));
        var b=new[]{west+5.75f*X,west+X*19,P(1005,77,919),P(1080,94,919),P(1155,108,919),
            P(1230,119,919),P(1305,130,919),P(1380,141,919),P(1440,146.62f,919),P(1487,146.62f,913),Mill(-38,0,37),Mill(-31,0,37)};
        Span("Kite bridge",b,6.4f,1.32f,1);
        VisitMill("Spring Arcade turn",west,b[1]);
        foreach(int j in new[]{2,4,7,9}){
            var p=b[j];
            Drum(P(p.x,-12,p.z),p-Y*3.1f,7.37f,2.56f,stone,11);
            Beam(p-Y*3-X*2,p-Y*3+X*2,12,3.2f,gun);
            foreach(int s in sides){
                var e=p+s*Z*4.58f;
                Beam(e-Y*4,e+Y*33,1.54f,1.93f,copper);
                Beam(e+Y*28,p+Y*25,1.17f,1.02f,bronze);
                Bar(e+Y*32,e+Y*34,1.43f,ox,12);
                Bar(e+Y*34,e+Y*34.5f,.48f,lamp,12);
            }
            Beam(p+Y*32-Z*5,p+Y*32+Z*5,2.3f,1.84f,slate);
        }
        foreach(int s in sides){
            foreach(var pair in new[]{(1,2),(2,4),(4,7),(7,9),(9,11)}){
                int start=pair.Item1,end=pair.Item2;
                Vector3 High(int i)=>b[i]+Z*s*4.58f+Y*(i==1||i==11?0:32);
                int n=Max(5,(int)(Vector3.Distance(b[start],b[end])/7));
                Vector3 Wire(float t)=>Vector3.Lerp(High(start),High(end),t)-Y*(start==1||end==11?3:18)*4*t*(1-t);
                for(int k=1;k<=n;k++){
                    float t=k/(float)n;var q=Wire(t);
                    Bar(Wire((k-1f)/n),q,.222f,gun,6);
                    if(k==n)continue;
                    float g=Lerp(start,end,t);int i=FloorToInt(g);
                    var p=Vector3.Lerp(b[i],b[i+1],g-i)-Y*1.38f;
                    var hook=P(q.x,p.y,q.z);
                    Beam(p,hook,.58f,.57f,bronze);
                    Bar(hook,q,.065f,gun,6);
                }
            }
        }
        MillPart("Kite suspension",1);
        foreach(var p in new[]{P(1542,68.5f,663),west+X*14-Z*2.72f}){
            Block(p+Y*1.85f,4.32f,.91f,.19f,ox);
            Lettering("MOTH HOUSE",p+Y*1.85f+Z*.106f,-X,.473f,cream);
            Lettering("MOTH HOUSE",p+Y*1.85f-Z*.106f,X,.473f,cream);
            foreach(int s in sides)Bar(p+X*s*1.93f-Y*.11f,p+X*s*1.93f+Y*2.37f,.088f,iron);
        }
        MillPart("Mill turnoffs",0);
        // A stepped cantilever above the existing wall gallery. Leave both ends open at the ramp mouths.
        Block(Mill(1,-.64f,0),68,1.28f,96,stone);
        foreach(int s in sides)Rail(Mill(-33,0,s*47.8f),Mill(35,0,s*47.8f));
        Rail(Mill(-32.83f,0,-47.8f),Mill(-32.83f,0,-43));
        Rail(Mill(-32.83f,0,-37),Mill(-32.83f,0,33));
        Rail(Mill(-32.83f,0,41),Mill(-32.83f,0,47.8f));
        MillPart("Upper landing",3);
        for(int i=-4;i<=4;i++){
            var p=Mill(-32,-1.54f,i*11.53f);
            Beam(p,Mill(22,-1.54f,i*11.53f),1.64f,1.81f,iron);
            Beam(p+X*1.23f,Mill(17,-17.6f,i*11.53f),1.13f,1.87f,ox);
            Beam(p+X*22,Mill(17,-17.6f,i*11.53f),1.24f,1.33f,bronze);
        }
        MillPart("Gantry cantilevers",1);
        VisitMill("Across the west lip",Mill(-31,0,-40),Mill(-30.5f,0,-40),Mill(-30.5f,0,37),Mill(-31,0,37));
        VisitMill("Wall side",Mill(-31,0,-40),Mill(33,0,-40),Mill(33,0,37),Mill(-31,0,37));
        VisitMill("Old corbel north",Mill(33,0,37),Mill(39,-.12f,37),Mill(39,-.12f,66));
        VisitMill("Old corbel south",Mill(33,0,-40),Mill(39,-.12f,-40),Mill(39,-.12f,-62));
    }
 }
}
