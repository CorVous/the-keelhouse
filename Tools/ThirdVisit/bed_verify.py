"""Check exported build geometry via topology and through-rays independent of the reducer."""
from pathlib import Path
import numpy as np
import collections
import sys
d=Path(__file__).resolve().parent/'Output'/sys.argv[1]
def read(path):
 with path.open('rb') as f:
  n,m=np.fromfile(f,dtype='<i4',count=2)
  p=np.fromfile(f,dtype='<f4',count=3*n).reshape(-1,3).astype(float)
  t=np.fromfile(f,dtype='<i4',count=m).reshape(-1,3)
  assert not f.read() and np.isfinite(p).all() and t.min()==0 and t.max()==len(p)-1
 return p,t
def parts(file):
 p,t=read(file)
 adj=[set() for _ in p]
 directed=set()
 for a,b,c in t.tolist():
  for x,y in ((a,b),(b,c),(c,a)):
   assert (x,y) not in directed and x!=y
   adj[x].add(y)
   directed.add((x,y))
 assert all((y,x) in directed for x,y in directed)
 pending=set(range(len(p)))
 while pending:
  init=pending.pop()
  todo=[init]
  found=[init]
  while todo:
   a=todo.pop()
   for b in adj[a]:
    if b in pending:
     pending.remove(b);todo.append(b);found.append(b)
  ii=np.array(sorted(found))
  faces=t[np.isin(t[:,0],ii)]
  assert len(faces)==2*len(ii)
  tri=p[faces]
  assert np.linalg.norm(np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0]),axis=1).min()>1e-8
  yield p[ii],tri
def crosses(tri,plane,coords):
 a,b,c=tri[:,:,plane].transpose(1,0,2)
 ab=b-a;ac=c-a
 def det(x,y):return x[...,0]*y[...,1]-x[...,1]*y[...,0]
 denom=det(ab,ac)
 good=np.abs(denom)>1e-10
 denom[~good]=1.
 for test in coords:
  aq=np.array(test)-a
  u=det(aq,ac)/denom;v=det(ab,aq)/denom
  if (good&(u>=-1e-9)&(v>=-1e-9)&(u+v<=1+1e-9)).any():yield test
def pathcheck(points,tri):
 # The tallest arch of the first ring is on the walk. Use the midpoint
 # of its opposed jamb curves. Probe inside the pedestrian envelope.
 x,y,z=(points[0]+points[36])/2
 base=points[:72,1].min()+1.33
 through=[(base+h,z+dz) for h in (.2,.9,1.65,2.1) for dz in (-.67,-.3,.0,.3,.67)]
 air=[(x+dx,z+dz) for dx in (-.45,0,.45) for dz in (-.45,0,.45)]
 return list(crosses(tri,[1,2],through)),list(crosses(tri,[0,2],air))
records=[]
for g,count,levels in ((4,10,3),(9,10,2),(23,4,3)):
 ref=None
 for l in range(levels):
  values=[v for f in sorted(d.glob('Beds%dL%dM*.bin'%(g,l))) for v in parts(f)]
  assert len(values)==count,(g,l,len(values))
  if not l:ref=values
  for idx,(pts,orig) in enumerate(ref):
   p,tri=min(values,key=lambda q:np.linalg.norm(pts.mean(0)-q[0].mean(0)))
   assert len(pts)==2520 and set(map(tuple,p))<=set(map(tuple,pts))
   a,b=pathcheck(pts,tri)
   records.append((g,l,idx,len(p),len(tri),len(a),len(b)))
   if a or b: print('obstruction',records[-1])
(d/'Openings.tsv').write_text('group\tlevel\tshell\tpoints\tfaces\tpassageBlocked\tventBlocked\n'+''.join('\t'.join(map(str,r))+'\n' for r in records))
print(len(records),'shell profiles',len(records)*29,'rays')
assert len(records)==62 and all(r[-2:]==(0,0) for r in records)
walk=[s.split('\t') for s in (d/'Walk.tsv').read_text().splitlines()]
print(len(walk),'sides',sum(int(r[3])!=0 for r in walk),'vary')
assert len(walk)==80 and all(int(r[3])==0 for r in walk)

