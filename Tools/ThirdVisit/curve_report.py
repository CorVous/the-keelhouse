"""Summarize two development views. No scene or production files are written."""
from pathlib import Path
import csv, re, shutil
from statistics import mean, median
from collections import Counter, defaultdict
t=Path(__file__).resolve().parent
o=t/'Output'
import sys
name=sys.argv[1] if len(sys.argv)>1 else 'CurveTrial'
assert name.isalnum()
e=t/'Evidence'/name
e.mkdir(exist_ok=True)
def rows(p):
 with p.open(encoding='utf-8-sig') as f:yield from csv.DictReader(f,delimiter='\t')
def keep(p):
 shutil.copyfile(p,e/p.name)
for name in (name,):
 p=o/(name+'.txt')
 msg=p.read_text(encoding='utf-8-sig')
 assert all(x in msg for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'))
 assert 'results = 4224' in msg
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
 keep(p)
d=o/name
sites=['Pier','Bank']
modes=['Control','Copy','Fine','Soft','Half','One','Two','Repeat']
data=list(rows(d/'Detail.tsv'))
keep(d/'Detail.tsv')
for site in sites:
 items=[x for x in data if x['site']==site]
 assert len(items)>100
 assert len(set(x['id'] for x in items))==len(items)
 for x in items:
  a=[int(x[k]) for k in modes[2:-1]]
  assert a==sorted(a) and 0<=a[0] and a[-1]<int(x['faces']) and all(k%2==0 for k in a)
 print(site,len(items),[sum(int(x[k]) for x in items) for k in ('vertices','locked','faces','Two')])
times=defaultdict(dict)
for line in (d/'Times.tsv').read_text(encoding='utf-8-sig').splitlines():
 site,mode,p,i,cpu,delta=line.split('\t')
 key=(site,mode,int(p))
 assert int(i) not in times[key]
 times[key][int(i)]=float(delta)
frames=list(rows(d/'Frames.tsv'))
counts=list(rows(d/'Counts.tsv'))
assert len(times)==96 and len(frames)==80 and len(counts)==16
for p in ['Frames.tsv','Counts.tsv','Times.tsv']:keep(d/p)
with (e/'Results.tsv').open('w',newline='',encoding='utf8') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('site mode removed worstOver2 worstOver8 worstOver32 maxChannel meanAllMs medianInteriorMs medianRoundGainVsCopyMs'.split())
 for site in sites:
  def turns(mode):
   r=[times[(site,mode,j)] for j in range(6)]
   assert all(set(x)==set(range(44)) for x in r)
   return [[x[i] for i in range(44)] for x in r]
  ref=turns('Copy')
  for mode in modes:
   a=[x for x in frames if x['site']==site and x['mode']==mode]
   assert {float(x['angle']) for x in a}=={0,-11,11,-4.5,7.5}
   c,=[x for x in counts if x['site']==site and x['mode']==mode]
   assert int(c['faces'])==sum(int(x.get(mode,0)) for x in data if x['site']==site)
   if mode in ('Control','Copy','Repeat'):assert all(int(x['over8'])==0 for x in a)
   v=turns(mode)
   row=[site,mode,c['faces'],*[max(int(x[k]) for x in a) for k in ['over2','over8','over32','peak']],*[round(x,4) for x in (mean(sum(v,[])),median(sum([r[3:-2] for r in v],[])),median(median(b[3:-2])-median(z[3:-2]) for b,z in zip(ref,v)))]]
   w.writerow(row)
   print(*row)
   if mode in ('Control','Half','One','Two'):keep(d/(site+mode+'.jpg'))
