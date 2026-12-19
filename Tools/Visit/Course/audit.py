"""Validate the unchanged course at a 5 ms target and include every completed timed read."""
from pathlib import Path
import csv,sys,statistics as st
from collections import defaultdict
from math import isfinite,ceil
base=Path("Tools/Visit/Output/bench")
tenth=Path("Tools/Tenth")
course=[r.split('\t')[0] for r in (tenth/'Traverse.tsv').read_text().splitlines() if r]+['Right','Pier']+['Water_'+r.split()[0] for r in (tenth/'Shore.tsv').read_text().splitlines() if r]
assert len(course)==len(set(course))==124
turns="ReverseHomes Right Pier LineGale LineReturn Harp Orchard Water_Diving".split()
stress="Pier Right Pier ReverseHomes Pier Harp".split()
revisit="Intake Water_Foam Water_Diving WatchRoof Lark ReverseYard".split()
routes={'Sweep':(39,course),'Back':(39,course[::-1]),
        'Turns':(75,[f'{k}_{i}' for i in range(6) for k in (turns if i%2==0 else turns[::-1])]),
        'Stress':(114,[f'{k}_{i}_{j}' for i in range(8) for j,k in enumerate(stress)]),
        'Revisit':(114,[f'{k}_{i}_{j}' for i in range(3) for j,k in enumerate(revisit)])}
def save(path,data):
 with path.open("w",newline="",encoding="utf8") as f:
  writer=csv.writer(f,delimiter="\t",lineterminator="\n")
  for row in data:writer.writerow([round(x,6) if isinstance(x,float) else x for x in row])
def p95(v):return sorted(v)[ceil(.95*len(v))-1]
def slow(v):return sum(x>=5 for x in v)
area,motion=defaultdict(list),defaultdict(list)
allsteady=[]
runs=sys.argv[1:]
assert runs and len(set(runs))==len(runs)
for tag in runs:
 root=base/"Output"/tag
 log=root.with_suffix('.txt').read_text(encoding="utf-8-sig")
 assert all(x in log for x in ("same = True","isDirty = False","restored = True","built = 22244","reverted = 0","Clustering = True","den = 0.6","slices = 48")),log
 assert (root/"Aspects.txt").read_text(encoding="utf-8-sig")=="0 None Depth"
 assert (root/"Ranges.txt").read_text(encoding="utf-8-sig")=="533 / 533"
 averages=[]
 report=[["Run","View","Renders","MeanMs","Intervals","AtLeast5","MedianMs","P95Ms","MaxMs"]]
 for route,(n,names) in routes.items():
  seen=defaultdict(list)
  for row in (root/("Normal"+route+".tsv")).read_text(encoding='utf-8-sig').splitlines():
   k,i,a,b,q,t,d=row.split('\t')
   samples=seen[k]
   assert int(i)==len(samples) and int(q)==min(n-1,int(i)+2)
   assert isfinite(float(d)) and float(d)>=0
   samples.append(float(d))
   assert abs(sum(samples)-float(t))<.001
  assert list(seen)==names and all(len(q)==n for q in seen.values())
  for k,v in seen.items():
   trim=1 if route=='Turns' else 2 if route in ('Stress','Revisit') else 0
   loc=k.rsplit('_',trim)[0]
   assert loc in course
   rev=route=='Back' or (route=='Turns' and int(k[-1])%2==1)
   m=st.mean(v); averages.append((m,k,route))
   steady=v[1:-2];allsteady+=steady
   report.append([route,k,n,m,len(steady),slow(steady),st.median(steady),p95(steady),max(steady)])
   area[loc].append((m,n))
   motion[loc,route,'Reverse' if rev else 'Forward'].append((m,n))
 assert len(averages)==362
 print(tag,'passes',sum(x[0]<5 for x in averages),'of 362. Slowest',sorted(averages,reverse=True)[:5])
 save(base/(tag+'Times.tsv'),report)
assert len(area)==124 and len(motion)==274 and len(allsteady)==19710*len(runs)
for table,title in [(area,'Areas'),(motion,'Motions')]:
 rows=[]
 for k,v in table.items():
  count=sum(n for m,n in v)
  avg=sum(m*n for m,n in v)/count
  rows.append((avg, k, len(v),count, max(m for m,n in v),slow([m for m,n in v])))
 print(title,sum(x[0]<5 for x in rows),'of',len(rows),'under 5 ms')
 print([(key,round(m,4)) for m,key,*_ in sorted(rows,reverse=True)[:12]])
 report=[["MeanMs","View","Turns","Renders","WorstTurnMs","TurnsAtLeast5"]]
 for m,k,*a in sorted(rows,reverse=True): report.append([m,k if type(k)==str else ' '.join(k),*a])
 save(base/((runs[0] if len(runs)==1 else '')+title+'.tsv'),report)
print("Intervals, median, p95, max, at least 5",len(allsteady),st.median(allsteady),p95(allsteady),max(allsteady),slow(allsteady))
timed=[x for turns_at_view in area.values() for x in turns_at_view]
renders=sum(n for _,n in timed)
print("Renders, weighted mean, turns under 5, all turns",renders,sum(m*n for m,n in timed)/renders,sum(m<5 for m,n in timed),len(timed))

