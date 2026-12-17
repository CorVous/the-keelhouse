"""Map the 111 active-view counts to the measured turning blocks."""
from collections import defaultdict
from statistics import median,correlation
from pathlib import Path
root=Path('Tools/Tenth')
out=root/'Output'
def rows(name):return [r.split('\t')for r in (out/name).read_text(encoding='utf-8-sig').splitlines()]
cost={r[0]:list(map(int,r[1:]))for r in rows('Study/Cost.tsv')}
times=defaultdict(list)
submit=defaultdict(list)
for name,mode,j,count,c,t in rows('RefitTimings.tsv'):
 if int(j)<0:continue
 assert int(count)==10 and mode=='Refit'
 times[name].append(float(t))
 submit[name].append(float(c))
assert cost.keys()==times.keys() and len(times)==111 and all(len(v)==4 for v in times.values())
lines=['View\tRenderers\tTriangles\tSubmitMs\tTotalMs']
for name in sorted(cost,key=lambda v:-median(times[v])):
 n,t=cost[name]
 lines.append(f'{name}\t{n}\t{t}\t{median(submit[name]):.4f}\t{median(times[name]):.4f}')
(root/'Sightlines.tsv').write_text('\n'.join(lines)+'\n',newline='\n')
for i,kind in enumerate(['Renderers','Triangles']):
 print(kind,*[round(correlation([d[i] for d in cost.values()],[median(table[k])for k in cost]),3) for table in (submit,times)])
