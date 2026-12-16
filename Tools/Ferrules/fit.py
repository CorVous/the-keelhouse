from pathlib import Path
import math,struct,collections
here=Path('Tools/Ferrules')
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

def mix(a,b,u):return tuple(x+(y-x)*u for x,y in zip(a,b))
def clamp(t):return max(0,min(1,t))
def ease(t):
 t=clamp(t);return t*t*(3-2*t)
def finish(i,m):
 assert max(max(t)for t in m.t)<len(m.v)<65535
 assert all(all(math.isfinite(x)for x in p[:6]) for p in m.v)
 counts.append([i,m.write(i)])
def alter(i,position,skip=()):
 v,t=read(i)
 m=Surface()
 m.v=[(*position(*p[:3]),*p[3:])for p in v]
 m.t=[r for j,r in enumerate(t)if j not in skip]
 return m
def plate(m,where,width,accent,mark):
 # x is measured across the sill, z along the path in the direction of travel.
 def field(pts,c,dy=0):
  p=[where(x,z,dy) for x,z in pts]
  m.sheet(p,c,flip=cross(sub(p[1],p[0]),sub(p[2],p[0]))[1]<0)
 w=width/2
 for s,e,c in [(0,.05,'283331'),(.05,.105,'e1a554'),(.105,.895,accent),(.895,.95,'e1a554'),(.95,1,'283331')]:
  field([(-w,s),(w,s),(w,e),(-w,e)],c)
 for x in [-w+.108,-w*.59,w*.59,w-.108]:
  for r,h,c in [(.045,.003,'814625'),(.03,.006,'ffbd65')]:
   field([(x+r*cos(tau*j/8),.5+r/.31*sin(tau*j/8)) for j in range(8)],c,h)
 # Inlaid pairs of curved half diamonds. The moving edge is legible in either direction.
 for sign in [-1,1]:
  for k in range(mark):
   x=sign*(.105+.127*k)
   for half in [-1,1]:
    field([(x,.5),(x+sign*.077,.5+half*.287),(x+sign*.122,.5+half*.287),(x+sign*.043,.5)],'efbd75',.0025)
counts=[]
# Meet the side of the old plank road squarely, then transition to the original skew and grade.
def mouth(i,k,bird,visible):
 v,t=read(i);m=Surface()
 m.copy(v,t[:k]+t[k+8:])
 row=t[k]
 a,b=[v[j][:3]for j in row[:2]]
 sign=1 if bird else -1
 x=683.058 if bird else 690.665
 start=-521.66 if bird else -594.34
 w=.995
 y=.639 if visible else .636
 def at(s,u,h):return x+sign*s,y+h,start+sign*(-.367+.387*u)
 if visible:plate(m,at,2*w,'286260' if bird else '88472b',1 if bird else 2)
 else:m.sheet([at(-w,1,0),at(w,1,0),at(w,0,0),at(-w,0,0)],flip=False)
 # The bearing closes the exposed end grain and both outer cheeks.
 for s in [-1,1]:
  f,g=at(w*s,0,0),at(w*s,1,0)
  m.sheet([f,g,drop(g,.236),drop(f,.236)],'413631',flip=s==-1)
 f,g=at(-w,0,0),at(w,0,0)
 m.sheet([f,g,drop(g,.236),drop(f,.236)],'3e3734',flip=False)
 m.sheet([drop(at(s*w,u,0),.236) for s,u in [(-1,0),(-1,1),(1,1),(1,0)]],'313f40')
 # Integrate a piecewise linear slope profile, leaving the far-end tangent unchanged.
 span=dist(yset(mid(a,b),0),yset(at(0,1,0),0));rise=a[1]-y
 slope=.1704 if bird else .00436
 p=.22;q=.68;top=(rise/span-slope*(1-q)/2)/(q-p/2+(1-q)/2)
 def section(u):
  dy=top*u*u/(2*p) if u<p else top*(u-p/2)
  if u>q:dy+=(slope-top)*(u-q)**2/(2*(1-q))
  return [yset(mix(at(s*w,1,0),z,u),y+dy*span)for s,z in [(-1,a),(1,b)]]
 for j in range(20):
  r=j/20;s=(j+1)/20
  l0,r0=section(r);l1,r1=section(s)
  uv=[(xx*2.752,3+u*10,2.752,42)for xx,u in [(0,s),(1,s),(1,r),(0,r)]]
  m.sheet([l1,r1,r0,l0],v[row[0]][6],uv,False)
  m.sheet([drop(l0,.236),drop(r0,.236),drop(r1,.236),drop(l1,.236)],'243939',flip=False)
  for left,f,g in [(True,l0,l1),(False,r0,r1)]:
   m.sheet([f,g,drop(g,.236),drop(f,.236)],'423734',flip=left)
 print(i,'slope',round(top,4),'height',round(a[1],4))
 finish(i,m)
for i,k in [(21,532),(22,194),(25,448),(26,100)]:mouth(i,k,i<25,i%2==1)
# Recut the lower ends of the paired beams. Leave the far shoe in place.
for i in (23,24,27):
 bird=i!=27
 def trim(x,y,z):
  if bird and abs(z+522.43)<.15:return (x+(x-683.06)*.028,y-.065,z+.79)
  if not bird and abs(z+593.54)<.32:return (690.665+(x-690.79)*1.037,y-.025,z-.82-(x-690.79)*.1563)
  return x,y,z
 finish(i,alter(i,trim))
# The Seedfall road and its far model descend together, clearing the top of the quay.
for i in [35,36,37]:
 def nest(x,y,z):
  return x,y-(.028 if i==37 else .024)*ease((x-366.95)/2),z
 m=alter(i,nest)
 if i==35:
  def pos(s,u,h):
   x=368.65+.30*u
   return x,nest(x,.923,0)[1]+.003+h,-551.95+s
  plate(m,pos,1.775,'28605d',3)
 finish(i,m)
def guard(m,kind):
 # Piles that take the ends of both rails. Acorns mark entry to the Wood.
 def circle(r,y,count):
  return [(742.052+r*cos(tau*k/count),y,-574+side*1.45+r*sin(tau*k/count))for k in range(count)]
 for side in [-1,1]:
  if kind==6:
   profile=[(-4.08,.119,'362e2c'),(.48,.119,'193239'),(.622,.112,'a36332'),(.648,.127,'dc9951'),(.692,.127,'754222'),(.706,.113,'21635f'),(.797,.106,'204442'),(.823,.1,'d0954b'),(.85,.1,'51331e'),(.862,.085,'263934'),(1.054,.077,'b77838'),(1.083,.088,'25544e'),(1.136,.088,'eabc70'),(1.154,.081,'273c39'),(1.52,.076,'88512c'),(1.546,.094,'d39143'),(1.60,.094,'694125'),(1.612,.093,'284d4a'),(1.734,.093,'774322'),(1.744,.114,'e5ad5f'),(1.769,.114,'23423d'),(1.784,.084,'7e4c2a'),(1.812,.111,'c88336'),(1.856,.126,'87512e'),(1.869,.117,'305957'),(1.903,.111,'408479'),(1.972,.088,'367468'),(2.019,.043,'fbba54'),(2.051,.016,'bb8437')]
   count=12
  elif kind==8:
   profile=[(-4.08,.11,'352f2c'),(.69,.11,'264343'),(1.735,.086,'be7c40'),(1.868,.112,'38766a'),(2.032,.028,'ad7537')]
   count=7
  else:
   profile=[(-4.08,.113,'264343'),(.64,.113,'264343'),(2.038,.095,'264343')]
   count=8
  for (y,r,c),(h,s,_) in zip(profile,profile[1:]):
   a=circle(r,y,count);b=circle(s,h,count)
   for j in range(count):m.sheet([a[j-1],b[j-1],b[j],a[j]],c,flip=False)
  m.sheet(circle(profile[-1][1],profile[-1][0],count),profile[-1][2])
  m.sheet(circle(profile[0][1],profile[0][0],count),profile[0][2],flip=False)
# Stop the spur at the pale stone. Under the timber use one sloping contact strip.
for i in (6,7,8):
 def spur(x,y,z):
  if x<740.96:return x,y,z
  if y>.64:return x,y,z
  if i==8:return (min(x,742),y,z)
  if abs(x-742.05)<.0002:x=742.
  if abs(y-.636)<.0001:
   y-=.016*ease((x-741.01)/.99)
  elif abs(y-.62)<.0001:y-=.021*ease((x-741.01)/.99)
  return x,y,z
 omit=set(range(8,16)) if i==8 else set(range(20,116))|set(range(132,228))
 if i==7:omit.update(range(244,292))
 m=alter(i,spur,omit)
 guard(m,i)
 if i==6:
  def pos(s,u,h):
   x=741.808+.192*u
   return x,.625-.002*u+h,-574+s
  plate(m,pos,2.418,'325953',2)
 if i==7:
  for k in range(12):
   def point(z,j):
    x=740.98+1.02*j/12
    return x,.636-.016*ease((x-741.01)/.99),z
   m.sheet([point(-575.28,k),point(-572.72,k),point(-572.72,k+1),point(-575.28,k+1)],flip=False)
 finish(i,m)
# Ease into the wet slope from the flat top. The toe and submerged extension stay put.
for i in range(44,60):
 v,t=read(i)
 a,b=[v[j][:3]for j in t[0][:2]]
 c,d=[v[j][:3]for j in t[2][:2]]
 length=dist(yset(a,0),yset(c,0));slope=(c[1]-a[1])/length
 m=Surface()
 m.copy(v,t[:2]+t[4:])
 # Ease the first 19 cm and return to the original gradient over the next metre.
 # The peak offset stays underneath the existing painted edge.
 def grade(s):
  h=.19;end=1.24;tail=.33
  peak=(end-tail*.5)/(end-(h+tail)*.5)
  if s<=h:return peak*s*s/(2*h)
  if s>=end:return s
  return peak*(s-h*.5)-(peak-1)*max(0,s-end+tail)**2/(2*tail)
 def section(s):
  return [yset(mix(p,q,s/length),a[1]+slope*grade(s))for p,q in [(a,c),(b,d)]]
 cuts=[.19*j/8 for j in range(9)]+[.91+.33*j/6 for j in range(7)]+[length]
 for u,w in zip(cuts,cuts[1:]):
  e,f=section(u);g,h=section(w)
  uv=[(x*2.36,8+s*34/length,2.36,42)for x,s in [(0,w),(1,w),(1,u),(0,u)]]
  m.sheet([g,h,f,e],v[t[2][0]][6],uv,False)
 finish(i,m)
(out/'Plan.tsv').write_text(''.join(f'{i}\t{n}\n' for i,n in counts))
assert len(counts)==29
