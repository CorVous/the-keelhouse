from pathlib import Path
from statistics import median
import sys,collections
sys.path.insert(0,'Tools/Tenth')
from sweep import summary
from paired import measure
p=Path('Tools/Tenth')
measure("Quarters",5,26)
summary("PassagewayTimes.tsv","PassagewayTimings.tsv",111)
settle=[r.split() for r in (p/"Output/PassagewaySettle.tsv").read_text().splitlines()]
assert len(settle)==555
print('transition frames, active groups',[(min(v),median(v),max(v))for v in [[int(r[i])for r in settle]for i in (1,2)]])
def table(name):
 return {k:[float(x)for x in v[1:]]for k,*v in [r.split()for r in(p/name).read_text().splitlines()[1:]]}
a=table('RefitTimes.tsv')
b=table('PassagewayTimes.tsv')
print('faster',sum(b[k][0]<a[k][0] for k in b),'median',median(v[0]for v in b.values()),'all blocks',sum(int(v[2])for v in b.values()))
print(*[(k,*v)for k,v in b.items()if v[1]>10],sep='\n')
