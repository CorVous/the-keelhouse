using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using UdonSharpEditor;
using UdonSharp;
using Seat=VRC.SDK3.Components.VRCStation;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string HsOut=Out+"/Handspan";
    static readonly float[] hsEyes={1.61f,1.05f,2.03f};
    sealed class HsLog {
        public List<string> hands=new List<string>{"id\tscript\tprompt\tpath\theight\trange\tcenter\tfoot\tdistance\tsides\tspokes\tview\tsupport\treason"};
        public List<string> cars=new List<string>{"system\tstop\tdirection\tcar\thandle\theight\tplatform\tenter\tleave\tboarding\tinside\tissues"};
        public List<string> seats=new List<string>{"id\theight\tentry\texit\tfloor\tissues"};
        public List<string> routes=new List<string>{"system\tstop\tposition\tline\tduration\tinterval\taccess"};
        public List<(string name,Vector3 eye,Vector3 aim)> views=new List<(string,Vector3,Vector3)>();
        public List<string> notes=new List<string>();
        public void Flush(string folder){
            Directory.CreateDirectory(folder);
            File.WriteAllLines(folder+"/Controls.tsv",hands);File.WriteAllLines(folder+"/Rides.tsv",cars);
            File.WriteAllLines(folder+"/Seats.tsv",seats);File.WriteAllLines(folder+"/Lines.tsv",routes);
            File.WriteAllLines(folder+"/Summary.txt",notes);
        }
    }
    static string HsHead(Vector3 foot,float eye){
        var hit=Physics.OverlapCapsule(foot+Y*.316f,foot+Y*Max(.33f,eye-.066f),.252f,~0,QueryTriggerInteraction.Ignore);
        return hit.Length==0?"":string.Join("|",hit.Select(x=>x.name).Distinct().Take(3));
    }
    static bool HsFloor(Vector3 pos,out RaycastHit floor,float above=.245f,float below=.28f){
        return Physics.Raycast(pos+Y*above,-Y,out floor,above+below,~0,QueryTriggerInteraction.Ignore)&&floor.normal.y>.786f;
    }
    static bool HsLine(Vector3 eye,Collider grip,float range,out float dist,out string issue,Vector3? mark=null){
        var c=mark??grip.bounds.center;dist=Vector3.Distance(eye,c);
        issue="range";
        if(dist>range)return false;
        if(Physics.Raycast(eye,c-eye,out var hit,range,~0,QueryTriggerInteraction.Collide)){
            dist=hit.distance;
            if(hit.collider==grip){issue="";return true;}
            issue=hit.collider.name;
        }else issue="no hit";
        return false;
    }
    static void HsBench(HsLog log,UdonSharpBehaviour b,int serial){
        var target=b.GetComponent<Collider>();
        var back=UdonSharpEditorUtility.GetBackingUdonBehaviour(b);
        if(!target||!back||!target.enabled||!b.gameObject.activeInHierarchy)throw new Exception("No active control "+QuPath(b.transform));
        var c=target.bounds.center;float range=back.proximity;
        if(b is KeelhouseHoist)c=b.transform.TransformPoint(P(0,0,-1.429f));
        var page=b as KeelPageant;var seat=page?page.seat:null;
        string id=serial.ToString("000");
        var field=new List<(int spoke,Vector3 p,string support)>();
        for(int i=0;i<48;i++){
            var radial=FleRay(i*PI/24f);
            for(float r=.61f;r<range;r+=.19f){
                var p=c+r*radial;
                if(!HsFloor(p,out var f,.18f,2.47f)||f.collider==target)continue;
                // Require enough continuous ground to take a step into the stance.
                if(!HsFloor(f.point+radial*.57f,out var outer,.27f,.27f))continue;
                field.Add((i,f.point,f.collider.name));
            }
        }
        foreach(float h in hsEyes){
            var problems=new Dictionary<string,int>();
            int count=0;float score=-100,dist=0;var best=Vector3.zero;string support="";
            var angles=new HashSet<int>();
            foreach(var test in field){
                string why=HsHead(test.p,h);
                var eye=test.p+Y*h;
                if(why==""&&HsLine(eye,target,range,out float d,out why,c)){
                    count++;angles.Add(test.spoke);
                    float face=seat?Vector3.Dot(seat.stationEnterPlayerLocation.forward,(eye-c).normalized):0;
                    float rank=face*1.5f-Abs(d-Min(1.57f,range*.7f))-.422f*Abs(test.p.y+1.03f-c.y);
                    if(rank>score){score=rank;dist=d;best=test.p;support=test.support;}
                    continue;
                }
                problems[why]=problems.TryGetValue(why,out var n)?n+1:1;
            }
            string issue=count>0?"":problems.Count==0?"no floor":string.Join(" / ",problems.OrderByDescending(x=>x.Value).Take(3).Select(x=>x.Key));
            bool picture=h==hsEyes[0]&&count>0;
            string label=picture?id+" "+b.GetType().Name:"";
            if(picture)log.views.Add((label,best+Y*h,c));
            log.hands.Add($"{id}\t{b.GetType().Name}\t{back.interactText}\t{QuPath(b.transform)}\t{h:F2}\t{range:F2}\t{c:F3}\t{best:F3}\t{dist:F3}\t{count}\t{angles.Count}\t{label}\t{support}\t{issue}");
            if(!seat)continue;
            var entry=seat.stationEnterPlayerLocation.position;var exit=seat.stationExitPlayerLocation.position;
            var faults=new List<string>();
            if(!HsFloor(exit,out var floor,.29f,.45f))faults.Add("footwell");
            else{
                string blocker=HsHead(floor.point,h);
                if(blocker!="")faults.Add("exit "+blocker);
            }
            log.seats.Add($"{id}\t{h:F2}\t{entry:F3}\t{exit:F3}\t{floor.point:F3}\t"+string.Join(" | ",faults));
        }
    }
    static void HsRide(HsLog log,string system,string stop,string dir,Transform car,KeelPassenger rider,bool board){
        var grip=rider.GetComponent<Collider>();float reach=UdonSharpEditorUtility.GetBackingUdonBehaviour(rider).proximity;
        var enter=rider.seat.stationEnterPlayerLocation.position;var leave=rider.exitPoint.position;
        foreach(float h in hsEyes){
            var faults=new List<string>();float platform=-1,standing=-1;
            var p=leave;
            if(!HsFloor(leave,out var ground,.26f,.445f))faults.Add("missing stop floor");
            else{
                p=ground.point;
                var block=HsHead(p,h);
                if(block!="")faults.Add("exit "+block);
                if(ground.collider.transform.IsChildOf(car))faults.Add("still on vehicle");
                for(int i=1;i<=4;i++){
                    var step=p-car.right*(i*.214f);
                    if(!HsFloor(step,out var f)){faults.Add("apron edge");break;}
                    block=HsHead(f.point,h);
                    if(block!=""){faults.Add("apron "+block);break;}
                }
            }
            if(!HsFloor(enter,out var cabin)||!cabin.collider.transform.IsChildOf(car))faults.Add("stand floor");
            var inside=HsHead(enter,h);if(inside!="")faults.Add("stand "+inside);
            if(board&&!HsLine(p+Y*h,grip,reach,out platform,out var why))faults.Add("board "+why);
            if(!HsLine(enter+Y*h,grip,reach,out standing,out var what))faults.Add("ring "+what);
            log.cars.Add($"{system}\t{stop}\t{dir}\t{car.name}\t{rider.name}\t{h:F2}\t{p:F3}\t{enter:F3}\t{leave:F3}\t{platform:F3}\t{standing:F3}\t"+string.Join(" | ",faults));
        }
    }
    static void HsMove(HsLog log,UdonSharpBehaviour[] programs){
        // Temporarily pose the serialized vehicles at each actual stop. Never write poses to disk.
        var rails=programs.OfType<KeelRailway>().OrderBy(b=>b.name).ToArray();
        var towers=programs.OfType<KeelCounterlift>().OrderBy(b=>QuPath(b.transform)).ToArray();
        var movers=rails.SelectMany(b=>b.cars.Concat(b.gates)).Concat(towers.SelectMany(b=>b.cars.Concat(b.shutters).Concat(b.carDoors)))
            .Select(t=>(node:t,point:t.localPosition,rot:t.localRotation)).ToArray();
        try{
            foreach(var rr in rails){
                var line=ChartLines().Single(t=>t.name==rr.name);
                if(rr.stopCount!=line.Count||rr.starts.Length!=2*rr.stopCount+1)throw new Exception("Schedule "+rr.name);
                for(int k=0;k<2*rr.stopCount;k++){
                    int s=k<rr.stopCount?k:2*rr.stopCount-1-k;
                    var station=line.stops[s];
                    log.routes.Add($"{rr.name}\t{station.name}\t{station.platform:F2}\t{k}\t{rr.clock[k+1]-rr.clock[k]:F1}\t{rr.period/rr.cars.Length:F1}\t{station.foot:F2}");
                }
                // Shift the entire line together so that no two surveyed cars occupy the same bay.
                for(int k=0;k<2*rr.stopCount;k++){
                    for(int i=0;i<rr.cars.Length;i++){
                        int leg=(k+i)%(2*rr.stopCount);
                        int j=rr.starts[leg];
                        var along=rr.route[j+1]-rr.route[j];along.y=0;
                        rr.cars[i].SetPositionAndRotation(rr.route[j],Quaternion.LookRotation(along));
                        rr.gates[i].localPosition=Z*2.26f;
                    }
                    Physics.SyncTransforms();
                    for(int i=0;i<rr.cars.Length;i++){
                        int leg=(k+i)%(2*rr.stopCount);
                        int s=leg<rr.stopCount?leg:2*rr.stopCount-1-leg;
                        bool board=leg!=rr.stopCount-1&&leg!=2*rr.stopCount-1;
                        for(int side=0;side<2;side++)HsRide(log,rr.name,line.stops[s].name,leg<rr.stopCount?"out":"home",rr.cars[i],rr.passengers[2*i+side],board);
                    }
                }
            }
            foreach(var tower in towers){
                string path=QuPath(tower.transform);
                for(int floor=0;floor<3;floor++){
                    for(int i=0;i<2;i++){
                        int stop=i==0?floor:2-floor;
                        tower.cars[i].localPosition=P(0,stop*tower.height*.5f,i==0?-2.08f:2.08f);
                        tower.carDoors[i].localPosition=Y*2.33f;
                        for(int j=0;j<3;j++)tower.shutters[j*2+i].localPosition=Y*(j==stop?2.33f:0f);
                    }
                    Physics.SyncTransforms();
                    for(int i=0;i<2;i++){
                        string stop=new[]{"Foot","Middle","Head"}[i==0?floor:2-floor];
                        for(int side=0;side<2;side++)HsRide(log,path,stop,i==0?"A":"B",tower.cars[i],tower.riders[2*i+side],true);
                    }
                }
            }
        }finally{
            foreach(var p in movers){p.node.localPosition=p.point;p.node.localRotation=p.rot;}
            Physics.SyncTransforms();
        }
    }

    static HsLog HsRead(Scene scene,string folder){
        Physics.SyncTransforms();
        var log=new HsLog();var programs=QuPrograms(scene);
        var inputs=programs.Where(b=>b.GetType().GetMethod("Interact").DeclaringType==b.GetType()).OrderBy(b=>QuPath(b.transform)).ToList();
        var fixedControls=inputs.Where(b=>!(b is KeelPassenger)).ToList();
        for(int i=0;i<fixedControls.Count;i++)HsBench(log,fixedControls[i],i+1);
        log.notes.Add($"{inputs.Count} controls, {fixedControls.Count} fixed, {inputs.OfType<KeelPassenger>().Count()} on vehicles");
        log.Flush(folder);
        HsMove(log,programs);
        foreach(var set in new[]{log.hands,log.cars,log.seats})log.notes.Add($"{set[0].Split('\t')[0]}: {set.Count-1} cases, {set.Skip(1).Count(x=>!x.EndsWith("\t"))} flagged");
        log.Flush(folder);return log;
    }
    [MenuItem("Tools/Nightjar/Survey Handspan")]
    static void HsTest(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=FleScene)throw new Exception("Start in Trials or Fleece");
        if(s.path!=FleScene)s=EditorSceneManager.OpenScene(FleScene);
        var log=HsRead(s,HsOut+"/Survey");
        Debug.Log(string.Join("  ",log.notes));
        HazePhotos("Survey/Views",HsOut,shot=>{
            foreach(var v in log.views)shot(v.name,v.eye,v.aim,75f);
        },log.views.Count);
    }
 }
}
