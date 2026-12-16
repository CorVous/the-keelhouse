import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Rivetwork')
D=shop.D=root/'Output'
def tops(i,minArea=.15):
 v,t=raw(i)
 for j,tri in enumerate(t):
  a,b,c=[V(*v[k][:3])for k in tri]
  n=(b-a).cross(c-a)
  if n[1]>2*minArea:yield j,n[1]*.5,v[tri[0]][6].hex(),[a,b,c]
def pp(a):return ','.join(str(round(x,3))for x in a)

from math import sin,cos,tau,sqrt
def ease(a,b,z):
 t=min(1,max(0,(z-a)/(b-a)))
 return t*t*(3-2*t)
def ribs():
 for s in (-1,1):
  v,t=raw((s+1)//2)
  coords=set(tuple(round(a,1)for a in q[:3])for q in v)
  def exists(p):
   return any(tuple(round(a+b,1)for a,b in zip(p,d))in coords for d in [V(0,0,0),X*.01,X*-.01,Y*.01,Y*-.01,Z*.01,Z*-.01])
  for j,z in enumerate([-3350,-3030,-2630,-2320,-2050,-1790,-1510,-1240,-980,-730,-470,-220,30,285,530,760,990,1220,1450,1670,1870,2070,2260,2440,2600,2740,2880]):
   x=530+s*(655+375*ease(-3320,-560,z)+132*ease(-410,1270,z)-580*ease(1770,3020,z))
   h=112+128*ease(-3270,300,z)+93*ease(250,1870,z)-124*ease(2020,3020,z)
   width=34+31*ease(-3000,200,z)
   for face in (-1,1):
    a=V(x+s*(23+face*205),28,z)
    b=V(x+s*(3+face*89),h+11,z)
    if not exists(a+Z*(width*.70))or not exists(b+Z*(width*.48)):
     print('Skip modified rib',s,z,face);continue
    yield s,j,face,a,b,width
def collars():
 for i,r in enumerate([62,57,79,96,80,101,138,89,143],3):
  v,t=raw(i)
  golds=[q for q in v if q[6].hex()=='f0aa4dff']
  assert len(golds)==2688
  center=V(*(sum(p[j]for p in golds)/len(golds)for j in range(3)))
  # Sample the fluted shaft across the complete depth of the shoe.
  ring=[]
  for tri in t:
   q=[V(*v[k][:3])-center for k in tri]
   for a,b in zip(q,q[1:]+q[:1]):
    if abs(a[1])<8:ring.append(a)
    for h in (-8,8):
     if (a[1]-h)*(b[1]-h)<0:ring.append(a+(b-a)*((h-a[1])/(b[1]-a[1])))
  yield i,center,r,max(math.hypot(a[0],a[2])for a in ring)+.85

def survey():
 with (D/'solids.tsv').open('w')as f:
  for s,j,face,a,b,w in ribs():
   d=(b-a).unit()
   n=V(d[1],-d[0],0)*(s*face)
   for k in [1,-1]:
    for l in range(20):
     mid=a+(b-a)*((l+.5)/20)+Z*(k*w*.29)+n*2.6
     print(f'R{s}_{j}_{face}_{k}_{l}',pp(mid),pp(d),pp(V(5.8,math.dist(a,b)/40+1,6)),file=f)
  for i,c,r,rho in collars():
   print(i,pp(c),r,rho)
   for j in range(32):
    d=V(cos(tau*j/32),0,sin(tau*j/32))
    print(f'P{i}_{j}',pp(c+d*(rho-4)),pp(Y),pp(V(11,15,rho*.106)),pp(d),file=f)
if __name__=='__main__':survey()
