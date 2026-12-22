"""Force both sides of the actual district switch at fixed cameras on both boundaries."""
from pathlib import Path
import subprocess,sys
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('LoomEdges','LoomEdgesNew')
s=(o/'SillWalk.cs.txt').read_text(encoding='utf-8-sig').replace('Output/SillWalk','Output/'+tag)
s=s[:s.index(' var roster=new')] +r'''
 var roster22=new List<string>{"district\tid\tgroup\tlevel\tname\tmaterial\tmesh\tfaces\tvertices\tcenter\tsize"};
 var changes22=new List<string>{"district\tdirection\tboundary\trange\tchange\tcontrol\tnear_count\tpoint\tfov"};
 var records22=new List<string>{"district\tname\tmaterial\tinput\tdetail\tfaces\tactive\tcenter\tsize"};
 var owners22=new Dictionary<Renderer,(int id,int level)>();
 for(int i=0;i<members.Length;i++)for(int l=0;l<members[i].Length;l++)foreach(var raw in members[i][l].renderers)if(raw)owners22[Shown(raw)]=(i,l);
 var source22=pairs.ToDictionary(kv=>(Renderer)kv.Value,kv=>(Renderer)kv.Key);
 foreach(int index22 in new[]{237,238,239,314,315,316,317,318,319,320,321,325,499,500,501}){
  var q=live[index22];
  var horizon=q.r.GetComponent<MeshFilter>().sharedMesh;
  records22.Add(string.Join("\t",index22,horizon.name,q.r.sharedMaterial.name,q.p.Length,owners22.ContainsKey(q.r),horizon.GetIndexCount(0)/3,q.r.enabled,q.c,q.r.bounds.size));
  foreach(var item in q.p){
   Renderer actual=source22.TryGetValue(item,out var src22)?src22:item;
   var id22=owners22.TryGetValue(item,out var tuple22)?tuple22:(-1,-1);
   var model22=actual.GetComponent<MeshFilter>().sharedMesh;
   roster22.Add(string.Join("\t",index22,id22.Item1,id22.Item1>=0?pool[id22.Item1].name:"none",id22.Item2,actual.name,actual.sharedMaterial.name,model22.name,model22.GetIndexCount(0)/3,model22.vertexCount,actual.bounds.center,actual.bounds.size));
  }
  for(int d=0;d<8;d++)for(int side=0;side<2;side++){
   float cut=Mathf.Sqrt(side==0?enterSquared[index22]:leaveSquared[index22]);
   var offset=Quaternion.Euler(new[]{-1f,-3f,1f,-5f,-27f,-39f,-11f,-21f}[d],new[]{14,-84,163,48,101,215,305,192}[d],0)*Vector3.forward;
   host.transform.position=q.c+cut*offset;host.transform.LookAt(q.c);
   cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=new[]{90f,80f,104f,90f,112f,78f,102f,96f}[d];
   var key22="Q"+index22+"D"+d+"S"+side;
   ready=false;set(host.transform.position,key22);
   var backup22=q.p.Select(r=>r.forceRenderingOff).ToArray();bool en=q.r.enabled;
   try{
    q.r.enabled=false;foreach(var r in q.p)r.forceRenderingOff=false;
    var levels22=Compute(host.transform.position);
    int count22=q.p.Count(r=>!owners22.TryGetValue(r,out var slot)||levels22[slot.id]==slot.level);
    var a=Snap();
    q.r.enabled=true;foreach(var r in q.p)r.forceRenderingOff=true;
    var b=Snap();
    q.r.enabled=false;foreach(var r in q.p)r.forceRenderingOff=false;
    var c=Snap();int jump22=Diff(a,b);
    changes22.Add(string.Join("\t",index22,d,side,cut,jump22,Diff(a,c),count22,host.transform.position,cam.fieldOfView));
    if(d==0||d==5||jump22>650){Save(a,key22+"a");Save(b,key22+"b");}
   }finally{q.r.enabled=en;for(int j=0;j<q.p.Length;j++)q.p[j].forceRenderingOff=backup22[j];}
  }
 }
 System.IO.File.WriteAllLines(outdir+"Changes.tsv",changes22);
 System.IO.File.WriteAllLines(outdir+"RosterDetails.tsv",roster22);
 System.IO.File.WriteAllLines(outdir+"Districts.tsv",records22);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/(tag+'.cs.txt')).write_text(s,encoding='utf8')
