"""Paired timings, including all raw intervals. Positive gain means faster."""
from pathlib import Path
from statistics import median,mean
from collections import defaultdict
import sys,csv,shutil
t=Path(__file__).resolve().parent
for tag in sys.argv[1:]:
 p=t/'Output'/tag
 d=t/'Evidence'/'Bollard'/tag
 d.mkdir(parents=True,exist_ok=True)
 def read(f):
  with (p/(f+'.tsv')).open(encoding='utf-8-sig') as src:return list(csv.reader(src,delimiter='\t'))
 timings=defaultdict(list)
 for site,name,j,i,cpu,dt in read('Probe'):
  lst=timings[site,name,int(j)]
  assert len(lst)==int(i)
  lst.append(float(dt))
 n=len(next(iter(timings.values())))
 rounds=1+max(x[2] for x in timings)
 assert n>=39 and rounds>=4 and all(len(q)==n for q in timings.values())
 sites=list(dict.fromkeys(k[0] for k in timings))
 names=list(dict.fromkeys(k[1] for k in timings))
 diff=read('Frames')[1:]
 summary=[['site','mode','median_ms','gain_ms','wins','rounds','vs_recompiled','full_ms','peak','above2','above8','above32','sum_max']]
 for site in sites:
  scores={k:[median(timings[site,k,j][3:]) for j in range(rounds)] for k in names}
  baseline=[mean(pair) for pair in zip(scores['Standard'],scores['Repeat'])]
  for k in names:
   gain=[a-b for a,b in zip(baseline,scores[k])]
   same=median(a-b for a,b in zip(scores['Recompile'],scores[k]))
   data=[list(map(int,r[3:])) for r in diff if r[0]==site and r[2]==k]
   assert len(data)>0
   summary.append([site,k,round(median(scores[k]),4),round(median(gain),4),sum(x>0 for x in gain),rounds,round(same,4),round(mean(x for j in range(rounds) for x in timings[site,k,j]),4)]+list(map(max,zip(*data))))
   if k not in ('Standard','Repeat'): print(*summary[-1])
 with (d/'Summary.tsv').open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(summary)
 for name in ['Probe','Grid','Frames','Properties']:shutil.copy(p/(name+'.tsv'),d/(name+'.tsv'))
 shutil.copy(p.with_suffix('.txt'),d/'Restore.txt')

