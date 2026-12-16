using UnityEngine;
using System.Linq;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    bool SideVisit(int i)=>i==3||i==4||i==7||i==9;
    void MaintenanceWalk(int i){
        var c=Well(i);var q=Pier(i);var u=Balcony(i);var w=Vector3.Cross(Y,u);
        Vector3 Rung(float x,float y,float offset)=>c+x*u+y*Y-w*offset;
        var p=q-w*5.84f;
        Vector3[] controls;
        if(i==3)controls=new[]{p,Rung(34,-.6f,10),Rung(28,-3.2f,15),Rung(18,-6.8f,18),Rung(9,-10.2f,23),Rung(5,-10.2f,26)};
        else if(i==4)controls=new[]{p,Rung(27,1,10),Rung(30,5,20),Rung(28,8.5f,30),Rung(22,11.7f,37),Rung(17,12,38)};
        else if(i==7)controls=new[]{p,Rung(41,1,10),Rung(40,4,17),Rung(36,7,24),Rung(29,9,26),Rung(26,9,26)};
        else controls=new[]{p,Rung(34,0,9),Rung(27,1,17),Rung(18,3,23),Rung(11,5,24),Rung(4,7.6f,24),Rung(0,8,24)};
        var path=Curve(controls);
        var last=path.Last();
        var dir=Vector3.ProjectOnPlane(last-path[path.Length-2],Y).normalized;
        var side=Vector3.Cross(Y,dir);
        var point=last+dir*2.38f;
        Vector3 Across(int j)=>Vector3.Cross(Y,path[Min(path.Length-1,j+1)]-path[Max(0,j-1)]).normalized;
        Vector3[] Profile(int j){
            var v=Across(j)*1.24f;
            return new[]{path[j]-v-Y*.34f,path[j]+v-Y*.34f,path[j]+v,path[j]-v};
        }
        for(int j=1;j<path.Length;j++){
            Join(Profile(j-1),Profile(j),plank,new[]{iron,bronze,j%3==0?plank:umber,gun});
            foreach(int s in sides){
                var a=path[j-1]+Across(j-1)*s*1.19f;
                var b=path[j]+Across(j)*s*1.19f;
                Rail(a,b,false);
                if(j%5==0){
                    var outer=b+Across(j)*s*.2f;
                    Bar(outer-Y*.41f,outer+Y*2,.066f,gun);
                    Lantern(outer+Y*2.13f,false,i==3||i==7);
                    Bar(outer-Y*.4f,P(outer.x,-9,outer.z),.209f,iron,7);
                    Beam(outer-Y*2.26f,path[j]-Y*.42f,.157f,.18f,bronze);
                }
            }
        }
        Beam(last-dir*.18f-Y*.317f,point+dir*2.61f-Y*.317f,6.7f,.634f,wood);
        foreach(int s in sides){
            var back=last+side*3.22f*s;
            var edge=point+dir*2.45f+side*3.22f*s;
            Rail(last+side*1.23f*s,back);
            Rail(back,edge);
            foreach(var post in new[]{back,edge}){
                var f=post-Y*.57f;
                Bar(P(f.x,-11,f.z),f,.32f,gun,9);
                Beam(f-Y*4,point-Y*.54f,.249f,.289f,bronze);
            }
        }
        Rail(point+dir*2.44f-side*3.22f,point+dir*2.44f+side*3.22f);
        HallPart(i,"service walk",0);
        routes.Add((calls[i]+" inspection",new[]{q}.Concat(path).Concat(new[]{point,point+dir*1.7f}).ToArray()));
        if(i==3){
            // The small return horn catches the note before it reaches the overhead trumpets.
            var ear=point+side*1.83f+Y*1.38f;
            Bar(ear-Y*1.42f,ear,.074f,bronze);
            Bar(ear,ear+dir*2,.15f,gun);
            Drum(ear,ear-side*.72f,.11f,.39f,brass,24,false);
            Drum(ear+dir*1.87f,ear+dir*4.17f+Y*1.8f,.15f,.88f,copper,24,false);
            var a=NoteAt(root,i,false,ear);a.volume=.12f;
            // The source is driven by the echo pipe below, using the same tide trigger as the horn.
            a.gameObject.name="Horn return";a.minDistance=1;a.maxDistance=8;
        }else if(i==4){
            // A hoist, two repair bones in slings, and a coiled measuring line.
            var t=point+side*2.06f;
            foreach(int s in sides){
                var post=t+dir*s*1.72f;
                Beam(post,post+Y*3.46f,.16f,.17f,iron);
                Beam(post+Y*2.26f,post+Y*3.35f-dir*s*.68f,.114f,.126f,gun);
            }
            Beam(t-dir*1.93f+Y*3.43f,t+dir*1.93f+Y*3.43f,.24f,.21f,bronze);
            foreach(int s in sides){
                var middle=t+side*s*.264f+Y*(.95f+.28f*s);
                for(int j=-5;j<5;j++){
                    Vector3 Rib(int k)=>middle+dir*(k*.237f)+Y*(.021f*k*k);
                    Drum(Rib(j),Rib(j+1),.086f+.009f*Abs(j),.086f+.009f*Abs(j+1),cream,9);
                }
                foreach(int k in sides)Bar(middle+dir*k*.776f+Y*.151f,t+dir*k*.89f+Y*3.42f,.019f,rope);
            }
            for(int j=0;j<5;j++)RingAt(t-dir*.66f+Y*(.032f+j*.048f),.33f,.051f,rope,14);
        }else if(i==7){
            // A mechanic's cedar cradle with an unfinished bird.
            var baseP=point-side*1.91f;
            foreach(int s in sides)Beam(baseP+dir*s*1.25f,baseP+dir*s*1.25f+Y,.143f,.49f,bronze);
            Beam(baseP-dir*1.57f+Y,baseP+dir*1.57f+Y,.98f,.109f,wood);
            var b=baseP+Y*1.22f;
            Drum(b-dir*1.21f,b+dir*.5f,.053f,.216f,glaze,10);
            Drum(b+dir*.48f,b+dir*1.19f,.217f,.021f,brass,10);
            for(int j=0;j<8;j++){
                var fan=b+dir*(.43f-.1f*j);
                Bar(fan,fan+Y*(1.12f-.027f*j)-side*.23f-dir*j*.049f,.022f,gilt,6);
            }
        }else{
            var ladder=point+dir*1.73f-side*2.38f;
            foreach(int s in sides)Bar(ladder+side*s*.46f,ladder+side*s*.46f+Y*2.61f,.067f,bronze);
            for(int j=0;j<7;j++){
                var h=ladder+Y*(.24f+j*.36f);
                Bar(h-side*.46f,h+side*.46f,.038f,brass);
                for(int k=-2;k<=2;k++){
                    var seal=h+side*k*.167f;
                    Bar(seal-side*.065f,seal+side*.065f,.099f,(k+j)%3==0?ox:cream,9);
                }
            }
        }
        HallPart(i,"inspection hardware",2);
    }
 }
}
