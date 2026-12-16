using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
using Nav=UnityEngine.AI.NavMesh;
using Builder=UnityEngine.AI.NavMeshBuilder;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string CxOut=Out+"/Passageways";
    static void CxLog(string line){
        File.AppendAllText(CxOut+"/Progress.txt",DateTime.Now.ToString("HH:mm:ss")+" "+line+"\n");
    }
    static Vector3 CxRead(string s){
        var a=s.Split(',');return P(float.Parse(a[0]),float.Parse(a[1]),float.Parse(a[2]));
    }
    static string CxStr(Vector3 a)=>$"{a.x:F4},{a.y:F4},{a.z:F4}";
    sealed class CxStop{
        public string id;
        public Vector3 foot,mark;
        public int index;public bool valid;
    }
    static void CxBake(){
        Physics.SyncTransforms();
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var bounds=new Bounds(P(662,782,0),P(3640,1604,7420));
        var input=new List<NavMeshBuildSource>();
        Builder.CollectSources(bounds,~0,NavMeshCollectGeometry.PhysicsColliders,0,new List<NavMeshBuildMarkup>(),input);
        var eligible=input.Where(a=>a.component is Collider c&&c.enabled&&!c.isTrigger&&c.bounds.max.y> -23&&c.gameObject.activeInHierarchy).ToList();
        File.WriteAllLines(CxOut+"/Sources.tsv",new[]{"id\tshape\tname\tmin\tmax"}.Concat(eligible.Select(a=>{
            var c=(Collider)a.component;
            return $"{c.GetInstanceID()}\t{a.shape}\t{QuPath(c.transform)}\t{CxStr(c.bounds.min)}\t{CxStr(c.bounds.max)}";
        })));
        CxLog($"{eligible.Count} solid inputs, {input.Count} total");
        if(eligible.Count<1500)throw new Exception("Missing solid geometry");
        var settings=Nav.GetSettingsByIndex(0);
        settings.agentHeight=1.85f;settings.agentRadius=.268f;
        settings.agentClimb=.26f;settings.agentSlope=36;settings.minRegionArea=.4f;
        settings.overrideTileSize=true;settings.tileSize=512;
        settings.overrideVoxelSize=true;settings.voxelSize=.15625f;
        settings.maxJobWorkers=2;
        var data=Builder.BuildNavMeshData(settings,eligible,bounds,Vector3.zero,Quaternion.identity);
        if(!data)throw new Exception("No temporary walk surface");
        var instance=Nav.AddNavMeshData(data);
        try{
            CxLog("Built temporary navigation surface "+watch.Elapsed);
            var tri=Nav.CalculateTriangulation();
            CxLog($"{tri.vertices.Length} vertices {tri.indices.Length/3} triangles");
            using(var w=new BinaryWriter(File.Create("Library/NightjarReview/Imprint walk.bin"))){
                w.Write(tri.vertices.Length);w.Write(tri.indices.Length);
                foreach(var v in tri.vertices){w.Write(v.x);w.Write(v.y);w.Write(v.z);}
                foreach(var i in tri.indices)w.Write(i);
            }
            var stops=new List<CxStop>();
            foreach(var line in File.ReadAllLines(CxOut+"/Stops.tsv").Skip(1)){
                string[] row=line.Split('\t');
                var pt=CxRead(row[1]);
                bool ok=Nav.SamplePosition(pt,out var hit,1.34f,Nav.AllAreas);
                stops.Add(new CxStop{id=row[0],foot=pt,valid=ok&&Abs(hit.position.y-pt.y)<.39f,mark=ok?hit.position:pt,index=stops.Count});
            }
            File.WriteAllLines(CxOut+"/Sample.tsv",new[]{"id\tinput\tprojected\tmove\tvalid"}.Concat(stops.Select(a=>$"{a.id}\t{CxStr(a.foot)}\t{CxStr(a.mark)}\t{Vector3.Distance(a.mark,a.foot):F3}\t{a.valid}")));
            var pairs=(from a in stops from b in stops where a.valid&&b.valid&&a.index<b.index
                 let d=Vector3.Distance(a.mark,b.mark) where d<1450&&Abs(a.mark.y-b.mark.y)<d*.57f+4
                 orderby d select (a,b,d)).ToArray();
            var parent=Enumerable.Range(0,stops.Count).ToArray();
            int Group(int a){while(a!=parent[a])a=parent[a];return a;}
            var path=new NavMeshPath();
            int tries=0,done=0;
            var rejected=new Dictionary<int,int>();
            using(var tracks=new StreamWriter(CxOut+"/Paths.tsv"))
            using(var failed=new StreamWriter(CxOut+"/Gaps.tsv")){
                tracks.WriteLine("a\tb\tpoints");failed.WriteLine("a\tb\tstraight\tgap\tend");
                foreach(var pair in pairs){
                    var a=pair.a;var b=pair.b;int x=Group(a.index),y=Group(b.index);
                    if(x==y)continue;
                    int query=x*stops.Count+y;
                    if(rejected.TryGetValue(query,out int misses)&&misses>=4&&pair.d>96)continue;
                    tries++;path.ClearCorners();
                    if(Nav.CalculatePath(a.mark,b.mark,Nav.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete){
                        var pts=path.corners;if(pts.Length<2)pts=new[]{a.mark,b.mark};
                        tracks.WriteLine($"{a.id}\t{b.id}\t"+string.Join(" ",pts.Select(CxStr)));
                        parent[x]=y;done++;
                    }else{
                        rejected[query]=misses+1;
                        var pts=path.corners;var end=pts.Length>0?pts[pts.Length-1]:a.mark;
                        failed.WriteLine($"{a.id}\t{b.id}\t{pair.d:F2}\t{Vector3.Distance(end,b.mark):F2}\t{CxStr(end)}");
                    }
                }
            }
            CxLog($"Calculated {tries} pairs, {done} paths, {stops.Count-done} groups");
        }finally{instance.Remove();Object.DestroyImmediate(data);}
    }
    [MenuItem("Tools/Nightjar/Scan Passageways")]
    static void CxScan(){
        HpClean();
        File.WriteAllText(CxOut+"/Progress.txt","");
        var s=SceneManager.GetActiveScene();
        if(s.path!=IpScene&&s.path!=QuScene)throw new Exception("Open saved Trials or Imprint");
        if(!File.Exists(CxOut+"/Stops.tsv"))throw new Exception("Prepare walking targets first");
        CxLog("Read "+s.path);
        if(s.path!=IpScene)EditorSceneManager.OpenScene(IpScene);
        CxLog("Opened Imprint");
        CxBake();CxCheck();
    }
    // A capsule can meet the next tread just before the floor ray crosses the riser.
    // Require the same collider under a near foot probe and headroom over the step.
    static bool CxTread(Vector3 q){
        var low=Physics.OverlapCapsule(q+Y*.364f,q+Y*1.624f,.216f,~0,QueryTriggerInteraction.Ignore);
        if(low.Length==0)return false;
        float rise=0;
        foreach(var collider in low){
            bool found=false;
            for(int j=0;j<16;j++){
                float a=j*PI/8;
                var p=q+.218f*P(Cos(a),0,Sin(a));
                if(!Physics.Raycast(p+Y*.322f,-Y,out var h,.58f,~0,QueryTriggerInteraction.Ignore))continue;
                if(h.collider!=collider||h.normal.y<.779f||h.point.y-q.y<.14f||h.point.y-q.y>.25f)continue;
                rise=Max(rise,h.point.y-q.y);found=true;
            }
            if(!found)return false;
        }
        return !Physics.CheckCapsule(q+Y*(rise+.22f),q+Y*(rise+1.624f),.216f,~0,QueryTriggerInteraction.Ignore);
    }
    [MenuItem("Tools/Nightjar/Check Passageways")]
    static void CxCheck(){
        HpClean();var current=SceneManager.GetActiveScene().path;
        if(current!=IpScene&&current!=CxScene&&current!=WtScene&&current!=SfScene)throw new Exception("Open saved Imprint, Passageways Watch or Spatfall");
        var results=current==SfScene?SfOut:current==WtScene?WtOut:CxOut;
        var source=current==SfScene?SfOut:CxOut;
        Physics.SyncTransforms();
        string file=File.Exists(source+"/Test.tsv")?"Test":"Paths";
        var node=File.ReadAllLines(source+"/Stops.tsv").Skip(1).Select(l=>l.Split('\t')).ToDictionary(p=>p[0],p=>CxRead(p[1]));
        var faults=new List<string>{"a\tb\tm\tposition\tissue\tobject"};
        var report=new List<string>{"a\tb\tdistance\tsamples\tmisses\tcontacts\tbiggest_step\tend_error\tadjacent_treads"};
        int total=0;
        foreach(var line in File.ReadAllLines(source+"/"+file+".tsv").Skip(1)){
            var row=line.Split('\t');var points=row[2].Split(' ').Select(CxRead).ToList();
            points.Insert(0,node[row[0]]);points.Add(node[row[1]]);
            float h=points[0].y,dist=0,worst=0;int count=0,fail=0,touch=0,treads=0;
            void ErrorAt(Vector3 p,string what,string obj){
                faults.Add($"{row[0]}\t{row[1]}\t{dist:F3}\t{CxStr(p)}\t{what}\t{obj}");
            }
            for(int i=1;i<points.Count;i++){
                var a=points[i-1];var b=points[i];
                float d=Vector3.Distance(a,b);int n=Max(1,CeilToInt(d/.176f));
                for(int j=i==1?0:1;j<=n;j++){
                    var p=Vector3.Lerp(a,b,j/(float)n);if(j>0)dist+=d/n;count++;
                    var from=P(p.x,h+.314f,p.z);
                    if(!Physics.Raycast(from,-Y,out var hit,.661f,~0,QueryTriggerInteraction.Ignore)||hit.normal.y<.779f){
                        fail++;if(fail<=18)ErrorAt(p,"no floor",hit.collider?hit.collider.name:"-");
                        h=p.y;continue;
                    }
                    var q=hit.point;float step=Abs(h-q.y);worst=Max(step,worst);h=q.y;
                    if(step>.25f||Abs(h-p.y)>.55f){
                        fail++;if(fail<=18)ErrorAt(q,step>.25f?"step":"height",hit.collider.name);
                    }
                    if(Physics.CheckCapsule(q+Y*.364f,q+Y*1.624f,.216f,~0,QueryTriggerInteraction.Ignore)){
                        if(CxTread(q)){treads++;continue;}
                        touch++;
                        if(touch<=16)ErrorAt(q,"contact",string.Join("|",Physics.OverlapCapsule(q+Y*.364f,q+Y*1.624f,.216f,~0,QueryTriggerInteraction.Ignore).Select(c=>c.name)));
                    }
                }
            }
            total+=count;
            report.Add($"{row[0]}\t{row[1]}\t{dist:F3}\t{count}\t{fail}\t{touch}\t{worst:F3}\t{Abs(h-points.Last().y):F3}\t{treads}");
        }
        File.WriteAllLines(results+"/"+file+" results.tsv",report);
        File.WriteAllLines(results+"/"+file+" faults.tsv",faults);
        CxLog($"Checked {file} {total} samples, {faults.Count-1} recorded issues");
        if(results==CxOut&&File.Exists(CxOut+"/Look.tsv")){
            var photos=File.ReadAllLines(CxOut+"/Look.tsv").Skip(1).Select(line=>line.Split('\t')).ToArray();
            HazePhotos("Walk",CxOut,s=>{int i=0;foreach(var f in photos)s((++i).ToString("00")+" "+f[0],CxRead(f[1]),CxRead(f[2]),float.Parse(f[3]));},photos.Length);
        }
        CxLog("Finished checks");
    }
 }
}
