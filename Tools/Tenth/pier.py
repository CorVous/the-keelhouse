"""Assemble local Unity trials with DesktopSweep's export simulation, or report them."""
from collections import defaultdict
from pathlib import Path
from statistics import median
import sys

root = Path("Tools/Tenth")
scratch = root / "Output"
scratch.mkdir(exist_ok=True)
name = sys.argv[1]
if name != "report":
    assert name in ("Load", "Parts", "Tiers", "Air", "Inventory")
    text = (root / "DesktopSweep.cs.txt").read_text()
    start = text.index(' mode("Variant");') + len(' mode("Variant");')
    end = text.rindex("}finally{")
    prefix, suffix = text[:start], text[end:]
    body = (root / ("Pier" + name + ".cs.txt")).read_text()
    before = ""
    restore = ""
    if name == "Tiers":
        before = "var sizes=new Dictionary<LODGroup,float>();"
        restore = "foreach(var e in sizes)e.Key.size=e.Value;"
        suffix = suffix.replace("return new{scene.isDirty", "return new{groups=sizes.Count,same=sizes.All(e=>!e.Key||e.Key.size==e.Value),scene.isDirty")
    if name == "Air":
        before = """var original=new Dictionary<MeshRenderer,Material[]>();
var remapped=new Dictionary<MeshRenderer,Material[]>();
var swaps=new Dictionary<Material,Material>();
var temporary=new List<Shader>();"""
        restore = """foreach(var e in original)e.Key.sharedMaterials=e.Value;
 foreach(var m in swaps.Values)UnityEngine.Object.DestroyImmediate(m);
 foreach(var sh in temporary)if(sh&&!EditorUtility.IsPersistent(sh))UnityEngine.Object.DestroyImmediate(sh);"""
        suffix = suffix.replace("return new{scene.isDirty", "return new{num=original.Count,materials=swaps.Count,scene.isDirty")
    prefix = prefix.replace("var originalBeds=new", before + "\nvar originalBeds=new")
    suffix = suffix.replace("}finally{", "}finally{\n " + restore)
    (scratch / ("Pier" + name + ".cs.txt")).write_text(prefix+"\n"+body+"\n"+suffix, newline="\n")
    sys.exit()


def read(tag):
    return [r.split("\t") for r in (scratch / (tag + ".tsv")).read_text(encoding="utf-8-sig").splitlines()]


out = ["Trial\tView\tArm\tPairs\tFaster\tBaseMedianMs\tTrialMedianMs\tMedianPairedSavingMs"]
for test in ("PierCost", "Tiers", "DryAir"):
    series = defaultdict(dict)
    for view, arm, run, n, submit, elapsed in read(test):
        if int(run) >= 0:
            series[view, run][arm] = float(elapsed)
    base = "Control" if test == "PierCost" else "Authored"
    assert len(series) == (8 if test == "PierCost" else 60)
    for view in sorted({k for k, i in series} | {"Overall"}):
        if view == "Overall" and test == "PierCost":
            continue
        vals = [v for (k, i), v in series.items() if view in (k, "Overall")]
        for arm in sorted(set(vals[0]) - {base}):
            a = [v[base] for v in vals]
            b = [v[arm] for v in vals]
            diff = [x - y for x, y in zip(a, b)]
            stats = [round(median(r), 4) for r in (a, b, diff)]
            out.append("\t".join(map(str, (test, view, arm, len(a), sum(x>0 for x in diff), *stats))))
(root / "PierTrials.tsv").write_text("\n".join(out) + "\n", newline="\n")
pix = read("TiersPixels")
assert len(pix) == 113
print("Number of groups", len(read("TiersList")))
print("Pixels above 12 and 48", *[sum(int(a[i]) for a in pix) for i in (3, 4)])
