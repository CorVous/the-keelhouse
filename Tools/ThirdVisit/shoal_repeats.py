"""Compare equivalent stalls across completed courses, with every draw retained."""
from pathlib import Path
import ast,csv
from interval_clock import split_clock
root=Path(__file__).resolve().parent
out=root/'Evidence'/'Shoal'
names=ast.literal_eval((root/'lamplight_stalls.py').read_text(encoding='utf-8-sig').split('runs=')[1].splitlines()[0])
names=names[:names.index('Shoal')+1]
rows=[['run','case','index','wait_ms','active_ms','interval','same_site_max_others','active_indices','positions']]
for name in names:
 for test,anchor,same,frame in [('Stress','Right_6_1','Right_',29),('Sweep','Rail2_5','Rail2_5',30)]:
  raw=root.parent/'Visit'/'Output'/'bench'/'Output'/(name+'D')/('Normal'+test+'.tsv')
  if not raw.exists():continue
  a=[j for j in csv.reader(raw.open(encoding='utf-8-sig'),delimiter='\t') if j[0].startswith(same) and int(j[1])==frame]
  if test=='Sweep':a=[j for j in a if j[0]==anchor]
  assert len(a)==(8 if test=='Stress' else 1)
  b=next(j for j in a if j[0]==anchor)
  peers=[float(j[-1]) for j in a if j[0]!=anchor]
  one=[(float(start),float(after),int(batch),float(end),float(delta)) for site,i,start,after,batch,end,delta in csv.reader(raw.open(encoding='utf-8-sig'),delimiter='\t') if site==anchor]
  active,submit,remainder=list(split_clock(one))[frame]
  x={4:','.join(map(str,active)),5:round(submit,6),6:round(remainder,6)}
  rows.append([name,anchor,frame,x[6],x[5],b[-1],max(peers,default=''),x[4],len(a)])
with (out/'Repeats.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
print('runs',len(names),'samples',len(rows)-1)
for anchor in ['Rail2_5','Right_6_1']:
 hits=[r for r in rows if r[1]==anchor]
 print(anchor,'spikes',sum(float(r[5])>=10 for r in hits),'others',sum(1 for r in hits if r[6] and r[6]>=10))
 print([(r[0],round(float(r[5]),2),r[6]) for r in hits[-10:]])

