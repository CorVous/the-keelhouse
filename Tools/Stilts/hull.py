from pathlib import Path
import struct,math,random
from math import sin,cos,pi,tau
from collections import Counter,defaultdict
D=Path('Tools/Stilts/Output')
def raw(i):
 b=(D/f'{i}.raw').read_bytes()
 nv,nt=struct.unpack_from('<2i',b)
 return list(struct.iter_unpack('<3f',b[8:8+nv*12])),list(struct.iter_unpack('<3i',b[8+nv*12:]))
def table(name):return [row.split('\t')for row in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
data={i:r[1]for i,r in enumerate(table('Survey'))}
class V(tuple):
 def __new__(cls,*a):return tuple.__new__(cls,a)
 def __add__(s,b):return V(*(i+j for i,j in zip(s,b)))
 def __sub__(s,b):return V(*(i-j for i,j in zip(s,b)))
 def __mul__(s,b):return V(*(i*b for i in s))
 def dot(s,b):return sum(i*j for i,j in zip(s,b))
 def unit(s):return s*(1/math.sqrt(s.dot(s)))
 def cross(s,b):
  x,y,z=s;a,c,d=b
  return V(y*d-z*c,z*a-x*d,x*c-y*a)
X=V(1,0,0);Y=V(0,1,0);Z=V(0,0,1)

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

def above(p,y):return V(p[0],y,p[2])
def flat(p):return above(p,0)
def horizontal(a):return X*cos(a)+Z*sin(a)
def dist(a,b):return math.dist(flat(a),flat(b))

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
chunks={}
feet=[];contacts=[];archive=[]

def rod(m,a,b,r,c,n=7,r2=None,cc=None):
 # Ring coordinates follow a right-handed frame about the axis.
 d=(b-a).unit();u=d.cross(Y if abs(d[1])<.97 else X).unit();v=d.cross(u)
 radial=[u*cos(tau*i/n)+v*sin(tau*i/n)for i in range(n)]
 x=m.loop([a+q*r for q in radial],c);y=m.loop([b+q*(r2 or r)for q in radial],cc or c)
 m.strip(x,y);m.cap(x[::-1]);m.cap(y)

# Index the current triangular shelf in 8 m cells.
cells=defaultdict(list)
def index():
 v,t=raw("Shelf")
 for tri in t:
  a,b,c=[v[j]for j in tri]
  x,y,z=zip(a,b,c)
  if max(x)<690 or min(x)>1210 or max(z)<-1590 or min(z)>-410:continue
  for i in range(int(min(x)//8),int(max(x)//8)+1):
   for j in range(int(min(z)//8),int(max(z)//8)+1):cells[i,j].append((a,b,c))
index()
def bed(p):
 x,_,z=p
 for (a,y,b),(c,v,d),(e,w,f) in cells[int(x//8),int(z//8)]:
  den=(c-a)*(f-b)-(d-b)*(e-a)
  if not den:continue
  u=((x-a)*(f-b)-(z-b)*(e-a))/den
  k=((z-b)*(c-a)-(x-a)*(d-b))/den
  if min(u,k,1-u-k)>-1e-6:return y+(v-y)*u+(w-y)*k
 raise ValueError(p)
def rows(i):
 cutoff={39:-3.31,40:-5.96,52:-3.4,53:-4.88,56:-3.9,82:-4.95}.get(i,-6.95 if 63<=i<=77 else -5.58 if i>=58 else -8.15)
 posts=[]
 for g in clusters(data[i],lambda p:p[1]<cutoff):
  mid=V(*(sum(t)/len(g)for t in zip(*g)))
  p=V(*min(g,key=lambda v:math.dist(v,mid)))
  r=max(dist(p,v)for v in g)
  posts.append((p,r))
 return posts
