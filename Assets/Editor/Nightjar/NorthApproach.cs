using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void WrackApproach(){
        var road=GameObject.Find(GaleRoot+"/Sea walk 839").GetComponent<MeshFilter>();
        BoreBatch(road,AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Sea walk 839.asset"),
            new List<VoidSpace>{new VoidSpace(Wr(13,0,walkH),Wr(17,0,walkH),3.04f,-.005f,3)},"North opening");
        routes.Add(("Last train",new[]{Wr(0,0,walkH+9.52f),Wr(0,-9,walkH+9.52f),Wr(0,-44,walkH+.032f),Wr(0,-47,walkH),Wr(7.63f,-47,walkH),Wr(7.63f,0,walkH),Wr(20,0,walkH)}));
        routes.Add(("Piles to the sea",new[]{P(1022,walkH,2846),Mouth(8,-77),Mouth(8,0),Mouth(8,177),Mouth(8,264),Wr(0,0,walkH),Wr(27,0,walkH)}));
        routes.Add(("End of the promenade",new[]{Wr(7.63f,-61,walkH),Wr(7.63f,42,walkH)}));
        var spiral=new List<Vector3>{Wr(14.96f,0,walkH),Wr(32,0,walkH)};
        void Arc(float x,float z,float start,float swing,float top,float bottom){
            for(int i=1;i<=10;i++){
                float t=i*.1f;
                float a=(start+swing*t)*Deg2Rad;
                spiral.Add(Wr(x+16*Cos(a),z+16*Sin(a),Lerp(top,bottom,t)));
            }
        }
        Arc(32,-16,90,-90,68.5f,62.1f);
        spiral.Add(Wr(48,-36,56.88f));spiral.Add(Wr(48,-56,51.66f));
        Arc(64,-56,180,90,51.66f,45.12f);
        spiral.Add(Wr(99,-72,36.32f));spiral.Add(Wr(134,-72,27.52f));
        Arc(134,-56,270,90,27.52f,22);
        spiral.Add(Wr(150,-54,22));
        int first=spiral.Count;
        spiral.Add(Wr(150,-48,22));
        spiral.Add(Wr(150,-26,18));spiral.Add(Wr(150,12,11.49f));spiral.Add(Wr(150,44,6));
        int second=spiral.Count;
        spiral.Add(Wr(150,50,6));spiral.Add(Wr(150,54,6));
        Arc(134,54,0,90,6,6);
        spiral.Add(Wr(100,70,6));Arc(100,54,90,90,6,4.6f);
        spiral.Add(Wr(84,36,1.58f));spiral.Add(Wr(84,18,-2.26f));spiral.Add(Wr(84,5,-5));
        // The centreline and both edges follow the same turns. Leave the two inside landings open.
        var ramp=spiral.ToArray();
        Vector3 Edge(int i,int s)=>ramp[i]+Vector3.Cross(Y,ramp[Min(i+1,ramp.Length-1)]-ramp[Max(0,i-1)]).normalized*3*s;
        Vector3[] Section(int i)=>new[]{Edge(i,-1)-Y*.84f,Edge(i,1)-Y*.84f,Edge(i,1),Edge(i,-1)};
        for(int i=1;i<ramp.Length;i++){
            Join(Section(i-1),Section(i),stone,new[]{gun,marine,stone,marine});
            foreach(int s in sides){
                var a=Edge(i-1,s);var b=Edge(i,s);
                if(!(s<0&&(i==first||i==second)))Rail(a,b);
                Beam(a-Y*.99f,b-Y*.99f,.29f,.44f,bronze);
                var inset=Vector3.Lerp(a,ramp[i-1],.092f);
                Beam(inset+Y*.012f,Vector3.Lerp(b,ramp[i],.092f)+Y*.012f,.087f,.021f,ochre);
            }
        }
        Cap(Section(0),gun,false);Cap(Section(ramp.Length-1),gun,true);
        WrackPart("Helical walk",7);
        routes.Add(("Around the intake",ramp));
        for(int i=1;i<ramp.Length-1;i++){
            if(i%5!=1&&(i<12||i>15)&&(i<26||i>31)&&i!=ramp.Length-4)continue;
            var p=ramp[i];if(i>1&&i<ramp.Length-2&&(ramp[i]-ramp[i-1]).magnitude<6&&i%5!=1)continue;
            var q=P(p.x,-23,p.z);var side=(Edge(i,1)-p).normalized;
            if(p.y<6)continue;
            Drum(q,p-Y*1.15f,1.45f,.76f,slate,12);
            Bar(q,q+Y*24.61f,1.61f,gun,10);
            Beam(p-side*3.47f-Y*1.56f,p+side*3.47f-Y*1.56f,1.28f,.91f,marine);
            foreach(int s in sides)Beam(p-Y*7,p+side*2.89f*s-Y*1.52f,.42f,.54f,bronze);
            if(i%2==1)Lantern(Edge(i,1)+Y*1.22f,false);
        }
        // Deep web between the long spans doubles as a sheltered line for the discharge pipe.
        for(int j=1;j<ramp.Length-1;j++){
            var p=ramp[j];var q=ramp[j+1];
            foreach(int s in sides){
                var a=Edge(j,s)-Y*2.33f;var b=Edge(j+1,s)-Y*2.33f;
                Beam(a,b,.21f,.23f,gun);
                int n=Max(2,CeilToInt((q-p).magnitude/2.7f));
                for(int u=0;u<n;u++)Beam(Vector3.Lerp(a,b,u/(float)n)+Y*(u%2)*1.37f,Vector3.Lerp(a,b,(u+1f)/n)+Y*((u+1)%2)*1.37f,.108f,.126f,marine);
            }
            if(j<=first)Bar(p-Y*1.82f,q-Y*1.82f,.751f,glaze,12);
        }
        WrackPart("Spiral truss",1);
        // The heads of the drive and drying floors connect at separate flat landings.
        foreach(int s in sides){
            float h=s<0?22:6,z=s<0?-51:47;
            Block(Wr(139,z,h-.45f),16.11f,.9f,6,wood);
            foreach(int j in sides)Rail(Wr(131,z+j*3,h),Wr(147,z+j*3,h));
            Beam(Wr(131,z,h-2),Wr(147,z,h-2),4.12f,1.54f,gun);
            Beam(Wr(131,z,h-9),Wr(145,z,h-2),1.08f,1.43f,marine);
            float depth=s<0?.65f:1.142f;
            Block(Wr(110,z,h-depth*.5f),42.09f,depth,12,plank);
            foreach(int end in sides)Rail(Wr(89,z+end*6,h),Wr(131,z+end*6,h));
            Rail(Wr(89,z-6,h),Wr(89,z+6,h));
            foreach(int j in sides)Rail(Wr(131,z+j*3,h),Wr(131,z+j*6,h));
            foreach(int x in new[]{90,110,130}){
                float column=s<0?-56.48f:z;
                Drum(Wr(x,column,-21),Wr(x,column,h-depth+.022f),1.38f,.97f,gun,12);
                if(column==z)Beam(Wr(x,z-6,h-1.84f),Wr(x,z+6,h-1.84f),1.38f,1.5f,marine);
                if(column==z)foreach(int j in sides)Beam(Wr(x,z,h-8),Wr(x,z+j*5,h-2),.54f,.62f,bronze);
            }
            float fascia=s<0?z-5:z;
            Beam(Wr(89,fascia,h-2),Wr(131,fascia,h-2),1.91f,1.88f,marine);
            WrackPart(s<0?"Drive floor":"Drying floor",0);
            routes.Add((s<0?"Inspection spur":"Loft spur",new[]{Wr(150,z,h),Wr(147,z,h),Wr(131,z,h),Wr(123,z,h),Wr(92,z,h)}));
        }
        foreach(int x in new[]{77,91})Beam(Wr(x,36,1.02f),Wr(84,36,-.11f),.45f,.98f,bronze);
        for(int j=0;j<3;j++){
            float z=48-18*j;
            var a=Wr(84,z,j==0?2.34f:j==1?-.86f:-4.71f);
            Beam(a-X*3.18f,a+X*3.18f,.55f,1.23f,marine);
            foreach(int s in sides)Bar(P(a.x+s*2.68f,-18,a.z),a+X*s*2.68f,.27f,gun,10);
        }
        WrackPart("Ramp trestles",1);
    }
 }
}
