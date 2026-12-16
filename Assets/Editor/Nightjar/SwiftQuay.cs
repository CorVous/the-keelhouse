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
    static readonly Color terr=H("DF693B"),chalkS=H("FFE0AC"),weatherS=H("29595A"),goldS=H("EDB760"),nightS=H("223849"),timberS=H("AF7851"),glowS=new Color(1,.68f,.24f,0);
    const float loftS=3.8f;
    static Vector3 SP(float x,float z,float y=0)=>P(x,y,z);
    void SwiftDeck(){
        // The two tongues fan into the grade of the existing road over the last four metres.
        foreach(int s in new[]{0,1}){
            float y=s*loftS,z=s*13.6f;
            float Ht(float x,float t)=>y+(.021f+.27883f*t)*Clamp01((x-14)/5);
            Vector3[] Rib(float x){
                var a=SP(x,z-1.45f,Ht(x,-1.45f));var b=SP(x,z+1.45f,Ht(x,1.45f));
                return new[]{a,b,b-Y*.31f,a-Y*.31f};
            }
            var last=Rib(s==0?9:8.75f);
            foreach(float x in new[]{14,15,16,17,18,19.34f}){
                var next=Rib(x);Join(last,next,timberS,new[]{timberS,bronze,nightS,bronze});last=next;
            }
        }
        Block(SP(-2.55f,0,-.161f),23.1f,.322f,3.18f,timberS);
        Block(SP(-.64f,4.93f,-.178f),19.28f,.356f,6.68f,timberS);
        Block(SP(-7.25f,0,loftS-.161f),19.7f,.322f,3.18f,timberS);
        Block(SP(-15.58f,6.87f,loftS-.161f),3.04f,.322f,10.56f,timberS);
        Block(SP(-4.175f,13.6f,loftS-.161f),25.85f,.322f,2.9f,timberS);
        var lower=SP(-12.23f,1.59f);var upper=SP(-12.23f,12.15f,loftS);
        Vector3[] Stair(Vector3 a)=>new[]{a-X*1.52f,a-X*1.52f-Y*.332f,a+X*1.52f-Y*.332f,a+X*1.52f};
        Join(Stair(lower),Stair(upper),timberS);Cap(Stair(lower),bronze,false);Cap(Stair(upper),bronze,true);
        SwiftPart(root,"Floors",0,true);
        // Cantilever trusses land on the chord and on the deep diagonal beneath the road.
        foreach(float z in new[]{.31f,6.18f,13.36f}){
            float y=z*.27883f;
            var start=SP(20.34f,z,y-1.45f);var bottom=SP(20.34f,z,y-24.21f);
            var end=SP(-15.8f,z,-1.23f);
            if(z<1)end=SP(-13.6f,z,-1.23f);
            var stem=SP(20.34f,z,-1.23f);
            Beam(stem,end,.78f,1.42f,nightS);
            Beam(start,bottom,1.32f,1.48f,weatherS);
            Beam(end,bottom,.83f,1.15f,nightS);
            for(int j=1;j<6;j++){
                var l=Vector3.Lerp(end,stem,j/6f);
                var r=Vector3.Lerp(end,bottom,j/6f);
                Beam(l,r,.49f,.51f,weatherS);
                Beam(l,Vector3.Lerp(end,bottom,(j+1)/6f),.36f,.51f,slipW);
                Block(l,1.22f,1.63f,.85f,weatherS);
                foreach(int s in sides)foreach(int t in sides){
                    var u=l+P(s*.391f,t*.5f,0);
                    Drum(u-Z*.54f,u+Z*.54f,.128f,.128f,bronze,7);
                }
            }
        }
        foreach(float x in new[]{-13.31f,-10.21f,-5.95f,-1.88f,2.17f,8.21f,13.91f,18.05f}){
            Beam(SP(x,-1.57f,-.495f),SP(x,14.92f,-.495f),.39f,.49f,weatherS);
            Beam(SP(x,13.61f,-.72f),SP(x,13.61f,3.38f),.38f,.44f,nightS);
            Beam(SP(x,12.22f,3.33f),SP(x,14.97f,3.33f),.38f,.41f,bronze);
        }
        foreach(float x in new[]{-16.53f,-14.6f}){
            Beam(SP(x,-1.6f,3.24f),SP(x,14.97f,3.24f),.34f,.51f,weatherS);
            foreach(float z in new[]{.31f,6.18f,13.36f})
                Beam(SP(-13.54f,z,-1.26f),SP(x,z,3.23f),.218f,.247f,nightS);
        }
        foreach(float x in new[]{-10.14f,-6.03f,-1.87f,2.02f}){
            Beam(SP(x,1.72f,.08f),SP(x,1.72f,3.6f),.18f,.19f,weatherS);
            Beam(SP(x,1.72f,1.97f),SP(x,-1.35f,3.55f),.149f,.18f,bronze);
            Beam(SP(x,1.78f,3.58f),SP(x,-1.5f,3.58f),.174f,.192f,nightS);
        }
        SwiftPart(root,"Iron knees",1,true);
        void Rail(Vector3 a,Vector3 b){
            int m=CeilToInt((b-a).magnitude/1.62f);
            for(int j=0;j<=m;j++){
                var p=Vector3.Lerp(a,b,j/(float)m);
                Drum(p-Y*.097f,p+Y*1.066f,.041f,.032f,bronze,8);
                Drum(p,p+Y*.101f,.081f,.069f,goldS,8);
                Drum(p+Y*.991f,p+Y*1.099f,.072f,.063f,goldS,8);
                Drum(p+Y*1.099f,p+Y*1.143f,.063f,.026f,goldS,8);
            }
            Drum(a+Y*1.04f,b+Y*1.04f,.04f,.04f,goldS,10);
            Drum(a+Y*.535f,b+Y*.535f,.019f,.019f,bronze,7);
            Beam(a-Y*.073f,b-Y*.073f,.14f,.245f,bronze);
        }
        void Row(float y,params (float x,float z)[] lane){
            for(int j=1;j<lane.Length;j++)Rail(SP(lane[j-1].x,lane[j-1].z,y),SP(lane[j].x,lane[j].z,y));
        }
        Row(0,(14,-1.44f),(-13.94f,-1.44f),(-13.94f,1.46f),(-13.66f,1.46f));
        Row(0,(14,1.44f),(8.92f,1.44f),(8.92f,8.19f),(-10.21f,8.19f),(-10.21f,1.49f),(-10.79f,1.49f));
        Row(loftS,(14,15),(-17,15),(-17,-1.44f),(2.52f,-1.44f),(2.52f,1.47f),(1.96f,1.47f));
        Row(loftS,(-10.22f,1.48f),(-14.13f,1.48f),(-14.13f,12.2f),(-13.68f,12.2f));
        Row(loftS,(-10.78f,12.2f),(14,12.2f));
        foreach(int s in sides){
            Rail(lower+X*s*1.44f,upper+X*s*1.44f);
            foreach(int t in new[]{0,1})Rail(SP(14,13.6f*t+s*1.44f,t*loftS),SP(18.94f,13.6f*t+s*1.44f,t*loftS+s*.4f));
        }
        SwiftPart(root,"Handrails",2,true);
    }
    void SwiftWalk(){
        void Run(string title,params Vector3[] pts)=>routes.Add((title,pts.Select(a=>a+SW(0,0)).ToArray()));
        Run("From Crown",SP(21,0),SP(8,0),SP(-12.23f,0));
        Run("The rising turn",SP(-12.23f,0),SP(-12.23f,1.59f),SP(-12.23f,12.15f,loftS),SP(-12.23f,13.6f,loftS));
        Run("Along the back",SP(21,13.6f,loftS),SP(-15.58f,13.6f,loftS));
        Run("Laundry gallery",SP(-15.58f,13.6f,loftS),SP(-15.58f,0,loftS),SP(1.23f,0,loftS));
        Run("Tea shop",SP(5,0),SP(5,3.12f),SP(5,5.92f));
        for(int j=0;j<6;j++){
            float x=NestX(j),y=j>=3?loftS:0;
            Run("Nest "+(j+1),SP(x,0,y),SP(x,2.53f,y),SP(x,4.27f,y));
        }
    }
 }
}
