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
    // Reuse all earlier dry openings. Only subdivide the ocean quad containing the new well.
    void ForewaterSurface(){
        var sea=GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Water around North and both heads.asset");
        var vs=source.vertices;var cs=source.colors32;
        var ids=source.triangles;int skipped=0;
        for(int i=0;i<vs.Length;i+=4){
            if(Abs(vs[i].x-225.28f)<.01f&&vs[i+2].x>615&&vs[i+2].z>3400){
                skipped++;
                void Patch(float a,float b,float d,float e){
                    Face(P(a,brine,d),P(a,brine,e),P(b,brine,e),P(b,brine,d),tide);
                }
                Patch(vs[i].x,448,-46000,46000);Patch(612,vs[i+2].x,-46000,46000);
                Patch(448,612,-46000,PierZ-54);Patch(448,612,PierZ+90,46000);
            }else Face(vs[i],vs[i+1],vs[i+2],vs[i+3],cs[i]);
        }
        if(skipped!=1||ids.Length!=108||vs.Length!=80)throw new Exception("Water partition "+skipped+" "+ids.Length+" "+vs.Length);
        sea.sharedMesh=WorksMesh("Forewater tidal datum");
        void Sheet(float a,float b,float d,float e){
            Face(Atoll(a,d,brine),Atoll(a,e,brine),Atoll(b,e,brine),Atoll(b,d,brine),tide);
            Face(Atoll(a,d,brine),Atoll(b,d,brine),Atoll(b,e,brine),Atoll(a,e,brine),tide);
        }
        Sheet(-82,82,-54,-6);Sheet(-82,-64,-6,8);Sheet(64,82,-6,8);Sheet(-82,82,8,90);
        for(int x=-64;x<64;x+=2)Face(GlassBay(x,brine),Atoll(x,8,brine),Atoll(x+2,8,brine),GlassBay(x+2,brine),tide);
        for(int x=-64;x<64;x+=2)Face(GlassBay(x+2,brine),Atoll(x+2,8,brine),Atoll(x,8,brine),GlassBay(x,brine),tide);
        ShorePart("Surface across reef",6);
    }
    static Vector3 GlassBay(float x,float y=well)=>Atoll(x,5+2.6f*Ease(16,0,Abs(x)),y);
    static float Strand(float x)=>well+(2-well)*Clamp01((Abs(x)-16)/46);
    void CaissonFloor(){
        ForewaterSurface();
        Vector3[] Frame(int x){
            float h=Strand(x);
            return new[]{Atoll(x,-6,h-1.16f),Atoll(x,-6,h),GlassBay(x,h),GlassBay(x,h-1.16f)};
        }
        for(int x=-64;x<64;x+=2){
            Join(Frame(x),Frame(x+2),stone,new[]{slate,H("64736F"),slate,gun});
            float y=Strand(x);
            var a=Atoll(x,-6,y);var b=Atoll(x+2,-6,Strand(x+2));
            float Top(float q)=>Max(-.6f,Strand(q)+(q<0?4.55f:3.58f));
            Vector3[] Back(int q)=>Rect(Atoll(q,-6,(Top(q)+Strand(q))*.5f),-Z*.26f,Y*((Top(q)-Strand(q))*.5f+.22f));
            Join(Back(x),Back(x+2),verdSea);
            if(x%8==0){
                var q=Atoll(x,0,y-1.06f);
                Drum(Atoll(x,0,-34),q,2.87f,1.59f,slate,10);
                Beam(q-6.2f*Z,q+Z*7.61f,1.19f,1.02f,inkSea);
            }
        }
        Cap(Frame(-64),slate,false);Cap(Frame(64),slate,true);
        ShorePart("Dry slope",2,true);
        // Curved pressure wall with double sided collision and a continuous watertight sill.
        for(int x=-64;x<64;x+=2){
            var a=GlassBay(x,Strand(x)-.19f);var b=GlassBay(x+2,Strand(x+2)-.19f);
            Vector3 c=GlassBay(x+2,Max(-.51f,b.y+(x+2<0?4.54f:3.57f))),d=GlassBay(x,Max(-.51f,a.y+(x<0?4.54f:3.57f)));
            Face(a,b,c,d,glaze);Face(d,c,b,a,glaze);
        }
        ShorePart("Pressure panes",7,true);
        for(int x=-64;x<64;x+=2){
            float hi=Max(-.51f,Strand(x)+(x<0?4.35f:3.38f)),end=Max(-.51f,Strand(x+2)+(x+2<0?4.35f:3.38f));
            var a=GlassBay(x,Strand(x));var b=GlassBay(x+2,Strand(x+2));
            var c=GlassBay(x,hi);var d=GlassBay(x+2,end);
            Beam(a+Y*.16f,b+Y*.16f,.37f,.44f,inkSea);Beam(a+Y*.375f,b+Y*.375f,.37f,.054f,bronze);
            Beam(c,d,.48f,.43f,verdSea);
            if((x+4)%8==0||Abs(x)==64){
                Bar(a,c,.117f,verdSea,10);
                if(Abs(x)>1)Bar(a-.071f*Z,c-.071f*Z,.059f,gilt);
                Bar(a,a+Y*.54f,.218f,bronze);
            }
            if(Abs(x)<=16){
                Beam(GlassBay(x,-1.45f),GlassBay(x+2,-1.45f),.71f,.69f,verdSea);
                Beam(GlassBay(x,-1.85f),GlassBay(x+2,-1.85f),.57f,.12f,bronze);
            }
            if((x+4)%8==0&&Abs(x)<=44){
                var e=Atoll(x,-5.7f,Strand(x));var f=Atoll(x,-5.7f,hi);
                Beam(e,f,.39f,.42f,inkSea);
                Beam(f,c,.33f,.51f,verdSea);
                Beam(f-Y*1.92f,f+Z*2.43f,.24f,.31f,bronze);
                Beam(c-Y*1.82f,c-Z*2.09f,.31f,.32f,verdSea);
            }
        }
        ShorePart("Pressure mullions",1,true);
        // The west ramp has a covered landing. A lower seat runs along the outside of the opposite ramp.
        for(int x=-64;x<64;x+=2){
            float Ht(int u)=>u<0?Max(-.87f,Strand(u)+4.35f):Max(-.87f,Strand(u)+3.38f);
            if(x>38||x< -52)continue;
            Vector3[] Edge(int j)=>new[]{Atoll(j,-6.2f,Ht(j)),Atoll(j,-6.2f,Ht(j)+.33f),GlassBay(j,Ht(j)+.33f),GlassBay(j,Ht(j))};
            Join(Edge(x),Edge(x+2),inkSea,new[]{bronze,verdSea,bronze,verdSea});
        }
        ShorePart("Breakwater roof",1,true);
        var route=Enumerable.Range(-32,65).Select(i=>Atoll(i*2,0,Strand(i*2))).ToArray();
        routes.Add(("From one ramp to the other",route));
        routes.Add(("Cleaning station",new[]{Atoll(0,0),Atoll(-2.4f,2),Atoll(-2.4f,5.91f),Atoll(0,6.1f),Atoll(0,2.42f),Atoll(5.2f,2.42f),Atoll(8,4.1f),Atoll(14,3.5f),Atoll(16,0)}));
        routes.Add(("Census",new[]{Atoll(-10,0),Atoll(-10,-3.4f),Atoll(0,-3.4f),Atoll(10,-3.4f),Atoll(10,0)}));
        Loop("Current in the pier","Lower air",Atoll(0,-5,-6),3,23,.33f,.85f);
        foreach(int s in sides)Loop("Eddy "+s,"Runoff",Atoll(s*53,5,-2),4,43,.39f,.77f);
    }
 }
}
