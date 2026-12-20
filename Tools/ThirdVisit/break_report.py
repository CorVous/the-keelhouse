"""Compare the exact two camera edges of each second distance level with matched controls."""
from lintel_report import read,save,t
from pathlib import Path
import csv,collections,statistics as st,sys,shutil
o=t/'Output'
e=t/'Evidence'/'Breakwater'
def table(src):
 return list(csv.DictReader(src.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def verify(key,frames,tables,extra=None):
 p=o/key
 msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(v in msg for v in ['same = True','isDirty = False','restored = True','Count = 1370',f'built = {frames},']+([extra] if extra else [])),msg
 assert sorted(read(p/'Roster.tsv'))==sorted(read(e/'Roster.tsv'))
 q=e/key
 q.mkdir(exist_ok=True,parents=True)
 shutil.copyfile(p.with_suffix('.txt'),q/'Run.txt')
 for k in [*tables,'Roster']:shutil.copyfile(p/(k+'.tsv'),q/(k+'.tsv'))
 return q
def samples(tag,n):
 q=verify('Break'+tag,n*4,['Inventory','Results'])
 rows=table(q/'Results.tsv')
 inventory=table(q/'Inventory.tsv')
 assert len(inventory)==533 and len(rows)==n and all(int(x['control'])==0 for x in rows)
 assert inventory==table(e/'BreakPilot'/'Inventory.tsv')
 assert len({(r['district'],r['direction'],r['distance'],r.get('step')) for r in rows})==n
 return inventory,rows
def figures(tag,i,j,distance):
 name=f'Q{i}D{j}R{distance}'
 if tag=='BreakCheck':name='G60'+name
 for letter in 'ab':
  f=name+letter+'.jpg'
  shutil.copyfile(o/tag/f,e/tag/f)
_,pilot=samples('Pilot',48)
stock,span=samples('Span',360)
_,study=samples('Study',120)
_,trial=samples('Check',360)
eligible={int(x['district']):x for x in stock if x['valid']=='True' and int(x['faces'])>=10000 and int(x['faces'])>=2*int(x['simple'])}
assert len(eligible)==18 and set(int(x['district']) for x in pilot)=={316,319}
assert all(float(r['step'])==.6 for r in trial)
assert len(study)==sum(int(r['district']) in (316,319) for r in study)
repeats=[['district','direction','distance','original1','original2','change1','change2','max_pixel_count_delta']]
for q in [316,319]:
 part=[x for x in study if int(x['district'])==q]
 assert {float(x['step']) for x in part}=={.35,.6,1}
 for row in part:
  if float(row['step'])!=.6:continue
  y,=[r for r in trial if all(r[j]==row[j] for j in ('district','direction','distance','fov','faces','vertices','step'))]
  repeats.append([q,row['direction'],row['distance'],row['original'],y['original'],row['change'],y['change'],max(abs(int(y[k])-int(row[k])) for k in ('original','candidate','change','lost','added'))])
save(e/'Repeatability.tsv',repeats)
print('Repeat measurements',len(repeats)-1,'max delta',max(r[-1] for r in repeats[1:]))
header=['district','group','full_triangles','old_triangles','new_triangles','original_pixels','coarse_change','new_change','coarse_lost','new_lost','coarse_peak','new_peak','coarse_flags','new_flags','worse_pairs']
out=[header]
paired=[['district','direction','range','angle','original','coarse_change','new_change','delta','coarse_lost','new_lost','coarse_added','new_added','coarse_run_original','difference_in_baseline']]
for i,g in sorted(eligible.items()):
 x,y=[[r for r in z if int(r['district'])==i] for z in (span,trial)]
 assert len(x)==len(y)==20 and len({r['faces'] for r in y})==1
 for a,b in zip(x,y):
  assert all(a[k]==b[k] for k in ('district','direction','distance','fov')), (a,b)
  paired.append([i,a['direction'],a['distance'],a['fov'],int(b['original']),int(a['change']),int(b['change']),int(b['change'])-int(a['change']),int(a['lost']),int(b['lost']),int(a['added']),int(b['added']),int(a['original']),int(b['original'])-int(a['original'])])
 rows=paired[-20:]
 out.append([i,'study' if i in (316,319) else 'other',int(g['faces']),int(g['simple']),int(y[0]['faces']),*[sum(r[n] for r in rows) for n in [4,5,6,8,9]],*[max(r[n] for r in rows) for n in [5,6]],*[sum(r[n]>120 for r in rows) for n in [5,6]],sum(r[7]>0 for r in rows)])
save(e/'Family.tsv',out)
save(e/'Matched.tsv',paired)
print('Between-run max baseline difference',max(abs(r[-1]) for r in paired[1:]))
for group in ['study','other','all']:
 lines=[r for r in out[1:] if r[1]==group or group=='all']
 print(group,len(lines),*[sum(r[n] for r in lines) if n not in [10,11] else max(r[n] for r in lines) for n in range(2,len(header))])
print('Worst',sorted(paired[1:],key=lambda r:-r[6])[:4])
print('Worse than older',sorted(paired[1:],key=lambda r:-r[7])[:3])
for r in sorted(paired[1:],key=lambda r:-r[6])[:6]:
 for k in ['BreakSpan','BreakCheck']:
  if (o/k/(('G60' if k=='BreakCheck' else '')+f'Q{r[0]}D{r[1]}R{r[2]}a.jpg')).exists():figures(k,*r[:3])
for i,j,d in [(316,4,640),(319,3,900)]:figures('BreakPilot',i,j,d)
if 'frames' in sys.argv:sys.exit()
q=verify('BreakTurns',18*4*4*42+18*4*4*3+18*(5+4),['Inventory','Frames','Intervals'],'results = 12096')
models=table(q/'Inventory.tsv')
assert {int(r['district']):int(r['candidate']) for r in models}=={r[0]:r[4] for r in out[1:]}
frames=table(q/'Frames.tsv')
assert len(frames)==72
base={r['view'] for r in table(t/'Evidence'/'Lintel'/'Baseline.tsv') if float(r['lintel'])>=5}
assert {r['site'] for r in frames}==base and len(base)==18
runs=collections.defaultdict(list)
for site,mode,k,i,submit,gap in read(q/'Intervals.tsv'):
 x=runs[site,mode,int(k)]
 assert len(x)==int(i)
 x.append(float(gap))
assert len(runs)==18*4*4 and all(len(x)==42 for x in runs.values())
med={k:st.median(v[3:]) for k,v in runs.items()}
summary=[['view','sample','trial','candidates','control_ms','trial_ms','paired_gain_ms','wins','inclusive_trial_mean','changed60','changed24','peak_rgb']]
for r in frames:
 v=r['site'];m=r['mode']
 if m=='Repeat':assert r['pdiff60']=='0',r
 control=[.5*(med[v,'Original',i]+med[v,'Repeat',i]) for i in range(4)]
 turns=[med[v,m,i] for i in range(4)]
 deltas=[a-b for a,b in zip(control,turns)]
 summary.append([v,'pilot' if v in ('Pier','Right','ReverseCrest','Arc','LineSound','Rain') else 'reserved',m,int(r['count']),round(st.median(control),5),round(st.median(turns),5),round(st.median(deltas),5),sum(x>0 for x in deltas),round(st.mean(vv for i in range(4) for vv in runs[v,m,i]),5),int(r['pdiff60']),int(r['pdiff24']),int(r['max'])])
save(e/'SlowViews.tsv',summary)
for part in ['pilot','reserved','all']:
 for arm in ['Coarse','Tapered','Repeat']:
  rows=[r for r in summary[1:] if r[2]==arm and (part=='all' or r[1]==part)]
  print(part,arm,len(rows),round(st.median(r[6] for r in rows),5),sum(r[7] for r in rows),sum(r[9] for r in rows),max(r[9] for r in rows))
for row in sorted([r for r in summary[1:] if r[2]=='Tapered'],key=lambda r:-r[9])[:3]:
 for name in ['Original','Coarse','Tapered']:
  path=row[0]+name+'.jpg'
  shutil.copyfile(o/'BreakTurns'/path,q/path)

trace=verify('BreakTrace',99,['Trace','Controls'])
scores=table(trace/'Controls.tsv')
assert sum(int(s['candidates']) for s in scores)==95 and all(s['control']=='0' for s in scores)
rows=table(trace/'Trace.tsv')
assert len(rows)==95
for s in scores:
 k=s['view']
 local=sorted([r for r in rows if r['view']==k],key=lambda r:-int(r['local_delta']))
 assert local[0]['name']=='18 Sling pool'
 print(k,local[0]['local_delta'],local[0]['plane'])
 for part in ['Before']+['Omit'+v['ordinal'] for v in local if int(v['local_delta'])>8]:
  name=k+part+'.jpg'
  shutil.copyfile(o/'BreakTrace'/name,trace/name)
