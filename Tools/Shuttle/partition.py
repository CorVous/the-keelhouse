"""Join only neighbouring bays with the same material, channels and detail steps."""
from pathlib import Path
from collections import defaultdict,Counter
import math,ast,sys
here=Path(__file__).resolve().parent
out=here/'Output'
rows=[r.split('\t') for r in (out/'Exchange.tsv').read_text(encoding='utf-8-sig').splitlines()]
groups=defaultdict(list)
for r in rows:
    if r[19]!='-':groups[r[19]].append(r)
assert len(groups)==348
points={n:ast.literal_eval(g[0][21])for n,g in groups.items()}
def point(g):return points[g[0][19]]
def span(g,k):return float(g[k][20])/float(g[k][25])
def strip(g):
    x,y,z=point(g)
    # Arrange homes along the four canals. Keep market sides and the silk beds separate.
    return sum(x>edge for edge in [-86,-25,9,49,96])
def key(g):return (g[0][1],len(g),g[-1][3],strip(g))
def compatible(g):
    return (g[0][1] in ('The Exchange','Lining','Byssus') and
            all(r[8:13]==['True','True','True','True','False'] and
                r[13:15]==['On','-1'] and r[22]=='None' and
                float(r[7])<70 for r in g) and
            g[-1][18]=='Transform,MeshFilter,MeshRenderer')
def score(block):
    a=[groups[k]for k in block]
    if len(a)>12 or sum(int(g[-1][4])for g in a)>60000:return math.inf
    # Limit both angular size and the spread in original switching distances.
    distance=max(math.dist(point(g),point(h)) for g in a for h in a)
    threshold=min(span(g,0)for g in a)
    reach=min(67,threshold*.32)
    spread=max(max(span(g,i)for g in a)/min(span(g,i)for g in a)-1 for i in range(len(a[0])-1))
    if distance>reach or spread>.3:return math.inf
    return distance/reach+spread
buckets=defaultdict(list)
for name,g in groups.items():
    if compatible(g):buckets[key(g)].append([name])
parts=[]
for k,cells in sorted(buckets.items()):
    while len(cells)>1:
        value,i,j=min((score(x+y),i,j)for i,x in enumerate(cells)for j,y in enumerate(cells)if j<i)
        if math.isinf(value):break
        cells[j]+=cells.pop(i)
    parts.extend(sorted(x)for x in cells if len(x)>1)
parts.sort()
(out/'Proposed.tsv').write_text(''.join('\t'.join(a)+'\n'for a in parts),encoding='utf8')
print(len(parts),sum(map(len,parts)),Counter(map(len,parts)))
print(Counter(groups[k][0][1] for a in parts for k in a))
for a in parts[:4]:print(a)
