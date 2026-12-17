"""Compare Daywatch's property writes and rendered water palettes."""
from pathlib import Path
from statistics import median

root = Path("Tools/Tenth")
def rows(name):
    text = (root / "Output" / (name + ".tsv")).read_text(encoding="utf-8-sig")
    return [line.split("\t") for line in text.splitlines()]

def save(name, labels, values):
    lines = ["\t".join(labels.split())] + ["\t".join(r) for r in values]
    (root / (name + ".tsv")).write_text("\n".join(lines) + "\n", newline="\n")

pix = rows("PalettePixels")
assert len(pix) == 66 and len({tuple(r[:3]) for r in pix}) == 66
assert all(int(r[3]) <= 4 and int(r[4]) == int(r[5]) == 0 for r in pix)
save("PaletteViews", "View Day Rose Maximum Above12 Above48 SumPeakChannel", pix)
cost = rows("PaletteCost")
assert len(cost) == 24
save("PaletteTiming", "Shared Run MeanMsPerUpdate", cost)
for flag in ("False", "True"):
    ms = [float(r[2]) for r in cost if r[0] == flag]
    assert len(ms) == 12
    print(flag, median(ms), "ms per palette update in C#")
print(len(pix), "image pairs, peak", max(int(r[3]) for r in pix))
