"""Create or audit the standard Keelhouse editor runs including the vertex streams."""
from pathlib import Path
from collections import defaultdict
from statistics import median
from math import ceil, isfinite
import sys
import subprocess

base = Path("Tools/Tenth")
scratch = base / "Output"
views = [row.split("\t")[0] for row in (base/"Traverse.tsv").read_text().splitlines() if row]
water = ["Water_"+row.split()[0] for row in (base/"Shore.tsv").read_text().splitlines() if row]
course = views+["Right","Pier"]+water
assert len(course)==len(set(course))==124
turns = ["ReverseHomes","Right","Pier","LineGale","LineReturn","Harp","Orchard","Water_Diving"]
stress = ["Pier","Right","Pier","ReverseHomes","Pier","Harp"]
revisit = ["Intake","Water_Foam","Water_Diving","WatchRoof","Lark","ReverseYard"]
routes = {
    "Sweep": (39,course),
    "Back": (39,course[::-1]),
    "Turns": (75,[f"{key}_{i}" for i in range(6) for key in (turns if i%2==0 else turns[::-1])]),
    "Stress": (114,[f"{key}_{i}_{j}" for i in range(8) for j,key in enumerate(stress)]),
    "Revisit": (114,[f"{key}_{i}_{j}" for i in range(3) for j,key in enumerate(revisit)])
}

if sys.argv[1:] == ["prepare"]:
    subprocess.run([sys.executable,"-B",str(base/"streams.py"),"Desktop"],check=True)
    source=(scratch/"StreamsDesktop.cs.txt").read_text()
    for tag in routes:
        code=source.replace('"SplitDesk','"Normal')
        if tag=="Back":
            code=code.replace("bool backwards=false","bool backwards=true")
        if tag=="Turns":
            code=code.replace("bool repeatTurns=false","bool repeatTurns=true")
        if tag in ("Stress","Revisit"):
            trial=(base/"PierLoad.cs.txt").read_text()
            trial=trial.replace("PierRepeat.tsv","NormalStress.tsv").replace("Clocks.tsv","NormalStressClocks.tsv")
            if tag=="Revisit":
                trial=trial.replace("NormalStress","NormalRevisit").replace("run<8","run<3")
                trial=trial.replace('","'.join(stress),'","'.join(revisit))
            code=source[:source.index(' views=views.Concat(new[]{new[]{"Right"')] + trial + source[source.rindex('}finally{'):]
        assert 'setStreams("Variant");' in code and "Normal"+tag+".tsv" in code
        (scratch/("Normal"+tag+".cs.txt")).write_text(code,newline="\n")
    sys.exit()

def row(*vals):
    return "\t".join(str(round(x,5)) if isinstance(x,float) else str(x) for x in vals)

def describe(samples):
    return [len(samples),sum(t>10 for t in samples),median(samples),sorted(samples)[ceil(.95*len(samples))-1],max(samples)]

report = ["Run\tView\tRenders\tMeanMs\tIntervals\tOver10\tMedianMs\tP95Ms\tMaxMs"]
for tag in sys.argv[1:] or routes:
    n,names=routes[tag]
    seen=defaultdict(list)
    for line in (scratch/("Normal"+tag+".tsv")).read_text(encoding="utf-8-sig").splitlines():
        key,i,begin,submit,batch,finish,elapsed=line.split("\t")
        assert int(i)==len(seen[key]) and int(batch)==min(n-1,int(i)+2)
        t=float(elapsed)
        assert isfinite(t) and t>=0 and abs(sum(seen[key])+t-float(finish)) < .001
        seen[key].append(t)
    assert list(seen)==names and all(len(v)==n for v in seen.values())
    means=[]
    intervals=[]
    for key,values in seen.items():
        avg=sum(values)/n
        means.append(avg)
        steady=values[1:-2]
        intervals.extend(steady)
        report.append(row(tag,key,n,avg,*describe(steady)))
    print(tag,"mean stats",row(*describe(means)),"intervals",row(*describe(intervals)))
    print("Slowest",sorted(zip(means,names),reverse=True)[:4])
if not sys.argv[1:]:
    (base/"NormalTimes.tsv").write_text("\n".join(report)+"\n",newline="\n")
