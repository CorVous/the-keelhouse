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
    static Vector3 Ep(float x,float z,float y=962.70f)=>P(x,y,z);
    void EggWalk(bool build){
        float Ht(float x)=>962.70f+.30f*InverseLerp(619.1f,621.4f,x);
        Vector3 Q(float x,float z)=>Ep(x,z,Ht(x));
        Vector3[] Turn(float bias)=>new[]{
            Q(624,1502.4f+bias),Q(621.4f,1502.4f+bias),Q(619.1f,1502.4f+bias),Q(618.1f+bias,1502.4f+bias),
            Q(618.1f+bias,1506.34f),Q(618.1f+bias,1510.3f-bias),Q(619.1f,1510.3f-bias),Q(621.4f,1510.3f-bias),Q(624,1510.3f-bias)};
        routes.Add(("Sieve passage",Turn(0)));
        routes.Add(("Sieve inner",Turn(.41f)));
        routes.Add(("Sieve outer",Turn(-.41f)));
        routes.Add(("From the compass rose",new[]{Q(627.61f,1498),Q(624,1502.4f),Q(624,1510.3f),Q(625,1513)}));
        routes.Add(("Sieve handle",new[]{Q(618.1f,1506.34f),Q(617.62f,1506.34f)}));
        routes.Add(("Pan keeper return",new[]{Ep(614.58f,1509.66f,961.96f),Ep(615.05f,1509.66f,961.96f),Ep(617.1f,1509.66f),Ep(618.1f,1509.66f)}));
        if(!build)return;
        int nb=0;
        void Run(Vector3 a,Vector3 b,Vector3 wide){
            int n=CeilToInt((a-b).magnitude/.213f);
            for(int i=0;i<n;i++){
                var p=Vector3.Lerp(a,b,i/(float)n);var q=Vector3.Lerp(a,b,(i+.981f)/n);
                WetBoard(p-wide,p+wide,q+wide,q-wide,Shade(H("A99074"),.93f+.15f*Sin(++nb*8.41f)),.108f);
            }
        }
        Run(Q(618.1f,1501.4f),Q(618.1f,1511.3f),X);
        foreach(float z in new[]{1502.4f,1510.3f}){
            Run(Q(619.1f,z),Q(621.405f,z),Z);
            foreach(int d in sides)Beam(Q(619.1f,z+.85f*d)-Y*.103f,Q(621.4f,z+.85f*d)-Y*.103f,.12f,.089f,srDark);
        }
        foreach(int d in sides){
            Beam(Q(618.1f+.84f*d,1501.4f)-Y*.113f,Q(618.1f+.84f*d,1511.3f)-Y*.113f,.14f,.079f,srDark);
            for(int j=0;j<5;j++){
                var p=Q(618.1f+.84f*d,1501.64f+j*2.34f);
                Bar(p-Y*.74f,p-Y*.12f,.076f,srDark,8);
                Bar(p-Y*.51f,p-Y*.22f,.089f,srTeal,8);
            }
        }
        var foot=Ep(615.05f,1509.66f,961.96f);var head=Ep(617.1f,1509.66f);
        Run(foot,head,Z*.817f);
        foreach(int side in sides){
            var a=foot+Z*(side*.79f);var b=head+Z*(side*.79f);
            Beam(a-Y*.093f,b-Y*.093f,.106f,.081f,srDark);
            Bar(a,a+Y*.9f,.042f,srTeal,7);Bar(a+Y*.9f,b+Y*.95f,.038f,srTeal,9);
        }
        SrPart("Sieve walk",0,true);
        // A sheltered drying ledge. There is a gap in the screen level with the nest.
        void Edge(Vector3 a,Vector3 b){
            int n=CeilToInt(Vector3.Distance(a,b)/1.42f);
            for(int i=0;i<=n;i++){
                var u=Vector3.Lerp(a,b,i/(float)n);
                Bar(u-Y*.064f,u+Y*1.014f,.041f,srTeal,8);
                Bar(u+Y*.87f,u+Y*.994f,.054f,srGold,8);
                Bar(u,u+Y*.138f,.061f,srDark,8);
            }
            foreach(float h in new[]{.434f,.948f})Bar(a+Y*h,b+Y*h,h>.5f?.034f:.021f,srTeal,9);
        }
        Edge(Q(621.48f,1483),Q(621.48f,1501.45f));
        Edge(Q(621.48f,1503.35f),Q(621.48f,1509.35f));
        Edge(Q(621.48f,1511.25f),Q(621.48f,1515));
        foreach(float z in new[]{1501.45f,1503.35f,1509.35f,1511.25f}){
            Edge(Q(621.48f,z),Q(619.07f,z));
            if(z<1502||z>1511)Edge(Q(619.07f,z),Q(617.14f,z));
        }
        Edge(Q(619.055f,1503.35f),Q(619.055f,1509.35f));
        Edge(Q(617.14f,1501.45f),Q(617.14f,1504.56f));
        Edge(Q(617.14f,1507.99f),Q(617.14f,1508.86f));
        Edge(Q(617.14f,1510.46f),Q(617.14f,1511.25f));
        WetTag(1);
        for(int i=0;i<24;i++){
            float z=1504.55f+.144f*i;
            var p=Q(617.098f,z);
            float h=1.024f+.169f*Sin(.48f*i)+.071f*Cos(.78f*i);
            h*=.711f;
            Block(p+Y*(h*.5f),.068f,h,.139f,Shade(srPine,.87f+.19f*Cos(i*4)));
            Bar(p+Y*(h-.088f),p+Y*(h-.088f)+X*.039f,.014f,srGold,6);
        }
        WetTag(0);
        // Low splayed shelf projecting out over the pond.
        for(int i=0;i<5;i++){
            var q=Q(616.504f+.142f*i,1506.27f)+Y*.919f;
            WetBoard(q-Z*1.69f,q+Z*1.69f,q+Z*1.69f+X*.139f,q-Z*1.69f+X*.139f,srPine,.078f);
        }
        foreach(int d in sides){
            var p=Q(617.16f,1506.27f+d*1.38f);
            Beam(p+Y*.211f,p-X*.571f+Y*.86f,.076f,.071f,srDark);
            Beam(p+Y*.839f,p-X*.65f+Y*.839f,.104f,.079f,srDark);
        }
        SrPart("Sieve screen",0,true);
    }
 }
}
