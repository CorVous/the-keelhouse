"""Summarize paired editor trials at the three spawn headings."""
from collections import defaultdict
from pathlib import Path
from statistics import median

root = Path("Tools/Tenth")
for trial in ("Foredeck", "Facing", "Stave"):
    pairs = defaultdict(dict)
    for line in (root/"Output"/(trial+".tsv")).read_text().splitlines():
        n, yaw, key, arm, size, submit, elapsed = line.split("\t")
        assert int(yaw) == (0, 29, 22)[int(n) % 3]
        assert (int(n),arm) not in pairs[key]
        pairs[key][int(n),arm] = float(elapsed)
    assert len(pairs) == (7 if trial=="Stave" else 9)
    data = []
    for key, group in pairs.items():
        assert len(group)==24
        gains = [group[i,"Full"]-group[i,"Test"] for i in range(12)]
        data.append((key,median(gains),sum(d>0 for d in gains),*gains))
    data.sort(key=lambda r:-r[1])
    rows=["Trial\tMedianSavingMs\tImproved\t"+"\t".join(f"Yaw{a}_{i}" for i in range(4) for a in (0,29,22))]
    rows += ["\t".join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r) for r in data]
    (root/(trial+"Times.tsv")).write_text("\n".join(rows)+"\n",newline="\n")
    print(trial,[(k,round(time,3),n) for k,time,n,*_ in data])
