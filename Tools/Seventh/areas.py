"""Summarize every completed course on the final settings, retaining cold starts."""
import csv
from collections import defaultdict
from pathlib import Path

base = Path("Tools/Seventh")
profiles = ("Normal", "Repeat", "Confirm", "Continuous", "Second", "Third")
by_view = defaultdict(list)
by_motion = defaultdict(list)
for profile in profiles:
    with (base / (profile+"Times.tsv")).open(encoding="utf8") as f:
        rows = list(csv.DictReader(f, delimiter="\t"))
    assert len(rows) == 362
    views = [r["View"] for r in rows if r["Run"]=="Sweep"]
    assert len(views) == len(set(views)) == 124
    for r in rows:
        suffix = {"Turns":1, "Stress":2, "Revisit":2}.get(r["Run"],0)
        v = r["View"].rsplit("_",suffix)[0] if suffix else r["View"]
        assert v in views
        by_view[v].append((profile, int(r["Renders"]),float(r["MeanMs"]), int(r["AtLeast7"])))
        # NormalTurns alternates yaw direction each lap. Stress and Revisit always
        # use the same yaw sequence even when one view recurs within a lap.
        reverse = r["Run"] == "Back" or (r["Run"] == "Turns" and int(r["View"].rsplit("_",1)[1])%2 == 1)
        by_motion[v, r["Run"], "Reverse" if reverse else "Forward"].append(by_view[v][-1])

def ms(items):
    return sum(n*t for _,n,t,_ in items)/sum(n for _,n,_,_ in items)

report = []
for v, items in by_view.items():
    assert {k for k,_,_,_ in items} == set(profiles)
    separate=[item for item in items if item[0] in profiles[:3]]
    together=[item for item in items if item[0] in profiles[3:]]
    report.append((v,len(items),sum(n for _,n,_,_ in items),round(ms(items),5),
                   round(ms(separate),5),round(ms(together),5),
                   max(t for _,_,t,_ in items),sum(t>=7 for _,_,t,_ in items),
                   sum(z for _,_,_,z in items)))
assert len(report)==124
report.sort(key=lambda r: -r[3])
with (base/"Areas.tsv").open("w",encoding="utf8",newline="") as f:
    writer=csv.writer(f,delimiter="\t",lineterminator="\n")
    writer.writerow(["Camera","Turns","Renders","AllMs","SeparateMs","ContinuousMs",
                     "WorstTurnMs","TurnsAtLeast7","IntervalsAtLeast7"])
    writer.writerows(report)
for i in [3,4,5]:
    print("Under 7 ms",sum(row[i]<7 for row in report),"of 124. Slowest",
          sorted([(row[i],row[0]) for row in report],reverse=True)[:5])
print("Totals for turns, renders, turns at least 7 ms, intervals at least 7 ms",
      [sum(row[i] for row in report) for i in (1,2,7,8)])
assert len(by_motion) == 274
assert sum(map(len,by_motion.values())) == 362 * len(profiles)
assert all(len(set(i[1] for i in items))==1 for items in by_motion.values())
with (base/"Motions.tsv").open("w",encoding="utf8",newline="") as f:
    writer=csv.writer(f,delimiter="\t",lineterminator="\n")
    writer.writerow(["Camera","Route","Direction","FramesPerTurn","Turns","MeanMs","WorstTurnMs","TurnsAtLeast7"])
    for key,items in sorted(by_motion.items(),key=lambda pair:-ms(pair[1])):
        writer.writerow([*key,items[0][1],len(items),round(ms(items),5),max(i[2] for i in items),sum(i[2]>=7 for i in items)])
print("Motions below 7 ms",sum(ms(items)<7 for items in by_motion.values()),"of",len(by_motion))
if report[0][3] >= 7 or max(map(ms,by_motion.values())) >= 7:
    raise SystemExit(1)
