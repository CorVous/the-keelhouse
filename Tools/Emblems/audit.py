"""Report serialized changes to the Exchange and the minimum route-to-post distances."""
from pathlib import Path
import ast,sys,re,math,subprocess
from collections import Counter
from itertools import pairwise
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Range'))
from verify import split
project=here.parents[1]
scene='Assets/Scenes/Keelhouse.unity'
before=split(subprocess.check_output(['git','show','85059c2a:'+scene],cwd=project))
after=split((project/scene).read_bytes())
assert not before.keys()-after.keys()
changes=[k for k in before if before[k]!=after[k]]
print('Modified',changes[:3],len(changes))
assert len(changes)==1
t,i=changes[0]
assert t==4
assert b'm_Name: The Exchange and the long court\n' in after[1,int(re.search(rb'm_GameObject: {fileID: (\d+)',after[t,i])[1])]
added=after.keys()-before.keys()
counts=Counter(k[0]for k in added)
print(counts)
assert counts=={1:24,4:24,205:8,33:16,23:16,65:7}
def old_children(m):
    return b'' if (4,int(m[1])) in added else m[0]
assert re.sub(rb'(?m)^  - {fileID: (\d+)}\n',old_children,after[t,i])==before[t,i]
for k in added:
    if k[0]==205:assert b'screenRelativeHeight: 0\n'in after[k]
from model import centre,umbrellas
posts=[]
for t,i in added:
    if t!=65:continue
    assert b'm_Size: {x: 0.16, y: 2.78, z: 0.16}' in after[t,i]
    go=int(re.search(rb'm_GameObject: {fileID: (\d+)',after[t,i])[1])
    tf=int(re.search(rb'component: {fileID: (\d+)',after[1,go])[1])
    pt=re.search(rb'm_LocalPosition: {x: (.*?), y: (.*?), z: (.*?)}',after[4,tf])
    posts.append(tuple(map(float,pt.groups())))
paths=[]
for r in (project/'Concepts/Keelhouse/Lace/Paths.tsv').read_text(encoding='utf-8-sig').splitlines():
    key,*data=r.split('\t')
    for p,q in pairwise(map(ast.literal_eval,data)):
        if min(p[1],q[1])<4.78:paths.append((key,p,q))
def distance(x,z,p,q):
    u,w=x-p[0],z-p[2]
    a,b=q[0]-p[0],q[2]-p[2]
    t=max(0,min(1,(u*a+w*b)/max(1e-12,a*a+b*b)))
    return math.hypot(u-t*a,w-t*b)
rows=[]
for i in sorted(umbrellas):
    x,z,f=centre(i)
    assert min(math.dist(v,(x,3.39,z)) for v in posts)<.0001
    gap,key=min((distance(x,z,p,q),k)for k,p,q in paths)
    assert gap>2.19
    rows.append(f'{i}\t{x:.3f}\t{z:.3f}\t{gap:.3f}\t{key}')
print(*rows,sep='\n')
(here/'Output/Clearance.tsv').write_text('\n'.join(rows)+'\n')
