from pathlib import Path
import math,struct,collections
here=Path('Tools/Fathom')
out=here/'Output'
def read(name):
 b=(out/(str(name)+'.raw')).read_bytes()
 nv,nt=struct.unpack_from('<2i',b)
 return list(struct.iter_unpack('<6f4s4f',b[8:8+nv*44])),list(struct.iter_unpack('<3i',b[8+nv*44:]))

from math import sin,cos,tau,hypot,dist
def sub(a,b):return tuple(x-y for x,y in zip(a,b))
def dot(a,b):return sum(x*y for x,y in zip(a,b))
def norm(a):return math.sqrt(dot(a,a))
def unit(a):return tuple(x/norm(a) for x in a)
def mid(a,b):return tuple((x+y)/2 for x,y in zip(a,b))
def yset(a,y):return a[0],y,a[2]
def drop(a,d):return yset(a,a[1]-d)
def cross(a,b):return a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]
def tint(h):return bytes.fromhex(h+'ff')
class Surface:
 def __init__(self):
  self.v=[];self.t=[];self.ids={}
 def add(self,p):
  if p not in self.ids:self.ids[p]=len(self.v);self.v.append(p)
  return self.ids[p]
 def copy(self,v,t):
  for tri in t:self.t.append(tuple(self.add(v[j]) for j in tri))
 def sheet(self,pts,col='285c57',uv=None,flip=True):
  normal=unit(cross(sub(pts[1],pts[0]),sub(pts[2],pts[0])))
  if flip:normal=tuple(-x for x in normal)
  color=tint(col) if type(col)==str else col
  ix=[self.add((*p,*normal,color,*st))for p,st in zip(pts,uv or [(.5,0,0,1)]*len(pts))]
  for i in range(1,len(ix)-1):
   t=(ix[0],ix[i],ix[i+1])
   self.t.append(t[::-1]if flip else t)
 def write(self,name):
  with (out/(str(name)+'.fit')).open('wb')as f:
   f.write(struct.pack('<2i',len(self.v),len(self.t)*3))
   for p in self.v:f.write(struct.pack('<6f4s4f',*p))
   for t in self.t:f.write(struct.pack('<3i',*t))
  return len(self.t)

from math import pi
# The floor mosaic, wall scales and clearance marks share the existing pier finish.
m=Surface()
ink='143039';green='146065';jade='3c9b8c';clay='bc5031';pearl='ffe8b0';brass='dda049'
def patch(pts,c):
 p=[at(*q) for q in pts]
 m.sheet(p,c,flip=dot(cross(sub(p[1],p[0]),sub(p[2],p[0])),face)<0)
def bar(x,y,w,h,c,d):
 patch([(x+i*w*.5,y+j*h*.5,d)for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]],c)
def coin(x,y,r,c,d,n=12):
 patch([(x+r*cos(i*tau/n),y+r*sin(i*tau/n),d)for i in range(n)],c)
# Gauges read depth relative to the local surface. Count the pips to the right.
for sign in (-1,1):
 face=(0,0,-sign)
 def at(x,y,d):return x,y,-71+sign*(5-d)
 for x,level in ([(58.4,-.608),(62.34,-.41)] if sign>0 else [(61.05,-.608),(64.12,-.41)]):
  bar(x,-2.77,.66,5.08,ink,.005)
  for q in (-1,1):
   bar(x+q*.303,-2.77,.023,5.03,brass,.008)
   for i in range(6):coin(x+.297*q,-.325-i*.98,.025,pearl,.011,7)
  for j in range(17):
   h=level-.25*j
   if j%4:
    bar(x-.109,h,.295 if j%2==0 else .16,.033,j%2==0 and brass or jade,.009)
   else:
    bar(x,h,.532,.063 if j else .092,pearl,.009)
    if j:
     bar(x,h-.145,.5,.153,clay if j%8 else green,.009)
     for k in range(j//4):
      coin(x+(k-(j//4-1)*.5)*.108,h-.145,.039,pearl,.012)
  # A shell-shaped pointer is aligned with the surface.
  for s in (-1,1):
   patch([(x,level,.012),(x+s*.19,level+.118,.012),(x+s*.08,level+.147,.012)],brass)
 for level,start,end in [(-.608,53.06,61.98),(-.41,62.02,66.94)]:
  for j in range(1,5):
   y=level-j
   for k in range(round(end-start)):
    x=start+(end-start)*(k+.5)/round(end-start)
    if min(abs(x-n) for n in (58.4,61.05,64.12,62.34))>.64:bar(x,y,.45,.03,brass if j%2 else jade,.003)
# Level lines on the long turn, indexed by one to four gold lozenges.
for sign in (-1,1):
 face=(-sign,0,0)
 def at(x,y,d):return 60+sign*(7-d),y,-71+x
 level=-.608 if sign==-1 else -.41
 for j in range(1,5):
  y=level-j
  bar(0,y,9.91,.086,ink,.003)
  bar(0,y,9.91,.036,jade if j%2 else brass,.005)
  for a in [-3,0,3]:
   bar(a,y,1.15,.33,ink,.008)
   for n in range(j):
    x=a+.24*(n-(j-1)*.5)
    patch([(x-.089,y,.012),(x,y+.113,.012),(x+.089,y,.012),(x,y-.113,.012)],pearl)
# Inlaid spiral modelled as a sequence of chambers with a widening mouth.
face=(0,1,0)
def at(x,y,d):return 60+x,-5.40+d,-71+y
def polar(r,a,h):return r*cos(a),r*sin(a),h
def arc(a,b,p,q,c,h,n):
 for k in range(n):
  u=a+(b-a)*k/n;v=a+(b-a)*(k+1)/n
  patch([polar(p,u,h),polar(q,u,h),polar(q,v,h),polar(p,v,h)],c)
coin(0,0,2.14,ink,.004,80)
arc(0,tau,2.04,2.104,brass,.007,80)
arc(0,tau,1.807,1.843,green,.007,80)
for i in range(32):
 a=tau*i/32
 coin(1.94*cos(a),1.94*sin(a),.050 if i%4==0 else .029,pearl,.011,8)
def turn(t,w):
 theta=t*1.94*tau+.19
 return polar(.09*math.exp(2.994*t)*w,theta,.01)
for j in range(26):
 u=j/26+.002;v=(j+1)/26-.002
 color=[jade,'57afa0','78c3af',pearl,brass,clay][(j//3)%6]
 for k in range(6):
  a=u+(v-u)*k/6;b=u+(v-u)*(k+1)/6
  for w,q,c in [(.27,.81,color),(.825,1,pearl)]:
   patch([turn(a,w),turn(a,q),turn(b,q),turn(b,w)],c)
coin(0,0,.086,pearl,.012)
# Chevron trains point towards the submerged ends of the striped slips.
for sign in [-1,1]:
 for j in range(4):
  cx=sign*(2.35+j*.48);cy=sign*(-.64-.34*j)
  for s in (-1,1):
   def point(u,v):return (cx+sign*(.83*u+.558*v),cy+sign*(-.558*u+.83*v),.007)
   patch([point(.2,0),point(-.064,.35*s),point(-.198,.35*s),point(.041,0)],brass if j%2 else pearl)
print('Inlays',len(m.v),m.write('Depth'))
