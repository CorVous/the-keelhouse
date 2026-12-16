import sys,math
from pathlib import Path
sys.path.insert(0,'Tools/Winnow')
import boards
boards.out=Path('Tools/Sills/Output')
p,q=boards.get("1")
def tri(k):return [p[i]for i in q[k]]
def strip(k):
 a,b,c=tri(k+4)
 return abs(math.dist(a,b)-.34)<.001 and abs(math.dist(a,tri(k+2)[0])-.14)<.001 and len(set(i for t in q[k:k+16]for i in t))>=26
def contact(t,deck):
 a,b,c=tri(deck+4)
 def minus(a,b):return [u-v for u,v in zip(a,b)]
 def dot(a,b):return sum(x*y for x,y in zip(a,b))
 u=minus(b,a);v=minus(c,b)
 g=minus(t,a)
 i=dot(g,u)/dot(u,u)
 h=(g[0]*v[0]+g[2]*v[2])/(v[0]*v[0]+v[2]*v[2])
 return i,h,g[1]-h*v[1]
def choose():
 for k in range(16,len(q)-15,8):
  if not strip(k):continue
  for deck in [k-16,k-48]:
   if deck<0:continue
   a,b,c=tri(deck+4)
   if math.dist(a,b)<1.1 or abs(a[1]-b[1])>.0006 or math.hypot(c[0]-b[0],c[2]-b[2])<.2:continue
   tests=[contact(t,deck)for t in tri(k+4)+tri(k+5)]
   if all(0<=x<=1 and 0<=y<=1 and -.03<=d<=.065 for x,y,d in tests):
    yield k,deck,min(d for x,y,d in tests),max(d for x,y,d in tests)
    break
def mid(a,b):return tuple((x+y)/2 for x,y in zip(a,b))
def add(a,b,f):return tuple(x+f*y for x,y in zip(a,b))
def dir2(a,b):
 l=math.hypot(b[2]-a[2],b[0]-a[0])
 return ((b[0]-a[0])/l,0,(b[2]-a[2])/l)
def dot(a,b):return sum(x*y for x,y in zip(a,b))
def ends():
 for k in sorted(set(r[1]for r in choose())):
  a,b,c=tri(k+4);d=tri(k+5)[2]
  u=dir2(b,c);s=mid(a,b);t=mid(c,d)
  for j,h,z,w in [(0,s,u,math.dist(a,b)),(1,t,tuple(-q for q in u),math.dist(d,c))]:yield k,j,add(h,z,.065),z,w
def butt():
 es=list(ends())
 def slope(i):
  a,b,c=tri(i+4);return abs((c[1]-b[1])/math.hypot(c[0]-b[0],c[2]-b[2]))
 for k,j,o,u,w in es:
  for m,n,t,v,h in es:
   if m<=k or math.dist(o,t)>.01 or dot(u,v)>-.95:continue
   shift=max(w,h)*.5*math.sqrt(max(0,1+dot(u,v))/(1-dot(u,v)))
   limit=(shift+.065)*max(slope(k),slope(m))
   if limit>.05 or limit==0:continue
   # Bisect each bend in plan. Use exactly the same seam for both surfaces.
   origin=mid(o,t);f=dir2(v,u)
   tangent=(-f[2],0,f[0])
   yield (k,j,m,n,*origin,*tangent,w/(2*dot(f,u)),h/(2*dot(f,u)),limit)
if __name__=='__main__':
 import csv
 items=list(choose());assert len(items)==168
 for k,deck,lo,hi in items:
  vs=set(j for t in q[k:k+16]for j in t)
  assert len(set(p[i]for i in vs))<=14
  assert max(p[j][1]for j in vs)-max(t[1]for t in tri(k+4))<.001
  assert min(p[j][1]for j in vs)>min(t[1]for t in tri(k+4))-.141
 with (boards.out.parent/'Curbs.tsv').open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(items)
 print(len(items),sum(math.dist(*tri(k+4)[1:]) for k,d,a,b in items))
 import collections
 pairs=list(butt());keys=[i for k,j,m,n,*_ in pairs for i in [(k,j),(m,n)]]
 assert len(set(keys))==len(keys)
 with (boards.out.parent/'Seams.tsv').open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(pairs)
 print(len(pairs),'seams')
