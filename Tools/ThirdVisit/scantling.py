"""Paired diagnostic only. Reserve Arc and both Backwash views for transfer."""
from pathlib import Path
import statistics as stats, csv, sys, collections
T=Path('Tools/ThirdVisit')
O=T/'Output'
tag='Broadside' if 'Broadside' in sys.argv else 'Scantling'
E=T/'Evidence'/tag
E.mkdir(exist_ok=True)
if 'prepare' in sys.argv:
 s=(O/'FootholdD.cs.txt').read_text(encoding='utf-8-sig')
 a=s.index('results.Clear();')
 b=s.index('  var heading=',s.index('var seq=new[]{"Pier"'))
 c=s.index('  if(at==seq.Length-1)',b)
 d=s.index(' }finally{scope?.Dispose();',c)
 hull=Path('Assets/Editor/Nightjar/KeelBays.cs').read_text(encoding='utf-8-sig')
 method=hull[hull.index('List<Mesh> Section(Mesh m)'):hull.rindex('return result;')+14]+'\n }'
 method=method.replace('Section(Mesh m)','Narrow(Mesh m, int Limit)').replace(' MeshUpdateFlags.', ' UnityEngine.Rendering.MeshUpdateFlags.')
 setup=s[s.index('  var go=new GameObject(r.name)',s.index('var inputs=')):s.index('  splits.AddRange')]
 extra=method+r'''
 var banks=new Dictionary<string,List<MeshRenderer>>{{"Normal",splits}};
 foreach(var limit in new[]{2800,1000}){
  var tiles=new List<MeshRenderer>();
  foreach(var r in sources){
   var m=r.GetComponent<MeshFilter>().sharedMesh;
   var parts=Narrow(m,limit);
   foreach(var part in parts)meshes.Add(part);
   if(parts.Count==0||parts.Sum(p=>(int)p.GetIndexCount(0))!=m.GetIndexCount(0))throw new Exception("Changed faces "+m.name);
 '''+setup+r'''
   tiles.AddRange(go.GetComponentsInChildren<MeshRenderer>());
  }
  banks.Add(limit.ToString(),tiles);
  foreach(var t in tiles)t.enabled=false;
 }
'''
 s=s[:a]+r'''results.Clear();
 var seq=new[]{"Pier","ReverseCrest"};
 var variants=new[]{"2800","1000"};
 var times=new List<string>();
 var overview=new List<string>{"View\tMode\tParts\tVertices\tVisibleParts\tVisibleTriangles\tAbove8\tPeak"};
 for(int run=0;run<4;run++)for(int at=0;at<seq.Length;at++){
  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  var v=views.Single(x=>x[0]==seq[(at+run)%2]);
  aim(v,shot);ready=false;set(host.transform.position,v[0]);
  var pos=host.transform.position;
  var planes=GeometryUtility.CalculateFrustumPlanes(cam);
  Color32[] pixelsNormal=null;
  for(int slot=0;slot<=variants.Length*2;slot++){
   var variant=slot%2==0?"Normal":variants[((run%2==0?slot/2:variants.Length-1-slot/2))%variants.Length];
   var key=string.Join("/",v[0],run,slot,variant);
   var bank=banks[variant];
   var originalRotation=host.transform.rotation;
   try{
    if(variant!="Normal"){
     foreach(var r in splits)r.enabled=false;
     foreach(var r in bank)r.enabled=true;
    }
    if(run==0){
     cam.Render();sync();pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply();
     var raw=pic.GetPixels32();
     if(pixelsNormal==null)pixelsNormal=raw;
     int above=0,peak=0;
     for(int ix=0;ix<raw.Length;ix++){
      var A=raw[ix];var B=pixelsNormal[ix];int diff=Math.Max(Math.Abs(A.r-B.r),Math.Max(Math.Abs(A.g-B.g),Math.Abs(A.b-B.b)));
      if(diff>8)above++;
      peak=Math.Max(peak,diff);
     }
     var inside=bank.Where(x=>GeometryUtility.TestPlanesAABB(planes,x.bounds)).ToList();
     overview.Add(string.Join("\t",v[0],variant,bank.Count,bank.Sum(x=>x.GetComponent<MeshFilter>().sharedMesh.vertexCount),inside.Count,inside.Sum(x=>x.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)/3),above,peak));
     if(variant!="Normal"||slot==0)System.IO.File.WriteAllBytes(outdir+v[0]+variant+".jpg",pic.EncodeToJPG(92));
    }
''' +s[b:c].replace('key,tick','key,bank.Count,tick')+r'''
   }finally{
    host.transform.rotation=originalRotation;
    if(variant!="Normal"){
     foreach(var r in bank)r.enabled=false;
     foreach(var r in splits)r.enabled=true;
    }
   }
  }
  System.IO.File.WriteAllLines(outdir+"Candidates.tsv",overview);
  System.IO.File.WriteAllLines(outdir+"Clocks.tsv",times);
  System.IO.File.WriteAllLines(outdir+"Intervals.tsv",results);
 }
 if(results.Count!=4560)return "Wrong count";
 }
''' +s[d:]
 s=s.replace("if(sources.Count!=42",extra+"\n if(sources.Count!=42")
 if tag=='Broadside':
  s=s.replace('new[]{2800,1000}','new[]{13000,26000}').replace('"2800","1000"','"13000","26000"')
  s=s.replace('   var parts=Narrow(m,limit);\n   foreach(var part in parts)meshes.Add(part);',
   '   var parts=Narrow(m,limit);\n   if(parts.Count==0)parts.Add(m);\n   foreach(var part in parts)if(part!=m)meshes.Add(part);')
 (O/(tag+'.cs.txt')).write_text(s.replace('Tools/Visit/Output/bench/Output/FootholdD','Tools/ThirdVisit/Evidence/'+tag))
 sys.exit()
def rows(f):
 return list(csv.reader((E/f).open(),delimiter='\t'))
data=collections.defaultdict(list)
for k,*r in rows('Intervals.tsv'):
 data[k].append(float(r[-1]))
assert len(data)==40 and all(len(v)==114 for v in data.values())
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
 w.writerow(['Site','Limit','Round','Parts','Before','After','Trial','MeanSaved','MedianSaved','Max'])
 for (site,variant),vs in sorted(out.items()):
  assert len(vs)==4
  print(site,variant,vs[0][0],*[round(stats.median(r[i] for r in vs),3) for i in (4,5)])
  for run,r in enumerate(vs):w.writerow([site,variant,run,*r])

