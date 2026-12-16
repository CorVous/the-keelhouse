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
    static WaStop WaSpur(){
        var a=P(441.0208f,4.98f,3785.139f);var b=P(441.3547f,4.98f,3787.473f);
        var n=-Vector3.Cross(Y,b-a).normalized;
        return new WaStop{bay=-1,key="West brine 5",front=n,road=(a+b)*.5f,top=(a+b)*.5f+n*1.49f+Y*.017f};
    }
    static readonly Vector3 waHut=P(384.5f,5.46f,3795.7f);
    void WaCatwalk(string key,Vector3[] path,float width){
        for(int i=1;i<path.Length;i++){
            var a=path[i-1];var b=path[i];var d=Vector3.Cross(Y,b-a).normalized;
            var w=width*d;
            Face(a-w,b-w,b+w,a+w,srPine);
            Face(a+w-Y*.216f,b+w-Y*.216f,b-w-Y*.216f,a-w-Y*.216f,srDark);
            foreach(int s in sides)Face(a+w*s,a+w*s-Y*.216f,b+w*s-Y*.216f,b+w*s,srDark);
        }
        SrPart("Clog "+key,0,true);
        SrPair(()=>{
            for(int i=1;i<path.Length;i++){
                var a=path[i-1];var b=path[i];var d=Vector3.Cross(Y,b-a).normalized;
                var w=width*d;var n=(b-a).normalized;
                float len=Vector3.Distance(a,b);
                int count=srFar?1:CeilToInt(len/.265f);
                for(int k=0;k<count;k++){
                    var p=Vector3.Lerp(a,b,k/(float)count)+Y*.026f;
                    var q=Vector3.Lerp(a,b,(k+.978f)/count)+Y*.026f;
                    if(srFar)Face(p-w,q-w,q+w,p+w,srPine);
                    else WetBoard(p-w,p+w,q+w,q-w,Shade(srPine,.97f+.184f*Sin(k*73+i)));
                }
                foreach(int s in sides){
                    var p=a+s*w;var q=b+s*w;
                    Beam(p-Y*.28f,q-Y*.28f,.195f,.29f,srDark);
                    var top=p+Y*.971f;var end=q+Y*.971f;
                    Beam(top,end,.096f,.081f,srGold);
                    int steps=CeilToInt(len/3);
                    for(int j=0;j<=steps;j++){
                        var foot=Vector3.Lerp(p,q,j/(float)steps);
                        if(j%3==1&&foot.y>2.15f){
                            var low=P(foot.x,.04f,foot.z);
                            Bar(low,foot,.177f,srDark,7);
                            Beam(foot-Y*1.39f,foot-Y*.3f-w*s,.13f,.147f,srTeal);
                        }
                        Bar(foot-Y*.34f,foot+Y*1.061f,.074f,srDark,6);
                        if(!srFar&&j<steps)WetCord(foot+Y*.65f,foot+(b-a)/steps+Y*.65f,.108f,.024f,wetRope,6);
                        if(!srFar&&j%3==0)Bar(foot+Y*.81f,foot+Y*.943f,.083f,srRed,7);
                    }
                }
            }
            SrPart("Clog rails "+key);
        });
    }
    void WaRest(){
        var site=waHut;var spur=WaSpur();
        var landing=site-Z*2.25f;
        var branch=new[]{spur.top,P(425,7.78f,3788.37f),P(395,7.78f,3792.38f),landing};
        WaCatwalk("upper",branch,.989f);
        var west=new[]{P(365.7f,1.249f,3798.45f),site-X*4.19f};
        var east=new[]{P(401.76f,1.249f,site.z),site+X*4.39f};
        WaCatwalk("west",west,1.12f);WaCatwalk("bath",east,1.12f);
        routes.Add(("The changing bench",new[]{spur.road}.Concat(branch).Concat(new[]{site,site+Z*2.03f}).ToArray()));
        routes.Add(("The fan bath",new[]{P(402.41f,1.24f,3796.6f),east[0],east[1],site,west[1],west[0],P(365.41f,1.24f,3800.62f)}.ToArray()));
        // Leave the foot of each board free of tall growth. Short shoots stay under the deck.
        var bank=GameObject.Find("/"+HpName);
        foreach(var group in bank.GetComponentsInChildren<LODGroup>(true)){
            var t=group.transform;var p=t.position;
            if(!t.name.StartsWith("Harp colony")||p.x<355||p.x>446||p.z<3776||p.z>3805)continue;
            float d=Vector3.Distance(new Vector3(p.x,site.y,p.z),site);
            if((p.x<407&&Abs(p.z-site.z)<5.02f)||d<7.2f||p.x>385&&Abs(p.z-(3786.3f+(441-p.x)*.132f))<4.92f){
                var a=t.localScale;
                if(Abs(p.z-site.z)<3.42f&&p.x>392&&p.x<405||p.x>361&&p.x<372&&Abs(p.z-3798.45f)<3.28f){
                    t.localScale=P(Min(.34f,a.x),.046f,Min(.34f,a.z));continue;
                }
                t.localScale=P(a.x,Min(a.y,p.y<2?.139f:.105f),a.z);
            }
        }
        Vector3 V(float x,float y,float z)=>site+P(x,y,z);
        Block(V(0,-.183f,1.17f),9.04f,.367f,6.94f,srDark);
        WorkTable(V(0,0,3.44f),6.69f,.76f,.49f,srPine);
        foreach(int s in sides)foreach(int t in sides){
            var q=V(s*3.94f,0,t<0?1.55f:4.18f);
            Beam(P(q.x,-.12f,q.z),q+Y*3.31f,.217f,.217f,srDark);
            Beam(q+Y*1.96f,q-X*s*.89f+Y*2.98f,.136f,.163f,srPine);
        }
        SrPart("Clog room",0,true);
        for(int i=0;i<30;i++){
            var p=V(i*.3f-4.5f,.028f,-2.29f);var q=p+Z*6.93f;
            WetBoard(p,q,q+X*.293f,p+X*.293f,Shade(srPine,.96f+.14f*Cos(4*i)));
        }
        foreach(int s in sides){
            Beam(V(s*4.42f,.98f,-2.24f),V(s*4.42f,.98f,-1.12f),.11f,.104f,srDark);
            Beam(V(s*4.42f,.98f,1.17f),V(s*4.42f,.98f,4.53f),.11f,.104f,srDark);
            Beam(V(s*4.42f,.98f,-2.24f),V(s*1.064f,.98f,-2.24f),.11f,.104f,srPine);
            foreach(float z in new[]{-2.24f,-1.15f,1.15f,4.53f}){
                var p=V(4.42f*s,0,z);Bar(p-Y*.36f,p+Y*1.094f,.101f,srDark,8);
                if(z>4)Lantern(p+Y*1.24f);
            }
            var post=V(1.064f*s,0,-2.24f);
            Bar(post-Y*2.55f,post+Y*1.12f,.116f,srDark,8);
        }
        foreach(float y in new[]{.63f,1.07f})Beam(V(-4.42f,y,4.53f),V(4.42f,y,4.53f),.114f,.11f,srPine);
        for(int j=0;j<10;j++){
            float x=-4.5f+j;
            var a=V(x,3.04f,.92f);var b=V(x,3.87f,2.63f);var c=V(x,2.92f,4.98f);
            Beam(a,b,.115f,.153f,srDark);Beam(b,c,.115f,.153f,srDark);
            if(j==9)continue;
            WetTag(0);
            var tint=j%4==0?srCloth:srTeal;
            Face(a,a+X,b+X,b,tint);Face(b,b+X,c+X,c,tint);
            Face(a,a-Y*.22f,a+X-Y*.22f,a+X,tint);
            WetTag(4);
        }
        foreach(float z in new[]{1.55f,4.18f})Beam(V(-4.23f,3.2f,z),V(4.23f,3.2f,z),.21f,.22f,srPine);
        WetCord(V(-3.94f,2.48f,4.16f),V(3.94f,2.48f,4.16f),.25f,.026f,wetRope,18);
        for(int j=0;j<5;j++){
            float x=-2.69f+j*1.05f+(j>2?.93f:0);
            var head=V(x,2.23f+.25f*Pow(x/3.94f,2),4.16f);
            var a=head-X*.326f;var b=head+X*.326f;
            WetTag(0);
            for(int k=0;k<9;k++){
                var p=a+X*(k*.072f)+Z*(.022f*Sin(k*5));
                var q=p+X*.073f+Z*(.027f*Sin(k*7));
                var edge=Y*(.71f+.11f*Cos(j*9)+.076f*Cos(k*4))+Z*.09f;
                Face(p,q,q-edge,p-edge,j%2==0?srCloth:srGold);
                Face(p-edge,q-edge,q-edge-Y*.076f,p-edge-Y*.076f,srRed);
            }
            WetTag(4);
            foreach(int s in sides){
                var toe=V(x+.11f*s,.056f,2.71f);
                Beam(toe-Z*.12f,toe+Z*.18f,.138f,.082f,srGold);
                foreach(int t in sides)Beam(toe+X*.062f*t,toe+Y*.097f,.047f,.043f,srRed);
            }
        }
        Stoneware(V(.91f,.49f,3.52f),.125f,srTeal);Lantern(V(1.33f,.682f,3.39f));
        SrPart("Clog rack",0);
    }
 }
}
