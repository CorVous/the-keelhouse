"""Rank remaining visible steps using whole-frame score and isolated contribution separately."""
from pathlib import Path
import csv
from collections import defaultdict
t=Path(__file__).resolve().parent
p=t/'Output'/'SparSky'
e=t/'Evidence'/'Lattice'/'SkyCourse'
def get(k):
 return list(csv.reader((p/(k+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
pool=get('Pool')
moves=get('Moves')
eyes={r[0]:r for r in get('Eyes')}
assert len(pool)==4124 and len(moves)==850
cuts=defaultdict(list)
for step,number,a,b,amount in get('Cuts'):
 if int(amount)>0:cuts[step].append((int(amount),int(number),a,b))
details=[['step','total','district_switches','top_group','top_contribution','from','to','members','camera']]
totals=defaultdict(list)
for step,score,control,swaps,district in sorted(moves,key=lambda r:-int(r[1])):
 if int(score)<=120:continue
 pick=sorted(cuts[step],reverse=True)
 desc=['','','','','']
 if pick:
  n,idx,a,b=pick[0]
  desc=[idx,n,a,b,pool[idx][2].split(' | ')[0]]
  totals[idx].append((step,n,a,b))
 else:totals[-1].append((step,0,'',''))
 details.append([step,score,district]+desc+[' '.join(eyes[step][1:8])])
rank=[['group','near_members','steps_led','sum_of_leading_contributions','largest_step','steps']]
for i,r in sorted(totals.items(),key=lambda kv:-sum(x[1] for x in kv[1])):
 rank.append([i,pool[i][2].split(' | ')[0] if i!=-1 else 'Unattributed',len(r),sum(x[1] for x in r),max(r,key=lambda x:x[1])[0],' '.join(x[0] for x in r)])
for name,rows in [('Focus',details),('Leaders',rank)]:
 with (e/(name+'.tsv')).open('w',newline='',encoding='utf8') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
print(len(details)-1,'steps over 120',len(totals.get(-1,[])),'unattributed')
for x in rank[1:8]:print(x[0],x[1][:30],*x[2:5])

