"""Summarize observed CPU pacing with a bounded readback queue."""
from pathlib import Path
import math
from statistics import median
from collections import defaultdict
import sys

root = Path("Tools/Tenth")
tag = sys.argv[1] if len(sys.argv)>1 else "DeskSweep"
rows = defaultdict(list)
for line in (root / 'Output' / (tag + '.tsv')).read_text(encoding='utf-8-sig').splitlines():
    name, n, submit, returned, batch, done, delta = line.split('\t')
    assert int(n) == len(rows[name])
    rows[name].append((int(batch), float(submit), float(returned), float(done), float(delta)))

def p95(t):
    return sorted(t)[math.ceil(.95*len(t))-1]


def report(t):
    return [len(t), sum(x <= 10 for x in t), median(t), p95(t), max(t)]


output = []
all_slots = []
for name, samples in rows.items():
    n = len(samples)
    assert n >= 10
    assert all(s[0] == min(n-1,i+2) for i,s in enumerate(samples))
    # The first wait includes submitting three cameras. The last two waits
    # do not submit another camera. Retain all three in the throughput mean.
    slots = [s[-1] for s in samples[1:-2]]
    all_slots.extend(slots)
    finish = samples[-1][3]
    assert abs(sum(s[-1] for s in samples)-finish) < .001
    output.append([name,n,finish/n,*report(slots),samples[0][-1],samples[-2][-1],samples[-1][-1]])

out = ['View Renders MeanMs Intervals Pass10 Median P95 Max Fill3 Drain1 Drain2'.replace(' ','\t')]
for r in output:
    out.append('\t'.join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r))
print('Views',len(output),'renders',sum(r[1] for r in output),'passing means',sum(r[2]<=10 for r in output))
print('Intervals, passing, median, p95, max',report(all_slots))
for r in sorted(output,key=lambda r:r[4]/r[3])[:12]:
    print(r[0],r[4],*[round(x,3) for x in [r[2],*r[5:8]]])
if tag in ("DeskSweep","DeskBack"):
    assert len(rows)==124 and all(len(v)==39 for v in rows.values())
(root / (tag+'Times.tsv')).write_text('\n'.join(out)+'\n', newline='\n')

if tag == "DeskTurns":
    assert len(rows)==48 and all(len(v)==75 for v in rows.values())
    groups = defaultdict(list)
    for key, samples in rows.items():
        groups[key.rsplit('_', 1)[0]].append(samples)
    for key, runs in groups.items():
        assert len(runs)==6
        intervals = [[s[-1] for s in run[1:-2]] for run in runs]
        t = [x for one in intervals for x in one]
        print(key, "counts over 10", [sum(x>10 for x in one) for one in intervals],
              "pooled", [round(x,4) for x in report(t)], "peak mean", round(max(r[-1][3]/len(r) for r in runs),4))
