using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    void MatWays(bool build){
        // Old jetty centreline samples in Bloom/Bearings.tsv. The seam carries the old
        // crossfall for a step, then unwinds to the unbanked section of each branch.
        var fen=P(-222,2,-7);var grove=P(-220.13f,9.67f,-87.24f);
        var low=P(-226,1.55f,-41);var high=P(-226,1.55f,-47);
        var blue=H("35768A");
        Vector3[] BranchMat(string key,string road,Vector3 at,Vector3 before,Vector3 after,Vector3 tangent,params Vector3[] knots){
            var along=tangent/Vector3.ProjectOnPlane(tangent,Y).magnitude;
            var outward=Vector3.Cross(along,Y);
            var sill=at+Y*.073f+outward*1.11f;
            var points=EasedW(new[]{sill,at+outward*5.12f}.Concat(knots).ToArray());
            var widths=new Vector3[points.Length];
            for(int i=0;i<points.Length;i++){
                var axis=Vector3.Cross(Y,points[Min(points.Length-1,i+1)]-points[Max(0,i-1)]).normalized;
                float reach=Vector3.Distance(points[i],sill);
                widths[i]=Vector3.Lerp(along,axis,Clamp01(reach/3.7f));
            }
            var line=new[]{at}.Concat(points).ToArray();
            routes.Add((key,line));
            foreach(int s in sides){
                var side=points.Select((p,i)=>p+widths[i]*(s*.86f)).ToArray();
                var approach=s<0?before:after;
                routes.Add((key+" gate "+s,new[]{approach,at+along*(s*.86f)}.Concat(side).ToArray()));
            }
            if(!build)return line;
            MatOpening(road,at,along,outward);
            const float half=1.5f;
            int last=points.Length-1;
            // The collision ribbon follows the visible board tops. Thin boards never
            // add their own collision seams to the incline.
            for(int i=0;i<last;i++){
                var a=points[i];var b=points[i+1];var r=widths[i]*half;var t=widths[i+1]*half;
                Face(a-r,b-t,b+t,a+r,srDark);
                foreach(int s in sides){
                    var u=a+s*r;var v=b+s*t;
                    Beam(u-Y*.165f,v-Y*.165f,.162f,.33f,srTeal);
                    Beam(u+Y*.09f,v+Y*.09f,.09f,.16f,srDark);
                    Beam(u+Y*1.01f,v+Y*1.01f,.108f,.088f,srPine);
                    if(a.y>3||b.y>3)Beam(u+Y*.53f,v+Y*.53f,.053f,.054f,blue);
                    Bar(u-Y*.21f,u+Y*1.09f,.067f,srTeal,8);
                    if(i==last-1)Bar(v-Y*.21f,v+Y*1.09f,.073f,srTeal,8);
                }
            }
            SrPart("Mat "+key,1,true);
            float reachSincePile=5;
            for(int i=0;i<last;i++){
                var a=points[i];var b=points[i+1];var r=widths[i];var t=widths[i+1];
                foreach(int s in sides){
                    var u=a+s*r*half;var v=b+s*t*half;
                    if(a.y<=3&&b.y<=3)WetCord(u+Y*.69f,v+Y*.69f,.12f,.026f,blue,4);
                    Bar(u+Y*.93f,u+Y*1.074f,.079f,blue,8);
                    Bar(u+Y*1.077f,u+Y*1.119f,.082f,srGold,8);
                    if(i==0||i==last-1){
                        // Paired collars in the same blue as the reed cutters' lashings.
                        var q=i==0?at+outward*1.408f+r*(s*half):v;
                        Bar(q-Y*.28f,q+Y*1.32f,.107f,srTeal,10);
                        foreach(float h in new[]{.8f,.9f,1.12f,1.21f})
                            Bar(q+Y*h,q+Y*(h+.059f),.122f,blue,10);
                        Drum(q+Y*1.32f,q+Y*1.38f,.123f,.086f,srCloth,9);
                    }
                    Beam(a+s*r*1.13f-Y*.286f,b+s*t*1.13f-Y*.286f,.225f,.355f,srRust);
                }
                Beam(a-r*1.54f-Y*.174f,a+r*1.54f-Y*.174f,.163f,.18f,srDark);
                if(reachSincePile>=5.8f&&Vector3.Distance(a,points[last])>2.1f){
                    reachSincePile=0;
                    Beam(a-r*1.64f-Y*.53f,a+r*1.64f-Y*.53f,.39f,.26f,srTeal);
                    foreach(int s in sides){
                        var top=a+r*(s*1.21f)-Y*.59f;
                        var foot=P(top.x,-4.8f,top.z)+r*s*.31f;
                        Drum(foot,top,.235f,.166f,srDark,9);
                        Bar(top-Y*.27f,top-Y*.084f,.197f,srTeal,9);
                        Beam(top-Y*1.32f,a-Y*.54f,.182f,.15f,srRust);
                    }
                }
                reachSincePile+=Vector3.Distance(a,b);
            }
            SrPart("Mat "+key+" trestles",1);
            for(int i=0;i<last;i++){
                var a=points[i];var b=points[i+1];
                int n=CeilToInt(Vector3.Distance(a,b)/.326f);
                Vector3 Edge(float u,int s)=>Vector3.Lerp(a,b,u)+Vector3.Lerp(widths[i],widths[i+1],u)*(s*1.46f)+Y*.011f;
                for(int k=0;k<n;k++){
                    float u=k/(float)n,v=(k+.969f)/n;
                    WetBoard(Edge(u,-1),Edge(u,1),Edge(v,1),Edge(v,-1),Shade(srPine,.98f+.125f*Cos(3.75f*i+12.33f*k)));
                }
            }
            SrPart("Mat "+key+" timber");
            return line;
        }
        var lower=BranchMat("Reed cut","Bloom 19 Outer carpet",fen,P(-219.16f,1.88f,-3.65f),P(-224.83f,2.08f,-9.33f),
            P(-2.86f,.1f,-2.84f),P(-214.7f,1.81f,-15.5f),P(-214.6f,1.66f,-23.5f),P(-226,1.55f,-36.4f),low);
        var upper=BranchMat("Root rise","Bloom 20 Through the boughs",grove,P(-223.41f,9.4f,-87.98f),P(-217,10,-87),
            P(3.21f,.30f,.5f),P(-231.6f,7.02f,-72),P(-231.2f,3.69f,-57.6f),P(-226,1.86f,-51.5f),high);
        var through=lower.Concat(upper.Reverse()).ToArray();
        routes.Add(("The last mat",through));
        foreach(int s in sides)routes.Add(("Mat passage "+s,new[]{low,low+X*(s*.86f)-Z,high+X*(s*.86f)+Z,high}));
        if(!build)return;
        MatThin(through);
        // Leave both long edges free for the weaver and the water exit.
        Block(P(-226.5f,1.36f,-44),7,.35f,6,srDark);
        foreach(float z in new[]{-41.34f,-46.66f}){
            Beam(P(-230,1.033f,z),P(-223,1.033f,z),.39f,.35f,srTeal);
            foreach(float x in new[]{-229.63f,-226.5f,-223.37f}){
                var top=P(x,1.065f,z);
                Bar(P(x,-4.5f,z),top,.199f,srDark,9);
                Bar(top-Y*.46f,top-Y*.263f,.242f,srRust,9);
            }
        }
        foreach(float x in new[]{-229.6f,-228,-226.5f,-225,-223.4f})
            Beam(P(x,1.204f,-47),P(x,1.204f,-41),.206f,.21f,srRust);
        SrPart("Mat weavers floor",1,true);
        for(int j=0;j<20;j++){
            var a=P(-230,1.55f,-47+.30f*j);
            float cut=j%2==0?3.1f:4.47f;
            foreach(var ends in new[]{(0f,cut-.008f),(cut,7f)}){
                var u=a+X*ends.Item1;var v=a+X*ends.Item2;
                WetBoard(u,v,v+Z*.292f,u+Z*.292f,Shade(srPine,.96f+.126f*Sin(j*7.5f+ends.Item1)));
            }
        }
        SrPart("Mat patchwork planks");
    }
 }
}
