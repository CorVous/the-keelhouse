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
    void TowSignals(int s){
        Vector3 A(float x,float y,float d)=>JawPoint(s,x,y,d);
        Color oxide=H("AA431F"),sea=H("316D67"),ink=H("172930");
        // Short, faceted overhang with external brackets seated in the wall.
        Vector3 Arc(float t,float y,float d)=>A(511+118*t,y,d+14-32*t*t);
        for(int i=0;i<24;i++){
            float u=i/12f-1,v=(i+1)/12f-1;
            foreach(float h in new[]{175f,207f,220f}){
                float z=h==175?0:h==207?5:8;
                var a=Arc(u,h,z);var b=Arc(v,h,z);
                Beam(a,b,8,h==220?12:5,h==220?oxide:deep);
                Beam(a+Y*3,b+Y*3,8.41f,1.17f,ochre);
                Face(a,b,Arc(v,h,-56),Arc(u,h,-56),slate);
                Face(a-Y*4,b-Y*4,Arc(v,h-4,-56),Arc(u,h-4,-56),ink);
                if(i%2==0)Beam(a,Arc(u,h-(h==220?14:24),-49),4.2f,5.1f,deep);
            }
            Beam(Arc(u,175,0),Arc(u,208,1),2.3f,2.7f,oxide);
            if(i%2==0)Beam(Arc(u,205,1),Arc(u,216,8),4.2f,4.7f,slate);
            Face(Arc(u,175,-6),Arc(v,175,-6),Arc(v,209,-6),Arc(u,209,-6),ink);
        }
        if(s>0){
            // Fan cowls on the pump side. Each bank leans back under the lip.
            for(int j=0;j<4;j++){
                float a=(j-2)*.416667f+.027f,b=a+.36f;
                foreach(float t in new[]{a,b})Beam(Arc(t,176,2),Arc(t,206,2),4,3,ochre);
                for(int h=0;h<5;h++){
                    float y=179+5.35f*h;
                    Face(Arc(a,y,6),Arc(b,y,6),Arc(b,y+4,-1),Arc(a,y+4,-1),sea);
                    Beam(Arc(a,y,6),Arc(b,y,6),1.9f,1.13f,bone);
                }
            }
        }else{
            // The range light is a bank of hooded lamps. Each can be shuttered independently.
            for(int j=0;j<12;j++){
                float t=(j+.5f)/6-1;
                var basePoint=Arc(t,187,0);
                var normal=(Arc(t,187,5)-basePoint+X*2.55f*s*t).normalized;
                Drum(basePoint-normal*8,basePoint+normal*4,6.7f,8.9f,oxide,24);
                Drum(basePoint+normal*3.9f,basePoint+normal*4.7f,8.9f,8.9f,ochre,24);
                Drum(basePoint+normal*4.63f,basePoint+normal*5,7.7f,7.7f,deep,24);
                Drum(basePoint+normal*5,basePoint+normal*6,6.8f,5.7f,H("FFBB3E"),24);
                Drum(basePoint+normal*5.89f,basePoint+normal*7,4.23f,2.44f,H("FFF5A3"),22);
                Beam(basePoint-Y*11,basePoint-Y*6,6,6,deep);
                for(int k=-1;k<=1;k++){
                    var p=basePoint+normal*7.11f+Y*k*3.2f;
                    Beam(p-X*6.94f,p+X*6.94f,.73f,.71f,ink);
                }
            }
        }
        TowMesh("Head "+s,1);
    }
    void Kingpins(int s){
        Vector3 D(float x,float y,float z)=>P(C+s*(420+x),y,-2480+z);
        var oxide=H("AF3F19");
        foreach(int t in sides){
            var a=D(239,116,398*t);var b=D(0,512,0);
            var e=Vector3.Cross(Y,b-a).normalized;
            var up=Vector3.Cross((b-a).normalized,e).normalized;
            for(int j=0;j<12;j++){
                var p=Vector3.Lerp(a,b,j/12f);var q=Vector3.Lerp(a,b,(j+1)/12f);
                foreach(int k in sides){
                    Vector3 U(Vector3 at,float d)=>at+e*43*k+up*d;
                    var c=j==7?cream:oxide;
                    Beam(U(p,-32),U(q,-32),5,5,c);
                    Beam(U(p,32),U(q,32),5,5,c);
                    Beam(U(p,32),U(p,-32),4,5,c);
                    Beam(U(p,j%2==0?-32:32),U(q,j%2==0?32:-32),4,4.5f,c);
                    if(j==7&&k==1)Beam(p,q,90,71,cream);
                }
            }
            for(int i=0;i<6;i++){
                float x=-235+35*i;
                var p=D(x,511,17*t);var q=D(x,511,23*t);
                Drum(p,q,16,16,deep,24);
                Drum(q,q+Z*t*2,12,11,oxide,24);
                Drum(q,q+Z*t*3,6,6,ochre,16);
                Beam(q+Y*14,q+Y*23,6,9,slate);
            }
            // Mast cross bracing is set inboard of the public ropewalk.
            for(int j=0;j<3;j++){
                float y=566+28*j;
                foreach(int k in sides)Beam(D(-21*k,y,t*24),D(21*k,y+28,t*24),4,4,oxide);
            }
            for(int j=0;j<10;j++){
                float x=-241+43*j,y=541;
                var p=D(x,y,32*t);
                Beam(p-Y*12,p+X*s*21.5f+Y*18,4.2f,3.7f,oxide);
                Beam(p+X*s*43-Y*12,p+X*s*21.5f+Y*18,4.2f,3.7f,oxide);
            }
        }
        TowMesh("Crane fittings "+s,1);
    }
 }
}
