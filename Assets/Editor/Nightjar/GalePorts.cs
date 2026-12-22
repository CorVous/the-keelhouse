using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 Mouth(int i,float along,float height=0,float side=0){
        float y=i==6?LerpUnclamped(146.5f,walkH,(along+68)/332):walkH;
        return P(C+Width(seaZ[i])+along,y+height,seaZ[i]+side);
    }
    static readonly Color[] lintels={ox,tide,H("B24127"),H("336889"),H("A75B46"),H("C87D24"),H("8F4247"),H("266461"),indigo};
    static readonly string[] insideName={"HARBOUR","REEF SLIP","EAST LOCK","BATHS","CLAY","RAIN COMB","MOTH HOUSE","SPRINGS","HEAD REACH"};
    void OpenEast(){
        const string key="02  Starboard caisson wall";
        var body=GameObject.Find(Root+"/"+key).GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+key+".asset");
        if(!source)throw new Exception(key);
        var bores=new List<VoidSpace>();
        for(int i=1;i<seaZ.Length;i++)
            bores.Add(new VoidSpace(Mouth(i,-92),Mouth(i,219),7.08f,.55f,11.77f));
        bores.Add(new VoidSpace(P(958,89.35f,2846),P(1018,68.5f,2846),3.16f,1.21f,6.36f));
        bores.Add(new VoidSpace(P(1017,68.5f,2846),P(1067,68.5f,2846),1.52f,1.11f,5.12f));
        BoreBatch(body,source,bores,"Windward eight openings");
        Physics.SyncTransforms();
        for(int i=1;i<seaZ.Length;i++){
            Vector3 At(float x,float y=0,float z=0)=>Mouth(i,x,y,z);
            var tag=seaCalls[i];
            var color=lintels[i];
            float inside=i==6||i==8?-68:-83;
            var start=i==6?At(-68):i==8?At(-77):At(-105);var end=At(264);
            var stages=new[]{start,At(0),At(178),end,Shore(seaZ[i],-14.41f)};
            Span(tag+" passage",stages,13.86f,1.03f,1);
            routes.Add((tag+" street sill",new[]{end,Shore(seaZ[i],-10)}));
            // The liner laps the actual opening. Every exterior surface stays present.
            float lip=i==8?181:171;
            foreach(int s in sides){
                var a=At(inside,5.63f,s*7.42f);var b=At(lip,5.63f,s*7.42f);
                Beam(a,b,1.28f,12.91f,slate);
                Beam(a-Y*4.19f,b-Y*4.19f,1.51f,1.71f,color);
                Beam(a+Y*3.46f,b+Y*3.46f,1.67f,1.67f,gun);
                Beam(a-Y*3.15f,b-Y*3.15f,1.57f,.16f,brass);
                Beam(a-Y*5.87f,b-Y*5.87f,1.92f,1.06f,gun);
            }
            Beam(At(inside,12.05f),At(lip,12.05f),16.22f,1.52f,gun);
            for(int j=0;j<=10;j++){
                float x=Lerp(inside,lip,j/10f);
                foreach(int s in sides){
                    var a=At(x,0,s*6.5f);var b=a+Y*7.18f;
                    Beam(a,b,.73f,.63f,iron);
                    Beam(b,At(x,10.88f,s*3.31f),.81f,.71f,bronze);
                    Bar(a+Y*3,a+Y*5.16f,.162f,j%3==0?lamp:blueLamp,6);
                    Beam(a+Y*2.91f-Z*s*.36f,a+Y*2.91f+Z*s*.32f,.61f,.26f,brass);
                    if(j>0){
                        var c=At(Lerp(inside,lip,(j-1)/10f),7.91f,s*(i==3?4.17f:4.52f));
                        Bar(c,At(x,7.91f,s*(i==3?4.17f:4.52f)),i==3?.81f:.31f,color);
                        if(i==5||i==6||i==7)
                            Line(c-Y*1.4f,At(x,6.51f,s*4.52f),1.92f,.103f,rope);
                    }
                }
                Beam(At(x,10.89f,-3.61f),At(x,10.89f,3.61f),.93f,.88f,color);
            }
            foreach(int s in sides){
                float x=s==1?lip:inside;
                var pos=At(x,5.05f);
                Block(pos+Y*6.94f,3.38f,3.82f,20.61f,color);
                foreach(int t in sides){
                    Block(At(x,5.12f,t*8.44f),3.34f,12.1f,3.59f,color);
                    Bar(At(x+1.72f*s,3.23f,t*8.44f),At(x+1.72f*s,8.61f,t*8.44f),.474f,t>0?blueLamp:lamp);
                }
                var sign=At(x+1.72f*s,12.02f);
                Lettering(s==1?insideName[i]:tag+" QUAY",sign,Z*s,1.89f,cream);
            }
            FinishPart("Caisson "+tag,2);
            // The view frames on the seaward side belong to the same ribs as the railway viaduct.
            var foot=At(245,-5);
            Beam(At(lip,-3.55f),foot,8,3.35f,slate);
            Beam(At(lip,-32),foot,3.54f,3.62f,bronze);
            Beam(foot,end-Y*1.72f,5,1.77f,gun);
            Bar(P(end.x,-9,end.z),end-Y*2.51f,2.26f,iron);
            FinishPart("Caisson foot "+tag,1);
            Loop(tag+" air","Lower air",At(58,3),6,90,.34f,.61f+.063f*i);
        }
    }
    void FeederRoads(){
        // The cape passes around the gate fingers on the open water side.
        var cap=Shore(seaZ[0],-14.34f);
        var path=new[]{P(875,25,-3342),P(875,25,-3369),P(882,27,-3396),P(902,29,-3412),P(942,33,-3417),
            P(1030,41,-3417),P(1120,49,-3417),P(1200,57,-3417),P(1317,64,-3417),P(1350,67,-3400),P(1366,68.5f,-3370),
            P(1366,68.5f,-3312),P(1375,68.5f,-3286),P(1392,68.5f,-3272),cap};
        Span("Around the horns",path,6.6f,1.51f,1,98,-14);
        routes.Add(("Cape turn",new[]{cap-X*4,Shore(seaZ[0])}));
        var roads=new Keelhouse();roads.Paths(true);
        foreach(int i in new[]{1,2,3,4,7}){
            string route=i==1?"Harbour arm":i==7?"Spring arcade":"East lock";
            var ps=roads.routes.Find(r=>r.Item1==route).Item2;
            int z=seaZ[i];Vector3 p=Vector3.zero;
            for(int j=1;j<ps.Length;j++)if((ps[j-1].z-z)*(ps[j].z-z)<=0)p=Vector3.Lerp(ps[j-1],ps[j],InverseLerp(ps[j-1].z,ps[j].z,z));
            if(p==Vector3.zero)throw new Exception("Missing "+route);
            float w=i==1?6:i==7?6.5f:7;
            var a=p+X*(w-.91f);var b=Mouth(i,-105);
            float run=b.x-a.x;
            var span=new List<Vector3>{a,a+X*12};
            for(int k=1;k<=6;k++){
                float t=k/7f;
                span.Add(P(a.x+12+(run-47)*t,Lerp(a.y,b.y,t),z));
            }
            span.Add(b-X*23);span.Add(b);
            Span("Feeder "+seaCalls[i],span.ToArray(),6.1f,1.1f,1,108,-14,endBearing:.025f);
            routes.Add((seaCalls[i]+" arterial turn",new[]{p,a+X*7}));
            routes.Add((seaCalls[i]+" gallery joint",new[]{b-X*14,b+X*14}));
        }
        routes.Add(("Rain Comb to the sea",new[]{P(1541,walkH,625),P(1543.53f,walkH,625),P(1543.53f,walkH,640),Mouth(5,-82)}));
        routes.Add(("Mill to the sea",new[]{Mill(32,0,19),Mill(39,-.12f,19),Mouth(6,-68),Mouth(6,-51)}));
        var n=Mouth(8,-77);
        Span("From Head Reach",new[]{P(778.7f,150,2846),P(790,150,2846),P(843,131,2846),P(901,110,2846),P(959,89,2846),P(1018,68.5f,2846)},5.5f,1.51f,1,64,-16);
        Span("Between intake piles",new[]{P(1017.94f,68.5f,2846),n+X},2.21f,.77f,0);
        foreach(int s in sides){
            Beam(P(970,88.11f,2846+s*3.29f),P(1018,71.43f,2846+s*3.29f),.53f,8.88f,slate);
            Beam(P(1018,71.22f,2846+s*1.71f),P(1065,71.22f,2846+s*1.71f),.47f,6.24f,glaze);
        }
        Beam(P(970,91.88f,2846),P(1018,75.22f,2846),6.74f,1.04f,slate);
        Beam(P(1017,73.8f,2846),P(1066,73.8f,2846),4.04f,.67f,iron);
        for(int i=0;i<6;i++)Block(P(1021+i*8,73.33f,2846),.28f,.26f,2.61f,lamp);
        FinishPart("Northern inspection sleeve",2);
        routes.Add(("Head Reach turn",new[]{P(774,150,2846),P(789,150,2846)}));
        routes.Add(("Intake turn",new[]{P(1015,69.54f,2846),P(1018,68.5f,2846),P(1022,68.5f,2846)}));
        routes.Add(("North joint",new[]{n-X*4,n+X*7}));
    }
 }
}
