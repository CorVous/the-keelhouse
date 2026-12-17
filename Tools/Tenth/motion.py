from pathlib import Path
from collections import defaultdict
from statistics import median
root=Path('Tools/Tenth')
import sys
stem='Backtrack' if '--reverse' in sys.argv else 'Motion'
if '--lantern' in sys.argv:stem='Lantern'+stem
q=defaultdict(list)
for l in (root/'Output'/(stem+'.tsv')).read_text().splitlines():
 name,b,submit,total,logic,work,travel=l.split()
 assert int(b)==len(q[name])
 q[name].append((float(total),float(logic),int(work),float(travel)))
assert len(q)==12 and all(len(a)==60 for a in q.values())
lines=['View\tMedianMs\tP95BlockMs\tWorstBlockMs\tAtOrUnder10\tMetresFromStart\tFramesWithPendingWork']
for n,a in q.items():
 v=sorted(r[0] for r in a)
 lines.append(f'{n}\t{median(v):.4f}\t{v[56]:.4f}\t{v[-1]:.4f}\t{sum(t<=10 for t in v)}\t{a[-1][3]:.2f}\t{sum(r[2] for r in a)}')
print(*lines,sep='\n')
print('Total on budget',sum(r[0]<=10 for a in q.values()for r in a))
(root/(stem+'Times.tsv')).write_text('\n'.join(lines)+'\n',newline='\n')
