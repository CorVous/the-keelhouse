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
    static readonly Color tileL=H("B94E31"),cushionL=H("2B3D66"),clothL=H("FAD391"),giltL=H("EEA04A"),inkL=H("1D2832");
    static Vector3 LCroad(float z,float across=9.55f){
        float x=285+(z-90)*(z>90?65f/515:27f/609)+across;
        return RailBed(P(x,619+(z-90)*.333f,z));
    }
    void PlayhouseWays(){
        // The two wide road segments overlap at a shallow angle. At the outer edge
        // the north deck rises an extra 27 cm. Bolt a tapered tread across that lip.
        Vector3 EndPlate(float d,float side){
            var lo=LCroad(86.1f,side);var hi=LCroad(90.91f,side);
            float z=89.97f-side*.126f;
            var lip=Vector3.Lerp(lo,hi,InverseLerp(lo.z,hi.z,z));
            lip.y=619.065f;
            return (d<0?Vector3.Lerp(lip,lo,-d):Vector3.Lerp(lip,hi,d))+Y*.022f;
        }
        for(int j=0;j<8;j++){
            float a=.38f+1.27f*j,b=a+1.27f;
            Vector3[] Section(float t){
                var v=EndPlate(t,a);var w=EndPlate(t,b);
                return new[]{v-Y*.156f,w-Y*.156f,w,v};
            }
            Join(Section(-1),Section(0),gun,new[]{iron,bronze,j%2==0?slate:gun,bronze});
            Join(Section(0),Section(1),gun,new[]{iron,bronze,j%2==0?slate:gun,bronze});
            Cap(Section(-1),gun,false);Cap(Section(1),gun,true);
            foreach(float t in new[]{-.95f,-.31f,0,.78f}){
                var p=EndPlate(t,a+.112f);
                Bar(p,p+Y*.009f,.046f,brass,6);
            }
        }
        StagePart("Incline knuckle",1,true);
        foreach(float x in new[]{1.07f,3.37f,5.84f,7.28f,9.83f}){
            routes.Add(("Across joint "+x,new[]{LCroad(85.7f,x),EndPlate(-1,x),EndPlate(0,x),EndPlate(1,x),LCroad(92,x)}));
        }
        var high=LCroad(123);var low=LCroad(95);
        var stair=RailBed(P(293.6f,635,134))+Y*.032f;
        routes.Add(("Lantern to Crown incline",new[]{P(285,640,90),P(285,640,99),stair,LCroad(136.46f,3.1f),LCroad(136.46f),LCroad(130),high}));
        routes.Add(("Between doors",new[]{high,LCroad(121.2f,6.62f),LCroad(114,6.6f),LCroad(104,6.6f),LCroad(97,6.6f),LCroad(95,6.6f),low}));
        routes.Add(("Kite bench turn",new[]{low,LCroad(91,8.3f),LCroad(89,8.3f),LCroad(83,8.3f),LCroad(70,8.3f),LCroad(64,8.3f),RailBed(P(293.35f,614,64))+Y*.082f}));
        Block(LC(0,1.5f,-.284f),20,.568f,21,wood);
        Rail(LC(-9.94f,-8.97f),LC(-9.94f,-8.54f));
        Rail(LC(-9.94f,-5.43f),LC(-9.94f,11.94f));
        Rail(LC(9.94f,-8.97f),LC(9.94f,7.45f));Rail(LC(9.94f,10.54f),LC(9.94f,11.94f));
        foreach(float z in new[]{-8.94f,11.94f})Rail(LC(-9.94f,z),LC(9.94f,z));
        StagePart("Apron",0,true);
        for(int i=0;i<75;i++){
            float z=-9+.28f*(i+.5f);
            for(int j=0;j<4;j++){
                float x=j*5-7.5f;
                Block(LC(x,z),4.984f,Flake(.017f,.029f),.271f,Color.Lerp(wood,dryOak,Flake(.15f,.94f)));
                foreach(int s in sides)Bar(LC(x+2.44f*s,z),LC(x+2.44f*s,z,.016f),.015f,bronze,5);
            }
        }
        StagePart("Tongue and groove",0);
        var balcony=Curve(high,high+X*4.5f,LC(-10,31,10.33f),LC(3,35,7.26f),LC(16,31,4.4f),LC(21,22,2.47f),LC(18,12,1.04f),LC(13,9),LC(9.97f,9));
        var house=Curve(low,low+X*3.7f,LC(-16,-7,1.28f),LC(-12,-7),LC(-9.97f,-7));
        LandingWalk("Upper balcony",balcony);
        LandingWalk("Players door",house);
        Playbill(balcony[2]);Playbill(house[2]);StagePart("Two playbills",1,true);
        // Knees bear on the lower chord of the Crown incline. Shoe locations are taken from the actual collider.
        var notes=new List<string>();
        Vector3 Shoe(float z){
            var p=P(356,619+(z-90)*170/515-25,z);
            var hit=Physics.RaycastAll(p,-X,85,~0,QueryTriggerInteraction.Ignore)
                .Where(a=>a.collider.name.StartsWith("11  Walking")).OrderBy(a=>a.distance).First();
            notes.Add($"Crown chord at {hit.point:F3} on {hit.collider.name}");
            return hit.point-X*.33f;
        }
        foreach(float z in new[]{96.7f,104,111,116.2f}){
            var a=Shoe(z);var b=LC(9.78f,z-105,-1.4f);var c=P(a.x,b.y,z);
            Beam(a,b,1.12f,1.26f,tileL);
            Beam(c,b,1.2f,1.08f,gun);
            Beam(a,c,.98f,1.01f,iron);
            Block(a,1.82f,2.26f,1.67f,bronze);
            for(int j=1;j<5;j++){
                var v=Vector3.Lerp(a,b,j/5f);
                Beam(v,P(v.x,b.y,z),.44f,.43f,slipBlue);
                Beam(v,Vector3.Lerp(c,b,(j-1)/5f),.35f,.37f,copper);
            }
        }
        for(int j=-3;j<=3;j++)Beam(LC(j*3.11f,-9,-.679f),LC(j*3.11f,12,-.679f),.33f,.59f,tileL);
        for(int j=1;j<balcony.Length;j++){
            var a=balcony[j-1];var b=balcony[j];
            Beam(a-Y*.96f,b-Y*.96f,.84f,1.13f,gun);
        }
        // The long arc outside the rear wall has its own outriggers. Keep struts beneath both walking grades.
        foreach(float u in new[]{.21f,.37f,.52f,.68f,.82f}){
            var b=balcony[RoundToInt(u*(balcony.Length-1))]-Y*1.12f;
            var a=Shoe(b.z);
            Beam(a,b,.768f,.81f,copper);
            Beam(a+Y*5,b-Y*.21f,.43f,.48f,iron);
            Beam(a+Z*4,b,.45f,.48f,slipBlue);
            Beam(a-Z*4,a+Z*4,1.32f,.97f,gun);
        }
        Beam(Shoe(95),LC(-9.62f,-7,-1.18f),.66f,.62f,bronze);
        StagePart("Fan trusses",1,true);
        File.WriteAllLines(LanternOut+"/Foundations.txt",notes);
        Loop("Across the wire","High wind",LC(13,29,4),6,48,.218f,.82f);
        Loop("Under the gallery","Lower air",LC(-4,0,-4),6,23,.136f,1.13f);
    }
    void LandingWalk(string title,Vector3[] run){
        Vector3 Edge(int j,int s){
            var side=Vector3.Cross(Y,run[Min(j+1,run.Length-1)]-run[Max(j-1,0)]).normalized;
            if(j==0||j==run.Length-1)side=j==0?-Z:side.z>0?Z:-Z;
            var p=run[j]+side*(s*1.48f);
            // Match the sideways slope of the road, then remove the bank over the first 5 m.
            return p+Y*(p.z-run[j].z)*.33f*Clamp01(1-(p.x-run[0].x)/5);
        }
        Vector3[] Cross(int j)=>new[]{Edge(j,-1)-Y*.43f,Edge(j,1)-Y*.43f,Edge(j,1),Edge(j,-1)};
        for(int i=1;i<run.Length;i++){
            Join(Cross(i-1),Cross(i),wood,new[]{gun,wood,dryOak,wood});
            foreach(int s in sides){
                var a=Edge(i-1,s);var b=Edge(i,s);
                if(i>1||a.x>run[0].x+1.4f)Rail(a,b);
                Beam(a-Y*.467f,b-Y*.467f,.28f,.36f,copper);
                if(i%5==0)Bar(b+Y*1.06f,b+Y*1.21f,.086f,lamp);
            }
        }
        Cap(Cross(0),wood,false);Cap(Cross(run.Length-1),wood,true);
        StagePart(title,0,true);routes.Add((title,run));
        for(int i=1;i<run.Length;i++)for(int j=0;j<6;j++){
            Vector3 Pt(int s,float t)=>Vector3.Lerp(Edge(i-1,s),Edge(i,s),t)+Y*.014f;
            Face(Pt(1,j/6f),Pt(-1,j/6f),Pt(-1,(j+.95f)/6),Pt(1,(j+.95f)/6),Color.Lerp(wood,rope,Flake(.13f,.79f)));
        }
        StagePart(title+" boards",0);
    }
 }
}
