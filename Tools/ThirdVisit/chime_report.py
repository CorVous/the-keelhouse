"""Summarize the separate Chime experiment. Do not modify course scores."""
from pathlib import Path
import csv, statistics as st, shutil, math
from interval_clock import split_clock, validate
t=Path(__file__).resolve().parent
dest=t/'Evidence/Chime'
dest.mkdir(exist_ok=True)
for path in ['Chime.txt','Chime/Trace.tsv']:
    p=t/'Output'/path
    if p.exists():shutil.copyfile(p,dest/p.name)
validate()
groups={}
with (dest/'Trace.tsv').open(encoding='utf-8-sig') as f:
    for k,cycle,slot,i,b,start,render,after,wait,end,delta,g0,g2 in csv.reader(f,delimiter='\t'):
        a=groups.setdefault((k,int(cycle),int(slot)),[])
        assert int(i)==len(a)
        a.append((float(start),float(after),int(b),float(end),float(delta),float(render),float(wait),int(g0),int(g2)))
assert len(groups)==90 and sum(map(len,groups.values()))==9510
def write(name,title,data):
    with (dest/(name+'.tsv')).open('w',newline='',encoding='utf8') as f:
        w=csv.writer(f,delimiter='\t',lineterminator='\n')
        w.writerow(title.split())
        for row in data:w.writerow([round(v,6) if isinstance(v,float) else v for v in row])
by_site={}
turns=[]
outliers=[]
for (k,cycle,slot),r in groups.items():
    assert len(r)==(39 if k=='Lark' else 114)
    details=[]
    for i,(active,sub,other) in enumerate(split_clock([item[:5] for item in r])):
        s,a,b,e,d,render,wait,g0,g2=r[i]
        assert s<=render<=a and r[b][1]<=wait<=e
        draw=sum(r[j][5]-r[j][0] for j in active)
        parts=[d,draw,sub-draw,e-wait,other-(e-wait),g0,g2]
        assert min(parts)>=-.0002
        details.append(parts)
        if d>=10 or (k=='Intake' and i==82):
            outliers.append([k,cycle,slot,i,','.join(map(str,active)),*parts])
    by_site.setdefault(k,[]).append(details)
    turns.append([k,cycle,slot,st.mean(p[0] for p in details),*[p[0] for p in details[:3]],max(p[0] for p in details[3:])])
assert all(len(v)==10 for v in by_site.values())
write('SpikesAndIntake','view cycle slot index submitted interval_ms render_ms request_ms wait_ms rest_ms gc0 gc2',outliers)
write('Turns','view cycle slot inclusive_mean_ms first_ms second_ms third_ms later_max_ms',turns)
summary=[]
for k,series in by_site.items():
    later=[v for turn in series for v in turn[3:]]
    ds=sorted(v[0] for v in later)
    allrows=[v for turn in series for v in turn]
    summary.append([k,len(allrows),st.mean(v[0] for v in allrows),sum(st.mean(v[0] for v in turn)<5 for turn in series),
                    sum(v[0]>=10 for v in allrows),sum(v>=10 for v in ds),st.median(ds),ds[math.ceil(.95*len(ds))-1],max(ds),
                    *[st.mean(v[i] for v in later) for i in range(1,5)],*[sum(v[i] for v in allrows) for i in [5,6]]])
write('Sites','view n inclusive_ms turns_under_5 over_eq10 later_over_eq10 later_median later_p95 later_peak later_render_mean later_request_mean later_wait_mean later_rest_mean gc0 gc2',summary)
print((dest/'Sites.tsv').read_text())
