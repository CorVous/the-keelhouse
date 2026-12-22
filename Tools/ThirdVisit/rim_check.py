"""Check the installed Splice trim, including the lane occupied by the rope bench."""
from pathlib import Path
import csv
import numpy as np
from PIL import Image

base = Path(__file__).parent
out = base / "Output"
e = base / "Evidence" / "Rim"


def read(label, name):
    with (e / label / (name + ".tsv")).open(encoding="utf-8-sig") as file:
        return list(csv.reader(file, delimiter="\t"))


fit = read("RimSaved", "Fit")
assert len(fit) == 9 and fit == read("RimCheck", "Fit")
assert sum(int(r[1]) for r in fit) == 804
assert sum(int(r[3]) for r in fit) == 9045
assert max(float(r[4]) for r in fit) < .00007
for r in fit:
    shape = read("RimSaved", r[0])
    assert shape == read("RimCheck", r[0])
    assert int(r[5]) == 16 and int(r[6]) >= 72
    assert len(shape[-1][0].split(",")) == int(r[2])
print("Matched nine saved profiles and 9,045 top samples.")
for name in ("RimTrack", "RimLong"):
    table = read(name, "Walk")
    assert len(table) == len({tuple(r[:3]) for r in table}) == 40
    assert all(int(r[3]) == int(r[7]) == 0 for r in table)
    route = [r for r in table if int(r[0]) < 2 or float(r[1]) >= -1]
    bench = [r for r in table if r not in route]
    assert all(int(r[4]) == 0 and float(r[5]) < .00007 and float(r[6]) == 0 for r in route)
    if name == "RimLong":
        assert len(bench) == 24 and all(int(r[4]) > 0 for r in bench)
    print(name, "clear", len(route), "across bench", len(bench))

# Recompute from the full original run when available. A small subset is in Git.
def frame(folder, key):
    p = out / folder / (key + ".jpg")
    if not p.exists():
        p = e / folder / p.name
    return np.asarray(Image.open(p), dtype=np.int16)


changes = []
for kind in ("RimBefore", "RimCache", "RimCheck"):
    for key, *pose in read(kind, "Cameras"):
        assert [key, *pose] in read("RimSaved", "Cameras")
        if not ((out / kind / (key + ".jpg")).exists() or (e / kind / (key + ".jpg")).exists()):
            continue
        d = abs(frame(kind, key) - frame("RimSaved", key)).max(axis=2)
        n = int((d > 8).sum())
        changes.append((kind, key, n, int(d.max())))
        if kind in ("RimCache", "RimBefore") and key.endswith(("Side", "Cut")):
            assert n > 1000, (kind, key, n)
        if kind == "RimCheck" and key.endswith(("Cut", "Side")):
            print(key, n, "changed pixels vs trial")
if len(changes) == 108:
    with (e / "Comparison.tsv").open("w", newline="") as target:
        w = csv.writer(target, delimiter="\t", lineterminator="\n")
        w.writerow(("Against", "Shot", "PixelsOver8", "MaxDifference"))
        w.writerows(changes)
else:
    results = read("", "Comparison")[1:]
    assert all(list(map(str, change)) in results for change in changes)
print("Matched camera poses:", len(changes))

