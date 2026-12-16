using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 Loggia(float x,float z,float h=0)=>Air(-214+x,z,insideH+h);
    // A small circular reading room is cradled by a fork beneath the collector.
    void WeatherRoom(){
        var p=Loggia(0,0);
        Block(Loggia(11.91f,0,-.416f),6.75f,.834f,10,plank);
        foreach(int s in sides){
            Rail(Loggia(15.2f,s*4.97f),Loggia(8.39f,s*4.97f));
            var foot=Air(-196,s*12,-75);
            Bar(foot,foot+Y*116,1.1f,gun,12);
            Beam(foot+Y*97,p+Z*s*8-Y,1.09f,.99f,bronze);
            Beam(foot+Y*82,p-X*9-Y,1.52f,1.24f,seaBlack);
            Beam(foot+Y*95,p+X*9-Y,1.3f,1.27f,iron);
            Beam(p+Z*s*8-Y,p-X*9-Y,1.16f,.83f,brass);
        }
        Drum(p-Y*1.88f,p,9.06f,10.37f,wood,48);
        RingAt(p-Y*.72f,10.02f,.52f,bronze,48);
        for(int i=0;i<48;i++){
            var a=Rad(i*PI/24);var b=Rad((i+1)*PI/24);
            if(i>=4&&i<44)Rail(p+a*10.18f,p+b*10.18f);
            if(i%4==0&&i!=0&&i!=24){
                var q=p+a*7.77f;
                Block(q+Y*1.94f,.193f,3.88f,.193f,ox);
                Block(q+Y*.38f,.28f,.76f,.28f,bronze);
                Beam(q+Y*3.81f,p+Y*3.81f+b*7.77f,.19f,.18f,wood);
                Beam(q+Y*2.63f,q+Y*4.16f-a*1.13f,.13f,.136f,wood);
                Beam(p+Y*5.9f+a*2.7f,p+Y*3.58f+a*8.88f,.129f,.181f,wood);
                if(i!=0&&i!=24){
                    var l=q-a*.32f+Y*2.4f;
                    Lantern(l,false);Bar(l+Y*.22f,l+Y*.22f+a*.39f,.024f,brass);
                }
            }
        }
        // A raised cowl keeps the central oculus open to daylight.
        Drum(p+Y*3.67f,p+Y*6,9.11f,2.73f,seaCopper,48,false);
        RingAt(p+Y*3.68f,9.11f,.23f,bronze,48);
        RingAt(p+Y*6,2.73f,.195f,gun,48);
        for(int j=0;j<12;j++){
            var a=Rad(j*PI/6);
            Bar(p+Y*5.98f+a*2.73f,p+Y*7.32f+a*2.73f,.089f,gun,8);
            Beam(p+Y*6+a*2.73f,p+Y*3.77f+a*9.11f,.084f,.11f,brass);
        }
        Drum(p+Y*7,p+Y*8.44f,3.67f,.159f,wetTeal,36);
        Bar(p+Y*8.37f,p+Y*9.68f,.11f,gilt,12);
        DraftPart("Weather room",2);
        // A timber ring of pigeonholes contains rolled chart records.
        for(int i=0;i<32;i++){
            var d=Rad(i*PI/16);var q=p+d*6.6f;var lateral=Rad(i*PI/16+PI/2);
            if(i<4||i>28||Abs(i-16)<3)continue;
            var h=i<16?2.03f:1.24f;
            Beam(q+Y*h*.5f-lateral*.65f,q+Y*h*.5f+lateral*.65f,.102f,h,wood);
            for(int k=0;k<(i<16?5:3);k++){
                var a=q+Y*(.174f+.392f*k)-d*.293f;
                Beam(a-lateral*.61f,a+lateral*.61f,.58f,.06f,umber);
                for(int j=-3;j<=3;j++){
                    if((i+2*j+k)%5==0)continue;
                    var end=a+Y*.109f+lateral*j*.157f-d*(.294f+.089f*Cos(j*i+k));
                    Bar(end,a+Y*.109f+lateral*j*.157f+d*.21f,.073f,j%3==0?bone:cream,8);
                    Drum(end-d*.004f,end,.04f,.04f,soot,6);
                    Drum(end+d*.09f,end+d*.13f,.076f,.076f,k==2?ox:tide,8,false);
                }
            }
        }
        DraftPart("Retired winds",2);
        WorkTable(p+Z*2.33f,6.46f,1.38f,.974f,wood);
        WorkTable(p-Z*2.47f-X,4.36f,1.42f,.84f,wood);
        foreach(int s in sides)WorkTable(p-Z*(2.47f+1.21f*s)-X,3.7f,.467f,.443f,plank);
        Beam(p-X*3.81f+Z*2.37f+Y*5.43f,p+X*3.81f+Z*2.37f+Y*5.43f,.088f,.112f,wood);
        for(int j=0;j<3;j++)RecordWind(p+Z*2.37f+X*(j-1)*2.08f+Y*.976f,j);
        var q0=p-Z*2.33f-X+Y*.86f;
        Block(q0,2.41f,.025f,.89f,cream);
        foreach(int s in sides)Bar(q0+X*s*1.21f-Z*.47f+Y*.051f,q0+X*s*1.21f+Z*.47f+Y*.051f,.074f,shell,16);
        for(int i=0;i<40;i++){
            Vector3 Trace(int j)=>q0+X*(j*.056f-1.12f)+Y*.016f+Z*(.088f*Cos(.34f*j)+.168f*Sin(.49f*j+.14f*Sin(j*13)));
            Beam(Trace(i),Trace(i+1),.009f,.003f,ox);
        }
        Stoneware(q0-X*1.68f,.161f,glaze);Stoneware(q0+X*1.61f,.137f,tide);
        DraftPart("Chart bench",2);
        routes.Add(("Find the observatory",new[]{Loggia(18,0),Loggia(15,0),Loggia(10,0),Loggia(6,1),Loggia(0,1),Loggia(-3,1),Loggia(-6,0),Loggia(-9.24f,0)}));
        routes.Add(("Chart cases",new[]{Loggia(5,0),Loggia(4,-3),Loggia(1,-4.62f),Loggia(-3.4f,-4.33f),Loggia(-4.27f,-3.0f),Loggia(-4.31f,0)}));
        var path=new List<Vector3>();
        for(int j=0;j<=36;j++)path.Add(p+Rad(j*PI/18)*8.97f);
        routes.Add(("Windward veranda",path.ToArray()));
        Loop("Paper and air","Lower air",p+Y*5,6,18,.24f,1.16f);
    }
    void RecordWind(Vector3 foot,int n){
        var p=foot+Y*.116f;
        Block(foot+Y*.061f,1.48f,.122f,.893f,seaBlack);
        Bar(p,p+Y*.039f,.386f,brass,32);
        Bar(p+Y*.04f,p+Y*.792f,.339f,cream,40);
        Bar(p+Y*.791f,p+Y*.866f,.363f,bronze,32);
        Bar(p+Y*.868f,p+Y*.942f,.077f,gun);
        for(int j=0;j<=10;j++){
            var a=p+Y*(.101f+j*.06f);
            Drum(a-Y*.0025f,a+Y*.0025f,.341f,.341f,stone,40,false);
        }
        for(int j=0;j<32;j++){
            var a=p+Rad(j*PI/16)*.341f;
            Bar(a+Y*.06f,a+Y*.769f,.002f,tide,4);
        }
        var lantern=foot+Y*1.34f;
        Lantern(lantern,false);
        Bar(lantern+Y*.236f,lantern+Y*3.13f,.015f,brass,6);
        var lever=p+X*.56f;
        Bar(lever,lever+Y*.88f,.044f,brass,12);
        Bar(lever+Y*.32f,lever+Y*.411f,.069f,gun);
        var from=lever+Y*.371f-Z*.423f;
        for(int j=0;j<100;j++){
            Vector3 Ink(int k){
                float ang=-PI*.5f+k*PI/50;
                float h=.36f+.116f*Sin(k*.59f+n)+.131f*Cos(k*.81f+4*n)+.036f*Sin(k*3.07f);
                return p+Y*h+Rad(ang)*.347f;
            }
            Face(Ink(j)-Y*.007f,Ink(j)+Y*.007f,Ink(j+1)+Y*.007f,Ink(j+1)-Y*.007f,n==0?glaze:n==1?ox:indigo);
            if(j==0){Bar(from,Ink(j),.014f,gun);Bar(lever+Y*.368f,from,.029f,bronze);}
        }
        Block(foot-Z*.451f+Y*.082f,.77f,.127f,.038f,bronze);
        Lettering(new[]{"LEE","TURN","HIGH"}[n],foot-Z*.476f+Y*.076f,X,.074f,black);
    }
 }
}
