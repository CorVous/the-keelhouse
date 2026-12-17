# Rebuild only the affected pieces of the existing near and distant meshes.
import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
import struct
import math
from pathlib import Path
from collections import Counter,defaultdict
R=Path('Tools/Companion')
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


paths={}
# The original stream is built from pairs of opposite edge vertices.
def planks(i,axis,sign):
 v,t=geo(i)
 b=max(parts(v,t),key=lambda b:bounds(v,b)[1]-bounds(v,b)[0])
 pairs=[(b[0][0],b[1][2])]+[(q[1],q[2])for q in b[::2]]
 return [tuple(.5*(p+q)for p,q in zip(v[a][:3],v[c][:3]))for a,c in pairs]
a=planks(1186879536,2,-1);b=planks(2101408143,0,1)
assert len(a)==21 and len(b)==63
paths["Windlass"]=a[2:]+[(81,4.6,-236),(81,4.6,-239)]
paths["West return"]=[(81,4.6,-239),(83,4.6,-239),(85,4.6,-239)]+b+[(198,19.08,-265),(200,19.08,-265)]
paths["Slings south"]=[(190,18.4,-265),*b[-4:],(197.5,19.08,-265),(199,19.07,-264.25),(200,18.98,-262),(200,18.6,-252)]
for side in (-1,1):
 paths['West Lock '+str(side)]=[(152,26.294,-698),(164.083,25,-698),(172,25,-698),(174.6,25,-698),(176.4,25,-698+side),(177,25,-698+side*3),(177,25,-698+side*14)]
paths["Pitch"]=[(2017,68.5,1743.04),(2017,71.86,1731),(2017,80.33,1704),(2017,84.5,1687.96)]
paths["Gallery"]=[(1496,66,625),(1513,68.5,625),(1542,68.5,625),(1552,68.5,625)]
paths["Landing"]=[(1544,68.5,633),(1544,68.5,629.25),(1543.5,68.5,627),(1542,68.5,625.35),(1537,68.5,625),(1530,68.5,625)]
paths["Watch"]=[(1943.65,68.5,669),(1943.65,68.5,681),(1944,68.5,684),(1945,68.5,686),(1946.7,68.5,686.5),(1947.234,68.5,685),(1947.234,68.532,684),(1947.234,78.02,649)]
paths["Gale"]=[(1947.234,68.5,699),(1947.234,68.532,684),(1947.234,78.02,649)]
paths["East approach"]=[(1944.82,68.5,670),(1944.82,68.5,684.8),(1944.82,68.5,695)]
with (R/'Routes.tsv').open('w')as fp:
 for i,(label,p) in enumerate(paths.items()):
  for a,b in zip(p,p[1:]):print(i,label,'',*a,*b,sep='\t',file=fp)
