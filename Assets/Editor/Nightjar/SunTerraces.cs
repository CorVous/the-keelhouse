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
    const float StepSun=4.25f;
    void CitrusWays(){
        // Open just the eastern rail at each new threshold, in both geometry and collision.
        foreach(int level in new[]{0,1}){
            string id=(level==0?"Port Wash ":"Port Dry ")+"78 frames";
            var filter=GameObject.Find("/"+GillRoot+"/"+id).GetComponent<MeshFilter>();
            var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+id+".asset");
            var holes=new List<VoidSpace>();
            foreach(int z in level==0?new[]{-24,24}:new[]{-24}){
                var p=GillWalk(z-1110,level);
                holes.Add(new VoidSpace(p,p+X*5,2.14f,.15f,2.81f));
            }
            BoreBatch(filter,src,holes,"Sun "+id);
            var qs=new List<Vector3>();
            for(int z=-1158;z<=-1056;z+=6)qs.Add(GillWalk(z,level));
            routes.Add(("Continuity "+level,qs.ToArray()));
        }
        for(int i=0;i<3;i++){
            float h=-i*StepSun,x=i==0?0:i==1?13:23;
            var doors=new List<(int,float,float)>();
            if(i==0)doors.AddRange(new[]{(0,-24f,4.2f),(0,24f,4.2f),(1,4f,4.32f),(1,-20f,3.08f)});
            else if(i==1)doors.AddRange(new[]{(0,0f,3.1f),(1,20f,3.1f)});
            else doors.AddRange(new[]{(0,0f,3.1f),(3,0f,3.05f)});
            StageM(LCit(x,0,h),i==0?16:10,64,doors.ToArray(),i==0?H("B7946F"):H("AA8C6B"));
            SunPart("Orchard floor "+i,3,true);
        }
        foreach(int sign in sides){
            int z=24*sign;var g=GillWalk(-1110+z,0);
            var path=new[]{g+X*1.88f,g+X*6,LCit(-8.05f,z)};
            Span("Low bridge "+sign,path,4.09f,.52f,0);
            routes.Add(("Entry "+sign,new[]{g,g+X*6,LCit(0,z)}));
            SunBoard(g+X*7,Z,"LEMON HOUSE",.44f,2);
            for(int j=0;j<=4;j++){
                var p=Vector3.Lerp(path[0],path[2],j/4f);
                Beam(p-Y*.69f,p-Y*2.61f,.29f,.304f,jBrass);
                if(j<4)Beam(p-Y*2.51f,Vector3.Lerp(path[0],path[2],(j+1)/4f)-Y*.71f,.29f,.3f,jDark);
            }
            Beam(path[0]-Y*2.51f,path[2]-Y*2.51f,.29f,.41f,jDark);
            SunPart("Entry iron "+sign,2,false,false);
        }
        routes.Add(("Upper garden",new[]{LCit(0,-30),LCit(0,30)}));
        routes.Add(("Peel room",new[]{LCit(0,-6.67f),LCit(-3.96f,-6.67f),LCit(-3.96f,-18),LCit(-3.96f,-24),LCit(0,-24)}));
        for(int k=0;k<2;k++){
            float x=8+k*10,h=-StepSun*k,z=k==0?-20:20;
            var path=new[]{LCit(x-.086f,z,h),LCit(x+2.02f,z,h),LCit(x+2.02f,z*.84f,h),LCit(x+2.02f,z*.16f,h-StepSun),LCit(x+2.02f,0,h-StepSun),LCit(x+4.35f,0,h-StepSun+.033f)};
            Span("Fruit ramp "+k,path,2.8f,.27f,0,0,-9,(j,s)=>j==1||j==path.Length-1);
            float a=k==0?0:15.7f,b=k==0?15.7f:25.8f;
            routes.Add(("Top gate "+k,new[]{LCit(a,z,h),path[0],path[1]}));
            routes.Add(("Foot "+k,new[]{path[4],path[5],LCit(b,0,h-StepSun)}));
            routes.Add(("Row "+k,new[]{LCit(b,-30,h-StepSun),LCit(b,30,h-StepSun)}));
            for(int j=1;j<10;j++){
                var f=Vector3.Lerp(path[2],path[3],j/10f);
                Beam(f-Y*.47f,f-X*2.51f-Y*.47f,.17f,.26f,jDark);
                Beam(f-Y*.56f,f-X*2.67f-Y*2.44f,.16f,.174f,bronze);
            }
            SunPart("Ramp ties "+k,2);
        }
        StageM(LCit(69,4),9,9,new[]{(0,0f,4.3f),(1,0f,4.3f),(3,0f,4.34f)},limewash);
        SunPart("Three ways",3,true,false);
        var road=SunRoad;var gate=road-X*5.14f;
        var crossing=new List<Vector3>{gate,gate-X*9};
        for(int j=1;j<=26;j++)crossing.Add(Vector3.Lerp(gate-X*9,LCit(82,4),j/26f));
        crossing.Add(LCit(73.44f,4));
        Span("From West Lock",crossing.ToArray(),4.2f,.58f,1,36,-15);
        routes.Add(("West Lock entry",new[]{road,gate-X*6}));
        SunBoard(gate-X*8,Z,"LEMON HOUSE",.464f,2.07f);
        SunPart("Road arch",2,false,false);
        Span("Viaduct",new[]{LCit(64.56f,4),LCit(46,4),LCit(28,4),LCit(8.03f,4)},4.2f,.67f,0);
        Span("To the sun",new[]{LCit(69,8.44f),LCit(69,26.08f)},4.23f,.71f,0);
        routes.Add(("Kitchen to Lock",new[]{LCit(-4,4),LCit(80,4)}));
        routes.Add(("To the bearing",new[]{LCit(69,4),LCit(69,30),LCit(75,31),LCit(75,38),LCit(83,38)}));
        StageM(LCit(69,38),24,24,new[]{(2,0f,4.31f),(1,0f,3.86f)},H("CB9F6D"));
        SunPart("Mirror apron",3,true,false);
        routes.Add(("Behind the mirror",new[]{LCit(69,30),LCit(60,30),LCit(60,46),LCit(77,46),LCit(77,38)}));
        SunBoard(LCit(82,4),Z,"PORT GALLERY",.44f,2.04f);
        SunPart("Viaduct sign",2,false,false);
        var start=GillWalk(-1134,1);
        var high=new[]{start+X*1.94f,start+X*6,LCit(-8,-24,78),LCit(4,-24,78),LCit(13,-27,77),LCit(21,-40,73),LCit(27,-67,65),LCit(36,-78,61),LCit(54,-84,56),LCit(78,-83,49),LCit(96,-72,43),LCit(107,-51,36),LCit(109,-24,28),LCit(109,8,19),LCit(105,28,13),LCit(99,36,9),LCit(89,38,4.1f),LCit(84,38,0),LCit(80.91f,38)};
        // Distribute the descent by length, keeping level landings at both doors.
        float len=0;for(int i=4;i<high.Length-1;i++)len+=Vector3.Distance(high[i],high[i-1]);
        float d=0;var prior=high[3];
        for(int i=4;i<high.Length-1;i++){
            d+=Vector3.Distance(high[i],prior);prior=high[i];
            float y=LCit(0,0).y+78*(1-d/len);
            high[i].y=y;
        }
        high[high.Length-2].y=LCit(0,0).y;
        Span("Mirror inspection",high,3.81f,.68f,0,0,-9,(j,s)=>j==1);
        routes.Add(("High gate",new[]{start,high[1]}));
        foreach(int sign in sides){
            // Both shoulders at every entrance, including the outer rail after the mesh cut.
            float offset=sign*.73f;
            foreach(int z in new[]{-24,24}){
                var at=GillWalk(z-1110+offset,0);
                routes.Add(($"Low side {z} {sign}",new[]{at,LCit(-11,z+offset),LCit(0,z+offset)}));
            }
            var top=GillWalk(-1134+offset,1);
            routes.Add(("High side "+sign,new[]{top,LCit(-5,-24+offset,78)}));
            routes.Add(("Viaduct side "+sign,new[]{LCit(0,4+offset),LCit(69,4+offset),LCit(81,4+offset)}));
            routes.Add(("West side "+sign,new[]{road+Z*offset,gate+Z*offset-X*7}));
            routes.Add(("Pier side "+sign,new[]{LCit(69+offset,4),LCit(69+offset,30)}));
        }
        SunBoard(start+X*8,Z,"SUN WALK",.4f,1.86f);
        SunPart("High iron",2,false,false);
        SunTrestles(high);
    }
    void SunBoard(Vector3 p,Vector3 axis,string txt,float k,float reach){
        float size=(txt.Length*.72f+1.27f)*k*.5f;
        foreach(int sign in sides){
            var b=p+axis*sign*reach;
            Beam(b-Y*.3f,b+Y*3.79f,.144f,.15f,inkS);
            Beam(b+Y*2.74f,b+Y*3.37f-axis*sign*.67f,.061f,.074f,jBrass);
            GillLamp(b+Y*3.98f,.207f);
        }
        if(reach>size)Beam(p+Y*3.42f-axis*reach,p+Y*3.42f+axis*reach,.11f,.18f,jDark);
        GillSign(p+Y*3.42f,axis,txt,k,tealS);
    }
 }
}
