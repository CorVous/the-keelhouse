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
    void SeedIsland(){
        var teal=H("295557");var clay=H("D57C52");
        foreach(int s in sides){
            StageM(NurseryM(0,12.5f*s),36,7,new[]{(s<0?1:5,0f,2.72f),(s<0?2:3,0f,4.39f),(s<0?3:2,-12f,4.39f),(s<0?3:2,12f,4.39f)},deckM);
            StageM(NurseryM(s*12.5f,0),11,18,new[]{(2,-.5f*s,4.39f),(3,-.5f*s,4.39f)},teal);
            routes.Add(("Seed beds "+s,new[]{NurseryM(0,-16.23f),NurseryM(0,-12),NurseryM(12*s,-12),NurseryM(12*s,12),NurseryM(0,12),NurseryM(0,16.26f)}));
            routes.Add(("Well "+s,new[]{NurseryM(0,12*s),NurseryM(0,9.86f*s)}));
            foreach(int k in sides){
                var p=NurseryM(s*16.6f,k*13.85f,-.92f);
                BraceToStone(p,-Y+X*s*.16f,.62f,true);
                var q=NurseryM(s*7.42f,k*9.43f,-.87f);
                Beam(p-Y*5,q,.55f,.49f,gun);
                Beam(p-X*s*.83f-Y*5,p-Y*5,.62f,.49f,gun);
                Beam(p,q,.5f,.46f,gun);
                var head=q+Y*16;
                Bar(q,head,.18f,umberM,10);
                BraceToStone(head,Y+X*s*.51f+Z*k*.39f,.126f,true);
                Bar(head-Y*.72f,head+Y*.48f,.31f,bronze);
                Beam(head-Y*3.71f,head-X*s*3.56f,.16f,.19f,bronze);
                Beam(head-Y*3.71f,head-Z*k*3.56f,.16f,.19f,bronze);
                var centre=NurseryM(s*15.56f,k*3.71f);
                Drum(centre,centre+Y*.72f,1.44f,1.79f,clay,24);
                Bar(centre+Y*.71f,centre+Y*.85f,1.88f,ochre,24);
                Bar(centre+Y*.85f,centre+Y*.88f,1.691f,teal,24);
                Bar(centre+Y*.88f,centre+Y*.95f,1.16f,umber,20);
            }
            Beam(NurseryM(s*7.42f,-9.43f,15.13f),NurseryM(s*7.42f,9.43f,15.13f),.39f,.46f,gun);
            Beam(NurseryM(-7.42f,s*9.43f,15.13f),NurseryM(7.42f,s*9.43f,15.13f),.39f,.46f,gun);
        }
        for(int i=0;i<3;i++)Beam(NurseryM(-7.42f,i*6-6,15.13f),NurseryM(7.42f,i*6-6,15.13f),.32f,.42f,bronze);
        MendPart("Nursery frames",1,true);
        int count=0;
        foreach(int s in sides)foreach(int k in sides){
            var p=NurseryM(s*15.56f,k*3.71f,.93f);
            SeedTree(p,count++,1.11f+.21f*s+.31f*k);
            var bed=NurseryM(s*8.41f,k*4.84f);
            WorkTable(bed,1.51f,4.75f,.805f,dryOak);
            for(int i=0;i<5;i++)foreach(int d in sides){
                var stem=bed+P(d*.28f,.805f,(i-2)*.705f);
                Drum(stem,stem+Y*.31f,.142f,.226f,clay,9);
                Bar(stem+Y*.29f,stem+Y*.332f,.236f,milkM,9);
                Bar(stem+Y*.332f,stem+Y*.333f,.188f,umber,9);
                if((i+k+d*s)%3!=0)SeedTree(stem+Y*.33f,i+d,.047f+.012f*i,true);
                Bar(stem+X*s*.174f+Y*.32f,stem+X*s*.22f+Y*.57f,.009f,goldM,5);
                Block(stem+X*s*.22f+Y*.53f,.021f,.091f,.135f,i%2==0?cream:teal);
            }
        }
        MendPart("Root stock",7);
        for(int i=0;i<6;i++){
            int s=i%2==0?-1:1;
            var p=NurseryM(s*(4.44f+.6f*Sin(i)),6*(i/2-1),new[]{1.3f,5.1f,3.72f,-3.5f,-1.5f,2.47f}[i]);
            float h=NurseryM(0,0,15.13f).y-p.y;
            for(int j=0;j<12;j++){
                Vector3 Dir(int n)=>X*Cos(n*PI/6)+Z*Sin(n*PI/6);
                Vector3 Basket(int n,float t)=>p+Dir(n)*(.56f+.91f*t)+Y*(1.61f*t-1.4f);
                var b=Basket(j,1);
                Beam(b,Basket(j,0),.13f,.15f,bronze);
                for(int l=0;l<=4;l++)Bar(Basket(j,l*.25f),Basket(j+1,l*.25f),l==4?.095f:.054f,dryOak,5);
                if(j%3==0)Bar(b,p+Y*h+X*Dir(j).x*.92f,.042f,goldM,6);
                var v=p+Dir(j)*.68f;
                float depth=3+4*Abs(Sin(j*83+i));
                for(int r=1;r<=6;r++){
                    var w=p+Dir(j)*(.51f+.37f*Cos(i+r+j))+Dir(j+3)*.22f*Sin(j+r)-Y*(depth*r/6);
                    Drum(v,w,.028f*(7-r),.023f*(7-r),r>3?teal:umber,5);v=w;
                }
            }
            Drum(p-Y*1.28f,p,.69f,1.37f,umber,14);
            SeedTree(p,i,.71f+.051f*i);
        }
        MendPart("Hanging orchard",7);
        DripRoomM();
        Loop("Root water","Lower air",NurseryM(0,0,1),7,40,.34f,1.34f);
    }
    void SeedTree(Vector3 p,int seed,float scale,bool small=false){
        Vector3 last=p;
        var crown=H("AFCD69");
        for(int i=1;i<=5;i++){
            var q=p+P(.36f*Sin(seed+i)-.28f*Sin(seed),.99f*i,.25f*Cos(i*.76f+seed))*scale;
            Drum(last,q,(.48f-.071f*i)*scale,(.41f-.071f*i)*scale,umberM,small?5:9);last=q;
            if(i<2)continue;
            for(int j=0;j<(small?1:4);j++){
                float a=seed*3+i*2.41f+j*1.57f;
                var d=P(Sin(a),0,Cos(a));var w=Vector3.Cross(d,Y);var u=q+d*(6-i)*scale*.463f+Y*scale*.78f;
                Drum(q,u,.112f*scale,.05f*scale,bronze,5);
                for(int l=-1;l<=1;l++){
                    var along=d+w*l*.74f;float f=scale*(.77f+.14f*Sin(seed+j+l));
                    var b=u+(along*.61f+Y*.6f)*f;
                    var tip=u+(along*1.81f-Y*(.73f+l*.54f))*f;
                    foreach(int side in sides){
                        var edge=b+w*(.38f*f*side)-Y*.23f*f;
                        Face(u,edge,tip,b,side<0?kelpM:i>3?crown:H("52AE82"));
                    }
                }
                if((seed+i+j)%3==0){
                    var fruit=u-Y*scale*.71f;
                    Bar(u,fruit,.026f*scale,kelpM,5);
                    Drum(fruit,fruit-Y*.34f*scale,.06f*scale,.216f*scale,goldM,7);
                    Drum(fruit-Y*.34f*scale,fruit-Y*.59f*scale,.216f*scale,.019f*scale,H("F86A32"),7);
                }
            }
        }
    }
 }
}
