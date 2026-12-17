from pathlib import Path
from collections import defaultdict
from statistics import median
root=Path("Tools/Tenth")
out=root/"Output"
def data(key):
    return [l.split("\t") for l in (out/(key+".tsv")).read_text().splitlines()]
def report(name,rows):
    result="\n".join("\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r) for r in rows)+"\n"
    print(result)
    (root/(name+"Times.tsv")).write_text(result,newline="\n")

cost=defaultdict(dict)
for k,yaw,key,mode,count,submit,total in data("LockCost"):
    cost[key][int(k),mode]=float(total)
assert len(cost)==17
rows=[]
for key,vals in cost.items():
    assert len(vals)==16
    d=[vals[i,"Full"]-vals[i,"Test"] for i in range(8)]
    rows.append([key,median(d[:3]+d[4:7]),median(d),*d])
rows.sort(key=lambda row:-row[1])
report("LockCost",[["Group","ApproachSaving","MedianSaving"]+[f"{v}{i}" for i in range(2) for v in ("Arrival","Pier","Bridge","Market")],*rows])

places=["Arrival","Pier","Bridge","Market","Homes","Arc"]
pixels={(k,a):(int(n),int(p),int(h)) for k,a,n,p,h in data("QuayOrderPixels")}
assert len(pixels)==42
raw=defaultdict(dict)
for k,b,i,size,submit,total in data("QuayOrder"):
    arm,side=b.split(":")
    assert size=="10" and (k,int(i),side) not in raw[arm]
    raw[arm][k,int(i),side]=float(total)
table=[["Arm","PairedGain","Faster","BeforePass","TrialPass","Above12","Peak","Above48",*places]]
assert len(raw)==7
for a,v in raw.items():
    assert len(v)==48
    before,trial=([v[k,i,b] for k in places for i in range(4)] for b in ("Full",a))
    d=[x-y for x,y in zip(before,trial)]
    n,peak,high=zip(*(pixels[k,a] for k in places))
    table.append([a,median(d),sum(t>0 for t in d),sum(t<=10 for t in before),sum(t<=10 for t in trial),sum(n),max(peak),sum(high),*[median(d[i:i+4]) for i in range(0,24,4)]])
report("QuayOrder",table)
