# Mesh and grouping primitives adapted from the White Beds in Tools/Holdfast.
import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Buttress')
D=shop.D=root/'Output'
def table(name):return [row.split('\t')for row in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def clusters(i,pred):
 v,t=raw(i)
 keys={j:tuple(round(q[k],3)for k in range(3))for j,q in enumerate(v)if pred(q)}
 groups={p:p for p in keys.values()}
 def leader(p):
  while groups[p]!=p:
   groups[p]=groups[groups[p]]
   p=groups[p]
  return p
 for tri in t:
  a=[keys[j]for j in tri if j in keys]
  for p in a[1:]:groups[leader(p)]=leader(a[0])
 out={}
 for p in groups:out.setdefault(leader(p),[]).append(p)
 return list(out.values())
def bounds(g):
 return [(min(q[k]for q in g),max(q[k]for q in g))for k in range(3)]
def centre(g):
 return V(*((a+b)/2 for a,b in bounds(g)))
def dims(g):return tuple(round(b-a,2)for a,b in bounds(g))

from math import sin,cos,pi,tau
import random
rng=random.Random(349)
def above(p,y):return V(p[0],y,p[2])
def flat(p):return above(p,0)
def horizontal(a):return X*cos(a)+Z*sin(a)
def dist(a,b):return math.dist(flat(a),flat(b))
def bed(p):
 x,_,z=p
 a=int(x//4)*4;b=int(z//4)*4
 return sum(grid[a+i,b+j]*(1-abs(x-a-i)/4)*(1-abs(z-b-j)/4)for i in (0,4)for j in (0,4))
def toe(p,r):return min(bed(p+horizontal(k*pi/4)*r)for k in range(8))-1.35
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

grid={(int(x),int(z)):float(y)for x,z,y,n in table('Bed')if n=='Skein 01 Silt shelf'}
