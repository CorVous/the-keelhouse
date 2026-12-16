using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    const string MoOut=LcOut+"/Molt";
    static readonly Vector3 moCorner=P(121,8.58f,228.426f),moCross=P(124,1.25f,257),moEnd=P(145,1.25f,329);
    void MoBuild(){
        var gauge=routes.First(r=>r.Item1=="Lace gauge ramp").Item2;
        var pier=P(114,2,326);var fork=P(130,1.25f,306);
        var loom=P(120.2f,1.25f,279.5f);var yard=P(121,8.55f,217.5f);
        flPads.AddRange(new[]{moCorner,moCross,moEnd,pier,fork,loom,yard});
        var south=LcAxis(2,198);var gap=LcAxis(2,260);
        // Narrow access stays entirely in the free span between the two existing bents.
        FlWay("Molt underpass",gap,P(99,1.25f,257.2f),P(112,1.25f,257),moCross);
        FlDeck("Molt crossing",moCross);
        FlWay("Molt cut",moCross,P(124,1.3f,252),P(121,8.53f,230),moCorner);
        FlWay("Molt to the yard",moCorner,P(121,8.55f,223.75f));
        FlWay("Molt southern road",south,P(94,2.09f,198),P(111.3f,6.26f,197),P(121,8.43f,206),P(121,8.55f,211.25f));
        MoPier("sun",yard,18,13,3,2);
        MoPier("hanks",loom,12,15,2,3);
        FlWay("Molt rake",moCross,P(120.2f,1.25f,268),P(120.2f,1.25f,272.25f));
        FlWay("Molt strand",P(120.2f,1.25f,286.75f),P(120.2f,1.25f,291),P(127,1.25f,298),fork);
        FlDeck("Molt elder",fork);
        FlWay("Molt north",fork,P(130,1.3f,320),P(127,1.7f,326),pier);
        FlWay("Molt back room",fork,P(141,1.25f,309),P(145,1.25f,319),moEnd);
        FlDeck("Molt shell seat",moEnd);
        var top=moEnd+Z*4.35f;var bottom=top+Z*15.9f-Y*3.83f;
        TideRamp("Molt wade",bottom,top,1.53f);
        routes.Add(("Molt swim",new[]{Vector3.Lerp(bottom,top,.28f),top,moEnd}));
        routes.Add(("Molt arrival from market",new[]{gap-X*2,gap,gap+X*3.8f}));
        routes.Add(("Molt arrival from cloth",new[]{south-X*2,south,south+X*3.9f}));
        routes.Add(("Molt upper crossing",new[]{moCorner-X*2.3f-Y*.17f,moCorner,moCorner+X*2.3f+Y*.18f}));
        routes.Add(("Molt through sun",new[]{P(121,8.48f,207),yard,moCorner,P(121,8.53f,230)}));
        routes.Add(("Molt through loom",new[]{P(120.2f,1.25f,270),loom,P(120.2f,1.25f,289)}));
        routes.Add(("Molt to Spool",new[]{pier-X*6,pier,pier+X*5.2f-Y*.12f}));
        MoTrestles(gauge,"Gauge");
        MoTrestles(routes.First(r=>r.Item1=="Molt southern road").Item2,"south");
        MoTrestles(routes.First(r=>r.Item1=="Molt cut").Item2,"cut");
        MoSeat();MoHouse();MoYard();
        MoBank();
    }
    void MoPier(string label,Vector3 o,float w,float d,int cols,int rows){
        var hx=X*w*.5f;var hz=Z*d*.5f;
        Block(o-Y*.206f,w,.408f,d,srDark);
        for(int j=0;j<=rows;j++){
            var c=o+Z*((j/(float)rows-.5f)*(d-.86f));
            Beam(c-hx-Y*.58f,c+hx-Y*.58f,.38f,.42f,srDark);
            for(int a=0;a<=cols;a++){
                var p=c+X*((a/(float)cols-.5f)*(w-.94f));
                Bar(P(p.x,-7,p.z),p-Y*.31f,.263f,srDark,8);
                Bar(p-Y*1.06f,p-Y*.84f,.284f,bronze,8);
                foreach(int s in sides){
                    if(a+s>=0&&a+s<=cols)Beam(p-Y*2.11f,p+X*s*1.73f-Y*.757f,.215f,.205f,srPine);
                    if(j+s>=0&&j+s<=rows)Beam(p-Y*2.32f,p+Z*s*1.54f-Y*.416f,.18f,.186f,srTeal);
                }
                if(j<rows&&o.y>4){
                    var q=p+Z*((d-.86f)/rows);
                    Beam(p-Y*1.09f-X*.23f,q-Y*6.88f-X*.23f,.2f,.232f,srPine);
                    Beam(q-Y*1.09f+X*.23f,p-Y*6.88f+X*.23f,.2f,.232f,srDark);
                }
            }
        }
        SrPart("Lace Molt "+label+" support",0,true);
        int n=CeilToInt(d/.31f);
        for(int j=0;j<n;j++)for(int a=0;a<cols;a++){
            var p=o-hx-hz+Y*.017f+Z*(d*j/n)+X*(w*a/cols);
            var r=X*(w/cols-.014f);var t=Z*(d/n-.011f);
            WetBoard(p,p+r,p+r+t,p+t,Shade(srPine,.74f+.12f*Sin(2.77f*j+a)));
        }
        SrPart("Lace Molt "+label+" boards");
    }
    void MoTrestles(Vector3[] path,string name){
        float run=0;
        Vector3 Across(int j)=>Vector3.Cross(Y,path[Min(path.Length-1,j+1)]-path[Max(0,j-1)]).normalized;
        for(int j=1;j<path.Length;j++){
            var a=path[j-1];var b=path[j];var r=Across(j-1);var s=Across(j);
            run+=(b-a).magnitude;
            foreach(int side in sides)Beam(a+r*(side*1.29f)-Y*.43f,b+s*(side*1.29f)-Y*.43f,.246f,.397f,srDark);
            if(run<=8&&j<path.Length-1)continue;
            run=0;
            if(name=="Gauge"&&j==path.Length-1)continue;
            if(name=="cut"&&b.z<231)continue;
            Beam(b-s*2.12f-Y*.728f,b+s*2.12f-Y*.728f,.443f,.372f,srPine);
            float drop=Min(6.21f,b.y+.9f);
            var dir=Vector3.Cross(s,Y);
            foreach(int side in sides){
                var top=b+s*1.64f*side;
                var baseP=P(top.x,-6,top.z);
                Beam(top-Y*.61f,baseP,.396f,.403f,srDark);
                Beam(top-Y*.86f,baseP+s*side*1.13f,.255f,.278f,srPine);
                if(drop>2.12f)Beam(top-Y*1.08f+dir*side*.214f,b-s*1.64f*side-Y*drop+dir*side*.214f,.19f,.2f,srPine);
                if(b.y>9)Beam(top-Y*(drop+.39f)+dir*side*.214f,b-s*1.64f*side-Y*(b.y+.7f)+dir*side*.214f,.19f,.2f,srPine);
                foreach(float y in new[]{.81f,drop}){
                    Bar(top-Y*(y+.155f),top-Y*(y-.155f),.296f,wetIron,8);
                    foreach(int t in sides)Bar(top-Y*y+s*side*.231f+dir*.101f*t,top-Y*y+s*side*.319f+dir*.101f*t,.052f,bronze,6);
                }
            }
            Beam(b-s*1.94f-Y*drop,b+s*1.94f-Y*drop,.222f,.209f,srTeal);
        }
        SrPart("Lace Molt beams "+name,0,true);
    }
    void MoSeat(){
        var c=moEnd+X*2.84f;
        for(int t=-3;t<=3;t++){
            Vector3 Bowl(float j)=>moEnd+P(3.26f*Cos(.257f*j),0,3.26f*Sin(.257f*j));
            var a=Bowl(t-.49f);var b=Bowl(t+.49f);
            Beam(a+Y*.469f,b+Y*.469f,.682f,.116f,srPine);
            Beam(a+Y*.839f+(a-moEnd)*.099f,b+Y*.839f+(b-moEnd)*.099f,.089f,.337f,srTeal);
            var p=Bowl(t);
            Bar(p,p+Y*.425f,.132f,bronze,7);
            Bar(p+(p-moEnd)*.091f,p+(p-moEnd)*.105f+Y*.983f,.055f,srDark,6);
        }
        var stem=c-X*1.27f-Z*1.39f;
        Bar(stem,stem+Y*.524f,.095f,srDark,9);Bar(stem+Y*.505f,stem+Y*.582f,.493f,srPine,24);
        SrPart("Lace Molt quiet return",0,true);
        Stoneware(stem+Y*.583f+Z*.222f,.134f,srCloth,false);
        Stoneware(stem+Y*.583f-Z*.184f,.134f,srTeal,false);
        WetTag(7);Lantern(stem+Y*.758f+X*.201f,false);
        SrPart("Lace Molt tea");routes.Add(("Molt tea",new[]{moEnd,c-X*.69f}));
    }
 }
}
