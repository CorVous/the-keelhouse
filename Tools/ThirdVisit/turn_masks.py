"""Paired diagnostic only. Reserve Arc and both Backwash views for transfer."""
from pathlib import Path
import statistics as stats, csv, sys, collections
T=Path('Tools/ThirdVisit')
O=T/'Output'
tag=next((x for x in sys.argv if x in ('SoundingDetail','SoundingHull')), 'Sounding')
E=T/'Evidence'/tag
E.mkdir(exist_ok=True)
if 'prepare' in sys.argv:
 s=(O/'FootholdD.cs.txt').read_text(encoding='utf-8-sig')
 a=s.index('results.Clear();')
 b=s.index('  var heading=',s.index('var seq=new[]{"Pier"'))
 c=s.index('  if(at==seq.Length-1)',b)
 d=s.index(' }finally{scope?.Dispose();',c)
 variants,rule={
  'Sounding':(' var variants=new[]{"Sea","Mist","Remote","Middle","Local","Forest"};',r'''    if(variant=="Sea")return sea;
    if(variant=="Mist")return mist;
    if(variant=="Forest")return sh=="Nightjar/White Forest";
    return variant==band(x)&&!sea&&!mist;
'''),
  'SoundingDetail':(' var variants=new[]{"Sheltered","Resolve","Catchment","Works","Remainder","Distant"};',r'''    if(variant=="Sheltered")return sh=="Nightjar/Sheltered mist";
    if(variant=="Resolve")return sh.Contains("Froxel Resolve");
    if(sea||mist||band(x)!="Remote")return false;
    if(variant=="Distant")return x.bounds.SqrDistance(pos)>700*700;
    if(sh=="Nightjar/Catchment")return variant=="Catchment";
    if(sh=="Nightjar/Outer Works")return variant=="Works";
    return variant=="Remainder";
'''),
  'SoundingHull':(' var variants=new[]{"Clay","Rivets","Shell","District","Others","Open"};',r'''    if(sea||mist||band(x)!="Remote")return false;
    if(variant=="Open")return x.sharedMaterial&&x.sharedMaterial.renderQueue>2500;
    if(sh=="Nightjar/Keelhouse Clay")return variant=="Clay";
    if(sh=="Nightjar/Keelhouse Rivetwork")return variant=="Rivets";
    if(sh=="Nightjar/Shellworks"||sh=="Nightjar/Bank nacre"||sh=="Nightjar/White Forest")return variant=="Shell";
    if(sh=="Nightjar/Catchment"||sh=="Nightjar/Outer Works")return false;
    if(distantSet.Contains(x))return variant=="District";
    return variant=="Others";
'''),
 }[tag]
 s=s[:a]+r'''results.Clear();
 var candidates=renderers.Concat(root.GetComponentsInChildren<MeshRenderer>(true)).Distinct().ToArray();
 var ids=candidates.ToDictionary(x=>x,x=>x.sharedMaterial&&x.sharedMaterial.shader?x.sharedMaterial.shader.name:"");
 var seq=new[]{"Pier","ReverseCrest"};
'''+variants+r'''
 var times=new List<string>();
 var overview=new List<string>{"View\tBand\tShader\tRenderers\tTrianglesBeforeLOD"};
 for(int run=0;run<4;run++)for(int at=0;at<seq.Length;at++){
  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  var v=views.Single(x=>x[0]==seq[(at+run)%2]);
  aim(v,shot);ready=false;set(host.transform.position,v[0]);
  var pos=host.transform.position;
  var planes=GeometryUtility.CalculateFrustumPlanes(cam);
  var active=candidates.Where(x=>x.enabled&&x.gameObject.activeInHierarchy&&!x.forceRenderingOff).ToArray();
  string band(Renderer r){
   var ds=r.bounds.SqrDistance(pos);
   return ds>180*180?"Remote":ds>35*35?"Middle":"Local";
  }
  if(run==0){
   foreach(var g in active.Where(x=>GeometryUtility.TestPlanesAABB(planes,x.bounds)).GroupBy(x=>band(x)+"\t"+ids[x])){
    overview.Add(string.Join("\t",v[0],g.Key,g.Count(),g.Sum(x=>(long)x.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3)));
   }
   cam.Render();sync();
   pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply();
   System.IO.File.WriteAllBytes(outdir+v[0]+".jpg",pic.EncodeToJPG(92));
  }
  for(int slot=0;slot<=variants.Length*2;slot++){
   var variant=slot%2==0?"Normal":variants[((run%2==0?slot/2:variants.Length-1-slot/2)+run/2*3)%variants.Length];
   var key=string.Join("/",v[0],run,slot,variant);
   var off=active.Where(x=>{
    string sh=ids[x];
    bool sea=sh.StartsWith("Mochie/Water");
    bool mist=sh.Contains("mist")||sh.Contains("Fog")||sh.Contains("Mist");
'''+rule+r'''   }).ToArray();
   var originalRotation=host.transform.rotation;
   try{
    foreach(var r in off)r.forceRenderingOff=true;
''' +s[b:c].replace('key,tick','key,off.Length,tick')+r'''
   }finally{
    host.transform.rotation=originalRotation;
    foreach(var r in off)r.forceRenderingOff=false;
   }
  }
  System.IO.File.WriteAllLines(outdir+"Candidates.tsv",overview);
  System.IO.File.WriteAllLines(outdir+"Clocks.tsv",times);
  System.IO.File.WriteAllLines(outdir+"Intervals.tsv",results);
 }
 if(results.Count!=11856)return "Wrong count";
 }
''' +s[d:]
 if tag!='Sounding':
  s=s.replace(r'Shader\tRenderers',r'Shader\tMaterial\tRenderers')
  s=s.replace('+ids[x]))',r'+ids[x]+"\t"+x.sharedMaterial.name))')
 if tag=='SoundingHull':
  s=s.replace(' var candidates=', ' var distantSet=new HashSet<Renderer>(distant);\n var candidates=')
 (O/(tag+'.cs.txt')).write_text(s.replace('Tools/Visit/Output/bench/Output/FootholdD','Tools/ThirdVisit/Evidence/'+tag))
 sys.exit()
def rows(f):
 return list(csv.reader((E/f).open(),delimiter='\t'))
data=collections.defaultdict(list)
for k,*r in rows('Intervals.tsv'):
 data[k].append(float(r[-1]))
assert len(data)==104 and all(len(v)==114 for v in data.values())
out=collections.defaultdict(list)
for k,n,*_ in rows('Clocks.tsv'):
 site,run,i,variant=k.split('/')
 if variant=='Normal':continue
 pre,post=[data[f'{site}/{run}/{int(i)+d}/Normal'][3:] for d in (-1,1)]
 vs=data[k][3:]
 def delta(fun):return .5*(fun(pre)+fun(post))-fun(vs)
 out[site,variant].append((int(n),stats.mean(pre),stats.mean(post),stats.mean(vs),delta(stats.mean),delta(stats.median),max(pre+post+vs)))
with (E/'Pairs.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t')
 w.writerow(['Site','Mask','Round','MaskedBeforeLOD','Before','After','Masked','MeanSaved','MedianSaved','Max'])
 for (site,variant),vs in sorted(out.items()):
  assert len(vs)==4
  print(site,variant,vs[0][0],*[round(stats.median(r[i] for r in vs),3) for i in (4,5)])
  for run,r in enumerate(vs):w.writerow([site,variant,run,*r])

