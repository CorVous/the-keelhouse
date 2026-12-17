"""Summarize light, shadow and receiver tests. Keep both comparison orders and all spikes."""
from pathlib import Path
from collections import defaultdict
from statistics import median
from math import ceil
import sys

root=Path("Tools/Tenth")
out=root/"Output"

def rows(stem):
    return [r.split("\t") for r in (out/(stem+".tsv")).read_text().splitlines()]

def write(name,table):
    body="\n".join("\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r) for r in table)+"\n"
    (root/(name+".tsv")).write_text(body,newline="\n")
    print(body)

def costs():
    for tag,count,n in (("ShadowCost",6,6),("SunCost",9,10)):
        profile=defaultdict(dict)
        for arm,flag,i,k,sub,ms in rows(tag):
            assert k=="10" and int(i) not in profile[arm]
            profile[arm][int(i)]=float(ms)
        assert len(profile)==count and all(set(t)==set(range(n)) for t in profile.values())
        table=[["Mode","MedianMs",*[f"Run{i}" for i in range(n)]]]
        for arm,t in sorted(profile.items()):
            table.append([arm,median(t.values()),*[t[i] for i in range(n)]])
        write(tag+"Times",table)

    images=rows("BeamPixels")
    table=[["Receiver","Views","Above12","Above48","Peak","WorstView","LargestArea"]]
    for arm,expected in (("Scene",113),("High",48),("Variant",48)):
        matches=[r for r in images if (r[1]=="-1" if arm=="Scene" else r[1]!="-1" and r[2]==arm)]
        assert len(matches)==expected==len({(r[0],r[1]) for r in matches})
        worst=max(matches,key=lambda r:int(r[3]))
        table.append([arm,len(matches),sum(int(r[3])for r in matches),sum(int(r[4])for r in matches),max(int(r[5])for r in matches),worst[0],worst[3]])
    write("BeamSummary",table)

def comparison(tag):
    grouped=defaultdict(dict)
    for route,run,arm,block,sub,elapsed,logic,pending,distance in rows(tag):
        key=int(run),int(block),arm
        assert key not in grouped[route]
        grouped[route][key]=float(elapsed)
    assert set(grouped)=={"Arrival","Pier","Lark","Start","WatchSea","Harp","Rail0_9","Rail2_1"}
    table=[["Route","Pairs",*[p+m for p in ("Original","Medium") for m in ("Pass","Mean","Median","P95","Max")],"Faster","MedianSaving"]]
    def summary(name,ab):
        def metrics(nums):
            return [sum(t<=10 for t in nums),sum(nums)/len(nums),median(nums),sorted(nums)[ceil(len(nums)*.95)-1],max(nums)]
        x,y=zip(*ab)
        table.append([name,len(ab),*metrics(x),*metrics(y),sum(a>b for a,b in ab),median(a-b for a,b in ab)])
    allpairs=[]
    for name,t in grouped.items():
        assert len(t)==96
        pairs=[(t[r,b,"Authored"],t[r,b,"Variant"]) for r in range(2) for b in range(24)]
        summary(name,pairs)
        allpairs+=pairs
    summary("All",allpairs)
    write(tag+"Times",table)

def sweep():
    expected={r.split("\t")[0]for r in (root/"Traverse.tsv").read_text().splitlines()}|{"Arrival","Pier"}
    turns=defaultdict(dict)
    for view,mode,run,n,sub,ms in rows("BeamTurns"):
        assert mode=="Saved" and n=="10" and int(run) not in turns[view]
        turns[view][int(run)]=float(ms)
    assert set(turns)==expected and len(expected)==113
    body=[]
    times=[]
    for view,group in turns.items():
        assert set(group)==set(range(4))
        values=[group[i] for i in range(4)]
        body.append([view,median(values),max(values),sum(t<=10 for t in values),*values])
        times.extend(values)
    body.sort(key=lambda r:-r[1])
    write("BeamTurnTimes",[["View","Median","Peak","Pass","Run0","Run1","Run2","Run3"],*body])
    print("Passing medians, all four, blocks",sum(r[1]<=10 for r in body),sum(r[3]==4 for r in body),sum(t<=10 for t in times))
    print("95th and peak",sorted(times)[ceil(.95*len(times))-1],max(times))
    print("Misses",[r[:4] for r in body if r[3]!=4])

if __name__=="__main__":
    if "--sweep" in sys.argv:
        sweep()
        sys.exit(0)
    costs()
    comparison(sys.argv[1] if len(sys.argv)>1 else "Beam")
