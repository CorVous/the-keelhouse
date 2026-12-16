using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        // The same survey stations drive construction and the walking checks.
        static float Shore(int side,int level=0,float d=0) => (side<0?-84:154)+side*(20*level+d);
        static float End(int direction) => direction<0?-100:122;
        static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);
        static Vector3 W(int side,int level,float d,float z) => P(Shore(side,level,d),22*level,z);

        // Along a straight edge, cut the rail at every real doorway.
        void Guard(float x,float z,float length,float y,bool north,params float[] gaps)
        {
            float start=north?z:x, end=start+length;
            void Part(float a,float b)
            {
                if(b-a<.13f) return;
                if(north) Fence(x,a,x,b,y);
                else Fence(a,z,b,z,y);
            }
            for(int i=0;i<gaps.Length;i+=2)
            {
                Part(start,Min(gaps[i],end));
                start=Max(start,gaps[i+1]);
            }
            Part(start,end);
        }

        void Terraces(int side)
        {
            string bank=side<0?"Western":"Eastern";
            for(int n=0;n<=6;n++)
            {
                float X(float d) => Shore(side,n,d);
                float y=n*22;
                Zone(bank+" embankment "+n,X(7),y,10);
                void Slab(string label,Material material,float a,float b,float from,float to,float top)
                {
                    Deck(label,material,Min(X(a),X(b)),Max(X(a),X(b)),from,to,top,1.2f);
                }
                Slab("Coping",n%2==0?stone:mist,0,14,-107,129,y);
                foreach(float z in new[]{-106.82f,128.82f})
                    Fence(X(.1f),z,X(n==6?13.85f:14),z,y);
                if(n==0)
                {
                    if(side<0) Guard(X(.14f),-107,236,0,true,65.5f,70.5f);
                    else Guard(X(.14f),-107,236,0,true,-25.5f,-20.5f);
                }
                else
                {
                    var cuts=new List<float>();
                    if(n%2==1) cuts.AddRange(new float[]{-107,-94});
                    if(n==6 || n==4) cuts.AddRange(new float[]{-46,-38});
                    if(n%2==0) cuts.AddRange(new float[]{4,16});
                    if(n==6) cuts.AddRange(new float[]{58,66,110,118});
                    if(n%2==1) cuts.AddRange(new float[]{116,129});
                    Guard(X(.12f),-107,236,y,true,cuts.ToArray());
                }
                // Brass and turquoise kerbs mark the uphill and level ways.
                foreach(float z in new[]{-100,10,122})
                {
                    Box("Crosswalk inlay",n%2==0?tile:copper,X(7),y+.009f,z,13.98f,.018f,.29f,false);
                    if(n<6) Lamp(X(12.82f),y,z+4.47f,3.8f);
                    // Knots on each marker correspond to the floor, even in dim light.
                    Box("Gauge",pine,X(3.77f),y+1.32f,z-3.62f,.84f,2.64f,.32f);
                    for(int k=0;k<=n;k++)
                        Box("Gauge stud",k==n?lamp:pearl,X(3.77f),y+.55f+k*.28f,z-3.62f,.98f,.122f,.41f,false);
                }
                if(n==6)
                {
                    Fence(X(13.8f),-107,X(13.8f),129,y);
                    break;
                }
                bool up=n%2==0;
                float mid=y+(up?0:22),end=y+(up?22:0);
                Slab("Central landing",tile,14,20,4,16,mid);
                Slab("South landing",tile,14,20,-107,-94,end);
                Slab("North landing",tile,14,20,116,129,end);
                foreach(int dir in new[]{-1,1})
                {
                    float a=dir<0?4:16,b=dir<0?-94:116;
                    Walk(P(X(17),mid,a),P(X(17),end,b),6,side<0?slate:pine);
                    float boundary=dir<0?-106.82f:128.82f;
                    Fence(X(14),boundary,X(20),boundary,end);
                    if(!up) Fence(X(19.89f),dir<0?-107:116,X(19.89f),dir<0?-94:129,y);
                    for(int j=1;j<=7;j++)
                    {
                        float z=Lerp(a,b,j/8f);
                        float h=Lerp(mid,end,j/8f)-y;
                        Box("Incline bearer",iron,X(16.91f),y+h-.71f,z,6.15f,.56f,.69f,false);
                        foreach(float d in new[]{14.52f,19.64f})
                            Box("Incline support",iron,X(d),y+(h-1)*.5f,z,.4f,h-.75f,.48f);
                        if(j%2==0) Lamp(X(19.8f),y+h,z,1.33f);
                    }
                }
                // A raised landing only opens inwards where a span meets it.
                if(up && (n==4 || (n==2 && side>0))) Fence(X(14.1f),-107,X(14.1f),-94,end);
                if(up && n==4) Fence(X(14.1f),116,X(14.1f),129,end);
                if(!up && n!=5) Fence(X(14.1f),4,X(14.1f),16,mid);
                if(up) Fence(X(19.88f),4,X(19.88f),16,y);

                // The back of every terrace is hollow, with two through-passages
                // under the high half of each incline. Walk alongside the plumbing.
                const float neg=-42, pos=62;
                Guard(X(13.91f),-94,98,y,true,neg-2,neg+2);
                Guard(X(13.91f),16,100,y,true,pos-2,pos+2);
                foreach(float z in new[]{neg,pos})
                {
                    Box("Inspection arch",pine,X(20),y+4.5f,z,1.08f,.49f,4.79f,false);
                    Box("Light trough",side>0?pearl:lamp,X(20),y+4.20f,z,.76f,.17f,3.92f,false);
                    foreach(int s in new[]{-1,1})
                        Box("Arch post",iron,X(20),y+2.28f,z+s*2.23f,.27f,4.56f,.26f);
                }
                Slab("Valve gallery",slate,20,34,-107,129,y);
                foreach(float z in new[]{neg,pos}) Slab("Cross passage",iron,14,20,z-2,z+2,y);
                Guard(X(20.11f),-107,236,y,true,neg-2,neg+2,pos-2,pos+2);
                if(n==0)
                {
                    foreach(var pair in new[]{new[]{-107,-45},new[]{-39,59},new[]{65,129}})
                        Box("Foundation",slate,X(33.73f),10.43f,(pair[0]+pair[1])*.5f,.54f,20.92f,pair[1]-pair[0]);
                    foreach(float z in new[]{neg,pos})
                        Box("Sill lintel",tile,X(33.73f),13.4f,z,1,14.96f,6.12f);
                }
                else Box("Retaining skin",slate,X(33.73f),y+10.43f,11,.54f,20.92f,236);
                foreach(float z in new[]{-106.67f,128.67f})
                    Box("End abutment",stone,X(27),y+10.42f,z,14,20.93f,.65f);
                for(int j=0;j<10;j++)
                {
                    float z=-96+24*j;
                    Box("Buttress",iMat(n),X(30.35f),y+10.45f,z,6.1f,20.95f,3.25f);
                    Box("Outfall",iron,X(26.8f),y+19.88f,z,13.59f,1.81f,2);
                    Box("Sodium inspection strip",lamp,X(26.8f),y+18.86f,z,6.8f,.23f,.42f,false);
                    if(Abs(z-neg)>4 && Abs(z-pos)>4)
                    {
                        Box("Intake jamb",stone,X(20.65f),y+10.42f,z,1.3f,20.9f,1.41f);
                        Box("Sight glass",glass,X(20.65f),y+5.44f,z,1.43f,6.42f,1.55f,false);
                    }
                    Drum("Expansion bell",j%3==0?copper:tile,X(29),y+3.4f,z+10,2.14f,6.8f,true);
                    Drum("Pressure stem",iron,X(29),y+13.6f,z+10,.78f,14.42f);
                }
                for(int j=0;j<3;j++)
                    Beam("Penstock",j==1?copper:iron,P(X(23.5f+j*2),y+9+j*2,-106.4f),P(X(23.5f+j*2),y+9+j*2,128.45f),1.27f,1.19f);
                Bench(X(26),y,10,4,90*side);
                Material iMat(int level) => level%2==0?pine:iron;
            }
        }

        void BasinLinks()
        {
            Zone("Saltmouth - reverse lock and gates",-68,0,10);
            // Open deck through the piers, with overhead sluice machinery and
            // room to watch the water on either side of each gate.
            Deck("Lock towpath",stone,-74,-62,-97,119,0,.95f);
            foreach(float z in new[]{-96, -72,-48,-24,0,24,48,72,96,118})
            {
                foreach(float x in new[]{-73.17f,-62.83f})
                {
                    Box("Gate pier",mist,x,31,z,1.63f,69,2.48f);
                    Box("Hoist runner",iron,x,30,z-1.36f,1.1f,64,.37f,false);
                    Box("Hoist lead",copper,x,29,z-1.63f,.28f,62,.24f,false);
                }
                Box("Raised tide shutter",slate,-68,29,z,9.62f,39,1.18f);
                Box("Sill",tile,-68,9.78f,z,10.17f,1.05f,1.59f);
                Box("Top lintel",iron,-68,64.5f,z,12,2,1.84f);
                Box("Shutter lamp",lamp,-68,9.09f,z,4.7f,.22f,.33f,false);
                foreach(float x in new[]{-70.8f,-65.2f}) Drum("Ram",iron,x,56.5f,z,.35f,16.53f);
            }
            foreach(float x in new[]{-73.89f,-62.11f})
                Guard(x,-97,216,0,true,65.5f,70.5f);
            foreach(float z in new[]{-96.83f,118.8f}) Fence(-74,z,-62,z);
            Walk(P(-23,0,68),P(-62,0,68),5,oak);
            Walk(P(-74,0,68),P(-84,0,68),5,oak);
            for(int i=0;i<5;i++) Box("Bridge pile",iron,-26-i*8,-1.32f,68,.7f,2.1f,4.94f);
            // Hatched workshop where boat crews keep their sounding weights.
            foreach(int i in new[]{-1,1})
            {
                float x=-68+i*3.98f;
                Bench(x,0,60,5.4f,-90*i);
                Deck("Gauge bench",oak,x-.76f,x+.76f,77,84,1,1);
                for(int j=0;j<5;j++) Drum("Plumb weight",j==2?pearl:copper,x,1.3f,78+j*1.2f,.35f,.6f);
            }
            Zone("Wrack line - strand and nesting rafts",35,0,-42);
            Walk(P(6,0,0),P(32,0,0),5,oak);
            Deck("Tide turn",stone,32,38,-3,3,0);
            Walk(P(35,0,-3),P(35,0,-35),5,oak);
            Deck("Steward blind",oak,24,46,-49,-35,0);
            Walk(P(35,0,-49),P(35,0,-113),5,oak);
            for(int side=-1;side<=1;side+=2)
            {
                float x=35+side*7;
                Bench(x,0,-38,4,180);
                Box("Low viewing blind",pine,x,.63f,-43,6,1.26f,.23f);
                foreach(int i in new[]{-1,1}) Box("Blind post",pine,x+i*2.85f,1.84f,-43,.25f,3.68f,.28f);
                Box("Hide eaves",reed,x,3.56f,-41,6.54f,.41f,6.22f);
                for(int j=0;j<18;j++)
                {
                    float rx=35+side*(14+j%5*6.15f+3*Sin(j*13)),rz=-31-j*1.85f;
                    Drum("Mudflat",j%3==0?reed:stone,rx,-1.11f,rz,3+j%3,1.42f);
                    for(int k=0;k<3;k++)
                        Drum("Hollow nest",oak,rx+1.4f*Sin(2*k),-.29f,rz+1.4f*Cos(2*k),.56f,.27f);
                    Drum("Clutch",pearl,rx,-.1f,rz+1.4f,.21f,.29f);
                }
            }
            foreach(float z in new[]{-48.85f,-35.15f})
                Guard(24,z,22,0,false,32.5f,37.5f);
            foreach(float x in new[]{24.15f,45.85f}) Fence(x,-49,x,-35);
            Zone("Crane run - nursery ferry landing",131,0,-23);
            Walk(P(131,0,4),P(131,0,-20),4,oak);
            Deck("Ferry dock",stone,128,134,-26,-20,0);
            Walk(P(134,0,-23),P(154,0,-23),5,oak);
            Walk(P(87,0,49),P(87,0,134),4.8f,oak);
            foreach(float z in new[]{-107,-95,-83,-71,-59,-47,-35,-23,-11})
                Box("Mud pile",iron,35,-1.28f,z,4.86f,2,.65f);
            foreach(float z in new[]{53,65,77,89,101,113,125})
            {
                Lamp(89.2f,0,z,1.48f);
                Box("Punt pile",iron,87,-1.28f,z,4.72f,2,.65f);
            }
            foreach(float x in new[]{9,20,31,137,146,153})
                Box("Saddle",iron,x,-1.34f,x<100?0:-23,.6f,2.14f,4.9f);
            foreach(float z in new[]{-3,-13}) Box("Saddle",iron,131,-1.34f,z,3.9f,2.14f,.6f);
        }
    }
}
