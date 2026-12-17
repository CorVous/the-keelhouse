# Rebuild only the affected pieces of the existing near and distant meshes.
import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
import struct
import math
from pathlib import Path
from collections import Counter,defaultdict
R=Path('Tools/Clearway')
D=R/'Output'
def rows(p):return [r.split('\t')for r in p.read_text(encoding='utf-8-sig').splitlines()]
paths=rows(R/'Routes.tsv')
def load(tag):return rows(D/(tag+'Hits.tsv'))
def locate(r):
 s=paths[int(r[0])];a,b=[tuple(map(float,s[k:k+3]))for k in (3,6)]
 step=.5*(float(r[5])+float(r[6]))/math.hypot(b[0]-a[0],b[2]-a[2])
 pos=tuple(i+(j-i)*step for i,j in zip(a,b))
 return s[1],pos,a,b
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

src={int(r[0]):r[1:]for r in rows(D/'Source.tsv')}
def at(i):
 v,t=geo(i)
 return v,t
sites=[(114,326,426667963,1638311545),(81.70341,198,2143382662,597062459),(73.28483,260,1238414765,1895515279)]
def bounds(v,t):
 p=[v[j][:3]for tri in t for j in tri]
 return [z for d in zip(*p)for z in (min(d),max(d))]
def groups(i,x,z):
 v,t=geo(i)
 for b in parts(v,t):
  a,h,c,d,e,f=bounds(v,b)
  yield len(b),v[b[0][0]][3].hex()[:6],*(round(k,3)for k in (a-x,h-x,c,d,e-z,f-z))

out=[]
class Part:
 def __init__(self,i):
  self.i=i;self.v,self.t=geo(i)
  attr=list(struct.iter_unpack('<7f',(D/f'{i}.attr').read_bytes()))
  self.orig=[(*a,*b)for a,b in zip(self.v,attr)]
  self.all=[];self.d={};self.idx=[]
 def add(self,q):
  if q not in self.d:self.d[q]=len(self.all);self.all.append(q)
  return self.d[q]
 def face(self,q):
  ids=[self.add(p)for p in q]
  for j in range(2,len(q)):
   tri=ids[0],ids[j-1],ids[j]
   if len(set(tri))==3:self.idx.append(tri)
 def copy(self,tr,move=None):
  q=[self.orig[i]for i in tr]
  if move:q=[(*move(*p[:3]),*p[3:])for p in q]
  self.face(q)
 def after(self,tr,x):
  src=[self.orig[j]for j in tr]
  p=src[-1];q=[]
  for a in src:
   if (p[0]<x)!=(a[0]<x):
    t=(x-p[0])/(a[0]-p[0])
    u=tuple(s+(w-s)*t if i!=3 else bytes(round(j+(k-j)*t)for j,k in zip(s,w))for i,(s,w)in enumerate(zip(p,a)))
    q.append(u)
   if a[0]>=x:q.append(a)
   p=a
  if q:self.face(q)
 def poly(self,points,c,grain=None):
  a,b,d=points[:3];n=(b-a).cross(d-a).unit()
  self.face([(*p,bytes.fromhex(c+'ff'),*n,*(grain[i] if grain else (0,0,0,0)))for i,p in enumerate(points)])
 def box(self,p,w,h,d,c):
  a=X*(w/2);b=Y*(h/2);k=Z*(d/2)
  for _ in range(3):
   for s in (1,-1):
    n=p+k*s;r=[n-a-b,n+a-b,n+a+b,n-a+b]
    self.poly(r if s>0 else r[::-1],c)
   a,b,k=b,k,a
 def plank(self,a,b,c,d,hue,i):
  # a to b follows the grain. Both ends may flare with the fan.
  w=math.dist(a,b);u=math.dist(d,c)
  self.poly([a,b,c,d],hue,[(0,i+.013,w,41),(w,i+.013,w,41),(u,i+.987,u,41),(0,i+.987,u,41)])
 def write(self,role='patch'):
  assert len(self.all)<65535
  with (D/f'{self.i}{role}.dat').open('wb')as f:
   f.write(struct.pack('<ii',len(self.all),len(self.idx)*3))
   for p in self.all:f.write(struct.pack('<3f4s7f',*p))
   for tri in self.idx:f.write(struct.pack('<3i',*tri))
  out.append((self.i,role,len(self.all),len(self.idx)))
oak='835038';ink='163d41';teal='236566';brass='e3b960';ivory='ffedbf';red='963d2e'
guards=[]
for x,z,i,j in sites:
 lean=-2.8/25.7152 if z==260 else 0
 slope={260:-.75/25.7152,326:-.3/13,198:.09/(94-x)}[z]
 def line(u):return z+lean*u
 centre=line(4.26)
 guards.append((i,x+4.26,z,centre-1.64,centre+1.64))
 for k in (i,j):
  m=Part(k)
  cuts=0
  for group in parts(m.v,m.t):
   a,h,c,d,e,f=bounds(m.v,group)
   if x+4.1<a and h<x+4.4 and c>2.03 and d>2.08 and z-4.2<e and f<z+4.2:
    if f-e>7:
     cuts+=1
     for sign in (-1,1):
      end=z+sign*4.175
      toe=centre+sign*1.73
      for tri in group:m.copy(tri,lambda u,y,w:(u,y,end+(toe-end)*abs(w-end)/8.35))
     continue
    if abs((e+f)/2-z)<3:
     mean=(e+f)/2;sign=-1 if mean<z else 1
     dest=centre+sign*1.73
     if abs(mean-z)>2:dest=(dest+z+sign*4.175)*.5
     for tri in group:m.copy(tri,lambda u,y,w:(u,y,w-mean+dest))
     continue
   for tri in group:m.copy(tri)
  assert cuts==(4 if k==i else 3),(k,cuts)
  for s in (-1,1):
   p=V(x+4.26,3.133,centre+s*1.73)
   m.box(p,.21,.063,.21,brass)
   m.box(p+Y*.05,.132,.041,.132,teal)
   if k==i:m.box(p+Y*.079,.061,.021,.061,ivory)
  # Enamel arrow set into the threshold following the existing pier palette.
  p=V(x+4.278,2.047,centre)
  m.box(p,.436,.007,1.16,red if z==326 else ink)
  for s in (-1,1):
   m.box(p+Z*(s*.492)+Y*.006,.432,.006,.036,brass)
  m.poly([p+V(-.136,.007,-.22),p+V(-.136,.007,.22),p+V(.14,.007,0)],ivory)
  # Ramp is level at the sill. End heights follow the original walkway.
  end=7.55 if z!=198 else 5.21
  def level(u):
   r=(u-4.487)/(end-4.487)
   return 2.055+(2+slope*end+.026-2.055)*r
  def edge(u,s):return V(x+u,level(u),line(u)+s*(1.64*math.hypot(1,lean)))
  def rib(u,s):return edge(u,s)-Y*.148
  n=(10 if z!=198 else 3)if k==i else 2
  for l in range(n):
   a=4.487+(end-4.487)*l/n;b=4.487+(end-4.487)*(l+1)/n
   m.plank(edge(a,-1),edge(a,1),edge(b,1),edge(b,-1),['bb8050','9b603a','b57348','a56a3f'][l%4],601+l)
  for s in (-1,1):
   rr=[edge(4.487,s),rib(4.487,s),rib(end,s),edge(end,s)]
   m.poly(rr if s<0 else rr[::-1],oak)
  m.write()
  if k==i and z!=198:
   b=Part(i)
   def q(u,s):return V(x+u,2.009 if u<5 else 2+slope*u,line(u)+s*1.64*math.hypot(1,lean))
   b.poly([q(4.5,-1),q(4.5,1),q(end,1),q(end,-1)],oak)
   b.write('grade')
# Trim the gently ascending southern bridge inside the deck on all levels.
for i in [1679275056,1855195371,197491703]:
 m=Part(i)
 for tri in m.t:
  v=[m.v[j]for j in tri]
  if all(81.65<p[0]<90 and abs(p[2]-198)<1.8 and 2<p[1]<2.15 for p in v):m.after(tri,81.70341+4.49)
  else:m.copy(tri)
 m.write()
(D/'Guards.tsv').write_text(''.join('\t'.join(map(str,r))+'\n'for r in guards))
# Two 3.28 m walks previously began at the same point. Replank as a
# single flare until the inner edges part. Keep the outside string lines.
start=609.666;split=624.25
def edge(x,s):
 slope=-.09283 if s<0 else .08368
 return 3430.277+slope*(x-605.1659)+s*1.64*math.hypot(1,slope)
def rim(x,s,h):return V(x,h,edge(x,s))
def slab(m):
 m.poly([rim(start,-1,14.39),rim(start,1,14.39),rim(split,1,14.39),rim(split,-1,14.39)],'90674b')
 m.poly([rim(start,1,14.14),rim(start,-1,14.14),rim(split,-1,14.14),rim(split,1,14.14)],'5e4634')
 for s in (-1,1):
  q=[rim(start,s,14.39),rim(start,s,14.14),rim(split,s,14.14),rim(split,s,14.39)]
  m.poly(q if s>0 else q[::-1],'5e4634')
 m.box(V(split-.055,14.27,3430.19),.128,.26,.6,'5e4634')
def flare(m,level):
 n=[46,11,4][level]
 for k in range(n):
  a=start+(split-start)*k/n;b=start+(split-start)*(k+1)/n
  hue=['966849','af7956','91613e','915f3d','b98458','946545','a3724e'][k%7]
  m.plank(rim(a,-1,14.409),rim(a,1,14.409),rim(b,1,14.409),rim(b,-1,14.409),hue,742+k)
 # A single bound bollard at the point of separation.
 p=V(623.755,14.39,3430.19)
 m.box(p-Y*9.66,.293,21.46,.293,'5e4634')
 for y,d,h,c in [(.101,.382,.172,ink),(.202,.344,.044,brass),(.84,.313,.081,teal),(1.04,.366,.094,teal),(1.104,.279,.049,brass)]:
  m.box(p+Y*y,d,h,d,c)
 if level<2:
  for s in (-1,1):
   m.box(p+Y*.645+X*(s*.148),.021,.115,.15,brass)
 # Paired chevrons in a small brass-rimmed inlay before the fork.
 c=V(621.5,14.416,3430.19)
 m.box(c,1.13,.016,1.13,brass)
 m.box(c+Y*.01,1.034,.012,1.034,ink)
 for s in (-1,1):
  a=c+Z*(s*.27)+Y*.021
  m.poly([a+V(-.023,0,-.15),a+V(-.023,0,.15),a+X*.35],ivory)
  m.box(a-X*.158,.287,.006,.078,teal if s<0 else brass)
for sign,ids in [(-1,[549611882,1970938074,1568556239,1551366430]),(1,[572608447,1869129744,1156952956,1304299379])]:
 for level,i in enumerate(ids,-1):
  m=Part(i)
  for tr in m.t:
   pts=[m.v[j] for j in tr]
   if min(p[0]for p in pts)>=split:m.copy(tr);continue
   if level<0 or all(abs(p[1]-14.409)<.004 for p in pts):
    m.after(tr,split);continue
   # Keep all outer rails and connections to the swimming stair.
   if all(abs(p[2]-edge(p[0],sign))<.34 for p in pts):
    m.copy(tr);continue
   if max(p[0]for p in pts)<623.94:continue
   # Ropes start inside the single post.
   m.after(tr,623.79)
  if sign<0:
   if level<0:slab(m)
   else:flare(m,level)
  m.write()
(D/'Changes.tsv').write_text(''.join('\t'.join(map(str,r))+'\n'for r in out))
print(len(out),sum(r[3]for r in out),'triangles')
