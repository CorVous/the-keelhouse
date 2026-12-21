"""Keep the original curve challenge. Independently check bridge stations against the saved mesh."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
o=T/'Output'
mode=sys.argv[1]
assert mode in ('Pilot','Other','Bridge','Rest')
txt=(T/'Footfall.cs.txt').read_text()
if mode in ('Pilot','Other'):
    (o/'Footfall.cs.txt').write_text(txt.replace('$FLAG',str(mode=='Pilot').lower()))
    sys.exit()
ref=(T/'BowFamily.cs.txt').read_text()
views=ref[ref.index('var rows='):ref.index('Vector3 P(')].replace('var report=new List<string>();','')
finish=ref[ref.index(' cam.targetTexture=null;'):ref.index('return new{sc.isDirty')]
block=r'''
string outdir="Tools/ThirdVisit/Output/Footfall/";System.IO.Directory.CreateDirectory(outdir);
$VIEWS
try{
var instances=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshFilter>(true)).Where(f=>f.sharedMesh&&f.GetComponent<MeshRenderer>()).ToArray();
var record=new List<string>{"Name\tObject\tStations\tUnmatched\tMaxAxisDrift\tWorstOldPoint\tNearestNewPoint"};
var here=new Dictionary<string,(int,string,int,int)>{
 {"Orchard",(5,"From the nursery",1,1)},{"Seed",(4,"Seed tunnel",1,1)},{"Tow",(7,"Along the nacre",2,1)},{"Flying",(1,"Between the shells",1,1)},{"HighRoad",(0,"East descent",1,0)}};
foreach(string key in runs.Keys.ToList()){
 if(!here.ContainsKey(key)||((key=="Orchard")!=$PILOT)){runs.Remove(key);continue;}
 var (id,label,left,right)=here[key];
 var f=instances.Single(g=>g.name=="Slings "+label);
 var vertices=f.sharedMesh.vertices.Select(v=>f.transform.TransformPoint(v)).ToArray();
 var edges=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Footfall/"+id+".tsv").Select(line=>line.Split('\t').Select(float.Parse).ToArray()).Select(v=>P(v[2],v[3],v[4])).ToArray();
 int absent=edges.Count(p=>!vertices.Any(v=>(v-p).sqrMagnitude<.000004f));
 var before=runs[key];
 var points=Enumerable.Range(0,edges.Length/2).Select(j=>(edges[j]+edges[j+edges.Length/2])*.5f).ToArray();
 var path=before.Take(left).Concat(points).Concat(before.Skip(before.Length-right)).ToArray();
 runs[key]=path;
 float drift=0;Vector3 from=Vector3.zero,to=Vector3.zero;
 foreach(var v in before){
  float closest=float.PositiveInfinity;var target=v;
  for(int i=1;i<path.Length;i++){
   var delta=path[i]-path[i-1];
   var near=path[i-1]+Vector3.Project(v-path[i-1],delta);
   near=Vector3.Lerp(path[i-1],path[i],Vector3.Dot(near-path[i-1],delta)/Mathf.Max(1e-7f,delta.sqrMagnitude));
   if((near-v).magnitude<closest){closest=(near-v).magnitude;target=near;}
  }
  if(closest>drift){drift=closest;from=v;to=target;}
 }
 record.Add(string.Join("\t",key,f.name,points.Length,absent,drift,from.ToString("F3"),to.ToString("F3")));
}
System.IO.File.WriteAllLines(outdir+"$MODEGeom.tsv",record);
if($PILOT){
 Shot("North",P(631.28f,105.14f,-937.11f),P(632,104.66f,-932),79);
 Shot("South",P(633.1f,106.12f,-929.3f),P(631.8f,104.5f,-935.2f),78);
 Shot("Lip",P(632,111.5f,-935),P(632,104,-934.8f),67);
}else{
 Shot("Tow",P(431.15f,166.6f,-1445.7f),P(431.23f,164,-1438),76);
 Shot("Seed",P(632.6f,105.56f,-966),P(632,104,-971),77);
 Shot("Flying",P(621,116.04f,-1066),P(620.5f,114,-1073),74);
 Shot("East",P(644,114.01f,-832),P(650,111.6f,-832),78);
}
System.IO.File.WriteAllLines(outdir+"$MODEViews.tsv",rows);
'''.replace('$VIEWS',views)
txt=txt.replace('var report=',block+'\nvar report=').replace('bool pilot=$FLAG;','').replace('if(pilot!=(run.Key=="WestBed"||run.Key=="Lower"))continue;','').replace('(pilot?"Pilot":"Other")','"$MODE"')
txt+='\n}finally{\n'+finish
(o/'Footfall.cs.txt').write_text(txt.replace('$MODE',mode).replace('$PILOT',str(mode=='Bridge').lower()))

