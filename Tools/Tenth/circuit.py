"""Summarize the installed sweep. Measurements are means of ten consecutive renders."""
from collections import defaultdict
from pathlib import Path
from statistics import median
from math import ceil

root = Path("Tools/Tenth")
out = root / "Output"
expected = {r.split("\t")[0] for r in (root/"Traverse.tsv").read_text().splitlines()} | {"Arrival"}
pixels = defaultdict(dict)
for row in (out/"CircuitPixels.tsv").read_text().splitlines():
    name,arm,count,peak=row.split()
    pixels[arm][name]=int(count),int(peak)
assert set(pixels)=={"Rebuilt","Control","Installed"}
for arm, items in pixels.items():
    assert set(items)==expected
    print(arm, "above 12",sum(n for n,_ in items.values()),"peak",max(p for _,p in items.values()),
          "largest area",max(items.items(),key=lambda item:item[1][0]))
assert all(n==0 and peak<=12 for arm in ("Installed","Rebuilt") for n,peak in pixels[arm].values()), "Saved and regenerated renders differ"
times=defaultdict(dict)
for line in (out/"Circuit.tsv").read_text().splitlines():
    name,mode,run,size,submit,ms=line.split()
    assert mode=="Installed" and size=="10" and int(run) not in times[name]
    times[name][int(run)]=float(ms)
assert set(times)==expected and len(expected)==112
assert all(set(samples)==set(range(4)) for samples in times.values())
headers="View\tMedianMs\tPeakMs\tPassed\tBlock1\tBlock2\tBlock3\tBlock4"
table=[]
all_blocks=[]
for name,samples in times.items():
    blocks=[samples[i] for i in range(4)]
    all_blocks.extend(blocks)
    table.append((name,median(blocks),max(blocks),sum(t<=10 for t in blocks),*blocks))
table.sort(key=lambda item:-item[1])
rows=[headers]+["\t".join(str(round(value,4)) if isinstance(value,float) else str(value) for value in row) for row in table]
(root/"CircuitTimes.tsv").write_text("\n".join(rows)+"\n",newline="\n")
print("Passing medians, complete views, blocks",sum(r[1]<=10 for r in table),sum(r[2]<=10 for r in table),sum(t<=10 for t in all_blocks))
print("95th and peak",sorted(all_blocks)[ceil(.95*len(all_blocks))-1],max(all_blocks))
print("\n".join(rows[:9]))
