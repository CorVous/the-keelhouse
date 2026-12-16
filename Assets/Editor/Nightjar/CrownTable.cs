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
    static Vector3 TableOrigin=>P(254,92,-1714.6f);
    const float tableDen=1250f;
    static Vector3 Mini(Vector3 v)=>TableOrigin+Y*.754f+(v-P(C,0,-165))/tableDen;
    void CrownTable(){
        Vector3 p=TableOrigin;
        var sea=H("135461");var brassEdge=H("DEA052");
        var plinth=ChildAt(root,"One in twelve hundred and fifty",p);
        var caseBox=plinth.gameObject.AddComponent<BoxCollider>();
        caseBox.center=Y*.53f;caseBox.size=P(2.71f,1.07f,5.68f);
        // The rule along each long edge is graduated in 25, 100 and 500 metres.
        Block(p+Y*.565f,2.62f,.31f,5.61f,wood);
        Block(p+Y*.715f,2.724f,.061f,5.703f,bronze);
        Block(p+Y*.746f,2.60f,.016f,5.57f,sea);
        foreach(int s in sides){
            Block(p+X*s*1.035f+Y*.397f,.152f,.09f,5.46f,gun);
            var side=p+X*s*1.321f;
            for(int i=-26;i<=26;i++){
                var q=side+Z*i*.1f;
                Block(q+Y*.749f,.047f,.008f,i%4==0?.01f:.006f,i%4==0?cream:gilt);
                for(int j=1;j<=4&&i<26;j++)Block(q+Y*.749f+Z*(.02f*j),.02f,.008f,.004f,gun);
            }
            for(int j=-5;j<=5;j++)Block(side+Y*.752f+Z*j*.4f,.068f,.009f,.014f,cream);
            foreach(float d in new[]{-2.25f,0,2.25f}){
                var foot=p+X*s*1.04f+Z*d;
                Drum(foot,foot+Y*.089f,.191f,.153f,gun,10);
                Drum(foot+Y*.089f,foot+Y*.386f,.108f,.072f,glaze,10);
                Drum(foot+Y*.331f,foot+Y*.43f,.116f,.201f,bronze,10);
                if(s>0)Beam(foot+Y*.133f,foot+Y*.133f-X*2.08f,.129f,.11f,gun);
                Beam(foot+Y*.132f,foot+Y*.4f-X*s*.41f,.072f,.074f,bronze);
            }
            // Sight the building in the same direction as its miniature.
            var end=p+Z*s*2.824f+Y*.561f;
            Block(end,2.695f,.284f,.055f,deep);
            Lettering(s>0?"INTAKE":"TOW GATE",end+Z*s*.031f,-X*s,.127f,cream);
            foreach(int t in sides)Drum(end+X*t*1.193f,end+X*t*1.193f+Z*s*.047f,.047f,.04f,gilt,12);
            var edge=side+Y*.558f;
            Block(edge,.043f,.26f,5.51f,deep);
            foreach(var pair in new[]{(-2f,"TOW GATE"),(-1.245f,"CROWN"),(.132f,"LOCKWATER"),(1.52f,"ORGAN"),(2.4f,"INTAKE")}){
                var pos=edge+Z*pair.Item1+X*s*.027f;
                Lettering(pair.Item2,pos,Z*s,.095f,pair.Item2=="CROWN"?gilt:cream);
                Beam(pos+Y*.071f,pos+Y*.127f,.008f,.008f,gilt);
            }
        }
        FinishPart("Crown scale and stand",2,0,false);
        // Build in full-scale coordinates first to retain the same arcs and water datum.
        void Cast(string label,int surface=2){
            for(int i=0;i<verts.Count;i++)verts[i]=Mini(verts[i]);
            FinishPart("Crown casting "+label,surface,0,false);
        }
        foreach(int s in sides){
            Vector3[] wall(float z){
                Vector3 T(float d,float h)=>P(C+s*(Width(z)+d),h,z);
                return new[]{T(-106,0),T(155,0),T(93,Spring(z)*.3f),T(32,Spring(z)),T(-42,Spring(z)),T(-89,Spring(z)*.66f)};
            }
            Sweep(-3350,3020,52,wall,new[]{deep,bronze,glaze,gilt,tide,slate},s<0);
            float End(float z)=>s>0?Opening(z).Item1:PI-Opening(z).Item2;
            Vector3 R(float z,float u,float d)=>Roof(z,s>0?u*End(z):PI-u*End(z),d);
            // The port roof is taken off the frames like a shipyard half model.
            if(s>0)for(int j=0;j<12;j++){
                Vector3[] Row(float z){
                    float a=j/12f,b=(j+1)/12f;
                    return new[]{R(z,a,7),R(z,b,7),R(z,b,-18),R(z,a,-18)};
                }
                Sweep(-3350,3020,94,Row,new[]{j%3==0?H("61A39A"):H("427C77"),bronze,gun,bronze});
            }
            foreach(float z in stations){
                for(int i=0;i<12;i++){
                    var u=R(z,i/12f,14);var v=R(z,(i+1)/12f,14);
                    Beam(u,v,18,22,s>0?brassEdge:bronze);
                }
            }
            for(int j=0;j<96;j++){
                float a=Lerp(-3350,3020,j/96f),b=Lerp(-3350,3020,(j+1)/96f);
                Beam(R(a,1,16),R(b,1,16),31,27,gilt);
            }
        }
        Cast("Open roof");
        for(int j=0;j<11;j++){
            int row=j%2;float z=990+151*j,x=C-Width(z)+114+row*164;
            float top=new[]{889,1025,1220,1150,1335,1428,1265,1185,1060,982,794}[j];
            float rad=79+8*row;
            Vector3 V(float h)=>P(x,h,z);
            Drum(V(0),V(top),rad,rad,bronze,14);
            Drum(V(top-46),V(top+5),rad+6,rad+7,gilt,14);
            Drum(V(top+5),V(top+7),rad-13,rad-13,black,14);
            Drum(V(top*.59f),V(top*.59f+31),rad+6,rad+6,glaze,14);
        }
        for(int j=-6;j<=6;j++)Box(C+j*85,106,2990,38,212,127,bone);
        Box(C,200,3015,1172,53,123,bronze);
        foreach(int s in sides){
            Box(C+s*520,111,-3200,211,222,286,bronze);
            var head=P(C+s*420,512,-2480);
            foreach(int t in sides)Beam(P(C+s*659,116,-2480+t*398),head,54,51,copper);
            Beam(head,head+Y*144,32,34,gilt);
            foreach(int t in sides){
                var end=head+X*t*213+Y*34;
                Beam(head+Y*144,end,9,9,bronze);
                Beam(head+Y*34,end,33,24,copper);
            }
            Beam(head-X*s*214+Y*36,P(C+s*206,218,-2480),9,9,black);
            Box(C+s*206,208,-2480,66,22,26,gilt);
            Beam(P(s<0?298:822,0,-2516),P(s<0?298:822,575,-2516),24,24,gilt);
        }
        Box(530,575,-2526,840,24,31,gilt);
        void Shell(float x,float y,float z,float radius){
            Vector3[] Tube(int k,float q)=>Enumerable.Range(0,16).Select(j=>{
                float a=PI*j/8;float r=q*radius*(1-.32f*k*k/4);
                return P(x+r*Cos(a),Max(2,y+.82f*r*Sin(a)),z+k*.715f*radius);
            }).ToArray();
            for(int j=-2;j<2;j++){Join(Tube(j,1),Tube(j+1,1),j==0?pearl:shell);Join(Tube(j+1,.61f),Tube(j,.61f),slate);}
            Join(Tube(2,1),Tube(2,.61f),cream);Join(Tube(-2,.61f),Tube(-2,1),cream);
        }
        Shell(C-55,156,-1485,117);Shell(C+102,121,-952,75);Shell(C,31,-2856,155);
        foreach(var pair in new[]{(C-55,-1485),(C+102,-952)}){
            var u=P(pair.Item1,422,pair.Item2);
            Beam(u-X*642,u+X*642,22,25,gun);
            Beam(u,u-Y*296,12,12,bronze);
            foreach(int s in sides)Beam(u+X*s*642,P(u.x+s*642,0,u.z),23,24,bronze);
        }
        foreach(int s in sides){
            Beam(P(C+s*659,116,-2878),P(C+s*659,0,-2878),52,64,gun);
            Beam(P(C+s*659,116,-2082),P(C+s*659,0,-2082),52,64,gun);
        }
        Cast("Pipes and hoists");
        var district=new Keelhouse();district.Paths(true);
        foreach(var path in district.routes){
            for(int j=1;j<path.Item2.Length;j++)Beam(path.Item2[j-1],path.Item2[j],13,9,cream);
        }
        foreach(var line in ChartLines()){
            var color=MetroColor(line);var track=line.spine;
            int i=0;
            while(i<track.Length-1){
                int j=i+1;
                while(j<track.Length-1&&(track[j]-track[i]).sqrMagnitude<52*52)j++;
                Beam(track[i],track[j],22,19,color);
                if((i/50)%3==0&&track[i].y>18)Beam(track[i],P(track[i].x,0,track[i].z),8,8,gun);
                i=j;
            }
            foreach(var stop in line.stops){
                var loc=stop.platform;
                Drum(loc-Y*15,loc+Y*17,34,34,cream,10);
                Drum(loc+Y*17,loc+Y*26,25,25,color,10);
            }
        }
        // The miniature town and the exact position of this very table.
        Box(23,4,18,128,8,84,wood);
        for(int i=0;i<7;i++){
            float x=-26+i*16,z=9+19*(i%2);
            Box(x,14,z,12,18,19,bone);
            Beam(P(x-8,22,z),P(x,29,z),20,5,copper);
            Beam(P(x,29,z),P(x+8,22,z),20,5,copper);
        }
        var here=TableOrigin;
        Beam(here,here+Y*240,11,11,brassEdge);
        Drum(here+Y*240,here+Y*260,9,34,H("FA5031"),16);
        Drum(here+Y*260,here+Y*288,34,19,H("FA5031"),16);
        Cast("Three lines",1);
        Vector3 Q(float x,float z)=>p+X*x+Z*z;
        routes.Add(("Table circuit",new[]{Q(0,-5.4f),Q(0,-3.76f),Q(-2.19f,-3.76f),Q(-2.19f,3.71f),Q(2.19f,3.71f),Q(2.19f,-3.76f),Q(0,-3.76f)}));
    }
 }
}
