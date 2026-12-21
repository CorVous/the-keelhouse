"""Summarize two development views. No scene or production files are written."""
from pathlib import Path
import csv, re, shutil
from statistics import mean, median
from collections import Counter, defaultdict
t=Path(__file__).resolve().parent
o=t/'Output'
import sys
name=sys.argv[1] if len(sys.argv)>1 else 'Smelter'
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
modes=['Control','Compile','Bronze','Quay','Clay','All','Simple','Repeat']
data=list(rows(d/'Detail.tsv'))
keep(d/'Detail.tsv')
keep(d/'Programs.txt')
for site in sites:
 items=[x for x in data if x['site']==site]
 assert len(items)>10
 print(site,len(items),Counter(x['material'] for x in items).most_common(6))
times=defaultdict(dict)
for line in (d/'Times.tsv').read_text(encoding='utf-8-sig').splitlines():
 site,mode,p,i,cpu,delta=line.split('\t')
 key=(site,mode,int(p))
 assert int(i) not in times[key]
 times[key][int(i)]=float(delta)
frames=list(rows(d/'Frames.tsv'))

assert len(times)==96 and len(frames)==80
for p in ['Frames.tsv','Times.tsv']:keep(d/p)
with (e/'Results.tsv').open('w',newline='',encoding='utf8') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('site mode worstOver2 worstOver8 worstOver32 maxChannel meanAllMs medianInteriorMs medianRoundGainVsCompileMs'.split())
 for site in sites:
  def turns(mode):
   r=[times[(site,mode,j)] for j in range(6)]
   assert all(set(x)==set(range(44)) for x in r)
   return [[x[i] for i in range(44)] for x in r]
  ref=turns('Compile')
  for mode in modes:
   a=[x for x in frames if x['site']==site and x['mode']==mode]
   assert {float(x['angle']) for x in a}=={0,-11,11,-4.5,7.5}
   if mode in ('Control','Compile','Repeat'):assert all(int(x['over8'])==0 for x in a)
   v=turns(mode)
   row=[site,mode,*[max(int(x[k]) for x in a) for k in ['over2','over8','over32','peak']],*[round(x,4) for x in (mean(sum(v,[])),median(sum([r[3:-2] for r in v],[])),median(median(b[3:-2])-median(z[3:-2]) for b,z in zip(ref,v)))]]
   w.writerow(row)
   print(*row)
   if mode in ('Control','Compile','All','Simple'):keep(d/(site+mode+'.jpg'))
