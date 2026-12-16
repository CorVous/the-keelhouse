using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void CapeHead(){
        var mf=GameObject.Find(GaleRoot+"/Around the horns frames").GetComponent<MeshFilter>();
        var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Around the horns frames.asset");
        BoreBatch(mf,src,new List<VoidSpace>{new VoidSpace(Horn(0)-Z*2,Horn(0)-Z*5,3.23f,.45f,2.1f)},"Cape gateway");
        var cap=Shore(-3272,-14.34f);
        Vector3[] old={P(875,25,-3342),P(875,25,-3369),P(882,27,-3396),P(902,29,-3412),P(942,33,-3417),
              P(1030,41,-3417),P(1120,49,-3417),Horn(0),P(1200,57,-3417),P(1317,64,-3417),P(1350,67,-3400),P(1366,68.5f,-3370),
              P(1366,68.5f,-3312),P(1375,68.5f,-3286),P(1392,68.5f,-3272),cap,Shore(-3272)};
        routes.Add(("Around the horns",old));
        routes.Add(("From Cape",new[]{cap,Shore(-3272,7.63f),Shore(-3225,7.63f),Shore(-3225),Shore(-3228)+Y*.032f,Shore(-3263,0,9.52f),Shore(-3272,0,9.52f)}));
        Vector3 JoinRoad(int s,float t)=>Vector3.Lerp(Horn(s*3.2f)-Z*3.23f,CP(s*3.2f,10.06f),t);
        for(int j=0;j<10;j++){
            Vector3[] Section(float t){
                var a=JoinRoad(-1,t);var b=JoinRoad(1,t);
                return new[]{a,b,b-Y*.57f,a-Y*.57f};
            }
            Join(Section(.1f*j),Section(.1f*(j+1)),stone);
        }
        foreach(int s in sides)Rail(JoinRoad(s,0),JoinRoad(s,1));
        Block(CP(0,16,-.47f),42,.94f,12,stone);
        foreach(int s in sides){
            Rail(CP(3.2f*s,10),CP(21*s,10));Rail(CP(s*21,10),CP(s*21,22));
            Rail(CP(s*21,22),CP(s*7.13f,22));Rail(CP(s*3.87f,22),CP(0,22));
            foreach(int d in new[]{11,20}){
                var a=CP(17*s,d,-2.02f);
                Beam(a,CP(0,d,-2.02f),1.62f,1.94f,gun);
                Beam(a-Y*12,CP(0,d,-2.06f),1.64f,1.64f,bronze);
                Drum(P(a.x,-17,a.z),a,2.12f,1.23f,slate,10);
            }
        }
        CapePart("Winch deck",2);
        routes.Add(("Branch to boathouse",new[]{Horn(0),Horn(0)-Z*3.21f,CP(0,10.1f),CP(0,12)}));
        foreach(int s in sides)routes.Add(("Board "+s,new[]{CP(0,12),CP(5.5f*s,12),CP(5.5f*s,19),CP(5.5f*s,22),Slip(5.5f*s,25)}));
    }
    void Ways(){
        foreach(int sign in sides){
            var pts=new List<Vector3>();
            foreach(float d in new[]{22,30,37,40,50,53,57,70,90,110,132,136,158,178,199,217,232,236,241})pts.Add(Slip(sign*5.5f,d));
            Span(sign==1?"Port walk":"Starboard walk",pts.ToArray(),3.26f,.48f,0,0,-16,(j,s)=>
                (sign==1&&j==3&&s==1)||(s==-sign&&(sign==1?(j==6||j==17):j==11)));
            var end=pts[pts.Count-1];
            Landing(sign,end);
            for(int j=0;j<=13;j++){
                var a=Slip(sign*5.5f,24+j*16,-1.12f);
                Drum(P(a.x,-19,a.z),a,.88f,.477f,slate,8);
                Beam(a-X*1.89f,a+X*1.89f,.42f,.62f,bronze);
                Beam(a-Y*4.3f,a+X*sign*1.58f,.339f,.397f,gun);
                if(j<13 ){
                    if(j==4||j==10)Beam(a-Y*14,a-Z*16-Y*12.45f,.31f,.36f,ox);
                    else Beam(a-Y*6,a-Z*16-Y*3.52f,.29f,.36f,ox);
                }
            }
            CapePart(sign==1?"Port piles":"Starboard piles",1);
        }
        for(int track=-1;track<=1;track++){
            int x=15*track;
            Vector3 W(float offset,float s,float h)=>Slip(x+offset,s,h-2.26f);
            foreach(int sign in sides){
                float u=sign*1.96f;
                Beam(W(u,22,-.62f),W(u,260,-.62f),.45f,1.13f,marine);
                Beam(W(u,22,-.1f),W(u,260,-.1f),.61f,.15f,peel);
                Beam(W(u,22,.036f),W(u,260,.036f),.195f,.114f,brass);
            }
            for(int j=0;j<=14;j++){
                int s=25+16*j;
                var a=W(0,s,-1.53f);
                Beam(a-X*2.64f,a+X*2.64f,.58f,.85f,peel);
                foreach(int side in sides){
                    var b=a+X*side*2.35f;
                    Drum(P(b.x,-15,b.z),b,.714f,.46f,slate,8);
                    Beam(b-Y*3.2f,a,.216f,.311f,gun);
                    if(j<14){
                        // At the crosswalks, carry the diagonal below the walking deck.
                        if(track==0&&(j==4||j==10))
                            Beam(b-Y*12,b-Z*16-Y*9.52f,.31f,.279f,bronze);
                        else Beam(b-Y*5.4f,b-Z*16-Y*3.54f,.24f,.22f,bronze);
                    }
                }
            }
            CapePart("Launch rail "+track,1);
            for(int j=0;j<=91;j++){
                float s=23+2.5f*j;
                var p=W(0,s,-.294f);
                Bar(p-X*1.89f,p+X*1.89f,.173f,gun,6);
                Drum(p-X*1.31f,p+X*1.31f,.292f,.292f,j%4==1?cork:wood,10,false);
                foreach(int k in sides)Bar(p+X*k*1.29f,p+X*k*1.41f,.318f,bronze,8);
            }
            CapePart("Rollers "+track,4,false);
        }
    }
    static Vector3 Bilge(float x,float d,float h=0)=>Slip(x,d,h-7.83f);
    void Recovery(){
        // The lower walk follows the underside of the occupied track.
        var first=new[]{Slip(7.08f,55),Slip(9.61f,55),Slip(9.61f,60),Slip(9.61f,71,-3.11f),Slip(9.61f,89,-7.83f),Bilge(9.61f,94),Bilge(6,94),Bilge(1.44f,94),Bilge(-1.44f,94),Bilge(-6,94),Bilge(-9.61f,94),Bilge(-9.61f,99),Slip(-9.61f,129),Slip(-9.61f,134),Slip(-7.08f,134)};
        Span("Under the rollers",first,2.88f,.467f,0,0,-15,(j,s)=>j==8&&s<0);
        for(int j=0;j<2;j++){
            float x=j==0?9.61f:-9.61f;
            var road=j==0?new[]{first[2],first[4]}:new[]{first[11],first[12]};
            for(int m=0;m<=2;m++){
                var a=Vector3.Lerp(road[0],road[1],m*.5f)-Y*.82f;
                Bar(P(a.x,-12,a.z),a,.56f,gun,8);
                Beam(a-X*1.72f,a+X*1.72f,.46f,.61f,bronze);
            }
            var f=Bilge(x,94)-Y*.96f;
            Beam(f,Bilge(0,94)-Y*.96f,.86f,.81f,gun);
            Bar(P(f.x,-14,f.z),f,.55f,slate,8);
        }
        CapePart("Cradle crosshead",4);
        routes.Add(("Below port",new[]{Slip(5.5f,55),first[0],first[1]}));
        routes.Add(("Above starboard",new[]{first[13],first[14],Slip(-5.5f,134)}));
        var low=new[]{Bilge(0,94)-Z*1.406f,Bilge(0,113),Bilge(0,145),Bilge(0,177),Bilge(0,197)+Z*1.408f};
        Span("Keel return",low,2.88f,.46f,0);
        var west=new[]{Bilge(-7.07f,197),Bilge(-1.44f,197),Bilge(1.44f,197),Bilge(5.5f,197),Bilge(9.61f,197),Bilge(9.61f,205),Slip(9.61f,230),Slip(9.61f,234),Slip(7.08f,234)};
        Span("Tide crossing",west,2.88f,.46f,0,0,-16,(j,s)=>j==2&&s<0);
        routes.Add(("Swing into shelter",new[]{Bilge(0,190),low[4],Bilge(0,197),west[1],west[0]}));
        routes.Add(("Underpass turn",new[]{Bilge(0,94),low[0],low[1]}));
        routes.Add(("Rejoin port",new[]{west[7],west[8],Slip(5.5f,234)}));
        for(int d=105;d<=185;d+=16){
            var p=Bilge(0,d)-Y*.812f;
            Beam(p-X*2.38f,p+X*2.38f,.47f,.612f,bronze);
            foreach(int s in sides){
                Beam(p+X*1.77f*s,p+X*1.97f*s+Y*5.11f,.11f,.12f,gun);
                if((d%32==9)==(s>0)){
                    Lantern(p+X*1.65f*s+Y*2.92f,false);
                    Bar(p+X*1.65f*s+Y*3.16f,p+X*1.94f*s+Y*3.16f,.028f,brass,6);
                }
            }
        }
        Beam(Bilge(-7.1f,197)-Y*.93f,Bilge(9.61f,197)-Y*.93f,.52f,.69f,bronze);
        foreach(var a in new[]{west[0],west[4],west[6]}){
            var p=a-Y*.93f;
            Bar(P(p.x,-12,p.z),p,.56f,gun,8);
            Beam(p-X*1.63f,p+X*1.63f,.54f,.66f,bronze);
        }
        CapePart("Suspended service walk",4);
        BoatLights();
        Loop("Sea under the launch","Runoff",Bilge(0,200),4,39,.51f,.67f);
        Loop("Under the ways","Cable strain",Bilge(1,142),3,27,.16f,.59f);
    }
 }
}
