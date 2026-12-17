# Mesh and grouping primitives adapted from the White Beds in Tools/Holdfast.
import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Soffit')
D=shop.D=root/'Output'
def table(name):return [row.split('\t')for row in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
from math import sin,cos,tau,pi
def mix(a,b,t):return a+(b-a)*t
class Mesh:
 def __init__(self):
  self.p=[];self.t=[]
 def loop(self,points,color):
  n=len(self.p)
  for i,v in enumerate(points):
   c=color[i]if isinstance(color,list)else color
   if len(c)==6:
    depth=max(0,min(1,(-v[1]-1)/21))
    shade=(.98-.22*depth,.99-.11*depth,1-.035*depth)
    color4=bytes([round(x*y)for x,y in zip(bytes.fromhex(c),shade)]+[255])
   else:color4=bytes.fromhex(c)
   self.p.append((*v,color4))
  return list(range(n,len(self.p)))
 def strip(self,s,t):
  for i in range(len(s)):
   self.t.extend([(s[i-1],s[i],t[i]),(s[i-1],t[i],t[i-1])])
 def cap(self,s):
  self.t.extend((s[0],s[j-1],s[j])for j in range(2,len(s)))
 def write(self,k):
  assert self.p and self.t
  with (D/(k+'.dat')).open('wb')as f:
   f.write(struct.pack('<2i',len(self.p),len(self.t)*3))
   for v in self.p:f.write(struct.pack('<3f4s',*v))
   for t in self.t:f.write(struct.pack('<3i',*t))
def rod(m,a,b,r,c,n=7,r2=None,cc=None):
 # Ring coordinates follow a right-handed frame about the axis.
 d=(b-a).unit();u=d.cross(Y if abs(d[1])<.97 else X).unit();v=d.cross(u)
 radial=[u*cos(tau*i/n)+v*sin(tau*i/n)for i in range(n)]
 x=m.loop([a+q*r for q in radial],c);y=m.loop([b+q*(r2 or r)for q in radial],cc or c)
 m.strip(x,y);m.cap(x[::-1]);m.cap(y)


def cube(m,p,a,b,c,colour):
 for _ in range(3):
  for s in (1,-1):
   v=p+c*s
   t=m.loop([v-a-b,v+a-b,v+a+b,v-a+b],colour)
   m.cap(t if a.cross(b).dot(c)*s>0 else t[::-1])
  a,b,c=b,c,a

from pathlib import Path
import struct,math
D=Path('Tools/Soffit/Output')
def geo(id):
 b=(D/f'{id}.bin').read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f',b[8:8+n*12])),list(struct.iter_unpack('<3i',b[8+n*12:]))

def table(s):return [r.split('\t')for r in (D/(s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
rows=table('Input')
def plate(i):
 return geo(next(r[0]for r in rows if r[2]==f'Stairs Sea fan {i} shale'))
def beam(m,a,b,r,c,w=None):
 d=b-a;u=d.cross(Y if abs(d.unit()[1])<.95 else X).unit()
 cube(m,(a+b)*.5,d*.5,u*r,d.cross(u).unit()*(w or r),c)
def box(m,p,w,h,d,c):
 cube(m,p,X*(w*.5),Y*(h*.5),Z*(d*.5),c)
def shaft(m,p,levels,n=8):
 # Each tier has an independent shoulder and face colour.
 for a,b in zip(levels,levels[1:]):
  def ring(v):
   y,r,c=v
   return m.loop([p+V(r*cos(tau*(i+.5)/n),y,-r*sin(tau*(i+.5)/n))for i in range(n)],a[2])
  u,v=ring(a),ring(b)
  if a==levels[0]:m.cap(u[::-1])
  m.strip(u,v)
  if b==levels[-1]:m.cap(v)
iv='f6dfa8';stone='d8ba90';wet='446661';ox='377e72';ink='2a4247';rust='c25028';sun='ffb849';deep='314e52'

def section(m,name):
 key=name.replace(' ','')+('' if near else 'C')
 if near:parts.append(name)
 assert len(m.p)<65535
 m.write(key)
 print(key,len(m.p),len(m.t))

parts=[];checks=[];stones=[]
for basin in range(1,7):
 v,t=plate(basin)
 V0=[V(*p)for p in v];y=v[0][1]
 # A single cast bed. Survey points on both lips follow the actual curved stockades.
 def grid(i,j):
  edge=i==96;last=j==8
  return V0[(min(i,95)*8+min(j,7))*4+((2 if last else 3) if edge else int(last))]
 def P(i,j,d):
  a=int(i);b=int(j)
  def line(k):
   p=grid(k,b)
   return p if b==8 else mix(p,grid(k,b+1),j-b)
  return (line(a) if a==96 else mix(line(a),line(a+1),i-a))-Y*d
 thick=.47
 raw=geo(next(r[0]for r in rows if r[2]==f'Stairs Sea fan {basin} islands'))[0]
 raw+=geo(next(r[0]for r in rows if r[2]==f'Stairs Sea fan {basin} fan roots'))[0]
 islands=[]
 for k in range(0,len(raw),56):
  ring=[V(*raw[k+j])for j in range(0,28,4)]
  assert all(raw[k+4*j+1]==ring[(j+1)%7]for j in range(7))
  c=sum(ring,V(0,0,0))*(1/7)
  if c[1]>y-thick+.001:continue
  a=min(range(96),key=lambda h:abs(grid(h,4)[0]-c[0]))
  islands.append((ring,c,a//16))
  stones.append((basin,k,c[0],c[1],c[2]))

 for r in rows:
  if not r[1].startswith(f'Wash Wader Salt {basin} '):continue
  v1,t1=geo(r[0]);low=min(q[1]for q in v1)
  assert y-.33<low<y-.3
  ends=set((x,z)for x,h,z in v1 if h<y-.231)
  for x,z in ends:checks.append((basin,r[0],x,y,z))
 for near in [True,False]:
  for j0 in range(0,96,16):
   m=Mesh()
   # Join duplicate stations so the underside is continuous, with no duplicate top faces.
   idx={}
   for i in range(j0,j0+17):
    for j in range(9):
     p=P(i,j,thick)
     idx[i,j]=m.loop([p],['718079','919181','858b7a','727e77'][(i//4+j//2+basin)%4])[0]
   for i in range(j0,j0+16):
    for j in range(8):
     a,b,c,d=[idx[k]for k in [(i,j),(i,j+1),(i+1,j+1),(i+1,j)]]
     m.t.extend([(a,c,b),(a,d,c)])
   # The front and back press into the vertical steel wall. End the side returns inside the curb.
   def side(A,B):
    m.cap(m.loop([A-Y*.012,B-Y*.012,B-Y*thick,A-Y*thick],wet))
   for i in range(j0,j0+16):
    side(grid(i,0),grid(i+1,0));side(grid(i+1,8),grid(i,8))
   end=0 if j0==0 else 96
   for j in (range(8) if j0 in (0,80) else []):
    a,b=grid(end,j),grid(end,j+1)
    side(*( (a,b) if end==96 else (b,a) ))
   # Each bent carries the pan between two real cutwater walls.
   # Flange and web are swept through the same cross sections. The
   # narrowed central crown leaves a clear lane underneath.
   for i in range(j0+2,j0+16,4):
    h=1 if basin<5 else (.66 if basin==5 else .225)
    def rib(width,d1,d2,c):
     old=None
     for j in range(9):
      q=(abs(4-j)*.25)**3
      low=.47+h*(.67+2.44*q)
      a=d1(low);b=d2(low)
      p=P(i,j,0)
      loop=m.loop([p+V(xx,-yy,0)for xx,yy in [(-width,b),(width,b),(width,a),(-width,a)]],c)
      if old is None:m.cap(loop[::-1])
      else:m.strip(old,loop)
      old=loop
     m.cap(old)
    rib(.39,lambda l:.418,lambda l:l,ox if basin%2==1 else wet)
    rib(.77,lambda l:l-.12,lambda l:l+.123,'b86039')
    if near:
     rib(.82,lambda l:.424,lambda l:.602,ink)
     rib(.225,lambda l:l+.112,lambda l:l+.16,stone)
     for j in [1,3,5,7]:
      low=.47+h*(.67+2.44*(abs(4-j)*.25)**3)
      p=P(i,j,0)
      box(m,p-Y*(low*.5+.151),1.22,low-.34,.216,deep)
      for s in [-1,1]:
       q=p+X*(.42*s)-Y*(low+.115)
       rod(m,q,q-Y*.089,.105,gold,6)
   # Narrow longitudinal tie beams. Smooth shoe lines follow the spill edges.
   for j in ([1,2,3,4,5,6,7] if near else [2,4,6]):
    major=j%2==0
    depth=.22 if major else .083
    width=.316 if major else .124
    vert=.435+depth
    old=None
    for i in range(j0,j0+17):
     p=P(i,j,0)
     loop=m.loop([p+V(0,-yy,z)for z,yy in [(-width,.427),(-width,vert),(width,vert),(width,.427)]],wet if major else '565e5b')[::-1]
     if old is None:m.cap(loop[::-1])
     else:m.strip(old,loop)
     old=loop
    m.cap(old)
    if near and major:
     for i in range(j0+4,j0+16,8):
      p=P(i,j,.65)
      # Clamped mineral drain plugs fed from the tray above.
      rod(m,p+Y*.12,p-Y*.112,.49,ink,12)
      rod(m,p-Y*.111,p-Y*.172,.372,rust,12)
      rod(m,p-Y*.169,p-Y*.202,.268,deep,12)
      for u in [-.1,.1]:
       box(m,p+V(u,-.21,0),.061,.049,.469,stone)
   # The original rocks have a seven-sided open skirt. Fit a tapered
   # base directly to each lower loop, sloping to shed brine.
   for ring,c,slot in islands:
    if slot!=j0//16:continue
    heel=c-Y*(.09+.154*(y-c[1]))
    for g,p in enumerate(ring):
     q=ring[g-1]
     n=(q-p).cross(heel-p)
     assert abs(n[1])>.001
     m.cap(m.loop([p,q,heel]if n[1]<0 else[q,p,heel],['475f55','526a5c','627864','535f50'][g%4]))
   section(m,'Bed '+str(basin)+' frame '+str(j0//16))
(D/'Parts.tsv').write_text(''.join(f"{s.replace(' ','')}\t{s}\n" for s in parts))
(D/'Ends.tsv').write_text(''.join('\t'.join(map(str,q))+'\n'for q in sorted(checks)))
(D/'Rocks.tsv').write_text(''.join('\t'.join(map(str,q))+'\n'for q in stones))
print('rock skirts',len(stones))
print('posts',len(set(q[1]for q in checks)),len(checks))
