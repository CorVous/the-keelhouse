from pathlib import Path
from statistics import median
from collections import defaultdict
import sys

root=Path("Tools/Tenth")
tag=sys.argv[1] if len(sys.argv)>1 else 'Spar'
assert tag in ('Fold','FoldWide','FoldStone','FoldFinal','Spar','Dowel','Spline')
def read(name):
    return [r.split('\t') for r in (root/'Output'/(tag+name+'.tsv')).read_text().splitlines()]

items=read('Models')
print('Models, triangles before and after, vertices before and after',len(items),*[sum(int(r[i])for r in items) for i in range(3,7)])
samples=read('Pixels')
assert len(samples)==112
print('Channel difference >12',sum(int(r[1])for r in samples))
print('Largest area',max(samples,key=lambda r:int(r[1])))
t=defaultdict(dict)
for v,k,i,n,sub,total in read('Time'):
    assert n=='10'
    t[v,i][k]=float(total)
rows=defaultdict(list)
for (v,i),p in t.items():
    rows[v].append((p['Authored'],p['Variant']))
    rows["All"].append(rows[v][-1])
lines=["View\tPairs\tFaster\tMedianSavingMs\tPassBefore\tPassAfter\tMedianBefore\tMedianAfter\tWorstBefore\tWorstAfter"]
for k,g in rows.items():
    a,b=zip(*g)
    vals=[k,len(g),sum(x>y for x,y in g),round(median(x-y for x,y in g),4),sum(x<=10 for x in a),sum(x<=10 for x in b),round(median(a),3),round(median(b),3),round(max(a),3),round(max(b),3)]
    lines.append('\t'.join(map(str,vals)))
print('\n'.join(lines))
if len(t) in (36,60,120):
    (root/(tag+'Times.tsv')).write_text('\n'.join(lines)+'\n',newline='\n')
