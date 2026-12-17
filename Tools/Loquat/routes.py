# Rebuild only the affected pieces of the existing near and distant meshes.
import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
import struct
import math
from pathlib import Path
from collections import Counter,defaultdict
R=Path('Tools/Loquat')
D=R/'Output'
def rows(p):return [r.split('\t')for r in p.read_text(encoding='utf-8-sig').splitlines()]
def geo(i):
 b=(D/(str(i)+'.bin')).read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f4s',b[8:8+16*n])),list(struct.iter_unpack('<3i',b[8+16*n:]))

v,t=geo(1758059183)
routes={}
for j,side in enumerate(('South','North')):
 pts=[]
 for x in range(1000,1465,4):
  zz=sorted(set(z for a,y,z,c in v if a==x))
  assert len(zz)==4
  pts.append((x,16.5,sum(zz[2*j:2*j+2])/2))
 routes[side]=pts
for x in (1012,1160,1240,1368,1452):
 k=(x-1000)//4
 routes[str(x)]=[routes['South'][k],routes['North'][k]]
routes['Orchard']=[(x,11+min(x-191,0)*5/88,160) for x in (143,165,180,191,192.4)]+[(196,11.04,160),(201,11.04,160),(205,11.04,158.8),(207.65,11.04,156),(207.65,11.04,149),(207.65,11,145.5)]
routes['Seed']=[(87,5.52+(z-132.9)*.052, z)for z in (128,132.9,135.2,142)]
with (R/'Routes.tsv').open('w')as fp:
 for i,(label,p) in enumerate(routes.items()):
  for a,b in zip(p,p[1:]):print(i,label,'',*a,*b,sep='\t',file=fp)
