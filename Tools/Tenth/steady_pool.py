import sys
from pathlib import Path
from collections import defaultdict
from statistics import median,mean
from math import ceil
data = defaultdict(list)
for tag in ("Steady","Shift"):
    values=defaultdict(dict)
    for r in (Path("Tools/Tenth/Output")/(tag+".tsv")).read_text().splitlines():
        name,run,k,b,sub,ms,*_=r.split()
        values[name,run,b][k]=float(ms)
    for (name,run,b),row in values.items():
        if len(row)!=2:continue
        p=(row["Authored"],row["Variant"])
        data[name].append(p)
        data["All"].append(p)
def p95(a):
    return sorted(a)[ceil(.95*len(a))-1]
assert len(data["All"])==672
print("Route Pairs Faster MedianSavingMs BeforePass InstalledPass BeforeMean InstalledMean BeforeP95 InstalledP95")
for k,p in data.items():
    a,v=zip(*p)
    d=[x-y for x,y in p]
    print(k,len(p),sum(i>0 for i in d),round(median(d),3),sum(x<=10 for x in a),sum(x<=10 for x in v),round(mean(a),3),round(mean(v),3),round(p95(a),3),round(p95(v),3))
