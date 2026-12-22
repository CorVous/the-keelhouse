"""Check three complete desktop runs of the same build profile, with no outlier filtering."""
import csv
from math import ceil
from pathlib import Path
from statistics import mean, median
import subprocess
import sys

base = Path("Tools/Seventh")
continuous = sys.argv[1:] == ["continuous"]
names = ["Continuous","Second","Third"] if continuous else ["Normal", "Repeat", "Confirm"]
tables = []
steady = []
for name in names:
    trail = [] if name == "Normal" else [name]
    subprocess.run([sys.executable, "-B", str(base / "verify.py"), *trail], check=True,
                   stdout=subprocess.DEVNULL)
    with (base / (name + "Times.tsv")).open(encoding="utf8") as f:
        table = {(r["Run"], r["View"]): r for r in csv.DictReader(f, delimiter="\t")}
    assert len(table) == 362 and (not tables or list(table) == list(tables[0]))
    tables.append(table)
    for route in dict.fromkeys(k[0] for k in table):
        prefix = name+"/Normal" if continuous else name
        raw = base / "Output" / (prefix + route + ".tsv")
        for line in raw.read_text(encoding="utf-8-sig").splitlines():
            key, i, _, _, _, finish, duration = line.split()
            row = table[route, key]
            n = int(row["Renders"])
            if 0 < int(i) < n - 2:
                steady.append(float(duration))
            if int(i) == n - 1:
                row["avg"] = float(finish) / n
    late = sorted([(r["avg"], k) for k,r in table.items() if r["avg"] >= 7],reverse=True)
    print(name, len(table)-len(late), "of", len(table), "below 7 ms. Slowest exceptions", late[:5])

assert len(steady) == 19710 * len(names)
total = []
with (base / ("ContinuousComparison.tsv" if continuous else "Comparison.tsv")).open("w",encoding="utf8",newline="") as f:
    writer = csv.writer(f, delimiter="\t",lineterminator="\n")
    writer.writerow(["Run","View","Renders",*names,"MeanMs","TurnsAtLeast7","IntervalsAtLeast7"])
    for k in tables[0]:
        rows = [t[k] for t in tables]
        times = [r["avg"] for r in rows]
        count = sum(int(r["Renders"]) for r in rows)
        assert count == len(names) * int(rows[0]["Renders"])
        total.append((mean(times), k))
        writer.writerow([*k,count,*[round(v,5) for v in times],round(mean(times),5),
                         sum(v >= 7 for v in times),sum(int(r["AtLeast7"]) for r in rows)])
print("Turn averages",sum(t<7 for t,k in total),"of",len(total),"below 7 ms")
print("Slowest",sorted(total,reverse=True)[:8])
print("Steady intervals, count, median, p95, maximum, at least 7 ms",len(steady),median(steady),
      sorted(steady)[ceil(.95*len(steady))-1],max(steady),sum(v>=7 for v in steady))
if max(total)[0] >= 7:
    sys.exit(1)
