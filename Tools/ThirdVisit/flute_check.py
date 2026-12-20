"""Measure matched positions. Never credit a self-comparison as a better model."""
from pathlib import Path
import csv, shutil
from collections import defaultdict
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Fluted'
def table(path):
 return list(csv.DictReader(path.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def write(key,data):
 with (e/(key+'.tsv')).open('w',newline='') as stream:
  csv.writer(stream,delimiter='\t',lineterminator='\n').writerows(data)
def proof(tag,files):
 src=o/('Flute'+tag)
 dst=e/tag
 dst.mkdir(exist_ok=True,parents=True)
 report=src.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(w in report for w in ['same = True','isDirty = False','restored = True']), report
 shutil.copy(src.with_suffix('.txt'),dst)
 for f in files:shutil.copy(src/f,dst)
def changes():
 proof('Saved',['Steps.tsv','Parts.tsv','615_0_0a.jpg','615_0_0b.jpg','2733_1_0a.jpg','2733_1_0b.jpg'])
 after=table(e/'Saved/Parts.tsv')
 ends={(r['id'],r['level']) for r in after if r['cut']=='Infinity'}
 for z in sorted({x['owner'] for x in after}):
  p=[x for x in after if x['owner']==z]
  print(z,p[0]['proxy'],p[0]['proxy_faces'],p[0]['proxy_cut'],[(x['id'],x['cut'],x['faces']) for x in p if x['level']!='0'][:7])
 base,new=[table(e/k/'Steps.tsv') for k in ['Stock','Saved']]
 assert len(base)==len(new)==336
 rows=[['id','switch','dir','split','validity','original','after','difference','control_before','control_after','position']]
 stats=defaultdict(list)
 for x,y in zip(base,new):
  assert [x[k] for k in list(x)[:8]]==[y[k] for k in list(y)[:8]]
  i,j,d=[int(x[k]) for k in ['id','level','dir']]
  split='pilot' if i in (615,2733,1104,3101) and d<2 or (i,j,d)==(615,0,2) else 'reserved'
  kind='removed cutoff' if (str(i),str(j)) in ends else 'model'
  if x['proxy']=='True' or y['proxy']=='True':kind='hidden'
  if i>=3101 or i in (777,778,779):kind='comparison group'
  a,b=[int(z['changed']) for z in [x,y]]
  rows.append([i,j,d,split,kind,a,b,b-a,x['control'],y['control'],x['eye']])
  family='beds' if i<5 else 'fans' if i in (2732,2733) else str(i)
  stats[kind,split,family if kind=='model' else 'all'].append((a,b,b-a,i,j,d))
 write('Comparison',rows)
 print('max repeat',max(int(x['control']) for x in base+new))
 for key,values in sorted(stats.items()):
  print(*key,len(values),sum(v[0] for v in values),sum(v[1] for v in values),'up',sum(v[2]>0 for v in values),'worst',max(values,key=lambda v:v[2]))
def edge():
 proof('Edge',['Trips.tsv'])
 rows=table(e/'Edge/Trips.tsv')
 assert len(rows)==216 and all(int(r['residual'])==0 for r in rows)
 summary=[['subject','signal_cases','visible_pixels','local_loss','proxy_loss','switch_pixels','whole_pixels','peak_switch','peak_whole']]
 for subject in sorted({r['code'] for r in rows}):
  case=[r for r in rows if r['code']==subject]
  assert len(case)==24
  summary.append([subject,sum(int(r['visible'])>0 for r in case)]+[sum(int(r[k]) for r in case) for k in ('visible','local_loss','proxy_loss','travel_pop','all_pop')]+[max(int(r[k]) for r in case) for k in ('travel_pop','all_pop')])
  print(*summary[-1])
 write('Transitions',summary)
 print('worst',max(rows,key=lambda r:int(r['all_pop'])))
if __name__=='__main__':
 import sys
 if 'edge' in sys.argv:edge()
 else:changes()

