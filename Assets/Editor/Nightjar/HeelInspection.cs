using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void OilShelf(){
        var path=new List<Vector3>();
        const float level=22.87f;
        for(int i=0;i<24;i++){
            float a=120+5*i,b=a+5;
            Vector3 At(float t,float r)=>AtGate(t,r,level);
            Vector3[] Deck(float t)=>new[]{At(t,19.06f)-Y*.37f,At(t,22.24f)-Y*.37f,At(t,22.24f),At(t,19.06f)};
            var l=Deck(a);var r=Deck(b);
            Join(l,r,gun,new[]{gun,bronze,i%4==0?ochre:slate,gun});
            Rail(l[3],r[3]);
            if(i!=11&&i!=12)Rail(l[2],r[2]);
            if(i==0)Rail(l[2],l[3]);if(i==23)Rail(r[2],r[3]);
            if(i%2==0||i==23){
                var anchor=At(a,17.71f)-Y*2.9f;
                Beam(anchor,l[2]-Y*.54f,.171f,.248f,iron);
                Beam(At(a,17.54f)-Y*.46f,l[2]-Y*.46f,.251f,.34f,slate);
            }
            // Stand 54 cm back from the rail at each end, within reach of the last tray.
            path.Add(At(i==0?a+1.5f:a,20.69f));if(i==23)path.Add(At(b-1.5f,20.69f));
        }
        routes.Add(("Oil shelf",path.ToArray()));
        var start=AtGate(180,31.08f,25);var end=AtGate(180,22.15f,level);
        Vector3[] End(Vector3 p,float w)=>new[]{p+Z*w-Y*.29f,p-Z*w-Y*.29f,p-Z*w,p+Z*w};
        Join(End(start,2.7f),End(end,1.91f),slate,new[]{iron,copper,stone,gun});
        foreach(int s in sides){
            var q=start+Z*2.7f*s;var v=end+Z*1.91f*s;
            Rail(q,v);Beam(q-Y*.38f,v-Y*.38f,.193f,.342f,gun);
            var foot=q-X*.28f;
            Bar(foot,foot+Y*1.737f,.076f,gun);
            Lantern(foot+Y*1.91f,false);
        }
        routes.Add(("Down to the oil",new[]{AtGate(180,33.39f),start,end,AtGate(180,20.69f,level)}));
        FinishPart("Oil shelf and gangway",2,3);
        // Sample glasses at three clock positions show the tilt in the oil bath.
        foreach(int degrees in new[]{124,142,222}){
            var d=Rad(degrees*Deg2Rad);var u=Vector3.Cross(Y,d);
            var p=AtGate(degrees,19.23f,level);
            var basePt=p-d*.59f;
            Beam(basePt-Y*.34f,basePt+Y*2.29f,.166f,.264f,gun);
            Beam(basePt+Y*2.28f,p+d*.25f+Y*2.28f,.137f,.138f,gun);
            Lantern(p+d*.228f+Y*2.02f,false);
            Beam(p-u*1.217f+Y*1.33f,p+u*1.217f+Y*1.33f,.51f,.095f,wood);
            for(int j=-1;j<=1;j++){
                var q=p+u*.401f*j+Y*1.382f;
                float amount=.235f+.038f*j+.095f*Cos(degrees*Deg2Rad);
                Bar(q,q+Y*amount,.114f,ochre,12);
                Drum(q+Y*amount,q+Y*.426f,.114f,.09f,glaze,12);
                Bar(q+Y*.426f,q+Y*.49f,.073f,umber,10);
                for(int k=0;k<4;k++){
                    var a=q+d*.114f+Y*(.07f+.067f*k);
                    Bar(a-u*.056f,a+u*.054f,.007f,cream,4);
                }
            }
            var panel=p-Y*.02f;
            Beam(panel-u*1.12f+Y*.74f,panel+u*1.12f+Y*.74f,.265f,.44f,deep);
            Lettering(degrees==124?"LOW":degrees==142?"HALF":"HIGH",panel+Y*.74f+d*.153f,-u,.244f,cream);
        }
        // The one missing meal token is in a shallow tray on the last gauge.
        var point=AtGate(222,19.23f,level)+Y*1.409f+Rad(222*Deg2Rad+PI*.5f)*.893f;
        Drum(point-Y*.029f,point,.183f,.181f,gun,16);
        RingAt(point+Y*.031f,.093f,.057f,gilt,18);
        FinishPart("Oil sample glasses",2,3,false);
        Loop("Drip tray","Runoff",AtGate(221,17.7f,22.5f),.72f,8,.111f,.69f);
        WindowSeat();
    }
    void WindowSeat(){
        // Past the mullions, a narrow tea break perch faces the open sea.
        Vector3 At(float x,float h,float z)=>Pivot(25)+P(x,h,-z);
        var l=AtGate(290,37.15f);var r=AtGate(295,37.15f);
        var u=At(12.81f,0,39.75f);var v=At(15.74f,0,39.75f);
        Vector3[] Cut(Vector3 a,Vector3 b)=>new[]{b-Y*.38f,a-Y*.38f,a,b};
        Join(Cut(l,r),Cut(u,v),plank);
        Rail(l,u);Rail(r,v);
        Block(At(14.275f,-.191f,43.57f),2.93f,.382f,7.67f,wood);
        Rail(u,At(12.81f,0,47.41f));Rail(v,At(15.74f,0,47.41f));
        Block(At(14.76f,-.23f,50.04f),9.13f,.46f,5.44f,plank);
        Rail(At(10.28f,0,47.44f),At(12.81f,0,47.44f));
        Rail(At(15.74f,0,47.44f),At(19.25f,0,47.44f));
        foreach(float x in new[]{10.28f,19.25f}){
            Rail(At(x,0,47.44f),At(x,0,52.65f));
            Beam(At(x,-.57f,52.62f),At(x,-8.15f,39),.29f,.41f,gun);
        }
        Rail(At(10.28f,0,52.65f),At(19.25f,0,52.65f));
        foreach(float x in new[]{12.82f,15.74f}){
            Beam(At(x,-.52f,34.65f),At(x,-.52f,52.61f),.29f,.43f,gun);
            Beam(At(x,-.55f,39.21f),At(x,-6,33.14f),.248f,.31f,bronze);
            Beam(At(x,-.55f,47.61f),At(x,-6,37.3f),.248f,.31f,bronze);
        }
        WorkTable(At(17.37f,0,48.42f),2.47f,.687f,.462f,plank);
        Block(At(17.37f,.649f,48.13f),2.47f,.627f,.083f,wood);
        FinishPart("Tea break outside",0,3);
        var p=At(18.227f,.466f,48.48f);
        Stoneware(p,.119f,cream);
        var flask=p+X*.197f;
        Bar(flask,flask+Y*.321f,.082f,tide,12);Bar(flask+Y*.321f,flask+Y*.41f,.058f,cream,10);
        Lantern(At(10.36f,1.26f,51.88f),false);
        FinishPart("First light flask",2,3,false);
        Loop("Sea slot","Lower air",At(14,1.3f,52),1.1f,18,.264f,1.47f);
        routes.Add(("Tea break",new[]{AtGate(292.5f,33.39f),AtGate(292.5f,37.15f),At(14.25f,0,39.75f),At(14.25f,0,51.61f),At(17.44f,0,51.61f),At(17.44f,0,49.49f)}));
    }
 }
}
