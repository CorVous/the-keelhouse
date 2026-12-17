"""Compare the six watch room paths in both orders. Retain every ten-render block."""
from collections import defaultdict
from math import ceil
from pathlib import Path
from statistics import median
import sys

root=Path("Tools/Tenth")
tag=sys.argv[1] if len(sys.argv)>1 else "WalkIn"
assert tag in ("WalkIn","WalkOut")
out=root/"Output"
paths={"Arrival","East","West","Back","Pier","Return"}
pairs=defaultdict(dict)
for line in (out/(tag+".tsv")).read_text().splitlines():
    name,run,arm,block,submit,ms=line.split()
    key=int(run),int(block),arm
    assert key not in pairs[name] and float(ms)>0
    pairs[name][key]=float(ms)
assert set(pairs)==paths
def summary(name,ab):
    def metrics(v):
        return [sum(x<=10 for x in v),sum(v)/len(v),median(v),sorted(v)[ceil(.95*len(v))-1],max(v)]
    a,b=zip(*ab)
    return [name,len(ab),*metrics(a),*metrics(b),sum(x>y for x,y in ab),median(x-y for x,y in ab)]
allpairs=[]
table=[["Path","Pairs"]+[side+metric for side in ("Before","Trial") for metric in ("Pass","Mean","Median","P95","Max")]+["Faster","MedianSaving"]]
for name,v in pairs.items():
    assert len(v)==96
    ab=[(v[i,b,"Authored"],v[i,b,"Variant"]) for i in range(2) for b in range(24)]
    allpairs.extend(ab)
    table.append(summary(name,ab))
table.append(summary("All",allpairs))
result="\n".join("\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r) for r in table)+"\n"
print(result)
image={}
for s in (out/(tag+"Pixels.tsv")).read_text().splitlines():
    name,j,n,peak=s.split()
    image[name,int(j)]=int(n),int(peak)
assert set(image)=={(p,i) for p in paths for i in range(10)}
print("Pixels changing by >12",sum(x for x,y in image.values()),"max area",max(image.items(),key=lambda a:a[1][0]),"peak",max(y for x,y in image.values()))
(root/(tag+"Times.tsv")).write_text(result,newline="\n")
