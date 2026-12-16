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
    void CraneLifts(){
        Mesh Existing(string n){
            var m=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+n+".asset");
            if(!m)throw new Exception(n);return m;
        }
        cabinA=Existing("Tern car");cabinB=Existing("Oyster car");wire=Existing("Double falls");capstan=Existing("Crown sheave");
        railGate=Existing("Car grille");frameGate=Existing("Landing screen");indicator=Existing("Position light");
        litFlag=Existing("Next landing");flipBoard=Existing("Next direction");
        var paint=AssetDatabase.LoadAssetAtPath<Material>(RailDir+"/Car enamel.mat");
        foreach(int s in sides){
            var b=LayBase(s);float h=layY-b.y;
            InstallCounterlift(s<0?"Port lift":"Starboard lift",b,-X,h,s<0?0:33,paint);
            // The cars run in counterpoise. Cross braces are all outside the travelling envelopes.
            foreach(int t in sides){
                var guide=b+X*t*4.45f;
                Beam(guide-Y*4,guide+Y*(h+9.2f),.312f,.293f,gun);
                Beam(guide+Y*(h+9.2f),b+Y*(h+9.2f),.426f,.497f,bronze);
                var foot=guide+Z*3.8f;
                Bar(P(foot.x,-13,foot.z),foot+Y*(h+7),1.18f,spruceL,12);
                Bar(P(foot.x,-13,foot.z),foot-Y*1.9f,2.32f,inkLay,12);
                for(int j=0;j<22;j++){
                    float l=j*h/22;
                    var p=foot+Y*l;var q=p+Y*(h/22);
                    Bar(p-Y*.56f,p+Y*.56f,1.44f,bronze,10);
                    Beam(p,p-X*t*4.45f,.49f,.49f,inkLay);
                    Beam(p,guide+Y*l,.314f,.45f,bronze);
                    Beam(p-X*.06f*t,q-X*t*8.84f,.382f,.351f,j%3==0?honeyL:metalT);
                    Beam(q,guide+Y*l,.247f,.277f,spruceL);
                }
                var axis=b+Y*(h+8.88f);
                Beam(axis+Z*t*1.02f,b+Y*(h+6)+X*4.43f*t,.26f,.314f,gun);
                Beam(axis+Z*t*1.02f,b+Y*(h+6)-X*4.43f*t,.26f,.314f,gun);
                Beam(guide+Y*(h+6),foot+Y*(h+6),.58f,.61f,inkLay);
            }
            Bar(b+Y*(h+8.88f)-Z*1.34f,b+Y*(h+8.88f)+Z*1.34f,.182f,bronze);
            for(int j=0;j<3;j++){
                float y=h*j*.5f;
                var o=b+Y*y;
                foreach(int t in sides){
                    Beam(o+X*t*4.73f-Z*1.9f-Y*1.1f,o+X*t*4.73f-Z*(j==2?7:17)-Y*1.1f,.48f,.81f,gun);
                    Beam(o+X*t*4.73f+Z*3.78f-Y*15.2f,o+X*t*4.73f-Z*(j==2?7:17)-Y*1.1f,.82f,.72f,spruceL);
                    Beam(o+X*t*4.73f+Z*3.78f-Y*1.53f,o+X*t*4.73f-Z*1.9f-Y*1.1f,.48f,.92f,gun);
                }
            }
            LayPart("Guide towers "+s,0,true);
            for(int j=0;j<3;j++)LayLanding(s,j);
            LayAccess(s);
        }
    }
    void LayLanding(int s,int level){
        var p=LayBase(s);p.y=Lerp(p.y,layY,level*.5f);
        Vector3 A(float x,float y,float z)=>p+P(x,y,z);
        float far=level==2?7.04f:18;
        string tag=s+" "+level;
        Block(A(0,-.386f,-(far+1.82f)*.5f),11,.772f,far-1.82f,wood);
        LayPart("Lift apron "+tag,1,true);
        foreach(int t in sides){
            var pillar=A(t*3.75f,0,-2.32f);
            Beam(pillar,pillar+Y*3.72f,.47f,.47f,inkLay);
            for(int j=0;j<3;j++)Beam(pillar+Y*(.56f+.77f*j)-X*.256f,pillar+Y*(.56f+.77f*j)+X*.256f,.108f,.049f,honeyL);
            Block(A(t*4.46f,.58f,-1.98f),2.38f,1.16f,.212f,spruceL);
            Rail(A(t*5.44f,0,-1.88f),A(t*5.44f,0,level==0&&t==s?-12.85f:-far));
            if(level==0&&t==s)Rail(A(t*5.44f,0,-17.15f),A(t*5.44f,0,-far));
            var light=A(t*4.6f,0,-3.13f);
            Bar(light,light+Y*2.02f,.081f,gun);
            Bar(light+Y*2.02f,light+Y*2.47f,.157f,lamp,10);
            Drum(light+Y*2.46f,light+Y*2.64f,.34f,.06f,bronze);
            routes.Add(("Stop "+tag+" bay "+t,new[]{A(0,0,-5.9f),A(2.08f*t,0,-5.9f),A(2.08f*t,0,-2.78f)}));
        }
        if(level!=2)Rail(A(-5.44f,0,-far),A(5.44f,0,-far));
        Block(A(0,1.47f,-2.04f),1.84f,2.94f,.24f,spruceL);
        Block(A(0,3.53f,-2.16f),9.2f,.829f,.29f,inkLay);
        Lettering(level==0?"ROPEWALK":level==1?"WATCH":"DOWN TO SEA",A(0,3.53f,-2.32f),X,.401f,salt);
        foreach(int t in sides)Block(A(t*4.1f,3.523f,-2.32f),.321f,.32f,.04f,s<0?madderL:spruceL);
        if(level==2)routes.Add(("Rim to walk "+s,new[]{A(0,0,-5.9f),A(0,0,-10)}));
        LayPart("Lift gates "+tag,0,true);
        if(level==1)WatchLay(s,p);
    }
    void LayAccess(int s){
        var r=LayRoad(s);var p=LayBase(s)-15*Z;
        float delta=s<0?.1652f:.0999f;
        var start=r-X*s*(s<0?5.28f:5.8f);var end=p+X*s*5.46f;
        Vector3 U(int t)=>start+Z*t*2+Y*(delta*t*2-.019f);
        Vector3 V(int t)=>start-X*s*6+Z*t*2;
        Vector3 W(int t)=>end+Z*t*2;
        Vector3[] Profile(Vector3 a,Vector3 b)=>new[]{a-Y*.67f,b-Y*.67f,b,a};
        var a=Profile(U(-s),U(s));var c=Profile(V(-s),V(s));var e=Profile(W(-s),W(s));
        // Leading edge conforms to the existing inclined road.
        Join(a,c,dryOak);Join(c,e,plank);Cap(a,gun,false);Cap(e,gun,true);
        LayPart("Pier path "+s,1,true);
        foreach(int t in sides){
            Rail(U(t)-X*s*.49f,V(t));Rail(V(t),W(t));
            Beam(U(t)-Y*.91f,W(t)-Y*.91f,.37f,.67f,gun);
        }
        int n=CeilToInt((end-start).magnitude/21);
        for(int j=0;j<n;j++){
            var q=Vector3.Lerp(start,end,(j+.5f)/n);
            var foot=P(q.x,-11,q.z);
            Drum(foot,q-Y*1.04f,1.54f,.64f,spruceL);
            Beam(q-Y*1.06f-Z*2.43f,q-Y*1.06f+Z*2.43f,.82f,.8f,bronze);
            foreach(int t in sides){
                Beam(q-Y*5,q-Y*1.11f+X*t*5,.56f,.53f,inkLay);
                var u=q+Z*t*1.94f;
                Bar(u,u+Y*1.72f,.054f,gun);
                Bar(u+Y*1.72f,u+Y*2.01f,.099f,lamp);
            }
        }
        var label=V(-1)+Z*2+Y*3.89f;
        foreach(int t in sides)Bar(label-Y*4.05f+Z*t*1.93f,label+Z*t*1.93f,.091f,bronze);
        Block(label,.257f,.78f,4.72f,spruceL);
        Lettering("ROPEWALK",label+X*s*.138f,Z*s,.286f,cream);
        LayPart("Pier frames "+s,0,true);
        routes.Add(("Through to lift "+s,new[]{r,start,V(1)-2*Z,end,p,p+9.1f*Z}));
    }
 }
}
