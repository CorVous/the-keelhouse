"""Pair ten-render blocks from matched arrival, walking and railway tests."""
import sys
from collections import defaultdict
from pathlib import Path
from statistics import median
from math import ceil

root = Path("Tools/Tenth")
tag = sys.argv[1] if len(sys.argv) > 1 else "Steady"
assert tag in ("Timber", "Still", "Steady", "Shift")
raw = root / "Output" / tag
samples = defaultdict(dict)
for row in raw.with_suffix(".tsv").read_text().splitlines():
    name, run, mode, block, submit, elapsed, logic, pending, distance = row.split()
    samples[name][run, block, mode] = float(elapsed)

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
assert set(samples) == {"Arrival", "Start", "West", "ReverseHomes", "Harp", "Rail0_9", "Rail2_1"}
for values in samples.values():
    assert set(values) == {(str(i), str(j), arm) for i in range(2) for j in range(24) for arm in ("Authored", "Variant")}
table.append(summary("All", all_pairs))
output = "\n".join("\t".join(map(str, r)) for r in table) + "\n"
print(output)
assert len(all_pairs) == 336
(root / (tag + "Times.tsv")).write_text(output, newline="\n")
if tag != "Shift":
    pixels = [list(map(int, r.split()[1:])) for r in Path(str(raw)+"Pixels.tsv").read_text().splitlines()]
    assert len(pixels) == 112
    print("Views, changed by >12, peak channel delta",len(pixels),sum(p[0] for p in pixels),max(p[1] for p in pixels))
