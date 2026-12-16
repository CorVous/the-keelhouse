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
    readonly System.Random buds=new System.Random(80315);
    float Bud(float a,float b)=>Lerp(a,b,(float)buds.NextDouble());
    static readonly Color[] fruitGreens={H("335A21"),H("316C36"),H("749526"),H("86A636"),H("487F29"),H("2E542C"),H("567816")};
    readonly List<(Vector3,Vector3,float)> sprigs=new List<(Vector3,Vector3,float)>();
    readonly List<(Vector3,float)> lemons=new List<(Vector3,float)>();
    readonly List<Vector3> petalsS=new List<Vector3>();
    readonly List<string> crop=new List<string>();
    // Fold each leaf at its midrib. The normal rolls across the waxy upper face.
    void Lance(Vector3 p,Vector3 d,float length,Color c){
        var u=d.normalized;var r=Vector3.Cross(u,Y).normalized;
        var normal=Vector3.Cross(r,u).normalized;
        float width=length*Bud(.185f,.266f);
        float twist=Bud(-.44f,.44f);
        int start=verts.Count;
        void Vert(float t,float side){
            var n=(normal+.5f*side*r+u*(t-.52f)*.77f).normalized;
            var at=p+u*length*t+r*(width*side)+Y*(length*(.132f*Sin(t*PI)-.132f*t*t)+width*(twist*side-.28f*Abs(side)));
            verts.Add(at);normals.Add(n);colors.Add(c);sunCoord.Add(new Vector2(side,t));
        }
        Vert(0,0);Vert(.36f,-1);Vert(.39f,0);Vert(.33f,1);Vert(.71f,-.77f);Vert(.73f,0);Vert(.73f,.76f);Vert(1,0);
        foreach(int j in bladeTris)indices.Add(start+j);
    }
    static readonly int[] bladeTris={0,1,2,0,2,3,1,4,5,1,5,2,2,5,6,2,6,3,4,7,5,5,7,6};
    void Citron(Vector3 p,float size,float lean,Color skin){
        Vector3 axis=(Y+X*lean+.134f*Z).normalized;
        Vector3 x=Vector3.Cross(axis,Z).normalized;Vector3 z=Vector3.Cross(axis,x);
        Vector3[] last=null;
        foreach(var q in new[]{(-1.39f,.081f),(-1.046f,.29f),(-.72f,.76f),(-.146f,1f),(.48f,.923f),(.955f,.54f),(1.113f,.112f)}){
            var ring=new Vector3[8];
            for(int j=0;j<8;j++){
                float a=j*PI/4;
                ring[j]=p+axis*(q.Item1*size)+(x*Cos(a)+z*Sin(a))*(q.Item2*size*.896f);
            }
            if(last!=null)Join(last,ring,skin);
            else Cap(ring,skin,false);
            last=ring;
        }
        Cap(last,fruitGreens[2],true);
    }
    void LemonTree(Vector3 p,float size,int id,bool small=false){
        var bark=H("60412A");float a=Bud(0,6.28f);
        var lean=Rad(a)*size;
        Vector3 Knot(float t)=>p+Y*((t*1.88f-.17f)*size)+lean*(.237f*Sin(t*7.4f+id*.037f)+.21f*t)+Rad(a+1.5f)*(.137f*Sin(t*5)*size);
        Vector3[] Rind(float t){
            var ring=new Vector3[12];
            for(int j=0;j<ring.Length;j++){
                float phase=j*PI/6;
                float radius=size*(.139f+.23f*Exp(-11*t)+.047f*Sin(t*6)+.032f*Sin(phase*5+1));
                ring[j]=Knot(t)+Rad(phase+t*1.63f)*radius;
            }
            return ring;
        }
        for(int i=0;i<10;i++)Join(Rind(i*.1f),Rind((i+1)*.1f),i%3==0?huskS:bark);
        for(int i=0;i<7;i++){
            float angle=a+2.4f*i;
            var b=Knot(.21f);var q=p+size*(Rad(angle)*Bud(.36f,.69f)-Y*.05f);
            Drum(q,b,.032f*size,.088f*size,huskS,6);
        }
        int arms=small?4:8;
        for(int i=0;i<arms;i++){
            float angle=a+2.41f*i;
            var dir=Rad(angle);
            var start=Knot(Bud(.31f,.52f)+.44f*i/(arms-1));
            var fork=start+size*(dir*Bud(.32f,.83f)+Y*Bud(.17f,.69f)+lean*.213f);
            var tip=p+size*(dir*Bud(.91f,1.97f)+Y*Bud(1.93f,3.17f));
            if(i==arms-1)tip=p+size*(dir*.41f+Y*3.51f);
            Drum(start-(fork-start).normalized*.062f,fork+(fork-start).normalized*.052f,.137f*size,.097f*size,bark,8);
            var elbow=Vector3.Lerp(fork,tip,.38f)+Rad(angle+1.57f)*(.17f*size*Sin(i*1.02f+id));
            Drum(fork-(elbow-fork).normalized*.071f,elbow,.102f*size,.073f*size,bark,7,false);
            Drum(elbow-(tip-elbow).normalized*.039f,tip,.079f*size,.041f*size,bark,7);
            for(int j=0;j<5;j++){
                float z=angle+j*2.35f;var spread=Rad(z);
                var from=Vector3.Lerp(elbow,tip,(j+.18f)/4.18f);
                var end=from+size*(spread*Bud(.48f,.89f)+Y*Bud(.07f,.76f));
                if(end.y<p.y+2.17f*size)end.y=p.y+2.17f*size;
                Drum(from,end,.031f*size,.008f*size,bark,5,false);
                int count=small?8:15;
                for(int k=0;k<count;k++){
                    float t=(k+.8f)/count;
                    var stem=Vector3.Lerp(from,end,t);
                    var facing=Rad(z+(k%2==0?1:-1)*Bud(.39f,1.96f))+Y*Bud(-.6f,.84f);
                    sprigs.Add((stem,facing,size*Bud(.333f,.641f)));
                }
                if((i*11+j*3+id)%7<3){
                    var b=Vector3.Lerp(from,end,Bud(.51f,.98f));
                    float rad=size*Bud(.081f,.127f);
                    var fruit=b-Y*(rad*Bud(1.57f,2.77f));
                    Bar(b,fruit,.009f*size,fruitGreens[0],5);lemons.Add((fruit,rad));
                }
                if((j+i*2+id)%6==0)petalsS.Add(end);
            }
        }
        if(!small){
            var collider=ChildAt(root,"Sun tree "+id,p+Y*.68f);
            var cc=collider.gameObject.AddComponent<CapsuleCollider>();cc.height=1.48f;cc.radius=.249f;
        }
    }
    void FlowerSet(string name){
        crop.Add(name+" | leaves "+sprigs.Count+" | fruit "+lemons.Count+" | blossom "+petalsS.Count);
        SunPart(name+" bark",1);
        foreach(var z in sprigs)Lance(z.Item1,z.Item2,z.Item3,fruitGreens[buds.Next(fruitGreens.Length)]);
        SunPart(name+" crown",4);
        foreach(var z in lemons)Citron(z.Item1,z.Item2,Bud(-.286f,.25f),Color.Lerp(H("FFE526"),H("FFAA0C"),Bud(0,.72f)));
        foreach(var b in petalsS){
            var f=Rad(Bud(0,6));var r=Vector3.Cross(Y,f);
            for(int k=0;k<5;k++){
                float a=k*PI*.4f;var d=Y*Cos(a)+r*Sin(a);var w=Y*Sin(a)-r*Cos(a);
                Face(b-w*.011f,b+d*.068f-w*.026f+f*.027f,b+d*.069f+w*.027f+f*.026f,b+w*.009f,milkS);
            }
            Drum(b,b+f*.023f,.018f,.013f,jGold,6);
        }
        SunPart(name+" fruit",5);
        sprigs.Clear();lemons.Clear();petalsS.Clear();
    }
    void CitrusGrove(){
        int id=0;
        for(int row=0;row<4;row++){
            float x=new[]{2.89f,-3.07f,13.23f,22.9f}[row];
            float h=-Max(0,row-1)*StepSun;
            var list=new List<Vector3>();
            for(int k=0;k<13;k++){
                float z=-29+k*4.81f+Bud(-.31f,.31f);
                if(row<2&&(Abs(z-4)<3.01f||Abs(z+20)<2.31f||Abs(z-24)<2.45f||Abs(z+24)<2.58f))continue;
                if(row==1&&z<.2f||row==2&&(Abs(z-2.1f)<5.25f||Abs(z-20)<2.45f)||row==3&&(Abs(z)<3||z>24))continue;
                list.Add(LCit(x+Bud(-.37f,.37f),z,h+.393f));
            }
            foreach(var p in list){
                Block(p-Y*.216f,1.64f,.41f,2.64f,H("623E24"));
                foreach(int s in sides){
                    Beam(p+X*.87f*s-Z*1.41f-Y*.18f,p+X*.87f*s+Z*1.41f-Y*.18f,.147f,.46f,clayS);
                    Beam(p+Z*1.364f*s-X*.96f-Y*.18f,p+Z*1.364f*s+X*.96f-Y*.18f,.14f,.46f,clayS);
                }
            }
            SunPart("Seed beds "+row,8,true);
            HerbBed(list,row);
            foreach(var p in list){LemonTree(p,Bud(.928f,1.252f),id++);if(row<2)EspalierBranch(p,row);}
            FlowerSet("Row "+row);
        }
        File.WriteAllText(CitrusOut+"/Trees.txt",id+" fruiting trees");
    }
 }
}
