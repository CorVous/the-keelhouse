"""Determine if intersecting cut fragments are contained by earlier coplanar pairs."""
from pathlib import Path
import sys,csv,struct,math
from collections import defaultdict
out=Path(__file__).parent/'Output'
def read(tag):
    p=out/('Throat'+tag)
    s=p.with_suffix('.bin').read_bytes()
    hits=list(csv.reader(p.with_suffix('.hits').open(),delimiter='\t'))
    return [[q[k:k+3] for k in (0,3,6)] for q in struct.iter_unpack('<9f',s)],hits
def sub(x,y):return (x[0]-y[0],x[1]-y[1],x[2]-y[2])
def cross(x,y):return (x[1]*y[2]-x[2]*y[1],x[2]*y[0]-x[0]*y[2],x[0]*y[1]-x[1]*y[0])
def dot(x,y):return x[0]*y[0]+x[1]*y[1]+x[2]*y[2]
def contains(big,small):
    if big==small:return True
    a,b,c=big
    normal=cross(sub(b,a),sub(c,a));norm=math.sqrt(dot(normal,normal))
    if norm<1e-7:return False
    if any(abs(dot(normal,sub(q,a)))>.001*norm for q in small):return False
    for i,j in [(a,b),(b,c),(c,a)]:
        half=cross(normal,sub(j,i))
        if min(dot(half,sub(q,i)) for q in small)<-.001*math.sqrt(dot(half,half)):return False
    return True
old,prev=read('Before')
tag=sys.argv[1]
new,hits=read(tag)
by_vertex=defaultdict(set)
allids=set()
for row in prev:
    for k in map(int,row[:2]):
        allids.add(k)
        for v in old[k]:by_vertex[v].add(k)
matched=set(tuple(sorted(map(int,row[:2]))) for row in prev)
def match(a,b):
    left=set().union(*(by_vertex[v] for v in a))
    right=set().union(*(by_vertex[v] for v in b))
    if not left:left=allids
    if not right:right=allids
    for i in left:
        if contains(old[i],a):
            for j in right:
                if tuple(sorted((i,j))) in matched and contains(old[j],b):return True
    return False
miss=[row for row in hits if not match(new[int(row[0])],new[int(row[1])])]
print(len(prev),'initial pairs,',len(hits),'after,',len(miss),'without an original containing pair at 1 mm tolerance.')
for row in miss[:4]:print(*row)
