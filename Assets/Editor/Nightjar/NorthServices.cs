using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void RackServices(){
        // Bearing frames straddle the flywheel and seat on two separate piles.
        foreach(int s in sides){
            var at=Wr(86+2.31f*s,-50,18);
            Bar(at-X*.53f,at+X*.53f,1.42f,marine,18);
            foreach(int t in sides){
                var foot=Wr(86+2.31f*s,-50+t*6,-23);
                Beam(foot,at,1.31f,1.48f,gun);
                Drum(foot,foot+Y*9,1.81f,1.28f,slate,12);
            }
            Beam(at-Y*7-Z,at-Y*7+Z,.71f,.77f,bronze);
        }
        foreach(int x in new[]{90,98,122,130}){
            Beam(Wr(x,-56,21.02f),Wr(x,-45,21.02f),.67f,.72f,marine);
            if(x==90||x==130)Beam(Wr(x,-56,13.27f),Wr(x,-45,21.02f),.71f,.74f,bronze);
        }
        foreach(float z in new[]{-55.35f,-45.71f}){
            Beam(Wr(89,z,21.06f),Wr(131,z,21.06f),.72f,.59f,gun);
        }
        foreach(int s in sides){
            var a=Wr(110+11.4f*s,-37,-9);var b=Wr(110+11.4f*s,-49,18);
            Beam(a+Z*2,b+Z*2,1.09f,1.07f,glaze);
            for(int k=0;k<=10;k++){
                var p=Vector3.Lerp(a,b,k*.1f);
                Beam(p-Z*1.11f,p+Z*2.46f,.44f,.53f,bronze);
                Bar(p+Z*2.12f-X*.71f,p+Z*2.12f+X*.71f,.311f,gun,12);
            }
            var summit=b+P(0,.82f,3.32f);
            Beam(b+Z*2,summit+Y*1.6f,.63f,.61f,marine);
            Bar(summit+Y*1.08f,summit-Y*3.74f,.47f,copper,14);
            Beam(summit+Y*.63f,summit+Y*2.36f-Z*2.9f,.49f,.44f,bronze);
        }
        // Return pressure washes the screen from a header on its upstream face.
        var manifold=Wr(110,-44.11f,16);
        Bar(manifold-X*12.27f,manifold+X*12.27f,.63f,marine,18);
        foreach(int s in sides){
            var p=manifold+X*s*11.95f;
            Bar(p,Wr(110+s*11.95f,-33.73f,-9),.45f,glaze,14);
            for(int i=0;i<8;i++){
                var q=Vector3.Lerp(p,Wr(110+s*11.95f,-33.73f,-9),i/8f);
                Bar(q-Y*.164f,q+Y*.164f,.557f,bronze,12);
            }
        }
        for(int j=0;j<26;j++){
            var p=manifold+X*(j-12.5f)*.79f;
            Bar(p-X*.095f,p+X*.095f,.696f,copper,12);
            Drum(p,p-P(0,1,1.17f),.104f,.22f,brass,8);
        }
        WrackPart("Spray bar",1,false);
        for(int i=0;i<26;i++){
            float x=110+(i-12.5f)*.79f;
            var a=Wr(x,-45.28f,15);
            var b=Wr(x,-44.62f,13.82f);
            var c=Wr(x,-37.81f,-.66f);
            Beam(a,b,.211f,.31f,cream);
            for(int k=0;k<4;k++){
                var d=X*(k-1.5f)*.164f;
                float w=RollWr(.054f,.126f);
                Face(b+d-X*w,b+d+X*w,c+d*1.72f+X*w,c+d*1.72f-X*w,cream);
            }
        }
        WrackPart("Backwash",11,false);
        Loop("Screen wash","Runoff",Wr(112,-39,2.1f),13,58,.46f,.98f);
        // Bolted intake combs fixed along each side of the moving belt trap the long weed.
        foreach(int s in sides){
            var a=Wr(110+s*7.22f,-37.56f,-1);
            var b=a+P(0,14,-6.22f);
            Bar(a,b,.103f,bronze,9);
            foreach(var end in new[]{a,b})Beam(end,end+X*s*4.91f,.257f,.19f,gun);
            for(int i=0;i<65;i++){
                var p=Vector3.Lerp(a,b,RollWr(.06f,.94f));
                var d=RollWr(-1.86f,1.43f);
                var q=p+P(d,-RollWr(.37f,3.62f),1.74f);
                Frond(p,q,P(.23f,.56f,.38f),RollWr(.097f,.31f),i);
            }
        }
        WrackPart("Weed on combs",4,false);
        foreach(int x in new[]{91,117,127}){
            var a=Wr(x,-55,22);
            Block(a+Y*.93f,1.16f,1.88f,1.19f,marine);
            var dial=a+Y*1.43f+Z*.61f;
            Bar(dial,dial+Z*.17f,.48f,brass,18);Bar(dial+Z*.17f,dial+Z*.185f,.393f,cream,20);
            for(int j=-5;j<=5;j++){
                var d=X*Sin(.36f*j)+Y*Cos(.36f*j);
                Beam(dial+d*.292f+Z*.19f,dial+d*.37f+Z*.19f,.022f,.022f,gun);
            }
            Bar(dial+Z*.199f,dial+Z*.199f+Y*.25f-X*.12f,.022f,ox,7);
            Bar(a-Y*1.31f-Z*.41f,a+Y*2.16f-Z*.41f,.069f,brass,9);
        }
        WrackPart("Screen gauges",1);
        routes.Add(("Flywheel rail",new[]{Wr(97,-51,22),Wr(90,-51,22),Wr(90,-53,22),Wr(116,-53,22)}));
    }
 }
}
