"""Summarize selected geometry by distance. Run after Wake.cs.txt."""
from pathlib import Path
from math import hypot

root = Path("Tools/Tenth")
out = root / "Output" / "Wake"
def table(path):
    return [line.split("\t") for line in path.read_text(encoding="utf-8-sig").splitlines()]

views = {k:tuple(map(float,a[:3])) for k,*a in table(root/"Traverse.tsv")}
views["Arrival"] = (0., 1.7, -7.)
models = table(out/"Stock.tsv")
assert all(int(row[0])==i for i,row in enumerate(models))
totals = {k:(int(count),int(tris)) for k,count,tris in table(out/"Cost.tsv")}
assert set(totals)==set(views)
results = []
for name,ids in table(out/"Visible.tsv"):
    selected = [models[int(i)] for i in ids.split(",")]
    def minimum(r):
        return hypot(*(max(0.,abs(float(r[j+8])-p)-float(r[j+11])/2) for j,p in enumerate(views[name])))
    far = [r for r in selected if minimum(r)>=600]
    def triangles(rows):
        return sum(int(r[4]) for r in rows)
    assert totals[name]==(len(selected),triangles(selected))
    classes = [triangles([r for r in far if r[27]==k]) for k in ("detail","proxy","free")]
    assert sum(classes)==triangles(far)
    solo = [r for r in far if r[27]=="free" and r[7]=="0" and r[28]=="0"]
    results.append([name,len(selected),triangles(selected),len(far),triangles(far),*classes,len(solo),triangles(solo)])
assert len(results)==112
lines=["View\tRenderers\tTriangles\tFarRenderers\tFarTriangles\tFarDetail\tFarProxy\tFarOther\tFarIndependentCount\tFarIndependentTriangles"]
for row in sorted(results,key=lambda row:-row[2]):
    lines.append("\t".join(map(str,row)))
(root/"WakeCounts.tsv").write_text("\n".join(lines)+"\n",newline="\n")
print("\n".join(lines[:6]))
