using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void NorthernWater(){
        // Partition the continuous sea surface around the two dry crossings. The
        // cut follows the changing section of the roof at the waterline.
        var sea=GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshFilter>();
        const float tideY=-.608f;
        void Strip(float x,float u,float a,float b){
            if(u>x&&b>a)Face(P(x,tideY,a),P(x,tideY,b),P(u,tideY,b),P(u,tideY,a),tide);
        }
        float zmin=-46000;
        Strip(-46000,218.72f,-46000,46000);Strip(225.28f,northX+54,-46000,46000);
        Strip(northX+180,46000,-46000,46000);
        Strip(northX+54,northX+180,-46000,2846-83);
        Strip(northX+54,northX+180,2846+83,46000);
        foreach(bool first in new[]{true,false}){
            float At(float y)=>first?186+(11+y-tideY)*88/23:470+(12+tideY-y)*166/(NorthDeck+12);
            float a=At(-.55f),b=At(4.49f);
            Strip(218.72f,225.28f,zmin,Min(a,b));zmin=Max(a,b);
            for(int j=1;j<RoofCut.Length;j++){
                var l=RoofCut[j-1];var r=RoofCut[j];
                float v=222+l.x,w=222+r.x;
                var p=P(v,tideY,At(l.y));var q=P(w,tideY,At(r.y));
                if(first)Face(p,P(v,tideY,b),P(w,tideY,b),q,tide);
                else Face(q,P(w,tideY,b),P(v,tideY,b),p,tide);
            }
        }
        Strip(218.72f,225.28f,zmin,46000);
        sea.sharedMesh=WorksMesh("Water around North and both heads");
    }
    // Exact same break points for the top of the water, glass panels and dry floor.
    static float CoveX(float z)=>124-17*Ease(32,7,Abs(z))-.81f*Sin(z*.31f)*Ease(30,8,Abs(z));
    static Vector3 Bank(float z,float h=-5)=>Wr(CoveX(z),z,h);
    void WrackPool(){
        NorthernWater();
        void Sheet(float x,float u,float a,float b)=>Face(Wr(x,a,brine),Wr(x,b,brine),Wr(u,b,brine),Wr(u,a,brine),tide);
        Sheet(54,180,-83,-32);Sheet(54,180,36,83);Sheet(54,72,-32,36);
        for(int i=-32;i<36;i+=2)Face(Bank(i,brine),Bank(i+2,brine),Wr(180,i+2,brine),Wr(180,i,brine),tide);
        WrackPart("Intake surface",8,false);
        var panes=new List<Vector3>();
        for(int z=-32;z<=36;z+=2)panes.Add(Bank(z));
        for(int x=120;x>=72;x-=4)panes.Add(Wr(x,36));
        for(int z=32;z>=-32;z-=4)panes.Add(Wr(72,z));
        for(int x=76;x<=124;x+=4)panes.Add(Wr(x,-32));
        for(int j=1;j<panes.Count;j++){
            var a=panes[j-1];var b=panes[j];
            float ht=6.32f;
            Face(a-Y*.53f,b-Y*.53f,b+Y*ht,a+Y*ht,glaze);
            Face(b-Y*.53f,a-Y*.53f,a+Y*ht,b+Y*ht,glaze);
        }
        WrackPart("Pressure panes",9,true);
        for(int j=1;j<panes.Count;j++){
            var a=panes[j-1];var b=panes[j];
            Beam(a+Y*6.37f,b+Y*6.37f,.37f,.26f,bronze);
            Beam(a+Y*.15f,b+Y*.15f,.36f,.31f,marine);
            Beam(a+Y*4.38f,b+Y*4.38f,.134f,.111f,brass);
            if(j>34||j%2==1||j==34){
                Beam(a-Y*1.62f,a+Y*6.44f,.236f,.289f,gun);
                foreach(float h in new[]{.61f,4.42f,6.19f})Bar(a+Y*h,a+Y*(h+.172f),.222f,brass,8);
            }
            Beam(a-Y*3,b-Y*3,1.1f,5.29f,slate);
        }
        WrackPart("Copper stanchions",1);
        for(int z=-32;z<36;z+=2){
            Vector3[] S(int j)=>new[]{Wr(72,j,-6.65f),Bank(j,-6.65f),Bank(j),Wr(72,j)};
            Join(S(z),S(z+2),stone,new[]{slate,gun,H("8E9C97"),slate});
        }
        foreach(int x in new[]{74,89,105,120})foreach(int z in new[]{-30,-16,0,16,33}){
            if(x>CoveX(z))continue;
            Drum(Wr(x,z,-25),Wr(x,z,-6.42f),1.69f,1.09f,slate,10);
            Bar(Wr(x,z,-8.2f),Wr(x,z,-6.58f),2.21f,bronze,10);
        }
        WrackPart("Wash floor",7);
        for(int i=-32;i<36;i+=2){
            var a=Bank(i);var b=Bank(i+2);
            Beam(a-X*1.09f+Y*.01f,b-X*1.09f+Y*.01f,.19f,.036f,bronze);
            if(i>26||i< -26)continue;
            Rail(a-X*.37f,b-X*.37f);
        }
        for(int x=74;x<105;x+=4){
            Beam(Wr(x,-31,-4.997f),Wr(x,35,-4.997f),.037f,.012f,gun);
        }
        for(int z=-30;z<=34;z+=4)Beam(Wr(72,z,-4.995f),Bank(z,-4.995f)-X*.63f,.037f,.013f,gun);
        WrackPart("Sounding marks",1);
        routes.Add(("Waterline to the shed",new[]{Wr(84,12,-3.52f),Wr(84,5),Wr(84,2),Wr(93,2),Wr(101,2),Wr(103,-11),Wr(103,-21),Wr(116,-26)}));
        var curl=new List<Vector3>();
        for(int j=-28;j<=30;j+=2)curl.Add(Bank(j)-X*2.47f);
        routes.Add(("Following the panes",curl.ToArray()));
        routes.Add(("Sill by the flume",new[]{Wr(103,-21),Wr(103,-29),Wr(109,-30),Wr(119,-30)}));
        routes.Add(("Under the landing",new[]{Wr(102,5),Wr(99,23),Wr(94,32),Wr(76,32),Wr(76,2)}));
        Loop("Inlet wash","Runoff",Wr(109,-31,-2),6,42,.33f,.68f);
        Loop("Glazed chamber","Lower air",Wr(105,8,-3),5,39,.23f,1.18f);
    }
 }
}
