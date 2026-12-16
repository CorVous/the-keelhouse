using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void FoundryRoad(){
        var walk=GameObject.Find(GaleRoot+"/Sea walk 748").GetComponent<MeshFilter>();
        var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Sea walk 748.asset");
        BoreBatch(walk,src,new List<VoidSpace>{new VoidSpace(Found(13,0),Found(17,0),5.02f,-.005f,3)},"Bell gate");
        var e=Shore(1748);
        routes.Add(("Gale to Bell",new[]{Shore(1748,0,9.52f),Shore(1757,0,9.52f),Shore(1792)+Y*.032f,Shore(1795),Shore(1795,7.63f),Shore(1748,7.63f),Found(18,0)}));
        routes.Add(("Springs crossing",new[]{Mouth(7,-112),Mouth(7,-85),Mouth(7,0),Mouth(7,175),Mouth(7,264),e,Found(38,0)}));
        routes.Add(("Continue on the promenade",new[]{Shore(1691,7.63f),Shore(1788,7.63f)}));
        Block(Found(24.96f,0,-.579f),20.13f,1.157f,10,stone);
        Rail(Found(15,5),Found(35,5));Rail(Found(15,-5),Found(25.57f,-5));Rail(Found(30.43f,-5),Found(35,-5));
        Block(Found(48.5f,8,-.623f),27,1.246f,72,stone);
        Rail(Found(35,-28),Found(35,-5));Rail(Found(35,5),Found(35,44));
        Rail(Found(35,44),Found(62,44));Rail(Found(62,44),Found(62,4));Rail(Found(62,-4),Found(62,-28));Rail(Found(35,-28),Found(62,-28));
        Block(Found(75.57f,0,-.622f),27.21f,1.244f,8,slate);
        foreach(int s in sides)Rail(Found(62,s*4),Found(89,s*4));
        var road=new[]{Found(93,-66),Found(93,-35),Found(93,-4),Found(93,4),Found(93,37),Found(93,94),Found(93,142),Found(93,158)};
        Span("Sounding walk",road,8,1.038f,0,0,-17,(j,s)=>j==3&&s<0);
        foreach(int j in new[]{0,7}){
            var v=Z*(j==0?-1:1);var a=road[j];var b=a+v*3;
            Block(a+v*1.48f-Y*.52f,8,1.04f,3.04f,plank);
            Rail(b-X*4,b+X*4);
            foreach(int s in sides)Rail(a+X*s*4,b+X*s*4);
        }
        for(int j=0;j<=10;j++){
            var a=Found(93,-64+j*22,-1.91f);
            Beam(a-X*4.38f,a+X*4.38f,.93f,1.23f,marine);
            Bar(P(a.x,-16,a.z),a,1.21f,slate,10);
            foreach(int s in sides)Beam(a-Y*7,a+X*s*3.72f,.58f,.66f,bronze);
        }
        foreach(int j in new[]{-25,-8,14,40}){
            var a=Found(48.5f,j,-2.46f);
            Beam(a-X*14,a+X*14,1.82f,2.48f,gun);
            foreach(int s in sides){
                var b=a+X*s*10.5f;
                Drum(P(b.x,-14,b.z),b,2.7f,1.56f,slate,12);
                Beam(b-Y*9,a,1.44f,1.39f,bronze);
            }
        }
        Beam(Found(59,0,-2),Found(93,0,-2),3.54f,1.55f,gun);
        Beam(Found(59,-8,-16),Found(78,0,-2),1.35f,1.44f,bronze);
        Beam(Found(93,2,-13),Found(75,0,-2),1.39f,1.47f,gun);
        Beam(Found(24,0,-2.01f),Found(38,0,-2.01f),4,1.78f,gun);
        BellPart("Moulding floor",2);
        routes.Add(("Between the furnaces",new[]{Found(29,0),Found(42,0),Found(60,0),Found(73,0),Found(93,0)}));
        var ramp=new[]{Found(28,-4.96f),Found(28,-17,3.36f),Found(28,-44,11.83f),Found(28,-60.04f,16)};
        Span("Pitch ramp",ramp,4.86f,.721f,0);
        routes.Add(("Turn toward the listening room",new[]{Found(28,0),ramp[0],ramp[1]}));
        Block(Found(43,-68.5f,15.46f),38,1.081f,17,stone);
        foreach(int s in sides)Rail(Found(43+s*19,-77,16),Found(43+s*19,-60,16));
        Rail(Found(24,-60,16),Found(25.57f,-60,16));Rail(Found(30.43f,-60,16),Found(31.57f,-60,16));Rail(Found(36.43f,-60,16),Found(62,-60,16));
        Rail(Found(24,-77,16),Found(62,-77,16));
        foreach(int x in new[]{28,42,59})foreach(int z in new[]{-63,-74}){
            var a=Found(x,z,14.12f);
            Drum(P(a.x,-14,a.z),a,2.29f,1.18f,slate,12);
            Beam(a-X*4,a+X*4,1.51f,1.69f,marine);
            Beam(a-Y*12,Found(43,z,14),1.22f,1.21f,bronze);
        }
        foreach(int z in new[]{-17,-44}){
            var a=Found(28,z,z==-17?2.11f:10.61f);
            Bar(P(a.x,-13,a.z),a,.986f,slate,12);
            Beam(a-X*2.71f,a+X*2.71f,.919f,1.18f,marine);
        }
        BellPart("Listening terrace",2);
        var climb=new[]{Found(34,-60.03f,16),Found(34,-39,20.76f),Found(34,-17,25.16f),Found(34,1,30),Found(34,7,30),Found(40,7,30),Found(49.14f,7,30)};
        Span("Maintenance stair",climb,4.86f,.711f,0);
        routes.Add(("Between stairs",new[]{ramp[2],ramp[3],Found(28,-64,16),Found(34,-64,16),climb[0],climb[1]}));
        for(int j=0;j<3;j++){
            float z=climb[j+1].z-1748;
            var a=climb[j+1]-Y*1.19f;
            Beam(a-X*2.64f,a+X*2.64f,.884f,1.05f,gun);
            var b=Found(28,z,(j==0?11:3)-1.1f);
            if(j==2)b=Found(37,8,-.6f);
            else b+=X*3;
            Beam(a+X*2,b,.43f,.51f,bronze);
            if(j<2)Beam(a-X*2,b,.48f,.54f,gun);
        }
        BellPart("Climb supports",1);
    }
 }
}
