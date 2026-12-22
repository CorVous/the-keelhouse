from pathlib import Path
from collections import defaultdict
import statistics as st, csv
t=Path(__file__).resolve().parent
b=t.parent/'Visit'/'Output'/'bench'/'Output'
e=t/'Evidence'/'Selvedge'
rows=[['Series','Turn','mean','median after warmup','max after warmup','count10','peak frame','peak submit','peak wait']]
for name in ['SelvedgeD','SelvedgeStress']:
 runs=defaultdict(list)
 for r in csv.reader((b/name/'NormalStress.tsv').open(),delimiter='\t'):
  runs[r[0]].append(list(map(float,r[1:])))
 assert len(runs)==48
 for key,a in runs.items():
  assert len(a)==114
  peak=max(a[1:112],key=lambda v:v[-1])
  draw=a[int(peak[3])]
  rows.append([name,key,sum(r[-1] for r in a)/114,st.median(r[-1] for r in a[1:112]),peak[-1],sum(r[-1]>=10 for r in a[1:112]),int(peak[0]),draw[2]-draw[1],peak[-1]-(draw[2]-draw[1])])
 pier=[r for r in rows if r[0]==name and r[1].startswith('Pier_')]
 print(name,'24 Pier turns, max, 10+ intervals, mean, medians >5',max(r[4] for r in pier),sum(r[5] for r in pier),st.mean(r[2] for r in pier),sum(r[3]>5 for r in pier))
 print(next(r for r in pier if r[1]=='Pier_1_4'))
with (e/'StressRepeat.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t').writerows(rows)

