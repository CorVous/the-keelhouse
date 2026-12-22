from pathlib import Path
from statistics import median
from math import ceil
from collections import defaultdict
output=Path(__file__).parent/'Output'
for name in ['Cold','NormalSweep','NormalBack','NormalTurns']:
 file=output/(name+'.tsv')
 if not file.exists():continue
 rows=defaultdict(list)
 for line in file.read_text(encoding='utf-8-sig').splitlines():
  k,i,start,submit,batch,finish,t=line.split('\t')
  assert int(i)==len(rows[k])
  rows[k].append(float(t))
  assert abs(sum(rows[k])-float(finish))<.001
 count,n=(48,75)if name=='NormalTurns' else (124,39)
 if len(rows)!=count or any(len(v)!=n for v in rows.values()):
  print(name,'incomplete',len(rows));continue
 means=[(sum(v)/n,k)for k,v in rows.items()]
 steady=sorted(t for v in rows.values()for t in v[1:-2])
 print(name, 'turns',count,'<=7',sum(a<=7 for a,k in means),'<=10',sum(a<=10 for a,k in means), 'steady median / P95 / >10',round(median(steady),3),round(steady[ceil(.95*len(steady))-1],3),sum(t>10 for t in steady),'slowest',[(round(a,3),k)for a,k in sorted(means,reverse=True)[:3]])
