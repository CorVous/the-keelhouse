"""Review the blind shell runs and paired frame times. Start from the ThirdVisit evidence."""
import csv,statistics as st
from pathlib import Path
root=Path(__file__).resolve().parent/'Evidence'/'Lace'
def rows(p,header=True):
 with p.open(encoding='utf-8-sig') as f:return list((csv.DictReader if header else csv.reader)(f,delimiter='\t'))
def save(name,data):
 with (root/name).open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
def timing():
 d=root/'Timing'
 data=rows(d/'Probe.tsv',False)
 by={}
 for site,mode,run,frame,cpu,interval in data:
  by.setdefault(site,{}).setdefault(mode,{}).setdefault(int(run),[]).append(float(interval))
 summary=[['site','current','beforeRail','complete','rangeOnly','controlRepeat','railDelta','shellDelta','controlDrift','candidateRoundsAtLeast5']]
 assert len(by)==11 and len(data)==11*5*6*36
 for site,block in by.items():
  times=[]
  for mode in ('Normal','Before','Fit','Move','Full'):
   series=block[mode]
   assert len(series)==6 and all(len(x)==36 for x in series.values())
   times.append([st.mean(series[i]) for i in range(6)])
  ctrl,pre,full,lite,repeat=times
  mid=[(a+b)*.5 for a,b in zip(ctrl,repeat)]
  delta=lambda a,b:st.median([x-y for x,y in zip(a,b)])
  measures=[st.median(a) for a in times]+[delta(mid,pre),delta(full,mid),delta(repeat,ctrl)]
  summary.append([site,*[round(a,4) for a in measures],sum(x>=5 for x in full)])
 save('Timing.tsv',summary)
def views():
 stages={'Pilot':[1663],'Trial':[1663],'Reserve':[1662,1665,2735],'Check':[1664,2734],'All':[1662,1663,1664,1665,1666,2734,2735],'Final':[1662,1663,1664,1665,1666,2734,2735]}
 out=[['stage','mode','group','views','total','peak','over120','lost','added','invisibleBoth']]
 for stage,groups in stages.items():
  d=root/stage
  if not d.is_dir():continue
  obs=rows(d/'Views.tsv')
  assert all(int(v['repeat'])==0 for v in obs)
  assert set(int(v['group']) for v in obs)==set(groups)
  assert len(obs)==len(set((v['group'],v['view']) for v in obs))
  modes=[''] if stage in ('Pilot','Final') else ['Built','Authored','Moved','Fitted']
  for mode in modes:
   for group in groups:
    part=[v for v in obs if v['group']==str(group) and v['view'].startswith(mode+'C')]
    actual={(int(v['tier']),int(v['view'].split('V')[-1])) for v in part}
    required={(tier,angle) for tier in range(2 if group<2000 else 3) for angle in range(8 if stage=='Final' else 4)}
    assert required==actual,(stage,mode,group,actual)
    changes=[int(v['rgb']) for v in part]
    out.append([stage,mode or 'Installed',group,len(part),sum(changes),max(changes),sum(v>120 for v in changes),sum(int(v['lost']) for v in part),sum(int(v['added']) for v in part),sum(int(v['priorVisible'])==0 and int(v['nextVisible'])==0 for v in part)])
 save('Summary.tsv',out)
def installed():
 # Compare both LOD membership and the actual number of faces. A matching group name alone is insufficient.
 def roster(stage):
  models=rows(root/stage/'Models.tsv')
  return [(x['index'],x['level'],x['part'],int(x['triangles']),x['material'],x['center'],float(x['range'])) for x in models if stage=='Final' or x['group']=='Fitted']
 a=roster('All')
 b=roster('Final')
 assert len(a)==len(b)
 for x,y in zip(a,b):
  assert x[:-1]==y[:-1] and abs(x[-1]-y[-1])<.01,(x,y)
 assert len([x for x in b if x[1]=='0' and 'Lace valve ' in x[2]])==36
 assert len([x for x in b if x[1]=='1'])==12
 print('installed',len(b),'models and distances matched')
 changes=[['profile','steps','sumBefore','sumNow','peakBefore','peakNow','flagsBefore','flagsNow','new','cleared']]
 flags=[['profile','step','old','installed']]
 for name,count in [('Saved',425),('Return',425),('High',850)]:
  pre=root.parent/'Widen'/name
  post=root/'Final'/name
  for f in ('Eyes.tsv','Profile.tsv'):
   assert (pre/f).read_text().splitlines()==(post/f).read_text().splitlines()
  original=rows(pre/'Moves.tsv',False)
  installed=rows(post/'Moves.tsv',False)
  assert len(original)==len(installed)==count
  assert [x[0] for x in original]==[x[0] for x in installed]
  assert all(int(x[2])==0 for x in installed)
  before=[int(x[1]) for x in original]
  after=[int(x[1]) for x in installed]
  for x,y in zip(original,installed):
   if max(int(x[1]),int(y[1]))>120:flags.append([name,x[0],x[1],y[1]])
  changes.append([name,count,sum(before),sum(after),max(before),max(after),sum(x>120 for x in before),sum(y>120 for y in after),sum(x<=120<y for x,y in zip(before,after)),sum(y<=120<x for x,y in zip(before,after))])
 save('Walk.tsv',changes)
 save('Flags.tsv',flags)
 checks=[r for r in rows(root/'Final/Views.tsv') if r['view'].startswith('C')]
 for label,subset in [('repeat',[v for v in checks if int(v['view'][-1])<4]),('fresh',[v for v in checks if int(v['view'][-1])>=4])]:
  assert len(subset)==64
  print(label,'peak',max(int(v['rgb']) for v in subset),'flags',[(v['view'],v['rgb']) for v in subset if int(v['rgb'])>120],'occluded or low-contrast',sum(int(v['priorVisible'])==0 and int(v['nextVisible'])==0 for v in subset))
if __name__=='__main__':
 views()
 if (root/'Timing/Probe.tsv').exists():timing()
 if (root/'Final/Views.tsv').exists():installed()

