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
    static Vector3 OnSilt(Vector3 p)=>MudTop(p.x-774,p.z+550);
    void FiddlerMud(Vector3 o,float phi,float size,int s){
        var f=Horiz(phi);var r=Vector3.Cross(Y,f);
        Vector3 A(float x,float y,float z)=>o+size*(r*x+Y*y+f*z);
        var back=H("9C3A23");var shin=H("D76232");var pin=H("FFE5AC");
        PlumageW(r,back,10,(A(0,.043f,-.041f),.036f,.009f),(A(0,.052f,-.02f),.057f,.021f),(A(0,.059f,.021f),.061f,.023f),(A(0,.06f,.037f),.048f,.012f));
        foreach(int d in sides){
            var e=A(d*.035f,.089f,.031f);
            Drum(A(.028f*d,.058f,.021f),e,.0036f*size,.0051f*size,ochre,6);
            Bar(e,e+Y*.008f*size,.0066f*size,black,7);
            for(int j=0;j<4;j++){
                var toe=OnSilt(A(d*(.111f+.012f*Sin(j)),0,(j-1.76f)*.045f));
                var knee=A(d*(.079f+.015f*Cos(j)),.067f-.008f*j,(j-2.03f)*.027f);
                var ankle=Vector3.Lerp(knee,toe,.68f)+f*.009f*size;
                var a=A(.031f*d,.041f,(j-2)*.012f);
                Drum(a,knee,.009f*size,.0062f*size,shin,5,false);Drum(knee,ankle,.0062f*size,.004f*size,back,5,false);
                Drum(ankle,toe,.0043f*size,.0012f*size,ochre,5,false);
            }
            var elbow=A(d*.082f,.033f,.044f);
            Drum(A(d*.047f,.053f,.027f),elbow,.013f*size,.009f*size,shin,6);
            if(d!=s){Drum(elbow,A(d*.074f,.054f,.079f),.009f*size,.004f*size,pin,6);continue;}
            var grip=A(d*.081f,.077f,.078f);
            Drum(elbow,grip,.016f*size,.028f*size,shin,7);
            PlumageW(f,pin,9,(A(d*.097f,.069f,.078f),.014f*size,.012f*size),(grip,.023f*size,.034f*size),
                (A(d*.043f,.101f,.082f),.018f*size,.021f*size),(A(d*.006f,.111f,.086f),.006f*size,.007f*size),(A(-d*.006f,.106f,.086f),.001f,.001f));
            Drum(grip,A(d*.01f,.077f,.086f),.012f*size,.003f*size,ochre,7);
        }
    }
    void TraceMud(Vector3 p,float a,int k){
        var ink=H("352523");int steps=mudFar?8:16;
        Vector3 Ring(int t,float d,float h)=>OnSilt(p+Horiz(t*PI*2/steps)*d)+Y*h;
        for(int j=0;j<steps;j++){
            var q=Ring(j,.045f,.028f);var r=Ring(j+1,.045f,.028f);
            Face(q,r,Ring(j+1,.084f,0),Ring(j,.084f,0),H("8B5B35"));
            Face(q,r,p+Y*.006f,p+Y*.006f,ink);
        }
        WetTag(2);
        if(!mudFar){
            for(int i=0;i<53;i++){
                var dir=Horiz(a+.114f*i+Sin(k*i)*.087f);
                var v=OnSilt(p+dir*(.091f+.097f*(.5f+.5f*Sin(i*3.92f+k))+.051f*i/52));
                float d=.0086f+.0037f*Cos(i*1.36f+k);
                Drum(v-Y*.005f,v+Y*d,d*1.22f,d*.72f,i%3==0?bronze:H("A57244"),5);
            }
            WetTag(2);
            var c=OnSilt(p+Horiz(a)*.37f);
            FiddlerMud(c,PI*.48f+.97f*Sin(k),.718f+.179f*Cos(k),k%3==0?1:-1);WetTag(7);
        }else{
            var c=OnSilt(p+Horiz(a)*.37f);Bar(c,c+Y*.06f,.048f,rustM,6);WetTag(7);
        }
    }
    void CrabsMud(){
        int k=0;
        foreach(var (x,z) in new[]{(-78f,-46.97f),(-77.29f,-46.72f),(-79.32f,-47.26f),(-80.34f,-47.05f),(-75.84f,-47.21f),(-78.31f,-47.78f),(-79.28f,-48.03f),(-77.36f,-48.62f)})
            TraceMud(MudTop(x,z),2.13f*k+.3f,k++);
        MudPiece("At the burrows",7);
    }
    void BirdsMud(){
        foreach(var (x,z,r) in new[]{(-84.4f,32.17f,3.8f),(-87.46f,32.19f,4.89f),(-89.58f,33.26f,1.2f),(-80.83f,39.27f,3.24f)}){
            var p=MudTop(x,z);
            if(mudFar){
                var d=Horiz(r);
                var c=p+Y*.483f;
                Bar(p,c,.019f,ironW,4);
                Drum(c-d*.23f,c+d*.15f,.049f,.109f,cream,6);
                Bar(c+d*.12f,c+d*.183f+Y*.38f,.053f,cream,5);
                Bar(c+d*.183f+Y*.388f,c+d*.326f+Y*.388f,.055f,cream,6);
                Drum(c+d*.31f+Y*.38f,c+d*.498f+Y*.36f,.024f,.004f,ochre,5);
            }else WhiteEgret(p,Horiz(r));
        }
        MudPiece("The tide readers",7);
    }
    partial void FaunaMud(){MudPair(BirdsMud);MudPair(CrabsMud);}
    static void RescueMud(){
        var report=new List<string>();
        foreach(var (p,f,title) in slipsMud){
            var side=Vector3.Cross(Y,f);
            Vector3 Ramp(float u)=>p+f*u+Y*(floorSoil-p.y)*InverseLerp(.45f,5.55f,u);
            foreach(int s in new[]{-1,0,1})foreach(float h in new[]{1.13f,1.85f}){
                var pt=Ramp(7.46f)+side*s*1.243f;
                var g=new GameObject("Soil return trial"){hideFlags=HideFlags.HideAndDontSave};
                g.transform.position=pt+Y*3.52f;var cc=g.AddComponent<CharacterController>();
                cc.radius=h<1.4f?.221f:.33f;cc.height=h;cc.center=Y*h*.5f;
                cc.skinWidth=.025f;cc.minMoveDistance=0;cc.stepOffset=.28f;cc.slopeLimit=40;
                Physics.SyncTransforms();
                try{
                    float vy=0;
                    for(int j=0;j<180;j++){vy+=Physics.gravity.y/90;cc.Move(Y*vy/90);if(cc.isGrounded)break;}
                    var landed=g.transform.position;
                    string result=cc.isGrounded&&Abs(landed.y-floorSoil)<.08f?"pass":"miss";
                    var t=side*(s*.68f);
                    var path=new[]{pt,Ramp(6.1f)+t,Ramp(5.55f)+t,Ramp(.45f)+t,p-f*2+t};
                    for(int j=1;j<path.Length&&result=="pass";j++){
                        int n=CeilToInt((path[j]-path[j-1]).magnitude/.118f);
                        for(int i=1;i<=n;i++){
                            var goal=Vector3.Lerp(path[j-1],path[j],i/(float)n);
                            cc.Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(goal-g.transform.position,Y),.142f));cc.Move(-Y*.092f);
                            if(Vector3.Distance(goal,g.transform.position)>.234f){result="stopped "+goal;break;}
                        }
                    }
                    report.Add($"{title} lane {s} body {h:F2} landed {landed:F2} reached {g.transform.position:F2} {result}");
                }finally{Object.DestroyImmediate(g);}
            }
        }
        File.WriteAllLines(MudOut+"/Shallows.txt",report);
    }
    static void ForestPairMud(){
        var dir=MudOut+"/Forest";Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            shot("01 Both groves",P(-81,153,88),P(-103,17,-155),76);
            shot("02 East",P(21,167,-101),P(78,29,-94),78);
            shot("03 West",P(-28,98,-95),P(-119,29,-139),78);
            shot("04 Across the gap",P(8,98,-343),P(4,22,-118),54);
            shot("05 Pearl Arcade",P(73.64f,1.64f,-17),P(68,12,-78),74);
            shot("06 Listening path",P(-133,15.62f,-135),P(-202,18,-108),73);
        });
    }
 }
}
