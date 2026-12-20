"""Diagnostic only. Use the same full course setup and the fog package's temporary camera buffers."""
from pathlib import Path
import statistics as stats, csv, sys, collections
T=Path('Tools/ThirdVisit')
O=T/'Output'
tag=sys.argv[1]
assert tag in ('Fathom','FathomCheck')
E=T/'Evidence'/tag
E.mkdir(exist_ok=True)
if 'prepare' in sys.argv:
 s=(O/'CrossingD.cs.txt').read_text(encoding='utf-8-sig')
 a=s.index('results.Clear();')
 b=s.index('  var heading=',s.index('var seq=new[]{"Pier"'))
 c=s.index('  if(at==seq.Length-1)',b)
 d=s.index(' }finally{scope?.Dispose();',c)
 body=(T/'Fathom.cs.txt').read_text(encoding='utf-8-sig')
 if tag=='FathomCheck':
  body=body.replace('"Pier","ReverseCrest"','"Arc","Backwash","Water_Backwash"')
 timing=s[b:c].replace('key,tick','key,nFog,tick').replace('cam.Render();','Frame();')
 s=s[:a]+body.replace('$TIMING',timing)+s[d:]
 (O/(tag+'.cs.txt')).write_text(s.replace('Tools/Visit/Output/bench/Output/CrossingD','Tools/ThirdVisit/Evidence/'+tag))
 sys.exit()

def rows(f):
 return list(csv.reader((E/f).open(),delimiter='\t'))
data=collections.defaultdict(list)
for k,*r in rows('Intervals.tsv'):
 data[k].append(float(r[-1]))
assert len(data)==(40 if tag=="Fathom" else 60) and all(len(v)==114 for v in data.values())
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
 w.writerow(['Site','Mode','Round','FogDraws','Before','After','Trial','MeanSaved','MedianSaved','Max'])
 for (site,variant),vs in sorted(out.items()):
  assert len(vs)==4
  print(site,variant,vs[0][0],*[round(stats.median(r[i] for r in vs),3) for i in (4,5)])
  for run,r in enumerate(vs):w.writerow([site,variant,run,*r])


