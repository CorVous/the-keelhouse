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
    static readonly Color rootMud=H("683826"),tieMud=H("524034");
    // Pairs of stakes press the woven cuttings together. Open lengths let water reach the next bar.
    void FenceMud(int id,float sign,float from,float to){
        var b=barsMud[id];int n=CeilToInt((to-from)*b.len/1.17f);
        Vector3 last=Vector3.zero,outer=last;
        bool connected=false;
        for(int j=0;j<=n;j++){
            float u=Lerp(from,to,j/(float)n);
            Vector3 q=BedPoint(id,u,sign*(.704f+.071f*Sin(u*7+id)));
            bool keep=true;
            foreach(var slip in slipsMud){
                var dif=q-slip.pos;
                float along=Vector3.Dot(dif,slip.dir),crossing=Vector3.Dot(dif,Vector3.Cross(Y,slip.dir));
                if(along> -1.1f&&along<10.6f&&Abs(crossing)<2.54f)keep=false;
            }
            if(!keep){connected=false;continue;}
            var facing=BedPoint(id,u,sign*.89f)-q;facing.y=0;facing.Normalize();
            var v=q;v.y=.013f+.073f*Sin(3.43f*u+id)+.022f*Cos(13*j);
            foreach(int s in sides){
                var foot=OnSilt(q+facing*s*.187f);
                var head=v+facing*s*(.17f+.049f*Sin(id+8*j*s))+Y*(.219f+.137f*Sin(j*4.3f+id+s));
                Drum(foot-Y*.38f,head,.071f,.051f,rushM,mudFar?4:7);
                if(!mudFar){
                    Bar(head-Y*.018f,head+Y*.004f,.053f,ochre,7);
                    Bar(head-Y*.194f,head-Y*.128f,.065f,tieMud,7);
                }
            }
            if(!mudFar)Bar(v-facing*.223f,v+facing*.223f,.033f,tieMud,6);
            if(connected){
                var a=last;var d=v;
                Face(a,d,d-Y*.771f,a-Y*.771f,H("69452F"));
                Face(a+outer*.119f,d+facing*.119f,d-facing*.119f,a-outer*.119f,wood);
                if(!mudFar){
                    var run=(d-a).normalized;
                    for(int k=0;k<11;k++){
                        int s=k%2==0?1:-1;
                        float depth=.041f*k;
                        var l=a+outer*s*.103f-run*(.12f+.076f*Cos(j+k))-Y*(depth+.079f*Sin(k*7.8f));
                        var r=d+facing*s*.092f+run*(.159f+.12f*Sin(j+k))-Y*(depth+.076f*Sin(k*21.7f+j));
                        Drum(l,r,.043f+.011f*Cos(k+5*j),.029f,Shade(H("A87849"),.87f+.239f*Sin(8*k-j)),4,false);
                        if(k%4==0)Drum(Vector3.Lerp(l,r,.24f),l+Y*.171f-run*.148f,.028f,.008f,rushM,4,false);
                    }
                }
            }
            last=v;outer=facing;connected=true;
        }
    }
    void WattleMud(){
        foreach(var (id,side) in new[]{(0,1),(1,-1),(2,1),(3,-1),(4,-1),(5,-1),(6,1),(7,-1),(8,-1),(9,1),(10,-1),(11,1),(12,1),(13,1)}){
            FenceMud(id,side,-.942f,.024f);FenceMud(id,side,.18f,.87f);
            if(id==3||id==6||id==10||id==13){MudPiece("Brush fence "+id,8);}
        }
    }
    void BladeMud(Vector3 p,Vector3 axis,float w,float h,Color col){
        var l=Vector3.Cross(Y,axis).normalized*w;
        var q=p+axis*.43f+Y*(.58f*h);
        var top=p+axis+Y*h;
        var u=q+.43f*(top-q)+Y*(w*.68f);
        int start=verts.Count;
        Face(p,q-l,u-l*.72f,top,col);
        Face(p,top,u+l*.72f,q+l,col);
        for(int j=start;j<verts.Count;j++){
            var d=verts[j]-p;wetUv.Add(new Vector4(0,d.magnitude*.63f,p.z,4));
            if(j%4!=0)colors[j]=Color.Lerp(col,H("B9BF44"),.28f);
        }
    }
    void SaplingMud(Vector3 a,float h,float phase){
        var top=a+Y*h+Horiz(phase)*h*.139f;
        Drum(a-Y*.086f,top,.021f*h+.009f,.012f,h>.63?rushM:oldM,5,false);
        if(mudFar){
            WetTag(8);BladeMud(top-Y*h*.3f,X*h*.26f,h*.24f,h*.46f,H("749526"));
            BladeMud(top-Y*h*.36f,Z*h*.25f,h*.21f,h*.44f,oldM);return;
        }
        for(int j=0;j<4;j++){
            var dir=Horiz(j*1.57f+phase);
            if(h>.65f){
                var toe=a+dir*h*.26f-Y*.18f;
                var knee=a+Y*h*.28f+dir*h*.181f;
                Drum(a+Y*h*.37f,knee,.026f,.016f,rootMud,4,false);
                Drum(knee,toe,.016f,.009f,rootMud,4,false);
            }
        }
        WetTag(8);
        for(int j=0;j<7;j++){
            var dir=Horiz(j*2.4f+phase);
            BladeMud(Vector3.Lerp(a,top,1-j*.067f),dir*h*(.22f+.084f*Sin(phase*3+j)),.078f*h,h*(.172f+.09f*Cos(j)),j==0?rustM:Color.Lerp(H("276036"),H("87A43B"),.49f+Sin(3.134f*j+phase)*.46f));
        }
    }
    void ShootsMud(){
        var rnd=new System.Random(171);
        int total=0;
        foreach(int id in new[]{0,1,2,3,4,5,6,7,8,9,10,11,12,13}){
            int nr=id==2||id==3||id==4||id==12?5:2;
            float R()=> (float)rnd.NextDouble();
            for(int r=0;r<nr;r++)for(int i=0;i<17;i++){
                float u=-.81f+.095f*i+.049f*R();float v=-.45f+(r+.5f)*.87f/nr+R()*.113f;
                float h=.383f+(.41f+.58f*R())*(id==2||id==4||id==11?1.41f:.651f);
                var p=BedPoint(id,u,v);float phase=R()*6;
                if(p.y<-.524f||p.y>-.019f&&id==7||R()<.21f||id==7&&Abs(p.x-mudCrab.x)<4.34f||id==0&&p.z< -576&&p.x>734)continue;
                if(id==1||id==5||id==7)h*=.53f;
                if(id==3)h*=.7f;
                SaplingMud(p,h,phase);total++;
            }
            if(id==3||id==7||id==10||id==13)MudPiece("New leaves "+id,8);
        }
        if(!mudFar)File.WriteAllText(MudOut+"/Planting.txt",total+" new starts");
    }
    void YoungTreeMud(Vector3 p,float height,float phase){
        var top=p+Y*(height*.73f)+Horiz(phase)*(.094f*height);
        Drum(p+Y*(height*.18f),top,.071f*height,.03f*height,H("654331"),mudFar?5:10);
        for(int j=0;j<(mudFar?5:10);j++){
            var dir=Horiz(j*2.4f+phase);
            var knee=p+dir*height*(.15f+.055f*Cos(j))+Y*height*.206f;
            var a=Vector3.Lerp(p,top,.39f+.17f*Sin(j*4))+dir*.019f;
            var b=p+dir*height*(.327f+.083f*Cos(j))-Y*1.2f;
            Drum(a,knee,height*.033f,height*.021f,rushM,mudFar?4:7,false);
            var ankle=Vector3.Lerp(knee,b,.49f)+height*(dir*.046f+Y*.027f);
            Drum(knee,ankle,height*.021f,height*.013f,rushM,mudFar?4:7,false);
            Drum(ankle,b,height*.013f,height*.008f,rootMud,mudFar?4:7,false);
            if(!mudFar){
                var toe=ankle+Horiz(phase+j*2.4f+.935f)*height*.099f-Y*(.041f*height);
                Drum(ankle,toe,height*.011f,height*.008f,rootMud,6,false);
                var tip=OnSilt(toe+Horiz(phase+j*2.4f+.935f)*height*.051f)-Y*.16f;
                Drum(toe,tip,height*.008f,height*.006f,rootMud,5,false);
            }
        }
        for(int i=0;i<8;i++){
            var dir=Horiz(phase+i*2.4f);float f=.256f+.14f*Sin(i+phase);
            var a=Vector3.Lerp(p,top,.51f+i*.063f);
            var k=a+dir*(.183f*height)+Y*height*.137f;
            var end=top+dir*(height*f)+Y*height*(.053f+.174f*Sin(phase+i*4));
            Drum(a,k,height*.033f,height*.019f,rootMud,mudFar?4:6,false);
            Drum(k,end,height*.019f,height*.009f,rushM,mudFar?4:6,false);
            var tips=new Vector3[5];
            for(int j=0;j<5;j++){
                tips[j]=end+Horiz(j*2.4f+phase)*height*(.071f+.055f*Sin(j*7+phase))+Y*height*.056f*Sin(j*1.37f+phase);
                if(!mudFar)Drum(end,tips[j],.014f*height,.006f*height,wood,4,false);
            }
            WetTag(8);
            for(int j=0;j<(mudFar?9:35);j++){
                var v=Horiz(phase+j*2.399f+i*.4f);
                var q=tips[j%5];
                var col=Color.Lerp(H("164D35"),H("6B923B"),.48f+.41f*Cos(i*3.74f+j));
                BladeMud(q,v*height*(.104f+.048f*Cos(i*7+j*1.48f)),height*(mudFar?.086f:.041f),height*(.106f+.11f*Sin(j*1.8f+phase)),col);
            }
        }
    }
    void CopseMud(){
        foreach(int id in new[]{2,8,11,12}){
            int n=id==2?3:id==8?5:id==11?6:3;
            for(int i=0;i<n;i++){
                float u=-.68f+i*1.34f/(n-1);
                if(id==2&&i==0)u=-.323f;
                if(id==12&&i==1)u=.31f;
                var p=BedPoint(id,u,.279f*Sin(i*5.141f));
                YoungTreeMud(p,(id==11?8.18f:5.58f)+1.81f*Sin(id+i*1.79f),id*3.17f+i*1.54f);
            }
            MudPiece("The first roots "+id,8,true);
        }
    }
    partial void FarmMud(){MudPair(WattleMud);MudPair(ShootsMud);MudPair(CopseMud);}
 }
}
