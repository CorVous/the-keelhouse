using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const float NorthDeck=28.074074f;
    static float BenchLevel(float z)=>z<176?11.31f+(z-172)*.048f:z<186?11.502f-.0502f*(z-176):
        11-23*Clamp01((z-186)/88)+(NorthDeck+12)*Clamp01((z-470)/166);
    static Vector3 U(float x,float h,float z)=>P(222+x,BenchLevel(z)+h,z);
    static Vector2[] RoofCut={new Vector2(-3.28f,2.86f),new Vector2(-2.81f,3.72f),new Vector2(-1.59f,4.29f),
        new Vector2(0,4.49f),new Vector2(1.59f,4.29f),new Vector2(2.81f,3.72f),new Vector2(3.28f,2.86f)};
    void WaterCollars(){
        // Partition the continuous sea surface around the two dry crossings. The
        // cut follows the changing section of the roof at the waterline.
        var sea=GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshFilter>();
        const float tideY=-.608f;
        void Strip(float x,float u,float a,float b){
            if(u>x&&b>a)Face(P(x,tideY,a),P(x,tideY,b),P(u,tideY,b),P(u,tideY,a),tide);
        }
        float zmin=-46000;
        Strip(-46000,218.72f,-46000,46000);Strip(225.28f,46000,-46000,46000);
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
        sea.sharedMesh=WorksMesh("Water around both heads");
    }
    void Underside(){
        WaterCollars();
        var zs=new SortedSet<float>{172,176,182,186,274,470,636,644,673};
        for(int i=186;i<636;i+=4)zs.Add(i);
        var z=zs.ToArray();
        for(int i=1;i<z.Length;i++){
            float a=z[i-1],b=z[i];
            Vector3[] Floor(float q)=>new[]{U(-3.28f,-.55f,q),U(3.28f,-.55f,q),U(3.28f,0,q),U(-3.28f,0,q)};
            Join(Floor(a),Floor(b),stone,new[]{deep,slate,gun,slate});
            if(i==1)Cap(Floor(a),iron,false);
            if(i==z.Length-1)Cap(Floor(b),iron,true);
            if(a<182||a>=644)continue;
            for(int j=1;j<RoofCut.Length;j++){
                var c=RoofCut[j-1];var d=RoofCut[j];
                Face(U(c.x,c.y,a),U(c.x,c.y,b),U(d.x,d.y,b),U(d.x,d.y,a),j<3||j>4?slate:bone);
            }
            foreach(int s in sides){
                bool port=a>=274&&a<470&&(s>0||a>=326&&a<398);
                void Side(float lo,float hi,Color c){
                    float x=s*3.28f;
                    var u=U(x,lo,a);var v=U(x,hi,a);var w=U(x,hi,b);var t=U(x,lo,b);
                    if(s>0)Face(u,v,w,t,c);else Face(t,w,v,u,c);
                }
                Side(-.04f,port?.53f:2.86f,port?glaze:stone);
                if(port)Side(2.64f,2.86f,glaze);
            }
        }
        FinishPart("Immersed tube and dry ramps",1,1);
        foreach(int s in sides){
            float x=s*3.28f;
            float a=s<0?326:274,b=s<0?398:470;
            Face(U(x,.53f,a),U(x,2.64f,a),U(x,2.64f,b),U(x,.53f,b),wax);
            Face(U(x,.53f,b),U(x,2.64f,b),U(x,2.64f,a),U(x,.53f,a),wax);
        }
        FinishPart("Thick pressure panes",-2,1);
        for(int j=1;j<z.Length;j++){
            float a=z[j-1],b=z[j];
            if(a<182||a>=644)continue;
            foreach(int s in sides){
                Beam(U(s*2.85f,.77f,a),U(s*2.85f,.77f,b),.074f,.067f,brass);
                Beam(U(s*3.11f,.48f,a),U(s*3.11f,.48f,b),.36f,.12f,ox);
                if(a>274&&a<470){
                    Beam(U(s*3.11f,2.67f,a),U(s*3.11f,2.67f,b),.3f,.16f,bronze);
                    foreach(int side in sides){
                        Beam(U(s*3.16f,2.13f,a),U(s*3.16f,2.63f,a+side*.46f),.21f,.17f,bronze);
                        Beam(U(s*3.16f,1.01f,a),U(s*3.16f,.58f,a+side*.42f),.21f,.17f,bronze);
                    }
                }
                Block(U(s*3.18f,1.4f,a),.34f,3.06f,.27f,gun);
                Beam(U(3.12f*s,.79f,a),U(2.84f*s,.79f,a),.056f,.056f,bronze);
                Beam(U(s*1.54f,.018f,a),U(s*1.54f,.018f,b),.072f,.027f,ochre);
                Bar(U(s*1.64f,4,a),U(s*1.64f,4,b),.115f,ox,8);
            }
            if(a<636&&((int)a-186)%8!=0)continue;
            for(int k=1;k<RoofCut.Length;k++){
                var c=RoofCut[k-1];var d=RoofCut[k];
                Beam(U(c.x,c.y,a),U(d.x,d.y,a),.32f,.36f,iron);
            }
            Block(U(0,3.47f,a),5.61f,.135f,.186f,iron);
            Bar(U(-.76f,3.29f,a),U(-.76f,3.5f,a),.047f,gun);
            Lantern(U(-.76f,3.17f,a),false);
        }
        // Anchors are founded on the same seabed as the exterior nursery racks.
        for(int j=190;j<656;j+=24){
            float h=BenchLevel(j);
            foreach(int side in sides){
                float x=222+side*2.72f;
                Drum(P(x,-37,j),P(x,h-.46f,j),1.19f,.57f,slate,9);
                Beam(P(x,h-1,j),P(222,h-6,j),.39f,.54f,iron);
            }
            Block(U(0,-.72f,j),8.27f,.6f,1.56f,ox);
        }
        FinishPart("Pressure frames",2,1);
        var path=z.Where(q=>q<=670).Select(q=>U(0,0,q)).ToList();path.Add(U(0,0,670));
        routes.Add(("Inner neck entrance",new[]{P(207,11,160),P(221.47f,11,166.83f),U(0,0,172),U(0,0,176),U(0,0,183)}));
        routes.Add(("Underside",path.ToArray()));
        Span("North return",new[]{U(-3,0,670),P(195,NorthDeck,670),P(166,NorthDeck,670),P(133,NorthDeck,670),P(98.3f,NorthDeck,670)},4.84f,.57f,1,34,-36);
        routes.Add(("Gauge walk join",new[]{U(0,0,670),P(200,NorthDeck,670),P(92,NorthDeck,670)}));
        Rail(U(-3.1f,0,174),U(-3.1f,0,182));Rail(U(3.1f,0,174),U(3.1f,0,182));
        Rail(U(-3.12f,0,644),U(-3.12f,0,667.5f));Rail(U(3.12f,0,644),U(3.12f,0,672.69f));Rail(U(-3.12f,0,672.69f),U(3.12f,0,672.69f));
        FinishPart("Head rails",2);
        for(int j=274;j<470;j+=4){
            for(int k=0;k<13;k++)Block(U(0,.016f,j+(k+.5f)*4/13f),2.88f,.03f,.298f,Shade(plank,R(.78f,1.12f)));
            foreach(int s in sides)for(int k=0;k<4;k++)Block(U(s*(1.71f+.315f*k),.023f,j+2),.296f,.042f,3.99f,wood);
        }
        FinishPart("Floating dry floor",0,1);
        Berths();OysterFarm();
        Loop("Water on outer skin","Runoff",U(3,2,271),1.5f,25,.3f,.66f);
        Loop("Under the pumps","Lower air",U(-3,1,362),3,45,.38f,1.49f);
        Loop("Tools on the rack","Shell chimes",U(-2,2,415),1.6f,14,.25f,.74f);
    }
    void Berths(){
        // A six-hour watch. The quilt hangs against the cold side of the casing.
        var red=H("B33221");
        foreach(int s in sides){
            float zz=303+s*1.19f;
            Block(U(-2.32f,.47f,zz),1.12f,.85f,.088f,wood);
            Block(U(-2.88f,1.56f,zz),.145f,3.12f,.148f,plank);
            Beam(U(-2.89f,2.35f,zz),U(-1.98f,2.9f,zz),.1f,.11f,wood);
            for(int j=0;j<4;j++)Block(U(-1.75f,.2f+j*.126f,zz*.5f+151.5f),.099f,.08f,.92f,plank);
        }
        Block(U(-2.34f,.51f,303),1.18f,.19f,2.39f,plank);
        Block(U(-2.29f,.696f,303),1.07f,.189f,2.26f,wax);
        Block(U(-2.32f,.836f,302.21f),.85f,.153f,.42f,bone);
        Block(U(-2.32f,.819f,303.49f),1.066f,.116f,1.36f,red);
        Block(U(-1.81f,.683f,303.49f),.084f,.38f,1.36f,ox);
        Block(U(-2.26f,2.93f,303),1.52f,.14f,2.76f,wood);
        Block(U(-2.97f,1.58f,303),.115f,2.23f,2.28f,wood);
        PlaceTile(1,U(-2.89f,1.786f,303),1.92f,Quaternion.identity,1);
        PlaceTile(0,U(-2.94f,1.53f,297.86f),1.32f,Quaternion.identity,1);
        foreach(int s in sides)Block(U(-3,1.58f,297.86f+s*.41f),.15f,2.08f,.11f,wood);
        Block(U(-2.62f,.89f,298.94f),.92f,.11f,3.92f,plank);
        foreach(float zz in new[]{297.14f,300.73f})foreach(float xx in new[]{-2.27f,-2.93f})Block(U(xx,.49f,zz),.12f,.89f,.123f,wood);
        Lantern(U(-2.42f,1.147f,300.27f),false);
        for(int j=0;j<6;j++){
            float q=298.65f+.209f*j;
            var p=U(-2.38f,.944f,q);
            Drum(p,p+Y*.139f,.068f,.09f,j%2==0?glaze:wax,12);
            Bar(p+Y*.14f,p+Y*.146f,.077f,gun,12);
            for(int k=0;k<=j;k++){
                var a=p+Y*.132f;
                Bar(a,a+P(R(-.055f,.055f),R(.054f,.191f),R(-.052f,.052f)),.011f,reed,6);
            }
        }
        // A stove with a vent running into a common exhaust and a copper water kettle.
        var stove=U(-2.37f,0,305.54f);
        Block(stove+Y*.51f,.69f,.894f,.83f,iron);
        Block(stove+P(.35f,.56f,0),.033f,.33f,.512f,lamp);
        for(int i=-2;i<=2;i++)Block(stove+P(.38f,.56f,.093f*i),.031f,.36f,.017f,gun);
        Block(stove+Y*.98f,.81f,.088f,.941f,slate);
        Bar(stove+P(-.26f,.99f,-.29f),stove+P(-.26f,3.83f,-.29f),.091f,gun,10);
        Drum(stove+Y*1.03f,stove+Y*1.24f,.19f,.121f,bronze,18);
        Eyelet(stove+Y*1.27f,.146f,.023f,.035f,gun,18);
        Bar(stove+Y*1.1f,stove+P(.08f,1.287f,.281f),.036f,brass,8);
        for(int j=0;j<5;j++){
            var v=U(-1.94f,2.59f,299.27f+j*.31f);
            Bar(v,v+Y*1.39f,.012f,rope,5);Drum(v-Y*.16f,v,.099f,.163f,ox,10);
            for(int k=0;k<8;k++){
                var q=v+Horiz(k*.7854f)*.127f;
                Beam(q,q+Horiz(k*.7854f)*R(.074f,.18f)-Y*R(.08f,.43f),.048f,.026f,moss);
            }
        }
        FinishPart("Sleepers and sample station",0,1);
        routes.Add(("Bunk and stove",new[]{U(0,0,296),U(-1.54f,0,298),U(-.94f,0,302),U(-1.23f,0,306),U(0,0,309)}));
        foreach(int s in sides)for(int j=0;j<3;j++){
            float q=358+j*6;
            var a=U(s*2.26f,0,q);
            Block(a+Y*.26f,1.37f,.48f,2.92f,stone);
            Bar(a+Y*1.57f-Z*1.41f,a+Y*1.57f+Z*1.41f,.53f,glaze,16);
            foreach(int side in sides){
                var p=a+Z*side*.96f;
                Block(p+Y*.74f,.83f,.72f,.19f,iron);
                Bar(p+Y*1.57f,p+Y*1.57f+.14f*Z,.659f,bronze,16);
            }
            Bar(a+Y*1.57f,a+Y*3.11f,.24f,ox,10);
            Bar(a+Y*3.11f,U(s*2.26f,3.11f,q+5.99f),.249f,bronze,12);
            var wheel=a-X*s*.706f+Y*1.57f;
            Bar(wheel,a+Y*1.57f,.044f,gun,8);Eyelet(wheel,.344f,.04f,.034f,ox,20);
            for(int k=0;k<5;k++)Bar(wheel,wheel+P(0,Sin(k*PI*.4f),Cos(k*PI*.4f))*.33f,.024f,brass,6);
        }
        for(int j=0;j<2;j++){
            var a=U(-2.33f,.04f,411+j*5);
            Block(a+Y*.49f,.94f,.95f,3.69f,glaze);
            Block(a+Y*1.019f,1.02f,.09f,3.84f,brass);
            for(int k=0;k<5;k++){
                var v=a+Z*(k-2)*.68f;
                Drum(v+Y*1.078f,v+Y*1.19f,.29f,.24f,bone,14);
                for(int t=0;t<6;t++)Drum(v+Y*1.19f,v+Y*1.19f+.27f*Horiz(t*PI/3)+Y*R(.06f,.25f),.085f,.029f,j==0?rose:wax,6);
            }
        }
        FinishPart("Brine pumps and sorting trays",2,1);
    }
    void OysterFarm(){
        // Submerged longlines, suspended from surface floats with weight stones at the bottom.
        foreach(int s in sides){
            for(int j=0;j<5;j++){
                float q=282+41*j,t=222+s*(10+j%2*5);
                var a=P(t,-2,q);
                Bar(a-Z*18,a+Z*18,.32f,wood,10);
                for(int k=-5;k<=5;k++){
                    var b=a+Z*k*3.4f;
                    if(k%2==0){
                        Bar(b,b+Y*1.32f,.145f,iron,7);
                        Drum(b+Y*.7f,b+Y*1.94f,.795f,.49f,ochre,12);
                        Bar(b+Y*1.94f,b+Y*2.09f,.32f,iron,10);
                    }
                    float len=R(12,22);
                    var end=b-Y*len+X*R(-1.8f,1.8f);
                    Bar(b,end,.061f,rope,6);
                    Bar(end,end-Y*.65f,.42f,slate,8);
                    for(float h=R(0,2);h<len;h+=R(.83f,2.47f)){
                        var c=Vector3.Lerp(b,end,h/len);
                        int n=3+j%3;
                        for(int u=0;u<n;u++){
                            var d=Horiz(2*PI*u/n+h);
                            var edge=c+d*R(.35f,1.23f)+Y*R(.02f,.81f);
                            float rad=R(.24f,.57f);
                            Vector3 Lip(float ang)=>edge+Vector3.Cross(Y,d)*(Cos(ang)*rad)+Y*(Sin(ang)*rad*.37f);
                            for(int r=0;r<6;r++){
                                var g=Lip(PI*r/3);var v=Lip(PI*(r+1)/3);
                                Face(c,g,v,c,r<3?pearl:stone);
                                Face(g,edge-Y*.034f,edge-Y*.034f,v,((k+u)%3==0)?rose:salt);
                            }
                        }
                    }
                }
            }
        }
        Block(P(222,-37,363),218,1,333,deep);
        FinishPart("Submerged shell gardens",3,2,false);
    }
 }
}
