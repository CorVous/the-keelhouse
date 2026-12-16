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
    static readonly int[][] lcRows={new[]{179,222,246,277,302,341},new[]{171,216,242,280,308,348},new[]{181,215,242,279,306,343}};
    static readonly float[] lcCols={-110,-53,75};
    static Vector3 LcAxis(int lane,float z)=>P(lcCols[lane]+4.55f*Sin(z*.063f+lane*4)+2.49f*Cos(z*.094f+lane*3),2,z);
    static Vector3 LcHome(int k){
        int lane=k/12,j=(k/2)%6;var p=LcAxis(lane,lcRows[lane][j]);float s=k%2==0?1:-1;
        return p-X*s*(14.3f+1.96f*Sin(k*1.384f))+Z*(1.94f*Cos(k*1.85f));
    }
    static Vector3 LcDeck(int s,float u,float z)=>P(9+s*u,2,z);
    static readonly int[] lcCross={198,260,326};
    void LcWays(Vector3[] homes){
        for(int lane=0;lane<3;lane++){
            var run=lcRows[lane].Concat(lcCross).OrderBy(z=>z).ToArray();
            var line=run.Select(z=>LcAxis(lane,z)).ToArray();
            flPads.AddRange(line);
            FlWay("Lace "+new[]{"Tenders","Lampwrights","Readers"}[lane],line);
            foreach(int z in run){
                var spot=LcAxis(lane,z);
                if(lcCross.Contains(z)){
                    FlDeck("Lace hinge "+lane+" "+z,spot);continue;
                }
                Block(spot-Y*.162f,5.1f,.34f,6.68f,srDark);
                foreach(int j in sides){
                    int index=12*lane+Array.IndexOf(lcRows[lane],z)*2+(j<0?1:0);
                    var p=homes[index];var q=p+X*(j*8.99f);
                    var a=spot-X*j*.39f;
                    Beam(a-Y*.17f,q-Y*.17f,3.66f,.34f,plank);
                    var start=spot+X*.62f*j;
                    routes.Add(("Doorway "+(index+1),new[]{start,spot,p+X*j*9.43f,p}));
                    if(LcHigh(index))routes.Add(("Stair link "+index,new[]{p,p+X*j*9.43f}));
                }
                SrPart("Lace throat "+lane+" "+z,0,true);
                for(int m=0;m<18;m++){
                    var a=spot+P(-2.55f,.041f,-3.34f+.371f*m);
                    WetBoard(a,a+X*5.1f,a+X*5.1f+Z*.36f,a+Z*.36f,Shade(plank,.88f+.12f*Sin(m*1.5f)));
                }
                foreach(int j in sides){
                    int index=12*lane+Array.IndexOf(lcRows[lane],z)*2+(j<0?1:0);
                    var p=homes[index]+X*j*9.1f;var d=p-spot;
                    var r=Vector3.Cross(Y,d).normalized*1.82f;
                    for(int m=0;m<14;m++){
                        var a=spot+d*(m/14f)+Y*.021f;var b=a+d*(.98f/14);
                        WetBoard(a-r,a+r,b+r,b-r,Shade(srPine,.88f+.09f*Cos(m*3)));
                    }
                }
                SrPart("Lace junction "+lane+" "+z);
            }
        }
        var gate=P(65.85f,5.02f,137.81f);var row=P(-43,5.02f,137.81f);
        FlWay("Lace from cloth",gate,gate+Z*4,P(66,2,168),LcAxis(2,181));
        FlWay("Lace from the net loft",row,row+Z*5,P(-48,2.11f,164),LcAxis(1,171));
        routes.Add(("Gate threshold",new[]{gate-Z*2.81f,gate,gate+Z*3}));
        routes.Add(("Loft threshold",new[]{row-Z*2.81f,row,row+Z*3}));
        foreach(int z in lcCross){
            var a=LcAxis(0,z);var b=LcAxis(1,z);var e=LcAxis(2,z);
            FlWay("Lace back channel "+z,a,(a+b)*.5f+P(0,1.89f,z==260?-3.4f:2.8f),b);
            float landing=z==260?z+1.28f:z;
            foreach(int s in sides){
                var curb=LcDeck(s,33.73f,landing);
                var point=s<0?b:e;
                FlWay("Lace tie "+s+" "+z,point,curb);
                routes.Add(("Through the exchange "+s+" "+z,new[]{point,curb,LcDeck(s,20.5f,landing),LcDeck(s,8.17f,landing)}));
            }
            LcArch(z,landing);
        }
        foreach(int s in sides){
            var p=LcDeck(s,21,262);
            Block(p-Y*.35f,26,.7f,136,srDark);
            for(int j=0;j<9;j++){
                float z=204+14*j;
                foreach(float u in new[]{10,21,32}){
                    var q=LcDeck(s,u,z);
                    Drum(q-Y*17,q-Y*.55f,.62f,.48f,gun,9);
                    Bar(q-Y*1.28f,q-Y*.91f,.64f,bronze,10);
                }
                Beam(LcDeck(s,8,z)-Y*.84f,LcDeck(s,34,z)-Y*.84f,.68f,.52f,srTeal);
            }
            SrPart("Lace exchange piles "+s,0,true);
            for(int m=0;m<422;m++){
                float z=194+136f*m/422;
                for(int i=0;i<4;i++){
                    float x=8+6.5f*i;
                    var a=LcDeck(s,x,z)+Y*.018f;var r=X*s*6.49f;
                    WetBoard(a,a+r,a+r+Z*.314f,a+Z*.314f,Shade(i==1||i==2?plank:srDark,.93f+.13f*Cos(m*2.38f+i*1.3f)));
                }
            }
            SrPart("Lace exchange boards "+s);
            routes.Add(("Canal aisle "+s,new[]{LcDeck(s,20.5f,195),LcDeck(s,20.5f,329)}));
            routes.Add(("Canal edge "+s,new[]{LcDeck(s,8.93f,195),LcDeck(s,8.93f,329)}));
        }
        var gauge=RailBed(P(170.3f,19,315));
        var edge=gauge-X*5.4f+Y*.119f;var end=edge+X*2.54f-Y*.087f;
        var foot=LcAxis(2,326);var pier=P(114,2,326);
        FlWay("Lace ferry",foot,pier);FlDeck("Lace spool",pier);
        flPads.Add(moCorner);
        FlWay("Lace gauge ramp",pier,pier-Z*8,P(107,6.3f,253),P(115,8.1f,228),P(129,9.22f,229),P(149,13.64f,294),P(156,edge.y,315),edge,end);
        routes.Add(("Gauge threshold",new[]{edge-X*4,edge,end,gauge}));
        for(int j=0;j<2;j++){
            var p=j==0?LcAxis(0,179):LcAxis(1,348);
            float sign=j==0?-1:1;
            var top=p+Z*sign*3.9f;
            FlDeck("Lace landing "+j,p+Z*sign*5.42f);
            top=p+Z*sign*9.74f;
            var toe=top+Z*sign*17.7f-Y*4.47f;
            TideRamp("Lace "+j,toe,top,1.45f);
            routes.Add(("Water stair "+j,new[]{Vector3.Lerp(toe,top,.275f),top,p}));
        }
    }
    void LcArch(int z,float landing){
        int n=34;float height=z==260?1.19f:1.48f;
        Vector3 Deck(float t)=>P(1+16*t,2.014f+height*4*t*(1-t),landing);
        var pts=Enumerable.Range(0,n+1).Select(j=>Deck(j/(float)n)).ToArray();
        routes.Add(("Canal bridge "+z,new[]{pts.First()-X*2.01f}.Concat(pts).Concat(new[]{pts.Last()+X*2.01f}).ToArray()));
        for(int i=0;i<n;i++){
            var a=pts[i];var b=pts[i+1];var r=Z*1.5f;
            Face(a-r,a+r,b+r,b-r,plank);
            foreach(int s in sides){
                var l=a+r*s;var m=b+r*s;
                Beam(l-Y*.23f,m-Y*.23f,.164f,.55f,wetGreen);
                Bar(l+Y*.95f,m+Y*.95f,.064f,bronze,7);
                if(i%2==0)Bar(l-Y*.29f,l+Y*1.08f,.067f,srTeal,8);
                if(i%8==0)Bar(l+Y*.96f,l+Y*1.19f,.087f,srGold,9);
            }
        }
        SrPart("Lace arch "+z,1,true);
        for(int j=0;j<54;j++){
            var a=Deck(j/54f)+Y*.021f;var b=Deck((j+.964f)/54)+Y*.021f;
            WetBoard(a-Z*1.51f,a+Z*1.51f,b+Z*1.51f,b-Z*1.51f,srPine);
        }
        SrPart("Lace arch deck "+z);
    }
 }
}
