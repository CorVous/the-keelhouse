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
    void LcUpper(Vector3[] homes){
        for(int k=0;k<homes.Length;k++){
            if(!LcHigh(k))continue;
            int id=k;var o=homes[k];float side=k%2==0?1:-1;
            Vector3 At(float x,float y,float z)=>LcPos(o,id,x,y,z);
            Vector3 Ray(float a)=>P(side*Cos(a),0,Sin(a));
            Vector3 AtTurn(float t,float r=9.43f)=>o+Ray(.16f+2.14f*t)*r+Y*(4.28f*Min(1,t/.87f));
            const int count=30;
            var path=new List<Vector3>{At(9.43f,0,0),AtTurn(0)};
            for(int j=0;j<count;j++){
                float t=j/(float)count,u=(j+1f)/count;
                var a=AtTurn(t);var b=AtTurn(u);path.Add(b);
                var r=Ray(.16f+2.14f*t)*1.03f;var s=Ray(.16f+2.14f*u)*1.03f;
                var v=Y*.32f;
                if(side>0){Face(a-r,b-s,b+s,a+r,stone);Face(a+r-v,b+s-v,b-s-v,a-r-v,wetPine);}
                else{Face(a+r,b+s,b-s,a-r,stone);Face(a-r-v,b-s-v,b+s-v,a+r-v,wetPine);}
                foreach(int t2 in sides){
                    var x=a+r*t2;var y=b+s*t2;
                    Beam(x-Y*.145f,y-Y*.145f,.127f,.36f,wetGreen);
                    if(j%5==0)Bar(P(x.x,-5,x.z),x,.114f,srDark,7);
                    if(t2<0)continue;
                    Bar(x,x+Y*1.03f,.044f,bronze,6);
                    Beam(x+Y*.96f,y+Y*.96f,.087f,.098f,srPine);
                }
            }
            // The whole top landing shares the walking surface, down to the last quarter turn.
            var loft=o+Y*4.28f;var d=Ray(2.30f);var left=Vector3.Cross(Y,d);
            Drum(loft-Y*.27f,loft,5.51f,5.61f,srDark,44);
            // Match the stair head and timber floor to the new irregular inside edge.
            Vector3 Joggle(int j){
                float a=j*PI/48;
                float t=InverseLerp(LcValve(o,id,a,0,0).y,LcValve(o,id,a,1,0).y,loft.y);
                var pt=LcValve(o,id,a,t,.272f)-loft;pt.y=0;
                return loft+pt.normalized*Clamp(pt.magnitude,5.65f,7.49f);
            }
            for(int q=0;q<96;q++){
                var a=Joggle(q);var b=Joggle(q+1);
                var r=loft+Ray(q*PI/48)*5.49f;var s=loft+Ray((q+1)*PI/48)*5.49f;
                if(side<0){var swap=a;a=b;b=swap;swap=s;s=r;r=swap;}
                var thick=Y*.254f;
                Face(r,s,b,a,srPine);Face(a,b,b-thick,a-thick,srTeal);
                Face(r-thick,a-thick,b-thick,s-thick,srDark);
            }
            Beam(loft+d*4.5f-Y*.14f,loft+d*10.48f-Y*.14f,2.43f,.28f,srPine);
            Beam(loft+d*10.35f+Y*.91f-left*1.21f,loft+d*10.35f+Y*.91f+left*1.21f,.115f,.118f,wetGreen);
            foreach(int j in sides)Bar(loft+d*10.35f+left*1.16f*j-Y*9,loft+d*10.35f+left*1.16f*j+Y*1.01f,.111f,srTeal,8);
            LcAtticSupports(loft,k);
            // A sill at the rear aperture lets short visitors look out from the walk.
            Beam(At(-5.1f,4.86f,-1.34f),At(-5.1f,4.86f,1.34f),.53f,.147f,srPine);
            foreach(int t in sides)Bar(At(-5.1f,4.28f,1.21f*t),At(-5.1f,4.85f,1.21f*t),.075f,srDark,7);
            SrPart("Lace stair "+id,0,true);
            for(int j=0;j<count;j++){
                float t=j/(float)count,u=(j+.972f)/count;
                // Flat treads have a separate continuous supporting slope for VR movement.
                var a=AtTurn(t,8.39f);var b=AtTurn(t,10.47f);
                var c=AtTurn(u,10.47f);var d2=AtTurn(u,8.39f);
                float y=c.y+.024f;
                a.y=b.y=c.y=d2.y=y;
                WetBoard(a,b,c,d2,Shade(srCloth,.79f+.099f*Sin(j*4.1f)),.192f);
            }
            for(int j=0;j<32;j++){
                float z=-5.59f+j*.35f,b=z+.339f;
                float r=Sqrt(Max(.02f,31.36f-z*z)),s=Sqrt(Max(.02f,31.36f-b*b));
                WetBoard(loft+P(-r,.015f,z),loft+P(r,.015f,z),loft+P(s,.015f,b),loft+P(-s,.015f,b),plank,.054f);
            }
            SrPart("Lace steps "+id);
            LcSkirt(o,k);
            new LaceRoom(this,loft,k).UpperRoom();
            routes.Add(("Lookout "+(id+1),new[]{loft,At(-2.66f,4.28f,0),At(-4.24f,4.28f,0)}));
            path.Add(loft+d*4.38f);path.Add(loft);
            routes.Add(("Loft "+(id+1),path.ToArray()));
        }
    }
 }
}
