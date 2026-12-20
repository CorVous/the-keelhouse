"""Check the saved sounding cradles against the pre-install Unity trial."""
from pathlib import Path
import csv

e = Path(__file__).parent / "Evidence" / "Pitch"
installed = e / "PitchSaved"


def read(name):
    file = installed / (name + ".tsv")
    if name in ("Fit", "Cantor", "Clear", "Return", "ExitCheck", "Swim", "Stations"):
        assert file.read_bytes() == (e / "PitchEdges" / file.name).read_bytes(), name
    with file.open(encoding="utf-8-sig") as source:
        return list(csv.reader(source, delimiter="\t"))


def paired(name, count=9, layers=False):
    rows = read(name)
    width = 3 if layers else 2
    expected = {(j, s) for j in range(count) for s in (-1, 1)}
    if layers:
        expected = {(*p, k) for p in expected for k in range(2)}
    assert len(rows) == len(expected)
    assert {tuple(map(int, row[:width])) for row in rows} == expected, name
    return rows


fit = paired("Fit", layers=True)
assert all(r[3] == "10" and int(r[4]) == (24, 12)[int(r[2])] for r in fit)
gap = max(float(r[5]) for r in fit)
assert gap < .00005
old = paired("Cantor", 5)
assert all(r[2:4] == ["16", "2"] and float(r[4]) < .00002 for r in old)
print("Peak position errors (mm), new and existing:", gap*1000, max(float(r[4])*1000 for r in old))

lines = paired("Clear")
assert all(not r[2] and not r[3] and .06 < float(r[4]) < .15 for r in lines)
print("Inshore probe contacts:", [(r[0], r[1], r[5]) for r in lines if r[5]])
assert all(r[3] == "1" and abs(float(r[4])+1.206) < .002 for r in paired("Stations"))
assert all(r[2:] == ["43", "0"] for r in paired("Swim"))
edges = read("ExitCheck")
assert len(edges) == 8 and all(r[3] == "0" for r in edges)
for target in ("Return 19", "North pilings"):
    assert sum(int(r[2]) for r in edges if r[0] == target) == 19152
ramp = read("Return")
assert len(ramp) == 10 and all(r[2:5] == ["0"]*3 for r in ramp)
assert {(int(r[0]), float(r[1])) for r in ramp} == {
    (d, k) for d in (-1, 1) for k in (0, -.43, .43, -.73, .73)}
print("Max step (m):", max(float(r[5]) for r in ramp))
assert max(float(r[5]) for r in ramp) < .019
walk = read("Walk")
assert {r[0].split("-")[0] for r in walk} == {"Walk"+str(j) for j in range(9)}
assert all(r[4] for r in walk)
mesh = read("Mesh")
assert len(mesh) == 12
print("Grounded views:", len(walk))
for layer in ("0", "1"):
    print("LOD", layer, "triangles:", sum(int(r[2]) for r in mesh if r[0].endswith("-"+layer)))
