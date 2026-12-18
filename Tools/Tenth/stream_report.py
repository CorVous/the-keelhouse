"""Compare matched desktop turns. Include queue fill and drain only in means."""
from collections import defaultdict
from pathlib import Path
from statistics import median
from math import ceil

base = Path("Tools/Tenth")
out = base / "Output"


def table(name):
    return [x.split('\t') for x in (out / (name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]


def read(name, size):
    d = defaultdict(list)
    timing = defaultdict(list)
    for key, i, start, submit, batch, end, elapsed in table(name):
        assert int(i) == len(d[key])
        assert int(batch) == min(int(i)+2, size-1)
        d[key].append((float(elapsed), float(end)))
        timing[key].append((float(start),float(submit)))
    for key, t in d.items():
        assert len(t) == size
        elapsed = sorted(e for e, _ in t[1:-2])
        assert len(elapsed) == size-3
        if size==114:
            i = max(range(1,size-2),key=lambda j:t[j][0])
            a,b = timing[key][i+2]
            phases.append(line(name,key,t[-1][1]/size,sum(e>10 for e in elapsed),i,t[i][0],b-a,t[i][1]-b))
        yield key, (t[-1][1]/size, elapsed)


def metrics(vals):
    a = [x for x, samples in vals]
    b = sorted(e for _, samples in vals for e in samples)
    return (len(a), sum(x>10 for x in a), median(a), max(a), len(b), sum(x>10 for x in b),
            b[ceil(len(b)*.95)-1], b[ceil(len(b)*.99)-1], max(b))


def line(*vals):
    return '\t'.join(str(round(x,5)) if isinstance(x,float) else str(x) for x in vals)



# Validate the compiled mesh check and the 113 full-resolution comparisons.
checks = table("SplitCheck")
assert len(checks) == 1
print("Vertices, bytes, indices, layouts, meshes, filters", *checks[0])
images = table("SplitInstalledPixels")
assert len(images)==113 and len({r[0] for r in images})==113
assert all(r[1]=="Variant" and int(r[5])>0 and int(r[6])==0 for r in images)
print("Highest difference",max(int(r[2]) for r in images))
print("Pixels over 12 and 48",*[sum(int(r[j]) for r in images) for j in (3,4)])
short = defaultdict(dict)
for key,arm,i,n,submit,r in table("SplitInstalled"):
    assert int(n)==12
    short[key,i][arm]=float(r)
assert len(short)==60
delta=[r['Authored']-r['Variant'] for r in short.values()]
print("Short blocks faster, median gain, passes per arm",sum(x>0 for x in delta),median(delta),
      *[sum(r[arm]<=10 for r in short.values()) for arm in ('Authored','Variant')])

phases = [line("Run","Turn","MeanMs","Over10Of111","PeakSlot","PeakMs","SubmitMs","ReadWaitMs")]
turns = defaultdict(dict)
for task in ("Pace", "Reverse"):
    for key, v in read("Split"+task, 114):
        view, run, arm = key.split('_')
        turns[task,view,run][arm] = v
assert len(turns) == 70 and all(set(q)=={"Authored","Variant"} for q in turns.values())
(base / "StreamPeaks.tsv").write_text('\n'.join(phases)+'\n', newline='\n')
labels = "Turns Over10Means MedianMeanMs MaxMeanMs Intervals Over10 P95Ms P99Ms PeakMs".split()
rows = [line("Test","View","Arm","FasterPairs","MedianPairedSavingMs",*labels)]
for name in ("Pace","Reverse","Both"):
    for key in [*dict.fromkeys(x for t,x,i in turns), "All"]:
        pairs = [q for (t,x,i),q in turns.items() if name in (t,"Both") and key in (x,"All")]
        diffs = [q['Authored'][0]-q['Variant'][0] for q in pairs]
        for arm in ('Authored','Variant'):
            rows.append(line(name,key,arm,sum(x>0 for x in diffs),median(diffs),*metrics([q[arm] for q in pairs])))
if (out / "SplitDeskSweep.tsv").exists():
    desktop = dict(read("SplitDeskSweep",39))
    assert len(desktop)==124
    for key, v in sorted(desktop.items()):
        rows.append(line("Desktop",key,"Variant","","",*metrics([v])))
    rows.append(line("Desktop","All","Variant","","",*metrics(list(desktop.values()))))
(base / "StreamResults.tsv").write_text('\n'.join(rows)+'\n', newline='\n')
for row in rows:
    if row.startswith(("Test","Both")) or "\tAll\t" in row:
        print(row)
