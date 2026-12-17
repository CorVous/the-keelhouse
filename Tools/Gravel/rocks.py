# Rebuild only the affected pieces of the existing near and distant meshes.
import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
import struct
import math
from pathlib import Path
from collections import Counter,defaultdict
R=Path('Tools/Gravel')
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


def bodies(i):
 v,t=geo(i)
 w=[tuple(round(k,3)for k in p[:3]) for p in v]
 for block in parts(w,t):
  idx=set(j for tri in block for j in tri)
  yield min(idx),max(idx)+1,len(idx),bounds(v,block)

def gap(x,z):
 best=(1e20,0,0)
 for r in roads:
  a,b,c,d=map(float,[r[3],r[5],r[6],r[8]])
  if abs(a-x)>7:continue
  u=d-b
  l=(16+u*u)**.5
  t=min(1,max(0,((x-a)*4+(z-b)*u)/(l*l)))
  dx=x-a-4*t;dz=z-b-u*t
  best=min(best,((dx*dx+dz*dz)**.5,dx,dz))
 return best
roads=rows(Path('Tools/Loquat/Routes.tsv'))[:232]
def near():
 v,t=geo(1113768112)
 for j in range(0,len(v),56):
  b=v[j:j+56]
  if min(p[1]for p in b)>=17:continue
  if max(p[1]for p in b)<=16.516:continue
  d,dx,dz=min(gap(x,z)for x,y,z,c in b)
  if d<1.065:
   e=[q for a in zip(*(p[:3]for p in b))for q in (min(a),max(a))]
   yield j,d,dx,dz,e

# Translate whole cobbles to the adjacent verge. Preserve the old embedment on flat ground.
def move(d,dx,dz):
 length=1.14-d
 return dx*length/d,-.045-length*.12,dz*length/d
ranges=[]
nearby=list(near())
for j,d,dx,dz,e in nearby:
 ranges.append([0,j,j+56,*move(d,dx,dz)])
far=list(bodies(1442219281))
moves={}
for a,b,n,(x,X,y,Y,z,Z) in far:
 if Y<16.5 or y>17:continue
 def score(row):
  l,h,k,m,o,p=row[4]
  return math.hypot(max(0,l-x,X-h),max(0,k-y,Y-m),max(0,o-z,Z-p))+.15*math.dist([(l+h)/2,(k+m)/2,(o+p)/2],[(x+X)/2,(y+Y)/2,(z+Z)/2])
 row=min(nearby,key=score)
 if score(row)>.095: continue
 j,d,dx,dz,e=row
 assert n==b-a
 for v in range(a,b):assert v not in moves;moves[v]=j
 ranges.append([1,a,b,*move(d,dx,dz)])
v,t=geo(1442219281)
assert all(len({moves.get(j)for j in r})==1 for r in t)
with (R/'Moves.tsv').open('w')as f:
 for line in ranges:print(*line,sep='\t',file=f)
print('Rocks',len(nearby),'proxies',len(set(moves.values())))
print('Unpaired',sorted({j for j,*_ in nearby}-set(moves.values())))
