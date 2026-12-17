from pathlib import Path
from collections import defaultdict
from statistics import median
root=Path("Tools/Tenth")
path=root/"Output/DrawCost.tsv"
d=defaultdict(dict)
for row in path.read_text().splitlines():
    view,k,i,n,sub,ms=row.split()
    key,b=k.rsplit(":",1)
    assert n=="10" and (int(i),b) not in d[view,key]
    d[view,key][int(i),b]=float(ms)
table=[["View","Trial","BaseMedian","SavingMs","Run0","Run1","Run2","Run3"]]
for (view,key),rows in sorted(d.items()):
    idx=[i for i in range(4) if (i,"Base") in rows and (i,"Trial") in rows]
    base=[rows[i,"Base"] for i in idx]
    delta=[rows[i,"Base"]-rows[i,"Trial"] for i in idx]
    table.append([view,key,median(base),median(delta),*delta])
result="\n".join("\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r) for r in table)+"\n"
print(result)
if len(d)==33 and all(len(v)==8 for v in d.values()):
    (root/"DrawCostTimes.tsv").write_text(result,newline="\n")
