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
    static Vector3 GillWalk(float z,int level){
        float dist=stations.Min(s=>Abs(s-z));
        float extension=Lerp(183,137,Ease(54,101,dist));
        return ShelfWest(z,level,extension)+Y*.088f;
    }
    void GillRoads(){
        var visits=new List<string>();
        // At the massive wall ribs the old gallery is entirely buried. Move out on a triangular cantilever.
        var lo=new SortedSet<int>();for(int z=-1956;z<400;z+=6)lo.Add(z);
        foreach(int z in new[]{-1956,-1670,-558,110,379,400})foreach(int d in new[]{-5,0,5})
            if(z+d>=-1956&&z+d<=400)lo.Add(z+d);
        var zs=lo.ToArray();
        void RunLevel(int level){
            int first=0;var side=level==0?"Wash":"Dry";
            while(first<zs.Length-1){
                int end=Min(first+78,zs.Length-1);
                var path=zs.Skip(first).Take(end-first+1).Select(z=>GillWalk(z,level)).ToArray();
                bool Gap(int j,int s){
                    if(s<0)return false;float z=(path[j-1].z+path[j].z)*.5f;
                    return level==0?(z< -1951||Abs(z+558)<4.99f||z>395||Abs(z-379)<4.99f||Abs(z+1670)<4.99f):
                        (Abs(z+1670)<4.99f||Abs(z-110)<4.99f);
                }
                Span("Port "+side+" "+first,path,5,.419f,1,0,-9,Gap);
                first=end;
            }
            foreach(int z in new[]{-1956,400}){
                var f=GillWalk(z,level);var d=Vector3.Cross(Y,GillWalk(z+1,level)-GillWalk(z-1,level)).normalized;
                Rail(f-d*2.5f,f+d*2.5f);
            }
            int i=0;
            for(int z=-1956;z<=400;z+=12){
                var p=GillWalk(z,level);
                var a=ShelfWest(z,level,107)-Y*1.7f;
                var b=ShelfWest(z,level,114)-Y*17.4f;
                if(p.x>a.x+12){
                    Beam(a,p-Y*1.09f+X*2.61f,1.16f,1.44f,gun);
                    Beam(b,p-Y*1.4f,1.11f,1.68f,i%5==0?bronze:slate);
                    Beam(p-Y*1.17f,p-Y*3.27f,.84f,1,bronze);
                    Beam(p-Y*2.19f-Z*6,p-Y*2.19f+Z*6,1.68f,1.24f,deep);
                }
                if(i%7==0){
                    var r=Vector3.Cross(Y,GillWalk(z+1,level)-GillWalk(z-1,level)).normalized;
                    var o=p-r*2.42f;
                    Beam(o,o+Y*3,.118f,.123f,gun);
                    Beam(o+Y*3,o+Y*3+r*.9f,.117f,.142f,bronze);
                    var tip=o+Y*2.74f+r*.766f;
                    Drum(tip,tip+Y*.24f,.116f,.142f,jLamp,8);
                    Drum(tip+Y*.24f,tip+Y*.34f,.277f,.112f,bronze,8);
                }
                i++;
            }
            FinishPart("Market port "+side+" brackets",2,0,false);
        }
        RunLevel(0);RunLevel(1);
        foreach(int s in sides){
            int a=s<0?-1954:398,b=s<0?-1670:110;
            var ps=new List<Vector3>{GillWalk(a,0)+X*1.74f,GillWalk(a,0)+X*9};
            for(int i=0;i<=48;i++){
                float t=i/48f;float z=Lerp(a,b,t);
                float x=GillWalk(z,0).x;
                if(i<4)x=Lerp(GillWalk(a,0).x,x,Ease(1,4,i));
                if(i>44)x=Lerp(GillWalk(b,0).x,x,Ease(1,4,48-i));
                var p=P(x+14.5f,68.588f+78*Clamp01((i-1)/46f),z);
                ps.Add(p);
            }
            ps.Add(GillWalk(b,1)+X*9);ps.Add(GillWalk(b,1)+X*1.76f);
            Span("Wall stair "+s,ps.ToArray(),3.48f,.6f,0,0,-9,(j,d)=>j==1||j==ps.Count-1);
            routes.Add(("Across to stair "+s,new[]{GillWalk(a,0),ps[1]}));
            routes.Add(("Across from stair "+s,new[]{ps[ps.Count-2],GillWalk(b,1)}));
            for(int i=2;i<ps.Count-2;i+=2){
                var p=ps[i];var q=GillWalk(p.z,0);
                Beam(p-Y*1.07f-X*2.1f,p-Y*1.07f+X*2.1f,.53f,.95f,gun);
                Beam(p-Y*.92f,q+X*12-Y*5.4f,.58f,.75f,bronze);
                Beam(q+X*12-Y*5.4f,ShelfWest(q.z,0,111)-Y*12,.73f,1.06f,gun);
                if(i>3)Beam(p-Y*1.42f,GillWalk(ps[i-2].z,0)+X*12-Y*5,.41f,.37f,slate);
            }
            GillSign(ps[1]-Z*s*1.96f+Y*2.8f,X,"DRY WALK",.329f,jGreen);
            Beam(ps[1]-Z*s*1.96f,ps[1]-Z*s*1.96f+Y*2.8f,.085f,.08f,jDark);
            FinishPart("Market stair web "+s,2,0,false);
        }
        // Platforms at both ends connect to the port side of the core network.
        foreach(int s in sides){
            int z=s<0?-1670:379;
            var at=GillWalk(z,0);
            var pt=s<0?P(202,90,z):P(155.15f,20,z);
            var rd=RailBed(pt);
            var path=new List<Vector3>{at+X*1.8f,at+X*6};
            var target=rd-X*5.35f+Y*.03f;
            for(int k=1;k<=19;k++)path.Add(Vector3.Lerp(at+X*6,target-X*8,k/19f));
            path.Add(target);
            Span(s<0?"West arc to Crown":"West arc to Gauge",path.ToArray(),4.18f,.633f,1,39,-11,(j,d)=>j==1);
            routes.Add(("Port gallery junction "+s,new[]{at,at+X*5}));
            routes.Add(("Main junction "+s,new[]{target-X*5,rd}));
            GillSign(target-X*9+Y*3.65f,Z,"PORT GALLERY",.43f,jGreen);
            foreach(int q in sides)Beam(target-X*9+Z*q*2.04f-Y*.7f,target-X*9+Z*q*2.04f+Y*3.62f,.142f,.152f,jDark);
            FinishPart("Market crossing boards "+s,2,0,false);
            visits.Add("Road "+s+" at "+rd+" landing "+at);
        }
        File.WriteAllLines(GillOut+"/Connections.txt",visits);
    }
 }
}
