"""Compare the variant with both unchanged controls and the recompiled copy."""
from pathlib import Path
from statistics import mean, median
from collections import defaultdict
import csv,sys,shutil
t=Path(__file__).resolve().parent
for tag in sys.argv[1:]:
 p=t/'Output'/tag
 d=t/'Evidence'/'Stillwater'/tag
 d.mkdir(exist_ok=True,parents=True)
 def rows(file):
  with (p/(file+'.tsv')).open(encoding='utf-8-sig') as src:return list(csv.reader(src,delimiter='\t'))
 trials=defaultdict(list)
 for site,name,j,i,cpu,dt in rows('Probe'):
  trials[site,name,int(j)].append(float(dt))
 modes=list(dict.fromkeys(k[1] for k in trials))
 sites=list(dict.fromkeys(k[0] for k in trials))
 assert all(len(v)==42 for v in trials.values()) and len(trials)==len(sites)*len(modes)*6
 delta=rows('Diff')[1:]
 assert len(delta)==len(sites)*len(modes)*3
 table=[['site','mode','med_ms','paired_gain_ms','faster_of_6','vs_recompiled','full_mean_ms','peak','max_over2','max_over8','max_over32','sum_max']]
 for site in sites:
  values={name:[median(trials[site,name,j][3:]) for j in range(6)] for name in modes}
  base=[mean(x) for x in zip(values['Original'],values['Again'])]
  for name in modes:
   gain=[x-y for x,y in zip(base,values[name])]
   gain2=[x-y for x,y in zip(values['Same'],values[name])]
   full=mean(x for j in range(6) for x in trials[site,name,j])
   dif=[list(map(int,r[3:])) for r in delta if r[0]==site and r[1]==name]
   result=[site,name,round(median(values[name]),4),round(median(gain),4),sum(x>0 for x in gain),round(median(gain2),4),round(full,4)]+list(map(max,zip(*dif)))
   table.append(result)
   if name not in ('Original','Again'):print(*result)
 with (d/'Results.tsv').open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(table)
 for f in ('Probe.tsv','Diff.tsv','Material.tsv'):shutil.copy(p/f,d/f)
 shutil.copy(p.with_suffix('.txt'),d/'Restore.txt')

