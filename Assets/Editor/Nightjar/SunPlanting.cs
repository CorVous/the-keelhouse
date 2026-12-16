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
    void HerbBed(List<Vector3> row,int n){
        foreach(var p in row){
            for(int j=0;j<12;j++){
                var b=p+P(Bud(-.77f,.77f),-.012f,Bud(-1.21f,1.21f));
                for(int k=0;k<7;k++)
                    Lance(b,Rad(k*2.4f)+Y*Bud(.23f,1.45f),Bud(.156f,.435f),fruitGreens[buds.Next(7)]);
            }
            foreach(int s in sides){
                for(int j=0;j<12;j++){
                    var at=p+X*Bud(1.07f,1.92f)*s+Z*Bud(-1.29f,1.29f)-Y*.381f;
                    var v=Rad(Bud(0,6.28f));var t=Vector3.Cross(Y,v)*.038f;
                    Face(at,at+v*.072f+t,at+v*.155f,at+v*.076f-t,j%3==0?jGold:fruitGreens[(n+j)%7]);
                    sunCoord.AddRange(new[]{new Vector2(0,0),new Vector2(-1,.53f),new Vector2(0,1),new Vector2(1,.5f)});
                }
            }
        }
        SunPart("Thyme "+n,4);
        foreach(var p in row)foreach(int s in sides){
            for(int i=0;i<10;i++){
                var at=p+X*s*.949f-Y*.318f+Z*(i-5)*.27f;
                Face(at,at+Y*.245f,at+Y*.245f+Z*.268f,at+Z*.268f,milkS);
                sunCoord.AddRange(new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)});
            }
        }
        SunPart("Raised bed tiles "+n,7);
    }
    void EspalierBranch(Vector3 p,int row){
        var u=row==0?-X:X;
        // Start from a real bough, then follow the training wire over the walkway.
        var from=sprigs[sprigs.Count-15].Item1;
        var a=p+u*1.4f+Y*Bud(2.58f,3.11f);
        var b=p+u*Bud(3.6f,4.34f)+Y*Bud(2.58f,3.22f)+Z*Bud(-.88f,.91f);
        Drum(from,a,.059f,.048f,caneS,7,false);Drum(a,b,.052f,.017f,caneS,7,false);
        for(int i=0;i<13;i++){
            var knot=Vector3.Lerp(a,b,i/12f);
            var end=knot+u*Bud(-.34f,.5f)+Z*Bud(.52f,1.46f)*(i%2==1?-1:1)+Y*Bud(-.234f,.51f);
            Bar(knot,end,.016f,huskS,5);
            for(int j=0;j<21;j++){
                var stem=Vector3.Lerp(knot,end,(j+1)/21f);
                sprigs.Add((stem,Rad(Bud(0,6.28f))+Y*Bud(-.57f,.55f),Bud(.28f,.56f)));
            }
            if(i%3==0){
                var pt=end-Y*.256f;Bar(end,pt,.01f,caneS,6);
                lemons.Add((pt,.109f));petalsS.Add(end);
            }
        }
    }
    void Cultivar(){
        // Fruit on the coastward side, trained round the columns and over the water.
        var sprays=new List<(Vector3,Vector3,Color)>();
        for(int row=0;row<3;row++){
            float x=row==0?6.85f:row==1?17.13f:27.08f;
            float top=4.36f-.46f*row;
            foreach(float z in new[]{-26.76f,-16.33f,-11,-5.6f,7.4f,13,22.06f,26.76f}){
                var o=LCit(x,z,-StepSun*row);
                var color=z< -12?H("AE4B80"):z>9?H("CE739E"):H("F27858");
                for(int side=0;side<2;side++){
                    Vector3 Stem(float t){
                        var v=Rad(t*7+side*PI);
                        return o+v*(t<.17f?.39f:.333f)+Y*(top*Min(1,t))+Z*(side==0?-1:1)*Max(0,t-1)*5;
                    }
                    var prev=Stem(0);
                    for(int i=1;i<=24;i++){
                        var q=Stem(i/18f);
                        Bar(prev,q,.018f,huskS,5);prev=q;
                        for(int k=0;k<4;k++)
                            sprays.Add((q,Rad(2.4f*k+i*.31f)+Y*Bud(-.71f,1),fruitGreens[buds.Next(7)]));
                        if(i>12&&i%2==1){
                            float drop=Bud(.19f,.89f);
                            for(int j=0;j<9;j++){
                                var v=Rad(j*2.39f);
                                var a=q-Y*j*drop/9+v*.035f;var w=Vector3.Cross(v,Y)*(.061f-.003f*j);
                                Face(a-w,a+Y*.05f,a+v*.113f+w,a+v*.08f-Y*.055f,color);
                                Face(a+w,a-w*.42f,a-w-Y*.044f,a-Y*.069f,j%2==0?H("F3B0AA"):color);
                            }
                            Bar(q,q-Y*drop,.008f,fruitGreens[0],4);
                        }
                    }
                }
            }
        }
        SunPart("Bower flowers",0);
        foreach(var v in sprays)Lance(v.Item1,v.Item2,Bud(.177f,.382f),v.Item3);
        SunPart("Bower leaves",4);
        // A single graft cut for examination. The rind is pith, the inside is nacre.
        var table=LCit(15.66f,33.42f,-8.5f);
        foreach(int s in sides)foreach(int t in sides){
            var q=table+X*s*1.14f+Z*t*.355f;
            Beam(q,q+Y*.95f,.087f,.09f,inkS);
        }
        Block(table+Y*.982f,2.72f,.137f,1.09f,caneS);
        foreach(int s in sides){
            var q=table+X*s*1.244f;
            Beam(q+Y*.98f,q+Y*2.34f,.064f,.064f,huskS);
            GillLamp(q+Y*2.5f,.148f);
        }
        Beam(table+Y*2.24f-X*1.21f,table+Y*2.24f+X*1.21f,.056f,.058f,bronze);
        for(int j=0;j<4;j++){
            var p=table+X*(.831f-.554f*j)+Y*1.051f;
            Drum(p,p+Y*.06f,.161f,.225f,jInk,16);
            Drum(p+Y*.054f,p+Y*.084f,.226f,.226f,milkS,16);
            if(j==1)continue;
            Drum(p+Y*.081f,p+Y*.143f,.125f,.113f,inkS,16);
            Citron(p+Y*.257f,.15f,.16f,j==3?H("8DA925"):jGold);
        }
        var c=table+X*.277f+Y*1.129f;
        Drum(c,c+Y*.028f,.069f,.116f,peelS,22);
        Drum(c+Y*.028f,c+Y*.073f,.116f,.155f,peelS,22);
        Drum(c+Y*.073f,c+Y*.108f,.155f,.174f,peelS,22);
        Drum(c+Y*.108f,c+Y*.16f,.174f,.179f,peelS,22);
        Drum(c+Y*.16f,c+Y*.18f,.178f,.178f,milkS,22);
        for(int i=0;i<9;i++)Bar(c+Y*.186f,c+Y*.186f+Rad(2*PI*i/9)*.156f,.004f,milkS,5);
        SunPart("Pearl lime",0,true);
        for(int i=0;i<36;i++){
            var centre=c+Y*.182f;
            int start=verts.Count;
            Face(centre,centre+Rad(i*PI/18)*.157f,centre+Rad((i+1)*PI/18)*.157f,centre,milkS);
            for(int v=start;v<verts.Count;v++)sunCoord.Add(new Vector2(verts[v].x-c.x,verts[v].z-c.z)*33);
        }
        SunPart("Cut face",6);
        routes.Add(("Pearl lime",new[]{LCit(18,35,-8.5f),LCit(15.91f,34.52f,-8.5f),LCit(13,35,-8.5f)}));
    }
 }
}
