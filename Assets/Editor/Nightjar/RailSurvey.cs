using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string RailScene="Assets/Scenes/Keelhouse Transit.unity",Tracks="Quay railway",RailOut=Out+"/Railway",RailDir=Dir+"/Transit";
    const float Lane=6, RailHead=6.15f;
    sealed class Stop {
        internal string name;
        internal Vector3 platform,foot;
        internal int access;
        internal Stop(string title,Vector3 center,int sign,Vector3 foot){
            name=title;platform=center;access=sign;this.foot=foot;
        }
    }
    sealed class Track {
        internal string name;
        internal int cars;
        internal Stop[] stops;
        internal Vector3[] spine;
        internal readonly List<Vector3> nodes=new List<Vector3>();
        internal readonly List<int> starts=new List<int>();
        internal readonly List<float> times=new List<float>();
        internal float period,total;
        internal int Count=>stops.Length;
        // Store nearly equal arc-length intervals. Each car only interpolates neighbouring samples.
        internal void Add(List<Vector3> points,bool loop=false){
            starts.Add(nodes.Count);times.Add(period);
            float length=0;
            var lengths=new float[points.Count];
            for(int i=1;i<points.Count;i++)lengths[i]=length+=Vector3.Distance(points[i],points[i-1]);
            total+=length;
            int n=CeilToInt(length/(loop?.38f:3f)),j=1;
            for(int k=0;k<n;k++){
                float distance=length*k/n;
                while(j<lengths.Length-1&&lengths[j]<distance)j++;
                nodes.Add(Vector3.Lerp(points[j-1],points[j],InverseLerp(lengths[j-1],lengths[j],distance)));
            }
            period+=loop?32:16+Ceil(length/21f+9);
        }
        internal void Generate(List<Vector3> controls){
            foreach(var station in stops){
                var p=station.platform;
                controls.Add(p-15*Z);controls.Add(p);controls.Add(p+15*Z);
            }
            var c=controls.OrderBy(p=>p.z).ToArray();
            Vector3 Slope(int index){
                if(index==0||index>=c.Length-1)return Z;
                var a=c[index]-c[index-1];var b=c[index+1]-c[index];
                if(a.z<.01f||b.z<.01f)throw new Exception("Duplicate path control");
                a/=a.z;b/=b.z;
                float Limit(float x,float y)=>x*y<=0?0:2*x*y/(x+y);
                return P(Limit(a.x,b.x),Limit(a.y,b.y),1);
            }
            var center=new List<Vector3>();
            for(int i=1;i<c.Length-2;i++){
                var a=c[i];var b=c[i+1];float dz=b.z-a.z;
                var ma=Slope(i)*dz;var mb=Slope(i+1)*dz;
                int n=CeilToInt(dz/2f);
                for(int k=0;k<n;k++){
                    float t=(float)k/n;
                    center.Add(a+(b-a)*(t*t*(3-2*t))+ma*(t*(1-t)*(1-t))-mb*(t*t*(1-t)));
                }
            }
            center.Add(stops.Last().platform);
            // Sample the road before the smoothing pass. Long cubic grades can
            // otherwise dip into the deck when leaving a level platform.
            var study=new Keelhouse();study.Paths(true);
            var beds=study.routes.Where(t=>(name=="Salt"?new[]{"Crown incline","Upper works"}:
                new[]{"West lock","Towpath","Gauge walk","Head reach"}).Contains(t.Item1)).Select(t=>t.Item2).ToArray();
            Vector3 Bed(Vector3 p){
                foreach(var ps in beds)for(int j=1;j<ps.Length;j++){
                    var a=ps[j-1];var b=ps[j];
                    if(p.z<Min(a.z,b.z)||p.z>Max(a.z,b.z)||Abs(b.z-a.z)<.1f)continue;
                    if(a.x>500||b.x>500)continue;
                    return Vector3.Lerp(a,b,InverseLerp(a.z,b.z,p.z));
                }
                throw new Exception("No road under "+p);
            }
            for(int k=0;k<center.Count;k++){
                var p=center[k];var road=Bed(p);
                var nearest=stops.OrderBy(s=>Abs(s.platform.z-p.z)).First().platform;
                float d=Abs(nearest.z-p.z);
                if(d<=15.001f)continue;
                float h=Max(p.y,road.y+(name=="Salt"?10:8));
                center[k]=P(Lerp(nearest.x,road.x,Ease(16,89,d)),Lerp(nearest.y,h,Ease(15,46,d)),p.z);
            }
            var raw=center.ToArray();
            for(int k=0;k<center.Count;k++){
                var p=raw[k];
                float d=stops.Min(s=>Abs(s.platform.z-p.z));if(d<=11)continue;
                float sy=0,weight=0,sx=0;
                for(int j=Max(0,k-13);j<=Min(raw.Length-1,k+13);j++){
                    float w=1-Abs(k-j)/14f;
                    sy+=raw[j].y*w;sx+=raw[j].x*w;weight+=w;
                }
                center[k]=P(Lerp(p.x,sx/weight,Ease(11,28,d)),Lerp(p.y,sy/weight,Ease(11,28,d)),p.z);
            }
            BindSpine(center);
        }
        internal void BindSpine(List<Vector3> center){
            spine=center.ToArray();
            var endpoints=stops.Select(s=>center.FindIndex(p=>(p-s.platform).sqrMagnitude<.001f)).ToArray();
            for(int side=1;side>=-1;side-=2){
                for(int j=0;j<stops.Length-1;j++){
                    int m=side==1?j:stops.Length-1-j;
                    var samples=new List<Vector3>();
                    for(int i=endpoints[m];side*i<=side*endpoints[m+side];i+=side){
                        var d=center[Min(i+1,center.Count-1)]-center[Max(i-1,0)];
                        samples.Add(center[i]+side*Lane*Vector3.Cross(Y,d).normalized);
                    }
                    Add(samples);
                }
                var last=side==1?stops.Last().platform:stops.First().platform;
                var turn=new List<Vector3>{last+X*side*Lane};
                for(int k=0;k<=64;k++)turn.Add(last+side*(Z*12+Rad(k*PI/64)*Lane));
                turn.Add(last-X*side*Lane);Add(turn,true);
            }
            nodes.Add(nodes[0]);starts.Add(nodes.Count-1);times.Add(period);
        }
    }
    static Track SoundLine(){
        var t=new Track{name="Sound",cars=12,stops=new[]{
            new Stop("LARK",P(202,33,-3298),1,P(204.86f,25,-3254)),
            new Stop("CROWN",P(207,103,-1720),1,P(205.38f,89.19f,-1676)),
            new Stop("SLINGS",P(202,28,-263),1,P(206.2f,17.36f,-219)),
            new Stop("LOCKWATER",P(207,19.6f,100),-1,P(209.8f,11.72f,56)),
            new Stop("VOICE",P(97,48.6f,861),-1,P(98.68f,35.97f,817)),
            new Stop("BELLOWS",P(185,101,1620),1,P(192.23f,97.64f,1664)),
            new Stop("INTAKE",P(280,159,2795),-1,P(282.81f,150,2751))
        }};
        t.Generate(new List<Vector3>{
            P(202,33,-3105),P(202,45,-2770),P(196,123,-2310),P(201,213,-2083),P(207,228,-2040),P(207,219,-2001),
            P(165,64,-1300),P(165,34,-887),P(197,34,-424),P(207,22,-102),P(207,20,160),P(91,39,650),
            P(100,53,935),P(106,66,1190),P(244,178,2230),P(280,159,2670)});
        return t;
    }
    static Track SaltLine(){
        var t=new Track{name="Salt",cars=8,stops=new[]{
            new Stop("CROWN",P(302,117.6f,-1680),1,P(299.63f,111.67f,-1636)),
            new Stop("LANTERN",P(285,640,90),1,P(293.6f,633.54f,134)),
            new Stop("PANS",P(461,1002,1480),-1,P(463.3f,987.086f,1436)),
            new Stop("RIDGE",P(396,812.7f,2650),-1,P(398.25f,806.07f,2606))
        }};
        t.Generate(new List<Vector3>{
            P(262,280,-1100),P(258,443,-519),P(350,802,605),P(455,947,1010),P(410,1004,1920),P(407,946,2223)});
        return t;
    }
    static IEnumerable<Track> Lines(){yield return SoundLine();yield return SaltLine();}
    [MenuItem("Tools/Nightjar/Survey rail clearances")]
    static void TestClearances(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        var scene=SceneManager.GetActiveScene().path;
        if(scene!=WorksScene&&scene!=RailScene)throw new Exception("Open Works or Transit.");
        Physics.SyncTransforms();Directory.CreateDirectory(RailOut);
        var log=new List<string>();
        foreach(var line in Lines())Clearance(line,log);
        File.WriteAllLines(RailOut+"/Clearance.txt",log);
    }
    static void Clearance(Track line,List<string> log){
        log.Add($"{line.name} {line.total:F1} m circuit, {line.cars} cars, {line.period} seconds, {line.period/line.cars:F1} s between cars");
        var group=GameObject.Find(Tracks);
        var found=new Dictionary<string,List<Vector3>>();
        for(int j=1;j<line.nodes.Count;j++){
            var a=line.nodes[j-1];var b=line.nodes[j];
            var rot=Quaternion.LookRotation(Vector3.ProjectOnPlane(b-a,Y));
            int steps=CeilToInt(Vector3.Distance(a,b)/1.2f);
            for(int k=0;k<steps;k++){
                var pos=Vector3.Lerp(a,b,(k+.5f)/steps);
                if(group)foreach(var hit in Physics.OverlapBox(pos+1.42f*Y,P(1.78f,1.745f,3.36f),rot,~0,QueryTriggerInteraction.Ignore)){
                    if(!hit.transform.IsChildOf(group.transform)||hit.name.StartsWith("Cabin "))continue;
                    if(!found.TryGetValue(hit.name,out var own))found.Add(hit.name,own=new List<Vector3>());
                    if(own.Count==0||Vector3.Distance(own.Last(),pos)>12)own.Add(pos);
                }
                foreach(var hit in Physics.OverlapBox(pos+Y*(RailHead*.5f+.11f),P(1.94f,RailHead*.5f+.59f,3.89f),rot,~0,QueryTriggerInteraction.Ignore)){
                    if(group&&hit.transform.IsChildOf(group.transform))continue;
                    if(!found.TryGetValue(hit.name,out var hits))found.Add(hit.name,hits=new List<Vector3>());
                    if(hits.Count==0||Vector3.Distance(hits.Last(),pos)>12)hits.Add(pos);
                }
            }
        }
        log.Add("Obstructions "+found.Count);
        foreach(var kv in found)log.Add(kv.Key+" "+string.Join(" ",kv.Value.Take(16)));
        foreach(var stop in line.stops){
            float x=stop.foot.x,z=stop.foot.z;
            var hits=Physics.RaycastAll(P(x,stop.foot.y+25,z),-Y,58).Where(h=>h.collider.name.StartsWith("11  Walking")).ToArray();
            log.Add($"{stop.name} {stop.platform}, road at {stop.foot} "+string.Join(" ",hits.Select(h=>h.point.y.ToString("F3"))));
        }
    }
 }
}
