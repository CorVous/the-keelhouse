# Rebuild only the affected pieces of the existing near and distant meshes.
import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
import struct
import math
from pathlib import Path
from collections import Counter,defaultdict
R=Path('Tools/Pinion')
D=R/'Output'
def rows(p):return [r.split('\t')for r in p.read_text(encoding='utf-8-sig').splitlines()]
def geo(i):
 b=(D/(str(i)+'.bin')).read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f4s',b[8:8+16*n])),list(struct.iter_unpack('<3i',b[8+16*n:]))
def parts(v,t):
 labels={}
 groups=list(range(len(t)))
 def find(i):
  while groups[i]!=i:
   groups[i]=groups[groups[i]]
   i=groups[i]
  return i
 for k,tri in enumerate(t):
  for j in tri:groups[find(k)]=find(labels.setdefault(v[j],k))
 blocks=defaultdict(list)
 for k,tri in enumerate(t):blocks[find(k)].append(tri)
 return list(blocks.values())

src={r[0]:r[1:]for r in rows(D/'Source.tsv')}
def at(i):
 v,t=geo(i)
 return v,t
def bounds(v,t):
 p=[v[j][:3]for tri in t for j in tri]
 return [z for d in zip(*p)for z in (min(d),max(d))]
def groups(i,x,z):
 v,t=geo(i)
 for b in parts(v,t):
  a,h,c,d,e,f=bounds(v,b)
  yield len(b),v[b[0][0]][3].hex()[:6],*(round(k,3)for k in (a-x,h-x,c,d,e-z,f-z))


def addon(i):
 b=(D/(i+'.dat')).read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<6f4s',b[8:8+28*n])),list(struct.iter_unpack('<3i',b[8+28*n:]))
v,t=addon("Iron")
def sweeps(i,y,z):
 base,idx=geo(i)
 # Each triangle remains inside this cylinder during rotation about X.
 for tr in idx:
  p=[base[j]for j in tr]
  x=[q[0]-1664 for q in p]
  yield round(min(x),4),round(max(x),4),max(math.hypot(q[1]-93-y,q[2]+1292-z) for q in p)
summary=[]
for i,y,z in [(1632887591,1.3475,-.2299),(1074082264,2.9375,3),(1241580483,21.5,3)]:
 bins=defaultdict(float)
 for a,b,d in sweeps(i,y,z):bins[a,b]=max(d,bins[a,b])
 print(i,len(bins))
 hit=[]
 for j,tr in enumerate(t):
  a,b,l,h,u,w=bounds(v,[tr])
  dist=math.hypot(max(0,l-y,y-h),max(0,u-z,z-w))
  for (x0,x1),r in bins.items():
   if x0-.002<b and x1+.002>a and dist<r+.002:hit.append((j,tuple(round(n,2) for n in (a,b,l,h,u,w,x0,x1,r,dist))));break
 print(len(hit),hit[:2])
 summary.append((i,len(bins),len(hit)))

assert len(summary)==3 and all(v[2]==0 for v in summary)
