"""Check rendering controls and report the cost of groups with little visible coverage."""
from pathlib import Path
from statistics import median,mean
import csv,re,shutil
t=Path(__file__).resolve().parent
p=t/'Output'
d=p/'ApertureCost'
e=t/'Evidence/ApertureCost'
def keep(f):
 shutil.copyfile(f,e/f.name)
def table(name):
 f=d/(name+'.tsv')
 keep(f)
 with f.open(encoding='utf-8-sig') as src:return list(csv.DictReader(src,delimiter='\t'))
state=p/'ApertureCost.txt'
msg=state.read_text(encoding='utf-8-sig')
assert all(x in msg for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370','results = 4224'))
assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
keep(state)
sites=['Pier','West']
modes='Control None Few Thin Small Faint Large Repeat'.split()
observed=table('Read')
counts=table('Counts')
frames=table('Frames')
assert len(observed)==10 and len(counts)==16 and len(frames)==80
assert all(int(x['ids'])>25 and int(x['invalid'])==0 for x in observed)
keep(d/'Times.tsv')
times={}
for x in (d/'Times.tsv').read_text(encoding='utf-8-sig').splitlines():
 site,variant,run,i,submit,delta=x.split('\t')
 key=(site,variant,int(run),int(i))
 assert key not in times
 times[key]=float(delta)
assert len(times)==4224
with (e/'Results.tsv').open('w',newline='',encoding='utf8') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('site variant skipped faces max2 max8 max32 peak meanMs innerMs gainMs wins'.split())
 for site in sites:
  members=table(site)
  assert sum(int(x['sum']) for x in members)==sum(int(x['covered']) for x in observed if x['site']==site)
  print(site,len(members),sum(int(x['faces']) for x in members))
  curves={k:[[times[site,k,j,i] for i in range(44)] for j in range(6)] for k in modes}
  center={k:[median(turn[3:-2]) for turn in v] for k,v in curves.items()}
  controls=[mean(q) for q in zip(center['Control'],center['Repeat'])]
  for k in modes:
   group=[x for x in frames if x['site']==site and x['variant']==k]
   assert {float(x['angle']) for x in group}=={0,-9.5,-3,4,8}
   c,=[x for x in counts if x['site']==site and x['variant']==k]
   gain=[a-b for a,b in zip(controls,center[k])]
   worst=[max(int(x[h]) for x in group) for h in ['n2','n8','n32','peak']]
   report=[site,k,c['pieces'],c['faces'],*worst,round(mean(sum(curves[k],[])),4),round(median(center[k]),4),round(median(gain),4),sum(x>0 for x in gain)]
   print(*report);w.writerow(report)
   if k in ['Control','None','Large']:keep(d/(site+k+'.jpg'))
