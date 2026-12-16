using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void OutletGallery(){
        Vector3 At(float x,float z)=>Air(x,z,insideH);
        string[] calls={"Turnmouth","Lee trumpet","Scallop"};
        var lintel=new List<Vector3>();
        lintel.Add(At(-196,-79));
        foreach(int z in new[]{-68,49,160}){
            lintel.Add(At(-196,z-2.12f));lintel.Add(At(-196,z+2.12f));
        }
        lintel.Add(At(-196,171));
        lintel.Insert(3,At(-196,-5));lintel.Insert(4,At(-196,5));
        Span("Landward collector",lintel.ToArray(),5.61f,.78f,0,0,-9,(j,s)=>s>0?(j==2||j==6||j==8):j==4);
        foreach(int z in new[]{-79,171}){
            float s=z<0?-1:1;
            Block(At(-196,z+s*.38f)-Y*.32f,5.6f,.64f,.79f,plank);
            Rail(At(-198.77f,z+s*.67f),At(-193.23f,z+s*.67f));
        }
        for(int i=0;i<3;i++){
            int z=scoops[i];var p=At(-196,z);
            Beam(p-X*2.91f-Y*1.12f,p+X*53-Y*1.12f,4.96f,1.26f,gun);
            var baseFoot=Air(-196,z,-78);
            Drum(baseFoot,p-Y*2,3.85f,1.28f,slate,12);
            foreach(int side in sides){
                Beam(p-Y*24,p+Z*side*23-Y*1.15f,.88f,.76f,bronze);
                Beam(p-Y*30,p+X*38-Y*1.15f,.97f,1.06f,gun);
            }
        }
        DraftPart("Leeward supports",1);
        for(int i=0;i<3;i++){
            int z=scoops[i],end=i==0?245:i==1?222:254;
            var runway=new List<Vector3>();
            foreach(int x in new[]{-193,-151,-98,-56,-14,28,70,112,146,151,162,190,211,end})
                runway.Add(At(x,z));
            var stem=runway[0]-X*.29f;runway[0]=stem;
            Span(calls[i]+" air walk",runway.ToArray(),4.19f,.49f,0,0,-9,(j,s)=>i==0&&j==9&&s>0);
            Block(At(end+.38f,z)-Y*.24f,.8f,.48f,4.19f,wood);
            Rail(At(end+.69f,z-2.07f),At(end+.69f,z+2.07f));
            routes.Add((calls[i]+" junction",new[]{At(-196,z),At(-189,z)}));
            for(int x=-140;x<=140;x+=28){
                var f=At(x,z);var center=ScoopHub(i)+X*(x-170);
                Beam(f-Y*.75f-Z*2.46f,f-Y*.75f+Z*2.46f,.31f,.69f,bronze);
                foreach(int side in sides){
                    var w=f+Z*side*2.38f;
                    var upper=center+DialDir(side*.269f)*(radii[i]-.32f);
                    Beam(w-Y*.91f,upper,.101f,.115f,brass);
                    Beam(w-Y*.86f,center-Y*(radii[i]-.17f),.22f,.31f,gun);
                    var l=w+Y*2.24f;
                    Bar(l-Z*side*.57f,l+Z*side*.24f,.05f,bronze);
                    Lantern(l-Z*side*.47f-Y*.19f,false);
                }
            }
            // The inspection balcony is a cantilever rooted inside the fixed throat.
            // Its chord and diagonal stays never touch the moving shell.
            int sections=i==1?10:13;
            for(int j=0;j<sections;j++){
                float start=Lerp(124,end,(float)j/sections);
                float finish=Lerp(124,end,(float)(j+1)/sections);
                foreach(int side in sides){
                    Vector3 Top(float x)=>At(x,z+side*1.77f)-Y*.79f;
                    Vector3 Low(float x)=>Top(x)-Y*(1.36f+1.11f*Sin(PI*InverseLerp(124,end,x)));
                    Beam(Top(start),Top(finish),.34f,.58f,seaBlack);
                    Beam(Low(start),Low(finish),.33f,.43f,wetTeal);
                    Beam(Low(start),Top(start),.24f,.27f,bronze);
                    Beam(Top(start),Low(finish),.25f,.28f,copper);
                    if(j==sections-1)Beam(Top(finish),Low(finish),.24f,.27f,bronze);
                }
            }
            for(int x=166;x<end-3;x+=13){
                var w=At(x,z);
                foreach(int s in sides){
                    var f=w+Z*2.03f*s;
                    Bar(f+Y*1.06f,f+Y*1.35f,.061f,brass);
                    Bar(f+Y*1.27f,f+Y*1.41f,.072f,blueLamp);
                }
            }
            DraftPart(calls[i]+" hangers",1,false);
            WindStation(i,end);
            Loop(calls[i]+" breath","Lower air",At(160,z)+Y*1.7f,6,44,.67f,.73f+i*.28f);
            Loop(calls[i]+" echo","Cable strain",At(-153,z)+Y*3.2f,4,28,.17f,.52f+.17f*i);
        }
    }
    void Turnbridge(){
        var inlet=new[]{Air(220,6.83f),Air(220,12),Air(220,39,6.1f),Air(220,62,12.04f),Air(220,76,15.83f),
            Air(216.5f,81.5f,15.83f),Air(211,82,15.83f),Air(206.5f,77,15.83f),Air(206,67,18.52f),Air(202,61,20.29f),Air(194,59,21.98f),Air(182.2f,59,deckH),Air(178,59,deckH)};
        Span("Trim stair",inlet,5.02f,.78f,0);
        routes.Add(("Street to stair",new[]{Air(220,0),inlet[1]}));
        routes.Add(("Draft street",new[]{Air(-119,0),Air(-105,0),Air(0,0),Air(178,0),Air(264,0),Shore(-1338,7.6f)}));
        routes.Add(("From Gale",new[]{Shore(-1338,7.6f),Shore(-1291,7.6f),Shore(-1291),Shore(-1294)+Y*.032f,Shore(-1329,0,9.52f),Shore(-1338,0,9.52f)}));
        Vector3 Deck(float x,float z)=>Air(x,z,deckH);
        Block(Deck(169,45)-Y*.681f,18.26f,1.36f,37,stone);
        Rail(Deck(160,26.6f),Deck(160,63.39f));
        Rail(Deck(160,63.39f),Deck(178,63.39f));
        Rail(Deck(178,63.39f),Deck(178,61.51f));Rail(Deck(178,56.49f),Deck(178,54));
        Rail(Deck(178,39),Deck(178,26.6f));
        Block(Deck(180.5f,46.5f)-Y*.692f,5,1.38f,15,stone);
        Rail(Deck(178,39),Deck(182.9f,39));Rail(Deck(182.9f,39),Deck(182.9f,54));Rail(Deck(182.9f,54),Deck(178,54));
        routes.Add(("At the controls",new[]{Deck(175.7f,51.9f),Deck(180,51.9f),Deck(179.26f,Crank.z+1338),Deck(180,40.42f),Deck(175.69f,40.42f),Deck(175.69f,35)}));
        Rail(Deck(160,26.6f),Deck(168,26.6f));Rail(Deck(172,26.6f),Deck(178,26.6f));
        for(int j=0;j<4;j++){
            var q=Deck(169,29+10*j)-Y*2;
            Beam(q-X*9,q+X*9,1.43f,1.51f,gun);
            Beam(q-X*79-Y*26,q+X*8,1.81f,1.73f,bronze);
            if(j==2)Beam(q-X*8-Y*12,q+X*13,.692f,1.31f,brass);
            Beam(q-X*67,q,1.74f,1.8f,gun);
        }
        for(int j=1;j<=9;j+=2){
            var a=inlet[j]-Y*1.27f;
            var d=Vector3.Cross(Y,inlet[j+1]-inlet[j-1]).normalized;
            Beam(a-d*2.81f,a+d*2.81f,.75f,1.1f,gun);
            Bar(P(a.x,-13,a.z),a,.887f,slate,10);
            foreach(int s in sides)Beam(a-Y*4,a+d*2.4f*s,.46f,.42f,bronze);
        }
        DraftPart("Turning floor",3);
        routes.Add(("Gear watch",new[]{Deck(180,59),Deck(175.7f,59),Deck(175.7f,56),Deck(175.7f,51.9f),Deck(164.37f,51.9f),Deck(164.37f,34),Deck(170,32),Deck(170,27)}));
        routes.Add(("Southern rail",new[]{Deck(164,34),Deck(176,34)}));
        var high=new[]{Deck(170,26.75f),Deck(170,22),Air(181,11,28),Air(188,-4,32),Air(185,-13,34),Air(176,-17,36),Air(158,-17,40),Air(150,-12,insideH),Air(148.5f,-6,insideH),Air(148.5f,21,insideH),Air(148.5f,47.03f,insideH)};
        Span("Salt bridge",high,3.91f,.67f,0);
        routes.Add(("Under the lintel",new[]{Deck(170,31),high[0],high[1]}));
        routes.Add(("Sleeve entry",new[]{high[9],Air(148.5f,49,insideH),Air(154,49,insideH)}));
        for(int j=2;j<=8;j+=2){
            var a=high[j]-Y*1.1f;
            var ray=Vector3.Cross(Y,high[j+1]-high[j-1]).normalized;
            Beam(a-ray*2.35f ,a+ray*2.35f,.63f,.81f,iron);
            var wall=a-X*63;
            Beam(wall-Y*11,a,.61f,.78f,bronze);Beam(wall,a,.63f,.55f,gun);
        }
        DraftPart("Salt bridge braces",1);
    }
 }
}
