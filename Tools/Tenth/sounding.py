"""Pick the first passing transition per group. Evaluate a full sweep with and without filtering."""
from collections import defaultdict
from pathlib import Path
from statistics import median
import sys

root = Path("Tools/Tenth")
out = root/"Output"

def read(name):
    return [r.split("\t") for r in (out/(name+".tsv")).read_text().splitlines()]

def screen():
    ranges = read("SoundingRanges")
    assert len(ranges)==533
    review=defaultdict(dict)
    for i,j,side,cut,count,high,a,b,total,num in read("SoundingReview"):
        key=int(i),int(j)
        assert int(side) not in review[key]
        review[key][int(side)] = (float(cut),int(count),int(high),int(a),int(b))
    keep=[]
    for ix, name, old, bound, far in ranges:
        for step in range(2):
            checks=review[int(ix),step]
            assert set(checks)==set(range(4))
            d=checks[0][0]
            assert abs(d-(float(far) if not step else (float(old)+float(far))/2))<0.01
            assert float(bound)+269.99<=d<float(old)
            if all(0<=n<=150 and h<=24 and abs(a-b)<=50 and not (a>24 and b==0) for _,n,h,a,b in checks.values()):
                keep.append([ix,step,d,max(c[1] for c in checks.values()), max(c[2] for c in checks.values()), name])
                break
    print("Selected",len(keep),"of",len(ranges),"from",sum(sum(c[1]>=0 for c in checks.values()) for checks in review.values()),"comparisons")
    (root/"SoundingKeep.tsv").write_text("".join("\t".join(map(str,row))+"\n" for row in keep),newline="\n")

def summarize(tag):
    timed={}
    for name,mode,run,size,submit,ms in read(tag):
        key=name,mode,int(run)
        assert key not in timed and size=="10"
        timed[key]=float(ms)
    assert len(timed)==144
    pixels={k:tuple(map(int,r)) for k,*r in read(tag+"Pixels")}
    assert set(pixels)=={r.split("\t")[0] for r in (root/"Traverse.tsv").read_text().splitlines()}|{"Arrival","Right"}
    print(tag,"changes above 12, 48, top views",sum(p[0] for p in pixels.values()),sum(p[2] for p in pixels.values()),sorted(pixels.items(),key=lambda r:-r[1][0])[:4])
    rows=["View\tBeforeMedian\tTrialMedian\tMedianSavingMs\tBeforePass\tTrialPass\tFaster\tAbove12\tPeakDelta\tAbove48\tTransitions"]
    for k in sorted({r[0] for r in timed}):
        a,b=([timed[k,mode,i] for i in range(8)] for mode in ("Authored","Variant"))
        delta=[x-y for x,y in zip(a,b)]
        row = [k, *[round(median(t),4) for t in (a,b,delta)], sum(t<=10 for t in a),sum(t<=10 for t in b),sum(t>0 for t in delta), *pixels[k]]
        rows.append("\t".join(map(str,row)))
    (root/(tag+"Times.tsv")).write_text("\n".join(rows)+"\n",newline="\n")
    print("\n".join(rows))

if __name__=="__main__":
    if "--select" in sys.argv:screen()
    summarize("Shoal" if "--filtered" in sys.argv else "Sounding")
