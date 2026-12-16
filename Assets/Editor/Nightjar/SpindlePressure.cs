using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const float serviceHeight=13.4f;
    // A tightening band above the wall's three penetrations carries a full circuit.
    static Vector3 GaugePt(float degrees,float radius,float y=serviceHeight)
        =>Sp(radius*Cos(degrees*Deg2Rad),y,radius*Sin(degrees*Deg2Rad));
    void PressureWalk(){
        var c=HalfWay(5);
        var holes=new List<VoidSpace>();
        foreach(int i in new[]{4,5}){
            CrossingEnds(i,out var a,out var b);
            holes.Add(new VoidSpace(a,b,5.19f,3.34f,8.48f));
        }
        holes.Add(new VoidSpace(Sp(40),Sp(105),6.27f,3.34f,9.32f));
        // Use the same planes as the bridge openings, including their grades.
        const float step=3.75f;
        for(int k=0;k<96;k++){
            float a=step*k,b=step*(k+1);
            Vector3 Pt(float angle,float y,float r=54.86f)=>GaugePt(angle,r,y);
            int count=14;
            for(int m=-count;m<count;m++){
                float lo=m*7.5f,hi=lo+7.5f;
                Face(Pt(a,lo),Pt(b,lo),Pt(b,hi),Pt(a,hi),Color.Lerp(H("558C9E"),H("94ABB1"),R(.04f,.7f)));
                Beam(Pt(a,lo,54.78f),Pt(b,lo,54.78f),.143f,.15f,slate);
            }
            if(k%3==0){
                Beam(Pt(a,-105,54.49f),Pt(a,105,54.49f),.87f,.86f,slate);
                for(int m=-4;m<5;m++){
                    var p=Pt(a,m*22.5f,54.49f);
                    Bar(p-Y*.26f,p+Y*.26f,.746f,stone,8);
                }
            }
            foreach(float y in new[]{-105,-61,-32,11.8f,32,57,88,105}){
                var q=Pt(a,y,54.1f);var t=Pt(b,y,54.1f);
                Beam(q,t,1.48f,1.15f,gun);
                Beam(q-Y*.53f,t-Y*.53f,1.61f,.21f,bronze);
            }
            foreach(int s in sides){
                for(int i=0;i<11;i++){
                    float y=s*(105+40*i);
                    Face(Pt(a,y),Pt(b,y),Pt(b,y+40*s),Pt(a,y+40*s),H("518292"));
                    Beam(Pt(a,y,54.21f),Pt(b,y,54.21f),1.48f,1.45f,slate);
                }
                if(k%6==0)Beam(Pt(a,105*s,54.26f),Pt(a,545*s,54.26f),1.19f,1.11f,slate);
            }
            Face(Pt(a,-545),Pt(b,-545),Pt(b,-559,66),Pt(a,-559,66),slate);
            Face(Pt(a,545),Pt(b,545),Pt(b,613,64.7f),Pt(a,613,64.7f),slate);
            Face(Pt(a,613,64.7f),Pt(b,613,64.7f),Pt(b,690.28f,75.9f),Pt(a,690.28f,75.9f),stone);
        }
        // Slender air feeds and the two large telescopic pressure returns run into
        // the lining through flared elbows. The rings are the bellows retainers.
        foreach(float a in new[]{-153,-111,-76,-57,-23,-13,16,39,81,106,161}){
            bool large=a==-23||a==81||a==-111;
            float r=large?1.55f:.76f;
            float y0=large?21:18.4f, high=large?79:52;
            var d=(GaugePt(a,1,0)-c);
            Vector3 Pipe(float y)=>c+d*(53-r*1.7f)+Y*y;
            var p=Pipe(y0);var q=Pipe(high);
            Bar(p,q,r,H("879995"),14);
            foreach(int s in sides){
                var v=s==1?q:p;
                for(int i=0;i<5;i++){
                    Vector3 Bend(float n)=>v+(Y*s*Sin(n*PI/10)+d*(1-Cos(n*PI/10)))*r*2;
                    Bar(Bend(i),Bend(i+1),r,gun,12);
                    if(i==4)Bar(Bend(5),Bend(5)+d*4,r,gun);
                }
            }
            for(float h=y0;h<high;h+=9.4f){
                var v=Pipe(h);
                Bar(v,v+Y*.48f,r*1.16f,bronze,14);
                Beam(v,v+d*6,r*1.17f,.39f,iron);
            }
            if(large)for(int j=0;j<9;j++){
                var v=Pipe(y0+3+j*.553f);
                Drum(v,v+Y*.21f,r,r*1.32f,copper,16,false);
                Drum(v+Y*.21f,v+Y*.57f,r*1.32f,r,umber,16,false);
            }
        }
        var skin=WorksMesh("Spindle formed blank");
        var lining=Mount(root,skin,Wash(8),Vector3.zero,true);
        BoreBatch(lining.GetComponent<MeshFilter>(),skin,holes,"Spindle riveted lining");
        lining.name="Spindle riveted lining";
        var test=new List<Vector3>();
        for(int i=0;i<96;i++){
            float a=i*step,b=(i+1)*step;
            var inner=GaugePt(a,50.21f);var outer=GaugePt(a,53.43f);
            var u=GaugePt(b,50.21f);var v=GaugePt(b,53.43f);
            Vector3[] Profile(Vector3 l,Vector3 r)=>new[]{r-Y*.47f,l-Y*.47f,l,r};
            Join(Profile(inner,outer),Profile(u,v),stone,new[]{gun,bronze,i%8==0?ochre:bone,slate});
            if(i!=17&&i!=78)Rail(inner,u);
            Rail(outer,v,false);
            if(i%2==0){
                Beam(inner-Y*.56f,outer-Y*.56f,.38f,.42f,iron);
                Beam(inner-Y*.63f,outer-Y*3.21f,.197f,.252f,gun);
            }
            if(i%3==0){
                var p=inner;
                Bar(p,p+Y*1.67f,.084f,black);
                Warm(p+Y*1.87f);
            }
            test.Add(GaugePt(a,51.81f));
        }
        test.Add(test[0]);CheckStreet("pressure collar",test.ToArray());Batch("Tension band",7);
        foreach(int s in sides)PressureRamp(s);
    }
    void PressureRamp(int s){
        var trail=new List<Vector3>();
        var start=Sp(s>0?44.82f:41.4f,s>0?4.2f:0,s>0?15.75f:-19.68f);
        var landing=GaugePt(28*s,47);
        landing.y=start.y+(s>0?2.36f:0);
        var path=new List<Vector3>{start,landing};
        trail.Add(start-Z*s*(s>0?.75f:3.3f));
        for(int i=1;i<=12;i++){
            float t=i/12f;
            path.Add(GaugePt(Lerp(28,63.75f,t)*s,47,Lerp(s>0?6.56f:0,serviceHeight,t)));
        }
        trail.AddRange(path);
        Vector3 Side(int i)=>i==0?X*s:Vector3.Cross(Y,FlatDir(path[Min(path.Count-1,i+1)]-path[i-1]));
        Vector3[] Cross(int i){
            var e=Side(i)*1.36f;var p=path[i];
            return new[]{p-e-Y*.34f,p+e-Y*.34f,p+e,p-e};
        }
        for(int i=1;i<path.Count;i++){
            var p=path[i-1];var q=path[i];
            var a=Cross(i-1);var b=Cross(i);
            Join(a,b,plank,new[]{gun,bronze,wood,bronze});
            foreach(int j in new[]{2,3}){Rail(a[j],b[j]);Beam(a[j]-Y*.35f,b[j]-Y*.35f,.21f,.42f,ox);}
            for(int k=0;k<5;k++)Beam(Vector3.Lerp(a[2],b[2],.2f*k),Vector3.Lerp(a[3],b[3],.2f*k),.075f,.029f,brass);
            if(i%2==0){
                var dir=FlatDir(q-HalfWay(5));
                Beam(q-Y*.49f-dir*1.35f,q-Y*.49f+dir*8.25f,.248f,.46f,iron);
                Beam(q-Y*.54f,q-Y*4.33f+dir*8.25f,.245f,.241f,bronze);
            }
        }
        var tail=path[path.Count-1];
        float angle=s*65.625f;
        var center=GaugePt(angle,47);
        var l=GaugePt(63.75f*s,45.63f);var r=GaugePt(67.5f*s,45.63f);
        var u=GaugePt(63.75f*s,50.27f);var v=GaugePt(67.5f*s,50.27f);
        Vector3[] Edge(Vector3 a,Vector3 b)=>new[]{a-Y*.35f,b-Y*.35f,b,a};
        Join(s>0?Edge(u,l):Edge(l,u),s>0?Edge(v,r):Edge(r,v),bronze,new[]{gun,iron,plank,iron});
        Rail(l,r);Rail(r,v);Rail(tail+FlatDir(tail-HalfWay(5))*1.36f,u);
        trail.Add(center);trail.Add(GaugePt(angle,51.84f));
        CheckStreet(s>0?"loft to collar":"kitchen to collar",trail.ToArray());
        Batch(s>0?"Sailmakers climb":"Potters climb",6);
    }
 }
}
