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

    sealed partial class LaceRoom {
        // Front bay, deep wall, stair-side bay. The passage to the rear opening stays clear.
        static readonly (Use front,Use back,Use stair)[] upstairs={
            (Use.Chart,Use.Books,Use.Settle),
            (Use.Loom,Use.Bolts,Use.Cot),
            (Use.Organ,Use.Settle,Use.Settle),
            (Use.Vat,Use.Herbs,Use.Bolts),
            (Use.Bells,Use.Chart,Use.Books),
            (Use.Garden,Use.Bunk,Use.Tea),
            (Use.Cot,Use.Chart,Use.Cot),
            (Use.Boat,Use.Sail,Use.Boat),
            (Use.Settle,Use.Garden,Use.Garden),
            (Use.Sail,Use.Loom,Use.Settle),
            (Use.Tea,Use.Pantry,Use.Stove),
            (Use.Books,Use.Books,Use.Bolts)
        };
        public void UpperRoom(){
            int n=id/3;
            var row=upstairs[n];
            var name="Lace upstairs "+plan[id].name;
            void Frame(int sector){
                switch(sector){
                    case 0:u=Z;f=-door;p=home+door*(n%3==0?3.41f:3.66f);break;
                    case 1:u=door;f=Z;p=home-Z*3.57f-door*.59f;break;
                    case 2:u=door;f=-Z;p=home+Z*3.58f+door*.52f;break;
                    case 3:u=door;f=Z;p=home-Z*.25f;break;
                }
            }
            w.SrPair(()=>{
                var roles=new[]{row.front,row.back,row.stair};
                for(int j=0;j<3;j++){Frame(j);Furniture(roles[j]);}
                Frame(3);
                if(n==10||n==2||n==8){
                    float r=n==10?1.053f:.92f;
                    var t=A(-.58f,0,-1.54f);
                    Cone(t,t+Y*.67f,.286f,.19f,srDark,0);
                    Cone(t+Y*.64f,t+Y*.75f,r-.1f,r,srPine,0,24);
                }
                Frame(0);
                if(n==6){
                    var a=A(-.15f,1.53f,-1.06f);
                    for(int j=0;j<3;j++)Line(a,a-Y*1.53f+Rad(j*2*PI/3)*.31f,.036f,srDark,0);
                    Cone(a+f*.49f,a-f*.712f+Y*.115f,.043f,.162f,srGold,1,12);
                }
                w.SrPart(name+" fittings",0,true);
                for(int j=0;j<3;j++){Frame(j);Goods(roles[j]);}
                Frame(3);
                if(n%3==0||n==5||n==11)Mat();
                else{
                    float r=n==10?1.91f:1.64f;
                    var centre=A(-.12f,.022f,-.09f);
                    for(int i=0;i<4;i++){
                        float radius=r-i*.12f;
                        Cone(centre+Y*(i*.006f),centre+Y*(i*.006f+.006f),radius,radius,
                             i==1?srCloth:i==2?trim:dye,4,36);
                    }
                }
                if(n==10||n==2||n==8){
                    var t=A(-.58f,.758f,-1.54f);
                    if(n==10){
                        Pot(t,.564f,srTeal);
                        for(int j=0;j<(far?3:8);j++)w.Stoneware(t+Rad(j*.7854f)*.834f,.178f,j%2==0?trim:srCloth,j%3!=0);
                        w.WetTag(7);
                    }else if(n==2){
                        for(int j=0;j<3;j++)Box(t+f*(j*.36f-.37f),.86f,.016f,.335f,srCloth,4);
                        if(!far)for(int j=0;j<21;j++)Box(t+Y*.011f+f*(j*.048f-.51f),.67f,.004f,.005f,srBlack,12);
                        Lamp(t+u*.631f);
                    }else{
                        Pot(t,.48f,dye);
                        for(int j=0;j<(far?3:21);j++){
                            var b=t+Y*.516f;
                            var d=Rad(j*2.4f);
                            var v=Vector3.Cross(d,Y)*.091f;
                            var c=b+Y*(.37f+.11f*Sin(j))+d*.23f;
                            w.Face(b,c-v,c+d*.26f+Y*.27f,c+v,YellowLeaf(j));
                        }
                        w.WetTag(12);
                    }
                }
                Frame(0);
                if(n==0||n==9)Instrument(n==9);
                if(n==3||n==4||n==7||n==11||n==1){
                    // The beam spans the back of the work place. Thin sample cloths hang to dry.
                    foreach(int j in sides){
                        Line(A(1.82f*j,0,-.51f),A(1.82f*j,3.17f,-.51f),.062f,srTeal,0);
                        if(!far)Line(A(1.82f*j,2.57f,-.51f),A(1.33f*j,3.09f,-.51f),.029f,srGold);
                    }
                    Line(A(-1.89f,3.08f,-.51f),A(1.89f,3.08f,-.51f),.061f,srDark,0);
                    if(n==3){
                        for(int j=0;j<6;j++)Cloth(A(-1.46f+j*.58f,3.06f,-.51f),.526f,1.23f+.39f*Cos(j*1.7f),j%2==0?H("355E7D"):H("242F62"),-.13f);
                    }else{
                        foreach(int s in sides)Cloth(A(1.54f*s,3.067f,-.509f),.49f,n==11?.8f:1.76f,dye,.17f);
                    }
                }
                Frame(3);
                // A lamp on a turned post casts its reflection in the rear opening.
                var foot=A(-3.68f,0,-1.51f);
                Cone(foot,foot+Y*.198f,.274f,.144f,srTeal,1,12);
                Cone(foot+Y*.173f,foot+Y*1.03f,.109f,.073f,srPine,0);
                Cone(foot+Y*.973f,foot+Y*1.04f,.129f,.237f,srGold,1,12);
                Lamp(foot+Y*1.04f);
                if(!far){
                    for(int j=0;j<9;j++){
                        var q=foot+Y*(.34f+.061f*j);
                        Cone(q,q+Y*.03f,.124f-.003f*j,.119f-.003f*j,srGold,1,10);
                    }
                }
                w.SrPart(name+" pieces",0);
            });
        }
        void Instrument(bool sewing){
            var o=A(.05f,1.82f,sewing?.34f:0);
            int bands=sewing?2:4,steps=far?12:36;
            foreach(int j in sides)Line(o+u*.79f*j-Y*1.01f,o+u*.77f*j,.046f,srDark,0);
            for(int j=0;j<bands;j++){
                float r=.78f-.047f*j;
                Vector3 Axis(float a)=>sewing?u:Rad(a);
                var horizontal=Axis(j*.94f);
                var vertical=j==3?Vector3.Cross(Y,horizontal):Y;
                Vector3 Pos(int n)=>o+r*(Sin(n*2*PI/steps)*horizontal+Cos(n*2*PI/steps)*vertical);
                for(int n=0;n<steps;n++)Line(Pos(n),Pos(n+1),j==0?.043f:.025f,j==1?srDark:srGold,1);
            }
            if(!sewing){
                Cone(o-Y*.76f,o+Y*.75f,.027f,.027f,srGold,1);
                Cone(o-Y*.135f,o,.054f,.151f,srTeal,7,12);
                Cone(o,o+Y*.135f,.151f,.054f,srTeal,7,12);
            }else{
                for(int j=-7;j<=7;j++){
                    float x=j*.096f,y=Sqrt(.53f-x*x);
                    Line(o+u*x-Y*y,o+u*x+Y*y,.014f,j%3==0?srCloth:trim,4);
                    if(!far)Line(o+u*y+Y*x,o-u*y+Y*x,.018f,j%2==0?dye:srGold,4);
                }
            }
        }
    }
 }
}
