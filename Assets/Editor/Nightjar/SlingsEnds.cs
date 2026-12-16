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
    void ShellEnds(){
        // The southern tip carries a quiet rest facing the cross bridge.
        SpanM("Tail walk",3.14f,0,Loom(3,-9.96f),P(440,154,-1529),P(454,147,-1561),P(439,137,-1592),P(451,137,-1632),P(456,141,-1645),P(456,141,-1656.08f));
        var rest=P(456,141,-1662);
        StageM(rest,14,12,new[]{(3,0f,3.54f)},deckM);
        foreach(int s in sides)BraceToStone(rest+P(s*5,-.79f,5),-Y+Z*.69f,.49f);
        WorkTable(rest+X*4,.914f,4.52f,.48f,dryOak);
        foreach(int s in sides){
            var p=rest+X*(s*5.33f)-Z*3.9f;
            Bar(p,p+Y*4.97f,.106f,gun);
            Beam(p+Y*4.97f,p+Y*4.41f+Z*3.77f,.153f,.147f,bronze);
        }
        for(int i=0;i<14;i++){
            Vector3 Pt(int j,float d)=>rest+P((j-7)*.761f,4.97f-.62f*Sin(PI*j/14)-d*.56f,-3.9f+d*3.77f);
            Face(Pt(i,0),Pt(i+1,0),Pt(i+1,1),Pt(i,1),i%3==0?goldM:cream);
        }
        MendPart("Far awning",2,true);
        routes.Add(("Under the hem",new[]{rest+Z*6.38f,rest,rest-Z*5.05f,rest+X*4-Z*4.86f}));
        Loop("High lip","High wind",rest,7,54,.31f,1.21f);
        var rim=P(491,128,-1316);
        SpanM("Along the nacre",3.96f,0,LookM(0,6.94f),P(431,164.7f,-1437),P(442,159,-1413),P(438,150,-1385),
            P(458,143,-1369),P(458,139,-1351),P(486,130,-1332),P(491,128,-1327),rim-Z*6.92f);
        StageM(rim,16,14,new[]{(2,0f,4.36f),(3,0f,4.29f)},navyM);
        foreach(int s in sides)BraceToStone(rim+P(6*s,-.71f,-5.5f),-Y-Z*.56f,.68f);
        var mouth=P(621,115,-1061);
        StageM(mouth,16,14,new[]{(2,0f,4.29f),(3,0f,4.39f)},deckM);
        foreach(int s in sides)BraceToStone(mouth+P(6*s,-.71f,5.6f),-Y+Z*.61f,.688f,true);
        MendPart("Facing ends",1,true);
        routes.Add(("North lip",new[]{rim-Z*7.35f,rim,rim+Z*7.32f}));
        routes.Add(("South lip",new[]{mouth-Z*7.4f,mouth,mouth+Z*7.25f}));
        var flying=SpanM("Between the shells",3.86f,4,rim+Z*6.94f,P(491,128,-1300),P(499,127,-1279),
            P(543,118,-1216),P(567,113,-1176),P(615,114,-1103),P(621,115,-1081),mouth-Z*6.93f);
        SuspendM(flying);
        Loop("Tension stay","Cable strain",P(567,116,-1176),6,49,.17f,.74f);
        SpanM("Seed tunnel",3.98f,2,mouth+Z*6.96f,P(621,115,-1047),P(608,115,-1022),P(613,108,-999),
            P(632,104,-978),NurseryM(0,-15.96f));
        SeedIsland();
        SpanM("From the nursery",3.98f,2,NurseryM(0,15.93f),P(632,104,-931),P(650,105,-903),P(647,112,-866),
            P(640,112,-851),P(640,112,-837.94f));
        var crown=P(640,112,-832);
        StageM(crown,15,12,new[]{(2,0f,4.38f),(1,0f,4.65f)},deckM);
        foreach(int s in sides)BraceToStone(crown+P(5*s,-.81f,-5.7f),-Y-Z*.79f,.61f,true);
        MendPart("Orchard head",1,true);
        routes.Add(("East turn",new[]{crown-Z*6.31f,crown,crown+X*7.96f}));
        var lockP=Physics.RaycastAll(P(875,26,-960),-Y,21).Where(h=>h.collider.name.StartsWith("11  Walking")).OrderBy(h=>h.distance).First().point;
        var east=SpanM("East descent",4.26f,3,crown+X*7.44f,P(663,111,-832),P(688,105,-837),P(715,94,-864),P(735,83,-897),
            P(749,74,-934),P(780,57,-968),P(827,39,-976),P(859,25,-961),lockP);
        SupportEast(east);
        routes.Add(("East lock join",new[]{lockP-X*.47f,lockP,P(879,20,-960),P(877.02f,20,-930)}));
    }
    static Vector3 RailSideM(Vector3[] run,int j)=>Vector3.Cross(Y,run[Min(run.Length-1,j+1)]-run[Max(0,j-1)]).normalized;
    void SuspendM(Vector3[] run){
        int l=RoundToInt(run.Length*.102f),r=RoundToInt(run.Length*.901f);
        Vector3 Point(int i,int s)=>run[i]+RailSideM(run,i)*s*2.31f;
        // Towers lean back onto the temporary collars on the rims. No columns in the navigation slot.
        foreach(int j in new[]{l,r}){
            bool first=j==l;
            var deck=first?P(491,127,-1316):P(621,114,-1061);
            foreach(int s in sides){
                var p=Point(j,s);var q=deck+X*s*6;
                var heel=q+P(0,-12,first?-18:18);
                BraceToStone(heel,-Y,.81f,!first);
                Beam(q,heel,1.33f,1.16f,bronze);
                Beam(heel,p-Y*1.14f,1.46f,1.42f,gun);
                Beam(p-Y*1.18f,p+Y*35,.99f,1.08f,copper);
                Beam(q,p-Y*.91f,.8f,.94f,slipBlue);
                Bar(q,p+Y*34,.317f,iron,10);
                Block(p+Y*34.5f,1.61f,1.83f,1.63f,ochre);
            }
            Beam(Point(j,-1)+Y*33,Point(j,1)+Y*33,.82f,.93f,gun);
        }
        foreach(int s in sides){
            Vector3 High(int j){
                float t=(float)(j-l)/(r-l);
                var a=Point(j,s);
                a.y=Lerp(run[l].y,run[r].y,t)+34.5f-24f*4*t*(1-t);
                return a;
            }
            for(int j=1;j<run.Length;j++){
                var a=Point(j-1,s);var b=Point(j,s);
                Beam(a-Y*.94f,b-Y*.94f,.49f,.781f,gun);
                if(j<=l||j>r)continue;
                // Keep hangers outside the path even as the deck bows across the channel.
                Bar(High(j-1),High(j),.211f,umberM);
                if((j-l)%4==0){
                    var top=High(j);
                    var q=Point(j,s)-Y*.78f;
                    Bar(top,q,.073f,bronze);
                    if(s==1&&(j-l)%16==0)Beam(High(j),High(j)-RailSideM(run,j)*4.62f,.17f,.158f,gun);
                    Beam(q,run[j]-Y*.77f,.264f,.36f,gun);
                }
            }
        }
        MendPart("Backstays",1,true);
    }
    void SupportEast(Vector3[] run){
        float d=0;
        for(int i=1;i<run.Length;i++){
            var a=run[i-1];var b=run[i];d+=(b-a).magnitude;
            foreach(int s in sides)Beam(a+RailSideM(run,i-1)*s*1.98f-Y*1.21f,b+RailSideM(run,i)*s*1.98f-Y*1.21f,.673f,1.5f,gun);
            if(d<37||i>run.Length-6)continue;
            d=0;var top=b-Y*2.08f;var toe=P(top.x,-11,top.z);
            Drum(toe,top,3.61f,1.16f,stone,12);
            Bar(top-Y*8,top-Y*5,1.75f,bronze,12);
            Beam(top-RailSideM(run,i)*2.62f,top+RailSideM(run,i)*2.62f,.84f,.9f,bronze);
            foreach(int s in sides)Beam(top-Y*10,run[Clamp(i+s*6,0,run.Length-1)]-Y*1.47f,.74f,.81f,copper);
        }
        MendPart("Tide feet",1,true);
    }
 }
}
