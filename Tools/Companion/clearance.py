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

# Sample the underside directly over the sloping boardwalk every 4 cm.
def triangles(key,fn):
 v,t=geo(key)
 for tri in t:
  pts=[v[j] for j in tri]
  if not any(88<a<104 and -253<z<-237 for a,y,z,c in pts):continue
  if not fn(pts):continue
  (x,y,z,_),(u,b,w,_),(i,d,k,_)=pts
  det=(u-x)*(k-z)-(i-x)*(w-z)
  if abs(det)<1e-8:continue
  yield min(x,u,i),max(x,u,i),min(z,w,k),max(z,w,k),x,y,z,(u-x,w-z,i-x,k-z,b-y,d-y,det)
def height(items,a,c):
 for lo,hi,p,q,x,y,z,(u,w,i,k,b,d,det) in items:
  if not lo<=a<=hi or not p<=c<=q:continue
  dx=a-x;dz=c-z
  l=(dx*k-dz*i)/det;r=(dz*u-dx*w)/det
  if min(l,r,1-l-r)>-1e-6:yield y+l*b+r*d
planks=list(triangles(2101408143,lambda p:all(k[3][:3]==bytes.fromhex("644238")for k in p)))
shell=[]
for key in (680835535,1713467099):
 v,t=geo(key)
 def moved(j):
  x,y,z,c=v[j]
  return math.hypot(x-96,z+244)<10 and y<35
 # The only faces changing length should belong to the stays.
 spans=[tri for tri in t if len(set(map(moved,tri)))>1]
 assert all(all(v[j][3][:3]==bytes.fromhex("34434b")for j in tri)for tri in spans)
 print(key,len(spans),'triangles with fixed upper ends')
 shell.extend(triangles(key,lambda p:all(0<y<9.5 and math.hypot(x-96,z+244)<10 for x,y,z,c in p)))
out=[]
for row in rows(R/'Routes.tsv'):
 if row[1]!='West return' or not 88<float(row[3])<103:continue
 x,y,z,u,v,w=map(float,row[3:]);h=math.hypot(x-u,w-z);n=math.ceil(h/.04)
 for j in range(n):
  for s in [-.52,0,.52]:
   a=x+(u-x)*j/n+(w-z)*s/h
   c=z+(w-z)*j/n+(x-u)*s/h
   cap=min(height(shell,a,c),default=None)
   if cap is None:continue
   road=max(height(planks,a,c))
   out.append((a,c,s,road,cap-road,cap-road+1.34))
print(len(out),'hits, lowest sampled clearance',min(out,key=lambda q:q[-1]))
assert len(out)>30 and min(r[-1]for r in out)>2.6
with (D/'Clearance.tsv').open('w') as f:
 print('x','z','lane_m','deck_y','before_m','after_m',sep='\t',file=f)
 for line in out:print(*line,sep='\t',file=f)
