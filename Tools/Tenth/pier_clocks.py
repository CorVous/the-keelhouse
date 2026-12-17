"""Report all turns, including outliers, alongside the GPU's reported operating state."""
from pathlib import Path
from datetime import datetime
from statistics import median, mean
from collections import defaultdict
import math

root = Path("Tools/Tenth")
d = root / "Output"


def rows(name, sep="\t"):
    return [line.split(sep) for line in (d / name).read_text(encoding="utf-8-sig").splitlines() if line]


def time(s):
    return datetime.fromisoformat(s.replace("/", "-"))


counters = [(time(r[0]), *map(float, r[1:7]), *(int(c == "Active") for c in r[7:]))
            for r in rows("Clocks.csv", ", ") if len(r) == 10]
turns = rows("Clocks.tsv")
frame = defaultdict(list)
for k, index, start, submit, queued, done, delta in rows("PierRepeat.tsv"):
    assert int(index) == len(frame[k])
    frame[k].append(float(delta))

header = "Turn MeanMs PassOf111 Median P95 Max Samples TempC CoreMHz MemoryMHz BusyPct MemoryPct Watts PowerCap HardwareHeat SoftwareHeat"
table = [header.replace(" ", "\t")]
for k, a, b in turns:
    metrics = [m for m in counters if time(a) <= m[0] <= time(b)]
    assert len(metrics)>0, k
    values = frame[k]
    assert len(values)==114
    steady = values[1:-2]
    out = [k,mean(values),sum(x<=10 for x in steady),median(steady),sorted(steady)[math.ceil(len(steady)*.95)-1],max(steady),len(metrics)]
    out.extend(median(m[j] for m in metrics) for j in range(1,7))
    out.extend(sum(m[j] for m in metrics) for j in range(7,10))
    table.append("\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in out))
print("\n".join(r for r in table if r.startswith(("Pier","Turn"))))
if len(turns)==48:
    assert len(frame)==48
    (root / "PierClocks.tsv").write_text("\n".join(table)+"\n", newline="\n")
