"""Keep forced waits separate from the streaming renderer. Never subtract the readback cost."""
from collections import defaultdict
from math import ceil
from statistics import median
from pathlib import Path

root=Path("Tools/Tenth")
import sys
tag="BedFrame" if "--beds" in sys.argv else "BeamReorder" if "--reorder" in sys.argv else "BeamFrame"
data=defaultdict(dict)
for line in (root/"Output"/("BeamReorder.tsv" if tag=="BeamReorder" else tag+"s.tsv")).read_text().splitlines():
    view,run,arm,i,queued,ms,extra,gc=line.split()
    k=(int(run),arm,int(i))
    assert k not in data[view]
    data[view][k]=float(ms),float(extra),int(gc)
assert set(data)=={"ReverseSpill","ReverseCrest","Rail0_9","ReverseNursery","Arrival","Pier","Harp","WatchSea"}
table=[["View","WaitMedian","WaitP95","WaitMax","WaitPassOf108","SecondReadMedian","GCs","Stream1","Stream2","Stream3"]]
for view,g in data.items():
    assert len(g)==216
    values=[g[r,"Wait",i] for r in range(3) for i in range(36)]
    waits,extra,gcs=zip(*values)
    stream=[sum(g[r,"Stream",i][0] for i in range(36))/36 for r in range(3)]
    table.append([view,median(waits),sorted(waits)[ceil(.95*len(waits))-1],max(waits),sum(x<=10 for x in waits),median(extra),sum(gcs),*stream])
text="\n".join("\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r) for r in table)+"\n"
(root/(tag+"Times.tsv")).write_text(text,newline="\n")
print(text)
print("Streaming passes",sum(x<=10 for r in table[1:] for x in r[-3:]),"of 24")
print("Waiting passes",sum(r[4] for r in table[1:]),"of 864")
