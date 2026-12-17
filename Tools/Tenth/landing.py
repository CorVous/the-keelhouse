"""Summarize paired render costs at the forward spawn. Positive means faster when isolated out."""
from collections import defaultdict
from pathlib import Path
from statistics import median

root = Path("Tools/Tenth")
import sys

second = "--works" in sys.argv
study = "Reeds" if "--reeds" in sys.argv else "Foundations" if second else "Landing"
count = 12 if second else 6
rows = defaultdict(dict)
for line in (root / "Output" / (study + ".tsv")).read_text().splitlines():
    n, yaw, key, mode, size, submit, ms = line.split("\t")
    rows[key][int(n), mode] = (float(ms), float(submit))

table = []
for key, samples in rows.items():
    assert len(samples) == count * 2
    full = [samples[i, "Full"][0] for i in range(count)]
    delta = [full[i] - samples[i, "Test"][0] for i in range(count)]
    submit = [samples[i, "Full"][1] - samples[i, "Test"][1] for i in range(count)]
    table.append((key, median(full), median(delta), median(submit), *delta))
lines = ["Omitted\tFullMs\tSavingMs\tSubmitSavingMs" + "".join(f"\t{heading}{cycle}" for cycle in range(1, count // 3 + 1) for heading in ("Left", "Center", "Right"))]
for key, *values in sorted(table, key=lambda r: -r[2]):
    lines.append(key + "\t" + "\t".join(f"{v:.3f}" for v in values))
(root / (study + "Times.tsv")).write_text("\n".join(lines) + "\n", newline="\n")
print("\n".join(lines))
