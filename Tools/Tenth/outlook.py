"""Pair ten-render blocks from matched arrival, walking and railway tests."""
import sys
from collections import defaultdict
from pathlib import Path
from statistics import median
from math import ceil

root = Path("Tools/Tenth")
tag = sys.argv[1] if len(sys.argv) > 1 else "Outlook"
assert tag in ("Outlook","Pendant","Spool","Installed","InstalledFirst","InstalledBoth","Ship")
tests = ("InstalledFirst", "Installed") if tag == "InstalledBoth" else (tag,)
samples = defaultdict(dict)
for index, trial in enumerate(tests):
    raw = root / "Output" / trial
    for row in raw.with_suffix(".tsv").read_text().splitlines():
        name, run, mode, block, submit, elapsed, logic, pending, distance = row.split()
        assert run in ("0", "1")
        key = int(run) + 2*index, int(block), mode
        assert key not in samples[name] and float(elapsed)>0
        samples[name][key] = float(elapsed)
    images = [r.split() for r in Path(str(raw)+"Pixels.tsv").read_text().splitlines()]
    if trial == "Ship":
        assert all(len(p)==7 and p[1]=="Variant" and p[-1]=="0" for p in images)
        pixels = [(int(r[3]), int(r[2])) for r in images]
    else:
        pixels = [list(map(int, r[1:])) for r in images]
    assert len(pixels) == 112
    print(trial, "views, changed by >12, peak channel delta",len(pixels),sum(p[0] for p in pixels),max(p[1] for p in pixels))

def metric(rows):
    values = sorted(rows)
    return [sum(t <= 10 for t in rows), round(sum(rows)/len(rows), 3),
            round(median(rows), 3), round(values[ceil(.95*len(rows))-1], 3), round(max(rows), 3)]

def summary(name, pairs):
    return [name, len(pairs), *metric([x for x,y in pairs]), *metric([y for x,y in pairs]),
            sum(x>y for x,y in pairs), round(median(x-y for x,y in pairs), 3)]

all_pairs = []
columns = ["Route","Pairs"]+[arm + item for arm in ("Before","Trial") for item in ("Pass","Mean","Median","P95","Max")]+["Faster","SavingMs"]
table = [columns]
for name, values in samples.items():
    pairs = [(values[run, b, "Authored"],values[run, b, "Variant"])
             for run,b,mode in values if mode == "Authored" and (run,b,"Variant") in values]
    if pairs:
        table.append(summary(name, pairs))
        all_pairs.extend(pairs)
assert set(samples) == {"Arrival", "Start", "Lark", "WatchSea", "Harp", "Rail0_9", "Rail2_1"}
for values in samples.values():
    assert set(values) == {(i, j, arm) for i in range(2*len(tests)) for j in range(24) for arm in ("Authored", "Variant")}
table.append(summary("All", all_pairs))
output = "\n".join("\t".join(map(str, r)) for r in table) + "\n"
print(output)
assert len(all_pairs) == 336*len(tests)
(root / (tag + "Times.tsv")).write_text(output, newline="\n")

if tag == "InstalledBoth":
    # Same movement and heading every run. Keep individual times to locate persistent misses.
    rows = []
    for route, values in samples.items():
        for b in range(24):
            a = [values[i, b, "Authored"] for i in range(4)]
            v = [values[i, b, "Variant"] for i in range(4)]
            rows.append([route, b, sum(t>10 for t in a), sum(t>10 for t in v),
                         round(median(a),4), round(median(v),4), *a, *v])
    rows.sort(key=lambda r: (-r[3], -r[5]))
    labels = ["Route", "Block", "BeforeMiss", "TrialMiss", "BeforeMedian", "TrialMedian"]
    labels += [arm + str(i+1) for arm in ("Before", "Trial") for i in range(4)]
    report = "\n".join("\t".join(map(str, r)) for r in [labels, *rows]) + "\n"
    (root/"InstalledByBlock.tsv").write_text(report, newline="\n")
    print("Repeated misses in at least three of four trials", [(r[0],r[1]) for r in rows if r[3]>=3])
